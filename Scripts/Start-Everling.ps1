param([switch]$Headless,[switch]$Smoke)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$data = "$root\Data"
$arguments = '-m Backend.server'
if (!$Headless) { $arguments += ' --wait-for-view' }
if ($Smoke) { $data += '\Smoke'; $arguments += ' --smoke' }
$exe = "$root\Builds\Everling.exe"
if (!$Headless -and !(Test-Path $exe)) { throw 'Run Scripts/Unity.ps1 -Build or use -Headless' }
$python = "$root\.venv\Scripts\python.exe"
if (!(Test-Path $python)) { $python = (Get-Command python).Source }
$port = if ($Smoke) { 8766 } else { 8765 }
function Read-EverlingHealth {
    try { Invoke-RestMethod "http://127.0.0.1:$port/health" -TimeoutSec 1 } catch { return $null }
}
$health = Read-EverlingHealth
if ($health -and ($Smoke -or $health.service -ne 'everling' -or $health.version -ne 1)) { throw "Port $port in use" }
if (!$health) {
    New-Item -ItemType Directory -Force $data | Out-Null
    $proc = Start-Process $python -WorkingDirectory $root -ArgumentList $arguments -PassThru -WindowStyle Hidden -RedirectStandardError "$data\server.log"
    for ($i=0; $i -lt 30; $i++) {
        Start-Sleep -Milliseconds 400
        if ($proc.HasExited) { throw "Backend exited. Read $data\server.log" }
        $health = Read-EverlingHealth
        if ($health.service -eq 'everling') { break }
    }
    if ($health.service -ne 'everling') { throw "Health timeout. Check $data\server.log" }
}
$health
if (!$Headless) {
    if ($Smoke) { Start-Process $exe -WindowStyle Normal -ArgumentList '-everlingSmoke' }
    else { Start-Process $exe -WindowStyle Normal }
}
