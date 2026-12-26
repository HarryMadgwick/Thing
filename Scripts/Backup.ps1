$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    $python = if (Test-Path .venv/Scripts/python.exe) { '.venv/Scripts/python.exe' } else { 'python' }
    & $python -m Backend.backup
    if ($LASTEXITCODE) { throw 'Backup failed' }
} finally { Pop-Location }
