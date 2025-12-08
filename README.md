# Patient Care Management System

A complete, production-ready **Patient History & Appointment Management System** built with **ASP.NET Core** (backend) and **React** with **TypeScript** (frontend). Designed for small to medium-sized clinics with role-based access control (RBAC), secure authentication, and comprehensive patient management features.

---

## 📋 Table of Contents

- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Database Setup](#database-setup)
- [Backend Setup](#backend-setup)
- [Frontend Setup](#frontend-setup)
- [Default Credentials](#default-credentials)
- [API Documentation](#api-documentation)
- [Project Structure](#project-structure)
- [Security Features](#security-features)

---

## 🛠 Tech Stack

### Backend
- **Framework**: ASP.NET Core 9.0 Web API
- **Language**: C# (Latest LTS)
- **Architecture**: Clean Architecture (Domain, Application, Infrastructure, API layers)
- **Database**: PostgreSQL 16+
- **ORM**: Entity Framework Core 9.0
- **Authentication**: JWT Bearer Tokens
- **Authorization**: Role-Based Access Control (RBAC)
- **API Documentation**: Swagger/OpenAPI (Swashbuckle)
- **Validation**: FluentValidation
- **Password Hashing**: BCrypt.Net

### Frontend
- **Framework**: React 18+ with TypeScript
- **Build Tool**: Vite
- **Routing**: React Router v6
- **UI Library**: Material-UI (MUI) v6
- **HTTP Client**: Axios with interceptors
- **Form Handling**: React Hook Form
- **Validation**: Yup schema validation
- **State Management**: React Context API / Zustand (optional)

### Database
- **RDBMS**: PostgreSQL 16+
- **Migrations**: EF Core Migrations
- **Unique Constraints**: National ID, Phone Number per patient

---

## 🏗 Architecture

The backend follows **Clean Architecture** principles:

```
Clinic.Domain        → Core entities, business rules (User, Patient, Appointment, etc.)
Clinic.Application   → DTOs, Interfaces, Business logic contracts
Clinic.Infrastructure → EF Core DbContext, Service implementations, Data access
Clinic.Api           → Controllers, Middleware, Startup configuration
```

### Key Design Patterns
- **Repository Pattern** (via EF Core DbContext)
- **Dependency Injection** (built-in ASP.NET Core DI)
- **DTO Pattern** (Data Transfer Objects for API contracts)
- **JWT Authentication** with role-based claims

---

## ✨ Features

### 1. **Authentication & Authorization**
- JWT-based stateless authentication
- Role-based access control (RBAC)
- Roles: **SuperUser**, **Doctor**, **Nurse**, **Cashier**, **Patient**
- Secure password storage (BCrypt hashed)

### 2. **Patient Management**
- Create, Read, Update, Delete (CRUD) operations
- **Unique constraints**: National ID and Phone Number
- **Duplicate detection**: API returns HTTP 409 Conflict for duplicates
- Soft delete functionality
- Comprehensive patient profile (demographics, allergies, chronic conditions)

### 3. **Appointment Management**
- Book, reschedule, cancel appointments
- Doctor-patient assignment
- Time slot validation
- Appointment statuses: Scheduled, Completed, Cancelled, No-Show
- View available doctor schedules

### 4. **Patient Visit & History**
- Doctor adds clinical notes, diagnosis, treatment plans
- Prescription management (medication, dosage, frequency)
- **Timeline view** of patient history (chronological)
- Vital signs tracking
- Follow-up reminders

### 5. **File Attachments**
- Upload patient documents (max **25MB** per file)
- Supported formats: PDF, JPG, PNG, DOC, DOCX, TXT
- Secure local file storage
- Attach files to patients or specific visits

### 6. **Billing & Payments**
- Cashier manages payment records
- Link payments to specific visits
- Payment methods: Cash, Card, Insurance
- Payment history per patient
- Payment status tracking

### 7. **Reports**
- Daily/Weekly appointments per doctor
- Patient visit history reports
- Payment reports by date range
- Exportable data (future enhancement)

### 8. **Audit Logging**
- Track all system operations
- User actions, timestamps, IP addresses
- Entity change tracking

---

## 📦 Prerequisites

### Required Software
- **.NET 9 SDK** ([Download](https://dotnet.microsoft.com/download))
- **PostgreSQL 16+** ([Download](https://www.postgresql.org/download/))
- **Node.js 20+ and npm** ([Download](https://nodejs.org/))
- **Git** (for cloning repository)

### Optional Tools
- **pgAdmin** or **DBeaver** (PostgreSQL GUI)
- **Postman** or **Insomnia** (API testing)
- **Visual Studio Code** or **Visual Studio 2022**

---

## 🗄 Database Setup

### 1. Install PostgreSQL
Download and install PostgreSQL from the official website. During installation:
- Set a password for the `postgres` user (e.g., `postgres`)
- Note the port (default: `5432`)

### 2. Create Database
Open pgAdmin or psql terminal:

```sql
CREATE DATABASE ClinicDB;
```

### 3. Update Connection String
Edit `src/Clinic.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=ClinicDB;Username=postgres;Password=YOUR_PASSWORD"
}
```

Replace `YOUR_PASSWORD` with your actual PostgreSQL password.

---

## 🚀 Backend Setup

### 1. Clone the Repository
```bash
git clone <repository-url>
cd PatientCareManagementSystem
```

### 2. Restore NuGet Packages
```bash
dotnet restore
```

### 3. Build the Solution
```bash
dotnet build
```

### 4. Run Database Migrations
```bash
cd src/Clinic.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../Clinic.Api
dotnet ef database update --startup-project ../Clinic.Api
```

### 5. Run the API
```bash
cd src/Clinic.Api
dotnet run
```

The API will start at:
- **HTTPS**: `https://localhost:5001`
- **HTTP**: `http://localhost:5000`
- **Swagger UI**: `https://localhost:5001/swagger`

### 6. Seed Initial Data
The database will auto-seed on first run with:
- 5 system roles
- 5 test users (admin, 2 doctors, 1 nurse, 1 cashier)
- 3 sample patients

---

## 🎨 Frontend Setup

### 1. Navigate to Frontend Directory
```bash
cd frontend
```

### 2. Install Dependencies
```bash
npm install
```

### 3. Configure API Base URL
Edit `src/config/api.ts`:

```typescript
export const API_BASE_URL = 'https://localhost:5001/api';
```

### 4. Run Development Server
```bash
npm run dev
```

The frontend will start at: `http://localhost:5173`

### 5. Build for Production
```bash
npm run build
```

---

## 🔑 Default Credentials

After database seeding, use these credentials to login:

| Role       | Username       | Password   | Access                              |
|------------|----------------|------------|-------------------------------------|
| SuperUser  | `admin`        | `Admin@123` | Full system access, user management |
| Doctor     | `dr.smith`     | `Admin@123` | View patients, add clinical notes   |
| Doctor     | `dr.jones`     | `Admin@123` | View patients, add clinical notes   |
| Nurse      | `nurse.mary`   | `Admin@123` | Manage patients & appointments      |
| Cashier    | `cashier.bob`  | `Admin@123` | Manage billing & payments           |

**⚠️ IMPORTANT**: Change these passwords in production!

---

## 📚 API Documentation

### Swagger UI
Once the backend is running, access interactive API documentation at:
```
https://localhost:5001/swagger
```

### Authentication Workflow
1. **Login** → `POST /api/auth/login`
   - Returns JWT token
2. **Add Bearer Token** to all subsequent requests:
   - Header: `Authorization: Bearer <your-token>`

### Key Endpoints

#### Authentication
- `POST /api/auth/login` - Login with username/password
- `POST /api/auth/register` - Register new user (SuperUser only)
- `GET /api/auth/me` - Get current user info

#### Patients
- `GET /api/patients` - Get all patients
- `GET /api/patients/{id}` - Get patient by ID
- `POST /api/patients` - Create new patient
- `PUT /api/patients/{id}` - Update patient
- `DELETE /api/patients/{id}` - Soft delete patient
- `GET /api/patients/check-duplicate-nationalid/{nationalId}` - Check duplicate
- `GET /api/patients/check-duplicate-phone/{phoneNumber}` - Check duplicate

*(Additional controllers for Appointments, Visits, Payments, Reports will follow similar patterns)*

---

## 📁 Project Structure

```
PatientCareManagementSystem/
├── src/
│   ├── Clinic.Domain/              # Domain entities & business rules
│   │   ├── Entities/
│   │   │   ├── User.cs
│   │   │   ├── Patient.cs
│   │   │   ├── Appointment.cs
│   │   │   ├── PatientVisit.cs
│   │   │   ├── Prescription.cs
│   │   │   ├── Payment.cs
│   │   │   └── ...
│   │   └── Constants/
│   │       └── SystemConstants.cs
│   │
│   ├── Clinic.Application/          # DTOs, Interfaces, Validators
│   │   ├── DTOs/
│   │   │   ├── Auth/
│   │   │   ├── Patient/
│   │   │   └── ...
│   │   └── Interfaces/
│   │       ├── IAuthService.cs
│   │       ├── IPatientService.cs
│   │       └── ...
│   │
│   ├── Clinic.Infrastructure/       # Data access, EF Core, Services
│   │   ├── Data/
│   │   │   ├── ClinicDbContext.cs
│   │   │   └── Seeding/
│   │   │       └── DatabaseSeeder.cs
│   │   └── Services/
│   │       ├── AuthService.cs
│   │       ├── PatientService.cs
│   │       └── ...
│   │
│   └── Clinic.Api/                  # Web API, Controllers, Middleware
│       ├── Controllers/
│       │   ├── AuthController.cs
│       │   ├── PatientsController.cs
│       │   └── ...
│       ├── Program.cs
│       └── appsettings.json
│
├── frontend/                        # React + TypeScript frontend
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── services/
│   │   ├── contexts/
│   │   └── App.tsx
│   ├── package.json
│   └── vite.config.ts
│
├── PatientCareManagement.sln       # Solution file
└── README.md                        # This file
```

---

## 🔒 Security Features

### Backend
- **JWT Authentication**: Stateless, secure token-based auth
- **BCrypt Password Hashing**: Industry-standard password security
- **Role-Based Authorization**: Fine-grained access control
- **CORS Policy**: Configured for frontend origin
- **HTTPS Enforced**: Redirect HTTP → HTTPS
- **SQL Injection Protection**: EF Core parameterized queries
- **File Upload Validation**: Size limits, type restrictions

### Frontend
- **JWT Storage**: Secure token management (httpOnly cookies recommended for production)
- **Protected Routes**: Role-based route guards
- **Axios Interceptors**: Auto-attach JWT to requests
- **Input Validation**: Client-side validation with Yup/Zod
- **XSS Protection**: React's built-in escaping

### Database
- **Unique Constraints**: National ID, Phone Number, Username, Email
- **Foreign Key Constraints**: Referential integrity
- **Soft Deletes**: Preserve data integrity
- **Audit Logging**: Track all changes

---

## 🧪 Testing

### Backend
```bash
dotnet test
```

### Frontend
```bash
cd frontend
npm test
```

---

## 🚢 Deployment

### Backend (Docker)
```bash
docker build -t clinic-api .
docker run -p 5000:80 clinic-api
```

### Frontend (Vercel/Netlify)
```bash
cd frontend
npm run build
# Deploy dist/ folder
```

### Database (Production)
- Use managed PostgreSQL (AWS RDS, Azure Database, Heroku Postgres)
- Update connection string in production environment variables

---

## 📝 Development Notes

### Adding New Entities
1. Create entity in `Clinic.Domain/Entities`
2. Add DbSet to `ClinicDbContext`
3. Configure relationships in `OnModelCreating`
4. Run migration: `dotnet ef migrations add <Name>`
5. Create corresponding DTOs, Services, Controllers

### JWT Configuration
Update `appsettings.json` → `JwtSettings`:
- **SecretKey**: Use a strong, random key (min 32 characters)
- **ExpirationHours**: Token lifetime (default: 8 hours)

### File Upload Configuration
Update `appsettings.json` → `FileUploadSettings`:
- **MaxFileSizeBytes**: 26214400 (25MB)
- **UploadDirectory**: Relative path for file storage
- **AllowedFileTypes**: Whitelist of allowed extensions

---

## 🐛 Troubleshooting

### "Connection refused" on PostgreSQL
- Ensure PostgreSQL service is running
- Check firewall allows port 5432
- Verify connection string credentials

### "Cannot find module" on Frontend
```powershell
cd frontend
Remove-Item -Recurse -Force node_modules, package-lock.json -ErrorAction SilentlyContinue
npm install
```

### EF Core Migration Errors
```bash
dotnet ef database drop --force
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 📄 License

This project is licensed under the MIT License.

---

## 🚀 Deployment

### Quick Deployment with Docker (Recommended)

```powershell
# 1. Clone repository
git clone https://github.com/DulanjanaB/patientCareManagementSystem.git
cd patientCareManagementSystem

# 2. Configure environment
copy .env.example .env
# Edit .env and set DB_PASSWORD and JWT_SECRET

# 3. Deploy with automated script
.\Deploy-System.ps1 -Action deploy

# OR manually with docker-compose
docker-compose up -d --build
docker-compose exec backend dotnet ef database update
```

**Access:** http://localhost (Frontend) | http://localhost:5234 (API)

### Other Deployment Options

📖 **Full deployment guides available:**
- **[DOCKER_QUICK_START.md](DOCKER_QUICK_START.md)** - Docker deployment (5 minutes)
- **[DEPLOYMENT_GUIDE.md](DEPLOYMENT_GUIDE.md)** - Complete guide with:
  - Windows Server (IIS) deployment
  - Linux server deployment
  - Azure App Service
  - AWS Elastic Beanstalk
  - SSL/HTTPS setup
  - Production configuration
  - Monitoring & health checks

### Deployment Management

```powershell
# Check status
.\Deploy-System.ps1 -Action status

# View logs
.\Deploy-System.ps1 -Action logs

# Backup database
.\Deploy-System.ps1 -Action backup

# Restart services
.\Deploy-System.ps1 -Action restart

# Stop services
.\Deploy-System.ps1 -Action stop
```

---

## 👥 Contributors

- **AI Assistant (GitHub Copilot)** - Full-stack architecture and implementation

---

## 🎯 Future Enhancements

- [ ] Email notifications (appointment reminders)
- [ ] SMS integration (Twilio)
- [ ] PDF report generation
- [ ] Lab results management
- [ ] Pharmacy integration
- [ ] Telemedicine features (video consultations)
- [ ] Mobile app (React Native)
- [ ] Real-time notifications (SignalR)

---

## 📧 Support

For questions or issues, please open an issue on GitHub or contact the development team.

---

**Built with ❤️ using ASP.NET Core, React, and PostgreSQL**
