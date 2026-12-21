using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using GarageGroup.Infra;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace GarageGroup.Internal.Timesheet;

internal static class ManagerAccessMiddleware
{
    private const string Role = "Timesheet.Manager";

    private static readonly JsonWebTokenHandler Handler = new();

    internal static EndpointApplication UseManagerAccess(this EndpointApplication builder)
    {
        builder.Use(async (HttpContext context, RequestDelegate next) =>
        {
            if (IsRestricted(context.Request.Path.Value) && await HasAccessAsync(context) is false)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;

                return;
            }

            await next(context);
        });

        ((ISwaggerBuilder)builder).Use(ConfigureSwagger);

        return builder;
    }

    private static bool IsRestricted(string? path)
    {
        var route = path?.Trim('/');

        return string.Equals(route, "searchUsers", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(route, "getPtoRequestsByUser", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(route, "getTimesheetsByUser", StringComparison.OrdinalIgnoreCase);
    }

    private static void ConfigureSwagger(OpenApiDocument document)
    {
        foreach (var (path, item) in document.Paths)
        {
            if (IsRestricted(path) is false || item.Operations is null)
            {
                continue;
            }

            foreach (var operation in item.Operations.Values)
            {
                operation.Extensions ??= new Dictionary<string, IOpenApiExtension>();
                operation.Extensions["x-required-roles"] = new JsonNodeExtension(new JsonArray(JsonValue.Create(Role)));
            }
        }
    }

    internal sealed record class ManagerAccessOptions(TokenValidationParameters? Validation, string? BotClientId);

    internal static TokenValidationParameters? BuildValidation(IConfiguration config)
    {
        if (Guid.TryParse(config["ManagerAccess:TenantId"], out var tenant) is false ||
            Guid.TryParse(config["ManagerAccess:Audience"], out var audience) is false)
        {
            return null;
        }

        var issuer = $"https://login.microsoftonline.com/{tenant}/v2.0";

        return new()
        {
            ValidAudience = audience.ToString(),
            ValidIssuer = issuer,
            ValidateIssuerSigningKey = true,
            ConfigurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                issuer + "/.well-known/openid-configuration", new OpenIdConnectConfigurationRetriever())
        };
    }

    private static async Task<bool> HasAccessAsync(HttpContext context)
    {
        var options = context.RequestServices.GetRequiredService<ManagerAccessOptions>();
        var validation = options.Validation;

        if (validation is null ||
            AuthenticationHeaderValue.TryParse(context.Request.Headers.Authorization, out var header) is false ||
            header.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase) is false ||
            string.IsNullOrEmpty(header.Parameter))
        {
            return false;
        }

        var result = await Handler.ValidateTokenAsync(header.Parameter, validation);

        if (result.IsValid is false || result.ClaimsIdentity.FindFirst("azp")?.Value is not string clientId)
        {
            return false;
        }

        return (clientId == validation.ValidAudience || clientId == options.BotClientId) &&
            result.ClaimsIdentity.HasClaim("roles", Role) &&
            result.ClaimsIdentity.FindFirst("scp")?.Value.Split(' ').Contains("default", StringComparer.Ordinal) is true &&
            result.ClaimsIdentity.HasClaim(static claim => claim.Type is "systemUserId") &&
            Guid.TryParse(result.ClaimsIdentity.FindFirst("oid")?.Value, out _);
    }
}
