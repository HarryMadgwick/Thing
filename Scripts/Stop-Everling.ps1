param([switch]$Smoke)
$data = "$(Split-Path $PSScriptRoot)\Data"
if ($Smoke) { $data += '\Smoke' }
New-Item -ItemType File -Force "$data\stop.request" | Out-Null
