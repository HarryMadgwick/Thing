$ErrorActionPreference='Stop'
& "$PSScriptRoot/Start-Everling.ps1" -Smoke -Headless
try {
    $uri = 'http://127.0.0.1:8766/v1/state'
    $before = Invoke-RestMethod $uri
    python -c "from websockets.sync.client import connect;import json; c=connect('ws://127.0.0.1:8766/v1/live'); a,b=[json.loads(c.recv(timeout=5)) for i in range(2)];assert b['seq']>a['seq'];print(a['seq'],b['seq']);c.close()"
    if ($LASTEXITCODE) { throw 'Live stream failed' }
    $after = Invoke-RestMethod $uri
    if ($after.seq -le $before.seq) { throw 'Clock stalled' }
    $after | Select-Object identity,seq,action
} finally {
    & "$PSScriptRoot/Stop-Everling.ps1" -Smoke
    Start-Sleep -Seconds 2
    Get-Content "$(Split-Path $PSScriptRoot)/Data/Smoke/server.log" -Tail 5
}
