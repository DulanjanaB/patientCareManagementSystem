# Start Both Backend and Frontend Servers
# This script opens two new PowerShell windows

param(
    [switch]$BackendOnly = $false,
    [switch]$FrontendOnly = $false
)

$projectRoot = "d:\System Development\PatientCareManagementSystem"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Starting Patient Care Management System" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Start Backend
if (-not $FrontendOnly) {
    Write-Host "Starting Backend API..." -ForegroundColor Yellow
    $backendPath = Join-Path $projectRoot "src\Clinic.Api"
    
    Start-Process powershell -ArgumentList @"
        -NoExit -Command `"
        Set-Location '$backendPath' ;
        Write-Host '========================================' -ForegroundColor Cyan ;
        Write-Host 'Backend API Server' -ForegroundColor Cyan ;
        Write-Host '========================================' -ForegroundColor Cyan ;
        Write-Host '' ;
        Write-Host 'Starting ASP.NET Core API...' -ForegroundColor Yellow ;
        Write-Host '' ;
        dotnet run ;
        Write-Host '' ;
        Write-Host 'Press any key to exit...' -ForegroundColor Red ;
        `$null = `$Host.UI.RawUI.ReadKey('NoEcho,IncludeKeyDown')
        `"
"@
    
    Write-Host "   [OK] Backend starting in new window..." -ForegroundColor Green
    Start-Sleep -Seconds 2
}

# Start Frontend
if (-not $BackendOnly) {
    Write-Host "Starting Frontend..." -ForegroundColor Yellow
    $frontendPath = Join-Path $projectRoot "frontend"
    
    if (-not (Test-Path (Join-Path $frontendPath "node_modules"))) {
        Write-Host "   [WARNING] node_modules not found. Run Setup-System.ps1 first!" -ForegroundColor Red
        Write-Host "   [INFO] Or run: cd frontend ; npm install" -ForegroundColor Yellow
    } else {
        Start-Process powershell -ArgumentList @"
            -NoExit -Command `"
            Set-Location '$frontendPath' ;
            Write-Host '========================================' -ForegroundColor Cyan ;
            Write-Host 'Frontend Development Server' -ForegroundColor Cyan ;
            Write-Host '========================================' -ForegroundColor Cyan ;
            Write-Host '' ;
            Write-Host 'Starting Vite Dev Server...' -ForegroundColor Yellow ;
            Write-Host '' ;
            npm run dev ;
            Write-Host '' ;
            Write-Host 'Press any key to exit...' -ForegroundColor Red ;
            `$null = `$Host.UI.RawUI.ReadKey('NoEcho,IncludeKeyDown')
            `"
"@
        
        Write-Host "   [OK] Frontend starting in new window..." -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Servers Starting..." -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

Start-Sleep -Seconds 3

Write-Host "Access URLs:" -ForegroundColor Cyan
if (-not $FrontendOnly) {
    Write-Host "   Backend API: https://localhost:5001" -ForegroundColor White
    Write-Host "   Swagger UI: https://localhost:5001/swagger" -ForegroundColor White
}
if (-not $BackendOnly) {
    Write-Host "   Frontend: http://localhost:5173" -ForegroundColor White
}
Write-Host ""

Write-Host "Login Credentials:" -ForegroundColor Cyan
Write-Host "   Username: admin" -ForegroundColor White
Write-Host "   Password: Admin@123" -ForegroundColor White
Write-Host ""

Write-Host "To stop servers:" -ForegroundColor Yellow
Write-Host "   - Press Ctrl+C in each server window, or" -ForegroundColor Gray
Write-Host "   - Close the PowerShell windows" -ForegroundColor Gray
Write-Host ""

Write-Host "Quick Tips:" -ForegroundColor Cyan
Write-Host "   - Backend logs show in API window" -ForegroundColor Gray
Write-Host "   - Frontend auto-reloads on code changes" -ForegroundColor Gray
Write-Host "   - Check browser console for frontend errors" -ForegroundColor Gray
Write-Host ""
