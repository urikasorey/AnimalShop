# Script để chạy cả API và MVC song song

Write-Host "Starting Animal Shop - API & MVC" -ForegroundColor Green
Write-Host "=================================" -ForegroundColor Green
Write-Host ""

# Start API in background
Write-Host "Starting API on https://localhost:7000 ..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\AnimalShop.API'; dotnet run"

# Wait a bit for API to start
Start-Sleep -Seconds 3

# Start MVC in background
Write-Host "Starting MVC on https://localhost:7001 ..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\AnimalShop.MVC'; dotnet run"

Write-Host ""
Write-Host "Both applications are starting..." -ForegroundColor Green
Write-Host ""
Write-Host "API (Swagger): https://localhost:7000/swagger" -ForegroundColor Cyan
Write-Host "MVC (Web):     https://localhost:7001" -ForegroundColor Cyan
Write-Host ""
Write-Host "Press any key to stop all applications..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

# Kill all dotnet processes (optional - be careful in production)
# Get-Process -Name "dotnet" | Stop-Process -Force
