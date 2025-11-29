# Patient Care Management System - Automated Setup Script
# Run this script in PowerShell as Administrator

param(
    [string]$PostgresPassword = "123456",
    [switch]$SkipFrontend = $false,
    [switch]$ResetDatabase = $false
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Patient Care Management System Setup" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$ErrorActionPreference = "Stop"
$projectRoot = "d:\System Development\PatientCareManagementSystem"

# Function to check if command exists
function Test-Command {
    param($Command)
    $null -ne (Get-Command $Command -ErrorAction SilentlyContinue)
}

# Check prerequisites
Write-Host "1. Checking Prerequisites..." -ForegroundColor Yellow

if (-not (Test-Command "dotnet")) {
    Write-Host "   [ERROR] .NET SDK not found. Install from: https://dotnet.microsoft.com/download" -ForegroundColor Red
    exit 1
}
Write-Host "   [OK] .NET SDK found: $(dotnet --version)" -ForegroundColor Green

if (-not (Test-Command "node") -and -not $SkipFrontend) {
    Write-Host "   [ERROR] Node.js not found. Install from: https://nodejs.org/" -ForegroundColor Red
    Write-Host "   [INFO] Or run with -SkipFrontend to skip frontend setup" -ForegroundColor Yellow
    exit 1
}
if (Test-Command "node") {
    Write-Host "   [OK] Node.js found: $(node --version)" -ForegroundColor Green
}

$postgresService = Get-Service -Name "postgresql*" -ErrorAction SilentlyContinue
if (-not $postgresService) {
    Write-Host "   [ERROR] PostgreSQL service not found. Install from: https://www.postgresql.org/download/" -ForegroundColor Red
    exit 1
}
if ($postgresService.Status -ne "Running") {
    Write-Host "   [WARNING] PostgreSQL is not running. Starting service..." -ForegroundColor Yellow
    Start-Service $postgresService.Name
    Start-Sleep -Seconds 3
}
Write-Host "   [OK] PostgreSQL is running" -ForegroundColor Green

Write-Host ""

# Update connection string
Write-Host "2. Configuring Database Connection..." -ForegroundColor Yellow
$appsettingsPath = Join-Path $projectRoot "src\Clinic.Api\appsettings.json"

if (Test-Path $appsettingsPath) {
    $appsettings = Get-Content $appsettingsPath -Raw | ConvertFrom-Json
    $appsettings.ConnectionStrings.DefaultConnection = "Host=localhost;Port=5432;Database=ClinicDB;Username=postgres;Password=$PostgresPassword"
    $appsettings | ConvertTo-Json -Depth 10 | Set-Content $appsettingsPath
    Write-Host "   [OK] Connection string updated" -ForegroundColor Green
} else {
    Write-Host "   [ERROR] appsettings.json not found" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Build backend
Write-Host "3. Building Backend..." -ForegroundColor Yellow
Set-Location $projectRoot

Write-Host "   Restoring packages..." -ForegroundColor Gray
dotnet restore | Out-Null

Write-Host "   Building solution..." -ForegroundColor Gray
$buildOutput = dotnet build --no-restore 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "   [ERROR] Build failed:" -ForegroundColor Red
    Write-Host $buildOutput -ForegroundColor Red
    exit 1
}
Write-Host "   [OK] Backend built successfully" -ForegroundColor Green

Write-Host ""

# Setup database
Write-Host "4. Setting Up Database..." -ForegroundColor Yellow
Set-Location (Join-Path $projectRoot "src\Clinic.Infrastructure")

if ($ResetDatabase) {
    Write-Host "   Dropping existing database..." -ForegroundColor Gray
    dotnet ef database drop --force --startup-project ..\Clinic.Api 2>&1 | Out-Null
}

Write-Host "   Applying migrations..." -ForegroundColor Gray
$migrationOutput = dotnet ef database update --startup-project ..\Clinic.Api 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "   [ERROR] Migration failed:" -ForegroundColor Red
    Write-Host $migrationOutput -ForegroundColor Red
    Write-Host ""
    Write-Host "   [TIP] Check PostgreSQL password in appsettings.json" -ForegroundColor Yellow
    Write-Host "   [TIP] Ensure ClinicDB exists or will be created automatically" -ForegroundColor Yellow
    exit 1
}
Write-Host "   [OK] Database updated successfully" -ForegroundColor Green
Write-Host "   [INFO] Test data seeded (5 users, 5 roles)" -ForegroundColor Cyan

Write-Host ""

# Setup frontend
if (-not $SkipFrontend) {
    Write-Host "5. Setting Up Frontend..." -ForegroundColor Yellow
    Set-Location (Join-Path $projectRoot "frontend")
    
    if (Test-Path "node_modules") {
        Write-Host "   [INFO] node_modules exists, skipping install (use -ResetDatabase to clean)" -ForegroundColor Cyan
    } else {
        Write-Host "   Installing npm packages (this may take 2-3 minutes)..." -ForegroundColor Gray
        npm install 2>&1 | Out-Null
        if ($LASTEXITCODE -ne 0) {
            Write-Host "   [ERROR] npm install failed" -ForegroundColor Red
            exit 1
        }
    }
    Write-Host "   [OK] Frontend dependencies installed" -ForegroundColor Green
} else {
    Write-Host "5. Skipping Frontend Setup (-SkipFrontend flag)" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Setup Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

Write-Host "Next Steps:" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. Start Backend (PowerShell #1):" -ForegroundColor Yellow
Write-Host "   cd `"$projectRoot\src\Clinic.Api`"" -ForegroundColor White
Write-Host "   dotnet run" -ForegroundColor White
Write-Host "   -> API: https://localhost:5001" -ForegroundColor Gray
Write-Host "   -> Swagger: https://localhost:5001/swagger" -ForegroundColor Gray
Write-Host ""

if (-not $SkipFrontend) {
    Write-Host "2. Start Frontend (PowerShell #2):" -ForegroundColor Yellow
    Write-Host "   cd `"$projectRoot\frontend`"" -ForegroundColor White
    Write-Host "   npm run dev" -ForegroundColor White
    Write-Host "   -> Frontend: http://localhost:5173" -ForegroundColor Gray
    Write-Host ""
}

Write-Host "3. Login Credentials:" -ForegroundColor Yellow
Write-Host "   Username: admin" -ForegroundColor White
Write-Host "   Password: Admin@123" -ForegroundColor White
Write-Host ""

Write-Host "4. Test Users:" -ForegroundColor Yellow
Write-Host "   dr.smith / Admin@123 (Doctor)" -ForegroundColor Gray
Write-Host "   nurse.mary / Admin@123 (Nurse)" -ForegroundColor Gray
Write-Host "   cashier.bob / Admin@123 (Cashier)" -ForegroundColor Gray
Write-Host ""

Write-Host "Documentation:" -ForegroundColor Cyan
Write-Host "   - QUICK_START.md - Quick reference guide" -ForegroundColor Gray
Write-Host "   - SYSTEM_ANALYSIS_REPORT.md - Complete system analysis" -ForegroundColor Gray
Write-Host "   - README.md - Full documentation" -ForegroundColor Gray
Write-Host ""

Set-Location $projectRoot
