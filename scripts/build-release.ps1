param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"

Write-Host "[nw-esp] restoring packages..."
dotnet restore src/NwEspOverlay/NwEspOverlay.csproj

Write-Host "[nw-esp] publishing $Configuration ($Runtime)..."
dotnet publish src/NwEspOverlay/NwEspOverlay.csproj `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o ./dist/$Runtime

Write-Host "[nw-esp] done -> ./dist/$Runtime"
}