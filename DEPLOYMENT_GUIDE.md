# 🚀 Deployment Guide - Patient Care Management System

**Last Updated:** December 8, 2025  
**System Version:** 1.0  

---

## 📋 Table of Contents

1. [Deployment Options](#deployment-options)
2. [Prerequisites](#prerequisites)
3. [Option 1: Docker Deployment](#option-1-docker-deployment-recommended)
4. [Option 2: Windows Server (IIS)](#option-2-windows-server-iis)
5. [Option 3: Linux Server](#option-3-linux-server)
6. [Option 4: Cloud Deployment](#option-4-cloud-deployment)
5. [Database Migration](#database-migration)
6. [Environment Configuration](#environment-configuration)
7. [SSL/HTTPS Setup](#sslhttps-setup)
8. [Health Checks & Monitoring](#health-checks--monitoring)

---

## 🎯 Deployment Options

| Option | Best For | Complexity | Cost |
|--------|----------|------------|------|
| Docker | Quick deployment, portability | Medium | Low |
| Windows Server (IIS) | Windows infrastructure | Medium | Medium |
| Linux Server | Performance, cost | Low | Low |
| Azure | Scalability, managed services | High | Medium-High |
| AWS | Global reach, flexibility | High | Medium-High |

---

## ⚙️ Prerequisites

### All Deployments Need:
- PostgreSQL 16+ database server
- Domain name (optional but recommended)
- SSL certificate (Let's Encrypt or commercial)
- Firewall rules configured

### Minimum Server Requirements:
- **CPU:** 2 cores
- **RAM:** 4GB
- **Disk:** 20GB
- **Network:** 100 Mbps

### Recommended for Production:
- **CPU:** 4+ cores
- **RAM:** 8GB+
- **Disk:** 50GB+ SSD
- **Backup:** Daily automated backups

---

## 🐳 Option 1: Docker Deployment (Recommended)

### Step 1: Create Docker Files

Create `Dockerfile.backend`:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5234

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/Clinic.Api/Clinic.Api.csproj", "Clinic.Api/"]
COPY ["src/Clinic.Application/Clinic.Application.csproj", "Clinic.Application/"]
COPY ["src/Clinic.Domain/Clinic.Domain.csproj", "Clinic.Domain/"]
COPY ["src/Clinic.Infrastructure/Clinic.Infrastructure.csproj", "Clinic.Infrastructure/"]
RUN dotnet restore "Clinic.Api/Clinic.Api.csproj"
COPY src/ .
WORKDIR "/src/Clinic.Api"
RUN dotnet build "Clinic.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Clinic.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Clinic.Api.dll"]
```

Create `Dockerfile.frontend`:
```dockerfile
FROM node:20-alpine AS build
WORKDIR /app
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

Create `docker-compose.yml`:
```yaml
version: '3.8'

services:
  postgres:
    image: postgres:16-alpine
    container_name: clinic-db
    environment:
      POSTGRES_DB: ClinicDB
      POSTGRES_USER: clinicuser
      POSTGRES_PASSWORD: ${DB_PASSWORD}
    volumes:
      - postgres-data:/var/lib/postgresql/data
    ports:
      - "5432:5432"
    restart: unless-stopped
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U clinicuser"]
      interval: 10s
      timeout: 5s
      retries: 5

  backend:
    build:
      context: .
      dockerfile: Dockerfile.backend
    container_name: clinic-api
    environment:
      ASPNETCORE_ENVIRONMENT: Production
      ConnectionStrings__DefaultConnection: "Host=postgres;Database=ClinicDB;Username=clinicuser;Password=${DB_PASSWORD}"
      JwtSettings__Secret: ${JWT_SECRET}
      JwtSettings__Issuer: "ClinicAPI"
      JwtSettings__Audience: "ClinicApp"
      JwtSettings__ExpiryMinutes: "60"
    ports:
      - "5234:5234"
    depends_on:
      postgres:
        condition: service_healthy
    restart: unless-stopped

  frontend:
    build:
      context: .
      dockerfile: Dockerfile.frontend
    container_name: clinic-web
    ports:
      - "80:80"
      - "443:443"
    depends_on:
      - backend
    restart: unless-stopped
    volumes:
      - ./ssl:/etc/nginx/ssl:ro

volumes:
  postgres-data:
```

Create `.env` file:
```env
DB_PASSWORD=YourStrongPasswordHere123!
JWT_SECRET=YourSuperSecretJWTKey32CharactersLongMinimum!
```

Create `nginx.conf`:
```nginx
server {
    listen 80;
    server_name _;
    
    location / {
        root /usr/share/nginx/html;
        index index.html;
        try_files $uri $uri/ /index.html;
    }

    location /api/ {
        proxy_pass http://backend:5234/api/;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection 'upgrade';
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

### Step 2: Deploy with Docker

```powershell
# Build and start all services
docker-compose up -d --build

# Check logs
docker-compose logs -f

# Run database migrations
docker-compose exec backend dotnet ef database update

# Stop services
docker-compose down

# Stop and remove volumes (clean reset)
docker-compose down -v
```

### Step 3: Access Your Application
- Frontend: http://your-server-ip
- API: http://your-server-ip:5234
- Swagger: http://your-server-ip:5234/swagger

---

## 🪟 Option 2: Windows Server (IIS)

### Step 1: Install Prerequisites on Server

```powershell
# Install .NET 9 Hosting Bundle
# Download from: https://dotnet.microsoft.com/download/dotnet/9.0

# Install IIS with ASP.NET Core Module
Install-WindowsFeature -name Web-Server -IncludeManagementTools
Install-WindowsFeature -name Web-Asp-Net45

# Install URL Rewrite Module
# Download from: https://www.iis.net/downloads/microsoft/url-rewrite
```

### Step 2: Build Backend for Production

```powershell
cd "d:\System Development\PatientCareManagementSystem\src\Clinic.Api"

# Publish backend
dotnet publish -c Release -o "C:\inetpub\wwwroot\ClinicAPI"

# Update appsettings.json
# Copy to C:\inetpub\wwwroot\ClinicAPI\appsettings.json
# Update connection string with production database
```

### Step 3: Build Frontend for Production

```powershell
cd "d:\System Development\PatientCareManagementSystem\frontend"

# Build production bundle
npm run build

# Copy dist folder to IIS
Copy-Item -Path "dist\*" -Destination "C:\inetpub\wwwroot\ClinicApp" -Recurse
```

### Step 4: Configure IIS

```powershell
# Create API Application Pool
New-WebAppPool -Name "ClinicAPI"
Set-ItemProperty IIS:\AppPools\ClinicAPI -Name managedRuntimeVersion -Value ""

# Create API Site
New-Website -Name "ClinicAPI" -Port 5234 -PhysicalPath "C:\inetpub\wwwroot\ClinicAPI" -ApplicationPool "ClinicAPI"

# Create Frontend Site
New-Website -Name "ClinicApp" -Port 80 -PhysicalPath "C:\inetpub\wwwroot\ClinicApp"

# Start sites
Start-Website -Name "ClinicAPI"
Start-Website -Name "ClinicApp"
```

### Step 5: Configure web.config for Frontend

Create `C:\inetpub\wwwroot\ClinicApp\web.config`:
```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <system.webServer>
    <rewrite>
      <rules>
        <rule name="React Routes" stopProcessing="true">
          <match url=".*" />
          <conditions logicalGrouping="MatchAll">
            <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
            <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
          </conditions>
          <action type="Rewrite" url="/" />
        </rule>
      </rules>
    </rewrite>
  </system.webServer>
</configuration>
```

---

## 🐧 Option 3: Linux Server (Ubuntu/Debian)

### Step 1: Install Prerequisites

```bash
# Update system
sudo apt update && sudo apt upgrade -y

# Install .NET 9
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 9.0

# Install Node.js 20
curl -fsSL https://deb.nodesource.com/setup_20.x | sudo -E bash -
sudo apt install -y nodejs

# Install Nginx
sudo apt install -y nginx

# Install PostgreSQL
sudo apt install -y postgresql postgresql-contrib
```

### Step 2: Configure PostgreSQL

```bash
sudo -u postgres psql
CREATE DATABASE ClinicDB;
CREATE USER clinicuser WITH ENCRYPTED PASSWORD 'YourPassword123!';
GRANT ALL PRIVILEGES ON DATABASE ClinicDB TO clinicuser;
\q
```

### Step 3: Deploy Backend

```bash
# Transfer files to server (use SCP or Git)
cd /var/www/clinic-api
git clone https://github.com/DulanjanaB/patientCareManagementSystem.git .

# Build and publish
cd src/Clinic.Api
dotnet publish -c Release -o /var/www/clinic-api/publish

# Create systemd service
sudo nano /etc/systemd/system/clinic-api.service
```

Add this content:
```ini
[Unit]
Description=Clinic API Service
After=network.target

[Service]
WorkingDirectory=/var/www/clinic-api/publish
ExecStart=/usr/bin/dotnet /var/www/clinic-api/publish/Clinic.Api.dll
Restart=always
RestartSec=10
SyslogIdentifier=clinic-api
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
```

```bash
# Enable and start service
sudo systemctl enable clinic-api
sudo systemctl start clinic-api
sudo systemctl status clinic-api
```

### Step 4: Deploy Frontend

```bash
# Build frontend
cd /var/www/clinic-app
npm install
npm run build

# Copy to Nginx directory
sudo mkdir -p /var/www/clinic-app/html
sudo cp -r dist/* /var/www/clinic-app/html/
```

### Step 5: Configure Nginx

```bash
sudo nano /etc/nginx/sites-available/clinic
```

Add this configuration:
```nginx
server {
    listen 80;
    server_name your-domain.com;
    
    # Frontend
    location / {
        root /var/www/clinic-app/html;
        index index.html;
        try_files $uri $uri/ /index.html;
    }
    
    # API Proxy
    location /api/ {
        proxy_pass http://localhost:5234/api/;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

```bash
# Enable site
sudo ln -s /etc/nginx/sites-available/clinic /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

---

## ☁️ Option 4: Cloud Deployment

### Azure App Service

```powershell
# Install Azure CLI
# Download from: https://aka.ms/installazurecliwindows

# Login to Azure
az login

# Create resource group
az group create --name clinic-rg --location eastus

# Create App Service Plan
az appservice plan create --name clinic-plan --resource-group clinic-rg --sku B1 --is-linux

# Create Web App for Backend
az webapp create --resource-group clinic-rg --plan clinic-plan --name clinic-api-app --runtime "DOTNETCORE:9.0"

# Create Web App for Frontend
az webapp create --resource-group clinic-rg --plan clinic-plan --name clinic-web-app --runtime "NODE:20-lts"

# Create PostgreSQL Database
az postgres flexible-server create --resource-group clinic-rg --name clinic-db-server --admin-user clinicadmin --admin-password 'YourPassword123!' --sku-name Standard_B1ms --tier Burstable --version 16

# Deploy backend
cd src/Clinic.Api
az webapp up --resource-group clinic-rg --name clinic-api-app

# Deploy frontend
cd ../../frontend
npm run build
az webapp up --resource-group clinic-rg --name clinic-web-app --src-path dist
```

### AWS Elastic Beanstalk

```powershell
# Install AWS CLI
# Download from: https://aws.amazon.com/cli/

# Configure AWS
aws configure

# Initialize EB
cd src/Clinic.Api
eb init -p "64bit Amazon Linux 2023 v3.1.1 running .NET 8" clinic-api

# Create environment
eb create clinic-api-prod

# Deploy updates
eb deploy

# For frontend (S3 + CloudFront)
cd ../../frontend
npm run build
aws s3 sync dist/ s3://clinic-app-bucket --delete
aws cloudfront create-invalidation --distribution-id YOUR_DIST_ID --paths "/*"
```

---

## 🗄️ Database Migration

### Run Migrations on Production

```powershell
# Using connection string
cd src/Clinic.Infrastructure
$env:ConnectionStrings__DefaultConnection="Host=production-server;Database=ClinicDB;Username=clinicuser;Password=YourPassword"
dotnet ef database update --startup-project ../Clinic.Api

# Or using Docker
docker-compose exec backend dotnet ef database update
```

### Backup Strategy

```bash
# Automated daily backup script
#!/bin/bash
BACKUP_DIR="/var/backups/clinic"
DATE=$(date +%Y%m%d_%H%M%S)
mkdir -p $BACKUP_DIR

# Backup database
pg_dump -U clinicuser -h localhost ClinicDB | gzip > $BACKUP_DIR/clinic_$DATE.sql.gz

# Keep only last 30 days
find $BACKUP_DIR -name "clinic_*.sql.gz" -mtime +30 -delete

# Add to crontab
# 0 2 * * * /usr/local/bin/backup-clinic.sh
```

---

## 🔐 Environment Configuration

### Production appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=production-db-server;Database=ClinicDB;Username=clinicuser;Password=${DB_PASSWORD}"
  },
  "JwtSettings": {
    "Secret": "${JWT_SECRET}",
    "Issuer": "https://api.yourclinic.com",
    "Audience": "https://yourclinic.com",
    "ExpiryMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "yourclinic.com,*.yourclinic.com"
}
```

### Frontend Environment (.env.production)

```env
VITE_API_BASE_URL=https://api.yourclinic.com
VITE_APP_NAME=Clinic Management System
VITE_APP_VERSION=1.0.0
```

---

## 🔒 SSL/HTTPS Setup

### Using Let's Encrypt (Free)

```bash
# Install Certbot
sudo apt install -y certbot python3-certbot-nginx

# Obtain certificate
sudo certbot --nginx -d yourclinic.com -d www.yourclinic.com

# Auto-renewal (already configured)
sudo certbot renew --dry-run
```

### Using Commercial Certificate

1. Purchase SSL certificate
2. Generate CSR
3. Install certificate files
4. Update Nginx/IIS configuration

---

## 🏥 Health Checks & Monitoring

### Add Health Check Endpoint

Update `Program.cs`:
```csharp
app.MapHealthChecks("/health");
```

### Monitoring Script

```powershell
# monitor.ps1
while ($true) {
    $apiStatus = Invoke-RestMethod -Uri "http://localhost:5234/health" -Method Get
    $webStatus = Invoke-WebRequest -Uri "http://localhost" -Method Get
    
    if ($apiStatus -ne "Healthy" -or $webStatus.StatusCode -ne 200) {
        # Send alert (email, SMS, etc.)
        Write-Host "Alert: Service Down!"
    }
    
    Start-Sleep -Seconds 60
}
```

---

## 📊 Post-Deployment Checklist

- [ ] Database migrations applied
- [ ] All environment variables set
- [ ] SSL certificate installed
- [ ] Firewall rules configured
- [ ] Health checks responding
- [ ] Backup schedule configured
- [ ] Monitoring alerts set up
- [ ] Login tested with all roles
- [ ] CRUD operations working
- [ ] Performance tested under load
- [ ] Security scan completed
- [ ] Documentation updated

---

## 🆘 Troubleshooting

### Check Service Status
```powershell
# Docker
docker-compose ps
docker-compose logs backend
docker-compose logs frontend

# Linux systemd
sudo systemctl status clinic-api
sudo journalctl -u clinic-api -f

# Windows IIS
Get-Website
Get-WebAppPoolState -Name "ClinicAPI"
```

### Common Issues

**Database Connection Failed**
- Check PostgreSQL is running
- Verify connection string
- Check firewall rules
- Test with `psql` or pgAdmin

**API Not Responding**
- Check if port 5234 is open
- Verify service is running
- Check application logs
- Test with curl or Postman

**Frontend Shows Blank Page**
- Check browser console for errors
- Verify API URL in environment
- Check Nginx/IIS configuration
- Clear browser cache

---

## 📞 Support

For deployment issues:
1. Check logs first
2. Review this guide
3. Search GitHub issues
4. Create new issue with logs

---

*Production Deployment Complete! 🎉*
