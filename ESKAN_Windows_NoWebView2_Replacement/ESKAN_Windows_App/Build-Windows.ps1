$ErrorActionPreference = 'Stop'
dotnet publish .\ESKAN.Company.Windows.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o .\publish
Write-Host 'Build complete. EXE is in .\publish' -ForegroundColor Green
