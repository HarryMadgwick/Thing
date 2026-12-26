param([switch]$Soak)
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    $python = if (Test-Path .venv/Scripts/python.exe) { '.venv/Scripts/python.exe' } else { 'python' }
    & $python -m unittest discover -s Backend/tests -v
    if ($LASTEXITCODE) { throw 'Tests failed' }
    if ($Soak) {
        & $python -m Backend.soak
        if ($LASTEXITCODE) { throw 'Soak failed' }
    }
} finally { Pop-Location }
