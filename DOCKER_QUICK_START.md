# 🚀 Quick Docker Deployment

## Prerequisites
- Docker Desktop installed (Windows/Mac) or Docker Engine (Linux)
- Docker Compose installed (usually included with Docker Desktop)

## 🏃 Quick Start

### 1. Clone Repository
```bash
git clone https://github.com/DulanjanaB/patientCareManagementSystem.git
cd patientCareManagementSystem
```

### 2. Configure Environment
```bash
# Copy example environment file
copy .env.example .env

# Edit .env and set your passwords
# DB_PASSWORD=YourStrongPasswordHere123!
# JWT_SECRET=YourSuperSecretJWTKey32CharactersLongMinimumRequired!
```

### 3. Start All Services
```bash
# Build and start (first time)
docker-compose up -d --build

# Check status
docker-compose ps

# View logs
docker-compose logs -f
```

### 4. Run Database Migrations
```bash
docker-compose exec backend dotnet ef database update
```

### 5. Access Application
- **Frontend:** http://localhost
- **API:** http://localhost:5234
- **Swagger:** http://localhost:5234/swagger

### Default Login Credentials
- **SuperAdmin:** admin@clinic.com / Admin@123
- **Doctor:** doctor@clinic.com / Doctor@123
- **Nurse:** nurse@clinic.com / Nurse@123
- **Cashier:** cashier@clinic.com / Cashier@123

## 🔧 Management Commands

### View Logs
```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f backend
docker-compose logs -f frontend
docker-compose logs -f postgres
```

### Restart Services
```bash
# Restart all
docker-compose restart

# Restart specific service
docker-compose restart backend
```

### Stop Services
```bash
docker-compose down
```

### Stop and Remove Data (Clean Reset)
```bash
docker-compose down -v
```

### Update Application
```bash
# Pull latest changes
git pull

# Rebuild and restart
docker-compose up -d --build
```

## 🗄️ Database Management

### Backup Database
```bash
docker-compose exec postgres pg_dump -U clinicuser ClinicDB > backup.sql
```

### Restore Database
```bash
docker-compose exec -T postgres psql -U clinicuser ClinicDB < backup.sql
```

### Access PostgreSQL Shell
```bash
docker-compose exec postgres psql -U clinicuser -d ClinicDB
```

## 🐛 Troubleshooting

### Check Service Health
```bash
docker-compose ps
```

### View Backend Logs
```bash
docker-compose logs backend
```

### Check Database Connection
```bash
docker-compose exec postgres pg_isready -U clinicuser
```

### Rebuild Everything
```bash
docker-compose down -v
docker-compose build --no-cache
docker-compose up -d
```

### Port Already in Use
If ports 80, 5234, or 5432 are already in use, edit `docker-compose.yml`:
```yaml
ports:
  - "8080:80"      # Change frontend to port 8080
  - "5234:5234"    # Keep backend as is
  - "5433:5432"    # Change postgres to 5433
```

## 📊 Production Deployment

For production deployment with SSL, custom domain, and scaling:
See full guide in [DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md)

## 🆘 Support

Issues? Check:
1. Docker is running: `docker --version`
2. Ports are available: `netstat -ano | findstr :80`
3. Logs for errors: `docker-compose logs`
4. Full deployment guide: `DEPLOYMENT_GUIDE.md`
