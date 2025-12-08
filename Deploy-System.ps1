# Deploy-System.ps1
# Automated Docker deployment for Patient Care Management System

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet('deploy', 'start', 'stop', 'restart', 'logs', 'backup', 'clean', 'status')]
    [string]$Action
)

$ErrorActionPreference = "Stop"
$ProjectRoot = $PSScriptRoot

Write-Host "Patient Care Management System - Docker Deployment" -ForegroundColor Cyan
Write-Host "=" * 60 -ForegroundColor Cyan
Write-Host ""

function Test-Prerequisites {
    Write-Host "Checking prerequisites..." -ForegroundColor Yellow
    
    # Check Docker
    try {
        $dockerVersion = docker --version
        Write-Host "  [OK] Docker installed: $dockerVersion" -ForegroundColor Green
    } catch {
        Write-Host "  [ERROR] Docker not found. Please install Docker Desktop." -ForegroundColor Red
        Write-Host "    Download from: https://www.docker.com/products/docker-desktop" -ForegroundColor Yellow
        exit 1
    }
    
    # Check Docker Compose
    try {
        $composeVersion = docker-compose --version
        Write-Host "  [OK] Docker Compose installed: $composeVersion" -ForegroundColor Green
    } catch {
        Write-Host "  [ERROR] Docker Compose not found." -ForegroundColor Red
        exit 1
    }
    
    # Check if Docker is running
    try {
        docker ps | Out-Null
        Write-Host "  [OK] Docker daemon is running" -ForegroundColor Green
    } catch {
        Write-Host "  [ERROR] Docker daemon is not running. Please start Docker Desktop." -ForegroundColor Red
        exit 1
    }
    
    Write-Host ""
}

function Initialize-Environment {
    Write-Host "Initializing environment..." -ForegroundColor Yellow
    
    if (-not (Test-Path "$ProjectRoot\.env")) {
        if (Test-Path "$ProjectRoot\.env.example") {
            Copy-Item "$ProjectRoot\.env.example" "$ProjectRoot\.env"
            Write-Host "  [OK] Created .env file from .env.example" -ForegroundColor Green
            Write-Host "  [WARNING] IMPORTANT: Edit .env file and set secure passwords!" -ForegroundColor Yellow
            Write-Host "     - DB_PASSWORD" -ForegroundColor Yellow
            Write-Host "     - JWT_SECRET" -ForegroundColor Yellow
            Write-Host ""
            
            $response = Read-Host "Do you want to edit .env now? (y/n)"
            if ($response -eq 'y') {
                notepad "$ProjectRoot\.env"
                Read-Host "Press Enter when done editing"
            }
        } else {
            Write-Host "  [ERROR] .env.example not found!" -ForegroundColor Red
            exit 1
        }
    } else {
        Write-Host "  [OK] .env file exists" -ForegroundColor Green
    }
    
    Write-Host ""
}

function Start-Deployment {
    Write-Host "Starting deployment..." -ForegroundColor Yellow
    Write-Host ""
    
    Test-Prerequisites
    Initialize-Environment
    
    Write-Host "Building Docker images..." -ForegroundColor Yellow
    docker-compose build --no-cache
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  [ERROR] Build failed!" -ForegroundColor Red
        exit 1
    }
    Write-Host "  [OK] Build completed" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "Starting services..." -ForegroundColor Yellow
    docker-compose up -d
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  [ERROR] Failed to start services!" -ForegroundColor Red
        exit 1
    }
    Write-Host "  [OK] Services started" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "Waiting for database to be ready..." -ForegroundColor Yellow
    Start-Sleep -Seconds 10
    
    Write-Host "Running database migrations..." -ForegroundColor Yellow
    docker-compose exec -T backend dotnet ef database update
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "  [WARNING] Migration failed. You may need to run it manually." -ForegroundColor Yellow
    } else {
        Write-Host "  [OK] Migrations completed" -ForegroundColor Green
    }
    Write-Host ""
    
    Show-Status
    
    Write-Host ""
    Write-Host "Deployment completed successfully!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Access your application:" -ForegroundColor Cyan
    Write-Host "   Frontend:  http://localhost" -ForegroundColor White
    Write-Host "   API:       http://localhost:5234" -ForegroundColor White
    Write-Host "   Swagger:   http://localhost:5234/swagger" -ForegroundColor White
    Write-Host ""
    Write-Host "Default login:" -ForegroundColor Cyan
    Write-Host "   Email:     admin@clinic.com" -ForegroundColor White
    Write-Host "   Password:  Admin@123" -ForegroundColor White
    Write-Host ""
}

function Start-Services {
    Write-Host "Starting services..." -ForegroundColor Yellow
    docker-compose start
    Start-Sleep -Seconds 5
    Show-Status
}

function Stop-Services {
    Write-Host "Stopping services..." -ForegroundColor Yellow
    docker-compose stop
    Write-Host "  [OK] Services stopped" -ForegroundColor Green
}

function Restart-Services {
    Write-Host "Restarting services..." -ForegroundColor Yellow
    docker-compose restart
    Start-Sleep -Seconds 5
    Show-Status
}

function Show-Logs {
    Write-Host "Showing logs (Ctrl+C to exit)..." -ForegroundColor Yellow
    Write-Host ""
    docker-compose logs -f --tail=100
}

function Backup-Database {
    $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
    $backupFile = "$ProjectRoot\backups\clinic_backup_$timestamp.sql"
    
    Write-Host "Creating database backup..." -ForegroundColor Yellow
    
    # Create backup directory
    if (-not (Test-Path "$ProjectRoot\backups")) {
        New-Item -ItemType Directory -Path "$ProjectRoot\backups" | Out-Null
    }
    
    docker-compose exec -T postgres pg_dump -U clinicuser ClinicDB > $backupFile
    
    if (Test-Path $backupFile) {
        $size = (Get-Item $backupFile).Length / 1KB
        Write-Host "  [OK] Backup created: $backupFile" -ForegroundColor Green
        Write-Host "  Size: $([math]::Round($size, 2)) KB" -ForegroundColor White
        
        # Keep only last 10 backups
        Get-ChildItem "$ProjectRoot\backups\clinic_backup_*.sql" | 
            Sort-Object LastWriteTime -Descending | 
            Select-Object -Skip 10 | 
            Remove-Item
        
        Write-Host "  [OK] Old backups cleaned (kept last 10)" -ForegroundColor Green
    } else {
        Write-Host "  [ERROR] Backup failed!" -ForegroundColor Red
    }
}

function Clean-System {
    Write-Host "Cleaning system..." -ForegroundColor Yellow
    Write-Host "  [WARNING] This will remove all containers, volumes, and data!" -ForegroundColor Red
    $confirm = Read-Host "Are you sure? Type 'yes' to confirm"
    
    if ($confirm -eq 'yes') {
        Write-Host "  Stopping and removing containers..." -ForegroundColor Yellow
        docker-compose down -v
        Write-Host "  [OK] Cleanup completed" -ForegroundColor Green
    } else {
        Write-Host "  Cancelled" -ForegroundColor Yellow
    }
}

function Show-Status {
    Write-Host "System Status:" -ForegroundColor Cyan
    Write-Host ""
    docker-compose ps
    Write-Host ""
    
    # Check service health
    $services = @('backend', 'frontend', 'postgres')
    
    foreach ($service in $services) {
        $status = docker-compose ps -q $service
        if ($status) {
            $running = docker inspect -f '{{.State.Running}}' "clinic-$service" 2>$null
            if ($running -eq 'true') {
                Write-Host "  [OK] $service is running" -ForegroundColor Green
            } else {
                Write-Host "  [ERROR] $service is not running" -ForegroundColor Red
            }
        } else {
            Write-Host "  [ERROR] $service container not found" -ForegroundColor Red
        }
    }
    Write-Host ""
}

# Main execution
switch ($Action) {
    'deploy' { Start-Deployment }
    'start' { Start-Services }
    'stop' { Stop-Services }
    'restart' { Restart-Services }
    'logs' { Show-Logs }
    'backup' { Backup-Database }
    'clean' { Clean-System }
    'status' { Show-Status }
}

Write-Host ""
Write-Host "For more help, see DOCKER_QUICK_START.md" -ForegroundColor Gray
