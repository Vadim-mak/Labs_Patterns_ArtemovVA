$ErrorActionPreference = 'Continue'
$failed = @()
for ($i = 1; $i -le 15; $i++) {
    $lab = 'Lab{0:D2}' -f $i
    $project = Join-Path $PSScriptRoot "$lab/src/$lab.csproj"
    Write-Host "`n===== $lab =====" -ForegroundColor Cyan
    dotnet build $project --configuration Release
    if ($LASTEXITCODE -ne 0) { $failed += $lab }
}
if ($failed.Count -gt 0) {
    Write-Host "Ошибки сборки: $($failed -join ', ')" -ForegroundColor Red
    exit 1
}
Write-Host "Все 15 проектов успешно собраны." -ForegroundColor Green
