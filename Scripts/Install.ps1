$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot)
python -m venv .venv
if ($LASTEXITCODE) { throw 'Python venv failed' }
.\.venv\Scripts\python.exe -m pip install -r Backend/requirements.txt
if ($LASTEXITCODE) { throw 'Dependency install failed' }
