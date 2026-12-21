#!/usr/bin/env bash
set -euo pipefail

client_id="${TIMESHEET_RESOURCE_CLIENT_ID:?}"
[[ "$client_id" =~ ^[0-9a-fA-F-]{36}$ ]] || { echo "Invalid Timesheet resource client ID" >&2; exit 1; }
graph="https://graph.microsoft.com/v1.0/applications"
app="$(az rest --method GET --url "$graph(appId='$client_id')?\$select=id,appRoles,api,identifierUris" --output json)"
jq -e --arg id "$client_id" '
  .api.requestedAccessTokenVersion == 2 and
  any(.identifierUris[]; endswith("/" + $id)) and
  any(.api.oauth2PermissionScopes[]; .isEnabled and .value == "default") and
  (.appRoles | type == "array")
' <<< "$app" >/dev/null || { echo "Unexpected Timesheet token audience or scopes" >&2; exit 1; }

if jq -e 'any(.appRoles[]; (.value | ascii_downcase) == "timesheet.manager")' <<< "$app" >/dev/null; then
  jq -e 'any(.appRoles[]; .value == "Timesheet.Manager" and .isEnabled and .allowedMemberTypes == ["User"])' <<< "$app" >/dev/null ||
    { echo "Incompatible Timesheet.Manager role. Review it in Entra." >&2; exit 1; }
  echo "Timesheet.Manager already exists."
  exit 0
fi

body="$(jq -c '{appRoles: ([.appRoles[] | del(.origin)] + [{
  id: "5a52be45-27d7-49ca-8b2e-f30a2be2edce",
  allowedMemberTypes: ["User"], displayName: "Timesheet Manager",
  description: "Search active employees and read their timesheets.",
  isEnabled: true, value: "Timesheet.Manager"
}])}' <<< "$app")"
az rest --method PATCH --url "$graph/$(jq -er '.id' <<< "$app")" --body "$body" --headers 'Content-Type=application/json' --output none
echo "Created Timesheet.Manager. Assign users separately in Enterprise Applications."
