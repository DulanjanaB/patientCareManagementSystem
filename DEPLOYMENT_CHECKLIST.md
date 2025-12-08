# ✅ Pre-Deployment Checklist

**System:** Patient Care Management System  
**Version:** 1.0  
**Deployment Date:** _______________  
**Deployed By:** _______________

---

## 📋 Phase 1: Pre-Deployment Planning

### Environment Selection
- [ ] Deployment environment chosen
  - [ ] Docker (Local/VPS)
  - [ ] Windows Server (IIS)
  - [ ] Linux Server
  - [ ] Azure App Service
  - [ ] AWS Elastic Beanstalk
  - [ ] Other: _______________

### Infrastructure Requirements
- [ ] Server/VM provisioned
  - [ ] CPU: 2+ cores (4+ recommended)
  - [ ] RAM: 4GB+ (8GB+ recommended)
  - [ ] Disk: 20GB+ (50GB+ recommended SSD)
  - [ ] Network: 100 Mbps+
- [ ] Domain name registered (if applicable): _______________
- [ ] SSL certificate obtained
  - [ ] Let's Encrypt (free)
  - [ ] Commercial certificate
  - [ ] Self-signed (development only)

### Database
- [ ] PostgreSQL 16+ server setup
- [ ] Database created: `ClinicDB`
- [ ] Database user created
- [ ] Database accessible from application server
- [ ] Connection string tested
- [ ] Backup strategy planned

---

## 🔐 Phase 2: Security Configuration

### Credentials & Secrets
- [ ] Strong database password generated (min 16 chars)
  - Password: _______________ (KEEP SECURE!)
- [ ] JWT secret key generated (min 32 chars)
  - Secret: _______________ (KEEP SECURE!)
- [ ] Default user passwords reviewed
  - [ ] SuperAdmin password changed from default
  - [ ] Doctor password changed from default
  - [ ] Nurse password changed from default
  - [ ] Cashier password changed from default

### Environment Variables
- [ ] `.env` file created from `.env.example`
- [ ] `DB_PASSWORD` set
- [ ] `JWT_SECRET` set
- [ ] `.env` file excluded from version control
- [ ] `.env` backed up securely (password manager, vault)

### API Configuration
- [ ] `appsettings.Production.json` reviewed
- [ ] Connection string configured
- [ ] JWT settings configured
  - [ ] Issuer set
  - [ ] Audience set
  - [ ] Expiry time set
- [ ] Allowed hosts configured
- [ ] CORS origins configured for production domain

### Frontend Configuration
- [ ] `frontend/.env.production` created
- [ ] `VITE_API_BASE_URL` set to production API URL
- [ ] Application name/version set

---

## 🌐 Phase 3: Network & Firewall

### Port Configuration
- [ ] Port 80 open (HTTP)
- [ ] Port 443 open (HTTPS)
- [ ] Port 5234 accessible (API) or behind reverse proxy
- [ ] Port 5432 secured (PostgreSQL - internal only recommended)

### Firewall Rules
- [ ] Incoming HTTP/HTTPS allowed
- [ ] Incoming API port allowed (if direct access)
- [ ] Outgoing database connections allowed
- [ ] Database port restricted to application server only
- [ ] SSH/RDP access secured (IP whitelist recommended)

### DNS Configuration
- [ ] A record pointing to server IP
- [ ] CNAME records configured (if using subdomains)
- [ ] DNS propagation verified
- [ ] Domain accessible via browser

---

## 🔒 Phase 4: SSL/HTTPS Setup

### Certificate Installation
- [ ] SSL certificate obtained
- [ ] Certificate installed on web server
- [ ] Private key secured
- [ ] Certificate chain complete
- [ ] HTTPS working: https://yourdomain.com

### SSL Configuration
- [ ] HTTP to HTTPS redirect enabled
- [ ] TLS 1.2+ enforced
- [ ] Weak ciphers disabled
- [ ] HSTS header configured
- [ ] Certificate auto-renewal configured (Let's Encrypt)

### Testing
- [ ] SSL Labs test passed (Grade A): https://www.ssllabs.com/ssltest/
- [ ] Mixed content warnings resolved
- [ ] All API calls using HTTPS

---

## 🐳 Phase 5: Docker Deployment (if using Docker)

### Docker Setup
- [ ] Docker Engine installed
- [ ] Docker Compose installed
- [ ] Docker service running
- [ ] Docker version verified: `docker --version`

### Build & Deploy
- [ ] `docker-compose.yml` reviewed
- [ ] `.env` file configured
- [ ] Images built: `docker-compose build --no-cache`
- [ ] Containers started: `docker-compose up -d`
- [ ] All containers running: `docker-compose ps`
- [ ] No errors in logs: `docker-compose logs`

### Database Migration
- [ ] Migrations applied: `docker-compose exec backend dotnet ef database update`
- [ ] Database tables created
- [ ] Seed data loaded (if applicable)
- [ ] Default users accessible

---

## 🪟 Phase 6: IIS Deployment (if using Windows Server)

### IIS Configuration
- [ ] IIS installed with ASP.NET Core module
- [ ] .NET 9 Hosting Bundle installed
- [ ] Application pool created
  - [ ] No Managed Code
  - [ ] Identity set correctly
- [ ] Website created
  - [ ] Physical path set
  - [ ] Binding configured (port, hostname)
- [ ] web.config deployed

### Backend Deployment
- [ ] Backend published: `dotnet publish -c Release`
- [ ] Files copied to IIS directory
- [ ] `appsettings.json` configured for production
- [ ] Application pool started
- [ ] Website started
- [ ] API accessible: http://server/api

### Frontend Deployment
- [ ] Frontend built: `npm run build`
- [ ] Dist folder copied to IIS
- [ ] URL Rewrite module installed
- [ ] web.config for SPA routing configured
- [ ] Static files serving correctly

---

## 🐧 Phase 7: Linux Deployment (if using Linux)

### Server Setup
- [ ] Server updated: `sudo apt update && sudo apt upgrade`
- [ ] .NET 9 runtime installed
- [ ] Node.js 20 installed
- [ ] Nginx installed
- [ ] PostgreSQL installed

### Backend Deployment
- [ ] Application deployed to `/var/www/clinic-api`
- [ ] systemd service created
- [ ] Service enabled: `sudo systemctl enable clinic-api`
- [ ] Service started: `sudo systemctl start clinic-api`
- [ ] Service running: `sudo systemctl status clinic-api`

### Frontend Deployment
- [ ] Built frontend deployed to `/var/www/clinic-app`
- [ ] Nginx site configuration created
- [ ] Site enabled
- [ ] Nginx restarted: `sudo systemctl restart nginx`
- [ ] Frontend accessible

### Nginx Configuration
- [ ] Reverse proxy configured
- [ ] Static file serving configured
- [ ] Gzip compression enabled
- [ ] SSL configured (if applicable)
- [ ] Security headers added

---

## ☁️ Phase 8: Cloud Deployment (if using Azure/AWS)

### Azure App Service
- [ ] Resource group created
- [ ] App Service Plan created
- [ ] Web App for API created
- [ ] Web App for frontend created
- [ ] PostgreSQL flexible server created
- [ ] Connection strings configured
- [ ] Application deployed
- [ ] Custom domain configured
- [ ] SSL binding configured

### AWS Elastic Beanstalk
- [ ] EB CLI installed
- [ ] Application initialized
- [ ] Environment created
- [ ] RDS PostgreSQL created
- [ ] Security groups configured
- [ ] Application deployed
- [ ] Load balancer configured
- [ ] SSL certificate attached

---

## 🗄️ Phase 9: Database & Data

### Database Setup
- [ ] PostgreSQL running
- [ ] Database created
- [ ] User permissions granted
- [ ] Migrations applied
- [ ] Database connection tested from application
- [ ] Indexes created (if custom)

### Seed Data
- [ ] Default users created
  - [ ] SuperAdmin accessible
  - [ ] Doctor account functional
  - [ ] Nurse account functional
  - [ ] Cashier account functional
- [ ] Test data loaded (if applicable)
- [ ] Reference data loaded (if applicable)

### Backup Configuration
- [ ] Backup schedule configured
  - [ ] Frequency: _______________
  - [ ] Retention: _______________
  - [ ] Location: _______________
- [ ] Backup script created
- [ ] Backup tested and verified
- [ ] Restore procedure documented
- [ ] Backup monitoring setup

---

## 🧪 Phase 10: Testing & Verification

### Functional Testing
- [ ] **Frontend accessible** at production URL
- [ ] **API accessible** at production URL
- [ ] **Login working** for all user roles
  - [ ] SuperAdmin
  - [ ] Doctor
  - [ ] Nurse
  - [ ] Cashier
- [ ] **Patient Management**
  - [ ] Create patient
  - [ ] View patient
  - [ ] Edit patient
  - [ ] Delete patient
  - [ ] Duplicate detection working
- [ ] **Appointment Management**
  - [ ] Create appointment
  - [ ] View appointments
  - [ ] Edit appointment
  - [ ] Cancel appointment
  - [ ] Time slot validation working
- [ ] **Time Slot Management** (SuperAdmin)
  - [ ] Create time slot
  - [ ] View time slots
  - [ ] Edit time slot
  - [ ] Delete time slot
  - [ ] Bulk operations working

### Performance Testing
- [ ] Page load times acceptable (< 3 seconds)
- [ ] API response times acceptable (< 500ms)
- [ ] Large dataset handling tested (100+ records)
- [ ] Concurrent users tested (10+ users)
- [ ] Database queries optimized
- [ ] No memory leaks observed

### Security Testing
- [ ] HTTPS enforced
- [ ] SQL injection protected
- [ ] XSS protected
- [ ] CSRF protected
- [ ] Authentication required for protected routes
- [ ] Authorization working (role-based access)
- [ ] Password hashing verified (BCrypt)
- [ ] JWT tokens expiring correctly
- [ ] API rate limiting considered (if applicable)

### Browser Testing
- [ ] Chrome/Edge tested
- [ ] Firefox tested
- [ ] Safari tested (if applicable)
- [ ] Mobile responsive design verified

---

## 📊 Phase 11: Monitoring & Logging

### Application Monitoring
- [ ] Health check endpoint working: `/health`
- [ ] Application logs accessible
- [ ] Error logging configured
- [ ] Log level set to Warning/Error for production
- [ ] Sensitive data not logged

### System Monitoring
- [ ] CPU/Memory monitoring setup
- [ ] Disk space monitoring setup
- [ ] Network monitoring setup
- [ ] Database monitoring setup
- [ ] Uptime monitoring configured (Pingdom, UptimeRobot, etc.)

### Alerting
- [ ] Email alerts configured for critical errors
- [ ] SMS alerts configured (if applicable)
- [ ] Alert thresholds defined
  - [ ] High CPU usage (> 80%)
  - [ ] Low disk space (< 10%)
  - [ ] Application errors
  - [ ] Database connection failures

---

## 📚 Phase 12: Documentation & Handover

### Documentation Complete
- [ ] **DEPLOYMENT_GUIDE.md** reviewed
- [ ] **DOCKER_QUICK_START.md** reviewed
- [ ] **DEPLOYMENT_PACKAGE.md** reviewed
- [ ] **README.md** updated with production URL
- [ ] Custom deployment notes documented
- [ ] Known issues documented

### Credentials Documented
- [ ] Production credentials stored securely
  - [ ] Database credentials
  - [ ] Admin user credentials
  - [ ] API keys (if any)
  - [ ] SSL certificate passwords
- [ ] Credentials shared with authorized personnel only
- [ ] Password manager used (LastPass, 1Password, etc.)

### Runbooks Created
- [ ] Deployment procedure documented
- [ ] Rollback procedure documented
- [ ] Backup/Restore procedure documented
- [ ] Troubleshooting guide created
- [ ] Emergency contact list created

---

## 🎉 Phase 13: Go-Live

### Final Checks
- [ ] All checklist items completed
- [ ] Smoke tests passed
- [ ] Stakeholders notified
- [ ] Support team briefed
- [ ] Rollback plan ready

### Go-Live
- [ ] DNS switched to production (if applicable)
- [ ] Old system taken offline (if applicable)
- [ ] Users notified of new system
- [ ] Login credentials distributed
- [ ] Training materials provided

### Post-Deployment
- [ ] System monitored for first 24 hours
- [ ] No critical errors
- [ ] User feedback collected
- [ ] Performance baseline established
- [ ] Celebration! 🎊

---

## 📞 Support Information

### Key Contacts
- **System Administrator:** _______________
- **Database Administrator:** _______________
- **Network Administrator:** _______________
- **Development Team:** _______________

### URLs
- **Production Frontend:** _______________
- **Production API:** _______________
- **Swagger Documentation:** _______________
- **Database Server:** _______________

### Emergency Procedures
- **Service Down:** _______________
- **Database Issue:** _______________
- **Security Incident:** _______________

---

## 📝 Notes

### Deployment Notes
```
(Add any specific notes, issues encountered, or special configurations here)




```

### Post-Deployment Issues
```
(Track any issues found after deployment)




```

---

**Deployment Sign-Off**

- [ ] All items completed
- [ ] System ready for production use
- [ ] Handover complete

**Signed:**  
Name: _______________  
Date: _______________  
Role: _______________

---

*Checklist Version: 1.0*  
*Last Updated: December 8, 2025*
