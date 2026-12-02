#!/usr/bin/env bash
set -euo pipefail

required=(APIM_RESOURCE_GROUP APIM_SERVICE_NAME APIM_WEB_API_ID APIM_WEB_API_PATH APIM_SWAGGER_NAME APIM_DNS APIM_SUBKEY WEB_APP_NAME)
for variable in "${required[@]}"; do
  [[ -n "${!variable:-}" ]] || { echo "Missing $variable" >&2; exit 1; }
done

az apim api import \
  --resource-group "$APIM_RESOURCE_GROUP" \
  --service-name "$APIM_SERVICE_NAME" \
  --api-id "$APIM_WEB_API_ID" \
  --path "$APIM_WEB_API_PATH" \
  --service-url "https://${WEB_APP_NAME}.azurewebsites.net/" \
  --subscription-required false \
  --specification-format OpenApi \
  --specification-url "https://${APIM_DNS}/swagger/${APIM_SWAGGER_NAME}/swagger.json?subscription-key=${APIM_SUBKEY}" \
  --only-show-errors

echo "Swagger imported into APIM API '$APIM_WEB_API_ID'."

# The import replaces the API and drops its authorization server, so the developer portal loses the Authorization
# section of the test console. The server is bound again after every import
if [[ -n "${APIM_AUTHORIZATION_SERVER_ID:-}" ]]; then
  api_id="$(az apim api show \
    --resource-group "$APIM_RESOURCE_GROUP" \
    --service-name "$APIM_SERVICE_NAME" \
    --api-id "$APIM_WEB_API_ID" \
    --query id --output tsv --only-show-errors)"

  # The identifier goes into JSON and into nothing else, so only the characters APIM allows in it are accepted
  [[ "$APIM_AUTHORIZATION_SERVER_ID" =~ ^[A-Za-z0-9-]+$ ]] || { echo "Invalid APIM_AUTHORIZATION_SERVER_ID" >&2; exit 1; }
  body="{\"properties\":{\"authenticationSettings\":{\"oAuth2AuthenticationSettings\":[{\"authorizationServerId\":\"$APIM_AUTHORIZATION_SERVER_ID\"}]}}}"

  az rest --method PATCH \
    --url "https://management.azure.com${api_id}?api-version=2024-05-01" \
    --headers 'Content-Type=application/json' 'If-Match=*' \
    --body "$body" --output none --only-show-errors

  echo "Authorization server '$APIM_AUTHORIZATION_SERVER_ID' bound to APIM API '$APIM_WEB_API_ID'."
else
  echo "APIM_AUTHORIZATION_SERVER_ID is not set: the API is left without an authorization server."
fi
