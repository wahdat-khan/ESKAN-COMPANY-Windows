$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
Write-Host 'Building ESKAN COMPANY for Windows...' -ForegroundColor Cyan
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
  Write-Host ' .NET 8 SDK is not installed. Install it first: https://dotnet.microsoft.com/download/dotnet/8.0' -ForegroundColor Yellow
  exit 1
}
dotnet restore '.\ESKAN.Company.Windows.csproj'
dotnet publish '.\ESKAN.Company.Windows.csproj' -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o '.\publish'
Write-Host ''
Write-Host 'Build finished. Run: publish\ESKAN COMPANY.exe' -ForegroundColor Green
