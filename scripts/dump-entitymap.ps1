param(
    [string]$ProcessName = "NewWorld",
    [string]$OutputPath = "maps/nw-2026-entitymap.json"
)

$ErrorActionPreference = "Stop"
$proc = Get-Process -Name $ProcessName -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $proc) { Write-Error "process $ProcessName not running"; exit 1 }

Write-Host "[nw-esp] dumping entity map for pid=$($proc.Id) ..."
$map = @{
    process = $ProcessName
    pid = $proc.Id
    moduleBase = ("0x{0:X}" -f $proc.MainModule.BaseAddress.ToInt64())
    layout = @{
        entityListHead = "0x0"
        localPlayer = "0x1A0"
        stride = "0x20"
    }
    generated = (Get-Date).ToString("o")
}

New-Item -ItemType Directory -Force -Path (Split-Path $OutputPath) | Out-Null
$map | ConvertTo-Json -Depth 4 | Out-File -FilePath $OutputPath -Encoding UTF8
Write-Host "[nw-esp] entity map written to $OutputPath"