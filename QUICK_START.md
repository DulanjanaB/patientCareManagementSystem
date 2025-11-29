# 🚀 Quick Start Guide - Patient Care Management System

**Last Updated:** November 29, 2025  
**Platform:** Windows with PowerShell  
**Estimated Setup Time:** 15 minutes

---

## ⚡ Prerequisites Check

Run these commands to verify prerequisites:

```powershell
# Check .NET SDK
dotnet --version
# Required: 9.0 or higher

# Check PostgreSQL
Get-Service -Name postgresql*
# Should show "Running"

# Check Node.js
node --version
# Required: v20.0 or higher

# Check npm
npm --version
# Required: 10.0 or higher
```

### Missing Prerequisites?

#### Install .NET 9 SDK
Download from: https://dotnet.microsoft.com/download/dotnet/9.0

#### Install PostgreSQL 16+
Download from: https://www.postgresql.org/download/windows/
- During install, set password (remember it!)
- Default port: 5432

#### Install Node.js 20+ LTS
Download from: https://nodejs.org/
- Choose "LTS" version
- Install with default options
- Restart PowerShell after install

---

## 🎯 5-Minute Setup

### Step 1: Database Setup (2 minutes)

```powershell
# Open PostgreSQL (pgAdmin or psql)
# Run this SQL command:
CREATE DATABASE ClinicDB;

# Update connection string
# File: src/Clinic.Api/appsettings.json
# Change password to your PostgreSQL password:
# "Password=YOUR_POSTGRESQL_PASSWORD"
```

### Step 2: Backend Setup (2 minutes)

```powershell
# Navigate to project
cd "d:\System Development\PatientCareManagementSystem"

# Build and run migrations
dotnet build
cd src\Clinic.Infrastructure
dotnet ef database update --startup-project ..\Clinic.Api

# Start API
cd ..\Clinic.Api
dotnet run
```

✅ **Backend running at:** https://localhost:5001  
✅ **Swagger UI:** https://localhost:5001/swagger

### Step 3: Frontend Setup (1 minute)

```powershell
# Open NEW PowerShell window
cd "d:\System Development\PatientCareManagementSystem\frontend"

# Install dependencies (first time only)
npm install

# Start development server
npm run dev
```

✅ **Frontend running at:** http://localhost:5173

---

## 🔐 Login & Test

1. **Open Browser:** http://localhost:5173
2. **Login with:**
   - Username: `admin`
   - Password: `Admin@123`
3. **Test Features:**
   - View Dashboard
   - Navigate to Patients
   - Create a new patient
   - Edit/delete patient

---

## 🐛 Quick Troubleshooting

### "npm is not recognized"
**Solution:** Restart PowerShell or add Node.js to PATH:
```powershell
$env:Path += ";C:\Program Files\nodejs\"
```

### "PostgreSQL connection failed"
**Solution:** Check password in `appsettings.json` matches your PostgreSQL password

### "Port 5001 already in use"
**Solution:** Kill existing process:
```powershell
Get-Process -Name "dotnet" | Stop-Process
```

### "Cannot connect to database"
**Solution:** Ensure PostgreSQL service is running:
```powershell
Start-Service postgresql-x64-16  # Replace with your service name
```

---

## 📊 Default Test Users

| Username       | Password    | Role      |
|----------------|-------------|-----------|
| admin          | Admin@123   | SuperUser |
| dr.smith       | Admin@123   | Doctor    |
| nurse.mary     | Admin@123   | Nurse     |
| cashier.bob    | Admin@123   | Cashier   |

---

## 🎯 What's Working

✅ **Backend API**
- Authentication (Login/Register)
- Patient CRUD operations
- Role-based authorization
- Duplicate checking

✅ **Frontend**
- Login page
- Dashboard
- Patient management
- Protected routes

✅ **Database**
- All tables created
- Test data seeded
- Migrations ready

---

## 🚧 Not Yet Implemented

- Appointments management
- Patient visits/clinical notes
- Payments/billing
- Reports & analytics
- File uploads
- Email notifications

---

## 📱 Quick Commands Reference

### Backend
```powershell
# Run API
cd "d:\System Development\PatientCareManagementSystem\src\Clinic.Api"
dotnet run

# View logs
dotnet run --verbosity detailed

# Stop API
Ctrl+C
```

### Frontend
```powershell
# Run dev server
cd "d:\System Development\PatientCareManagementSystem\frontend"
npm run dev

# Build for production
npm run build

# Preview production build
npm run preview

# Stop server
Ctrl+C
```

### Database
```powershell
# Apply migrations
cd "d:\System Development\PatientCareManagementSystem\src\Clinic.Infrastructure"
dotnet ef database update --startup-project ..\Clinic.Api

# Reset database
dotnet ef database drop --force --startup-project ..\Clinic.Api
dotnet ef database update --startup-project ..\Clinic.Api
```

---

## 🎓 Learning Resources

### API Testing
- Open Swagger: https://localhost:5001/swagger
- Click "Authorize" → Enter `Bearer YOUR_TOKEN`
- Test endpoints interactively

### Frontend Development
- Components: `frontend/src/components/`
- Pages: `frontend/src/pages/`
- Services: `frontend/src/services/`

### Backend Development
- Controllers: `src/Clinic.Api/Controllers/`
- Services: `src/Clinic.Infrastructure/Services/`
- Entities: `src/Clinic.Domain/Entities/`

---

## ✅ Success Checklist

- [ ] PostgreSQL installed and running
- [ ] .NET 9 SDK installed
- [ ] Node.js 20+ installed
- [ ] Database created (ClinicDB)
- [ ] Connection string updated
- [ ] Backend running (port 5001)
- [ ] Frontend running (port 5173)
- [ ] Can login with admin account
- [ ] Can view patients list
- [ ] Can create new patient

---

## 🆘 Getting Help

### Check Documentation
1. **Full README:** `README.md`
2. **System Analysis:** `SYSTEM_ANALYSIS_REPORT.md`
3. **This Guide:** `QUICK_START.md`

### Verify Setup
```powershell
# Check all services
dotnet --version
node --version
npm --version
Get-Service postgresql*

# Test database connection
# Use pgAdmin or psql to connect to ClinicDB
```

---

## 🎉 Next Steps

After successful setup:

1. **Explore the codebase** - Understand architecture
2. **Test all features** - Login as different users
3. **Read API docs** - Check Swagger UI
4. **Modify something** - Try adding a field to Patient
5. **Deploy to production** - Follow deployment guide in README

---

**Need More Help?**
- Review: `SYSTEM_ANALYSIS_REPORT.md` for detailed analysis
- Check: `README.md` for comprehensive documentation
- Debug: Enable detailed logging in `appsettings.json`

---

*Happy Coding! 🚀*
