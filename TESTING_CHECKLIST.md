# 🧪 Testing Checklist - Patient Care Management System

**Version:** 1.0.0  
**Last Updated:** November 29, 2025  
**Test Environment:** Development (localhost)

---

## 🎯 Pre-Testing Setup

### ✅ Environment Verification
- [ ] Backend running at https://localhost:5001
- [ ] Frontend running at http://localhost:5173
- [ ] PostgreSQL service running
- [ ] Database ClinicDB exists and populated
- [ ] Browser dev tools open (F12)

---

## 🔐 Authentication Tests

### Test Case 1: Admin Login
**Priority:** Critical  
**User:** admin / Admin@123

- [ ] Navigate to http://localhost:5173
- [ ] Login form displays correctly
- [ ] Enter username: `admin`
- [ ] Enter password: `Admin@123`
- [ ] Click "Sign In"
- [ ] **Expected:** Redirect to /dashboard
- [ ] **Expected:** User name displayed in header
- [ ] **Expected:** Logout option available

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 2: Doctor Login
**Priority:** High  
**User:** dr.smith / Admin@123

- [ ] Logout if logged in
- [ ] Login with dr.smith credentials
- [ ] **Expected:** Dashboard access granted
- [ ] **Expected:** "Patients" menu visible
- [ ] **Expected:** "Payments" menu NOT visible
- [ ] **Expected:** Role displayed as "Doctor"

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 3: Invalid Login
**Priority:** High

- [ ] Logout if logged in
- [ ] Enter username: `invalid`
- [ ] Enter password: `wrongpass`
- [ ] Click "Sign In"
- [ ] **Expected:** Error message displayed
- [ ] **Expected:** No redirect
- [ ] **Expected:** Form remains on screen

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 4: Token Persistence
**Priority:** Medium

- [ ] Login successfully
- [ ] Refresh browser (F5)
- [ ] **Expected:** Still logged in
- [ ] **Expected:** Dashboard displayed
- [ ] **Expected:** No redirect to login

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

## 👥 Patient Management Tests

### Test Case 5: View Patients List
**Priority:** Critical  
**User:** admin / nurse.mary

- [ ] Login as admin or nurse
- [ ] Click "Patients" in sidebar
- [ ] **Expected:** Table with patient data loads
- [ ] **Expected:** At least 3 sample patients visible
- [ ] **Expected:** "Add Patient" button visible
- [ ] **Expected:** Edit/Delete icons on each row

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 6: Create New Patient (Valid Data)
**Priority:** Critical  
**User:** admin / nurse.mary

**Test Data:**
- National ID: `1234567890123`
- Phone: `0501234567`
- First Name: `John`
- Last Name: `Doe`
- Date of Birth: `1990-01-01`
- Gender: `Male`

Steps:
- [ ] Navigate to Patients page
- [ ] Click "Add Patient"
- [ ] Fill all required fields with test data
- [ ] Click "Create Patient"
- [ ] **Expected:** Success message displayed
- [ ] **Expected:** Redirect to patients list
- [ ] **Expected:** New patient appears in table

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 7: Create Patient (Duplicate National ID)
**Priority:** High

**Test Data:**
- Use same National ID from Test Case 6
- Different phone number

Steps:
- [ ] Click "Add Patient"
- [ ] Enter duplicate National ID
- [ ] Fill other fields with valid data
- [ ] Click "Create Patient"
- [ ] **Expected:** Error message: "National ID already exists"
- [ ] **Expected:** HTTP 409 Conflict response
- [ ] **Expected:** Form remains visible for correction

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 8: Create Patient (Duplicate Phone)
**Priority:** High

**Test Data:**
- Different National ID
- Use same phone from Test Case 6

Steps:
- [ ] Click "Add Patient"
- [ ] Enter duplicate phone number
- [ ] Fill other fields with valid data
- [ ] Click "Create Patient"
- [ ] **Expected:** Error message: "Phone number already exists"
- [ ] **Expected:** HTTP 409 Conflict response

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 9: Edit Patient
**Priority:** High

Steps:
- [ ] Navigate to Patients page
- [ ] Click Edit icon on any patient
- [ ] Modify email address
- [ ] Modify address
- [ ] Click "Save"
- [ ] **Expected:** Success message
- [ ] **Expected:** Changes reflected in table
- [ ] **Expected:** UpdatedAt timestamp changed

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 10: Delete Patient (Soft Delete)
**Priority:** Medium  
**User:** admin only

Steps:
- [ ] Login as admin
- [ ] Navigate to Patients page
- [ ] Click Delete icon on test patient
- [ ] Confirm deletion
- [ ] **Expected:** Patient removed from list
- [ ] **Expected:** IsActive = false in database
- [ ] **Expected:** Data NOT physically deleted

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

## 🔒 Authorization Tests

### Test Case 11: Doctor Cannot Delete Patients
**Priority:** High  
**User:** dr.smith

Steps:
- [ ] Login as dr.smith
- [ ] Navigate to Patients page
- [ ] **Expected:** Delete button NOT visible
- [ ] Try direct API call: `DELETE /api/patients/{id}`
- [ ] **Expected:** HTTP 403 Forbidden

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 12: Cashier Cannot Access Patients
**Priority:** High  
**User:** cashier.bob

Steps:
- [ ] Login as cashier.bob
- [ ] **Expected:** "Patients" menu NOT visible in sidebar
- [ ] Try direct URL: http://localhost:5173/patients
- [ ] **Expected:** Redirect or access denied

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 13: Unauthenticated Access Blocked
**Priority:** Critical

Steps:
- [ ] Logout completely
- [ ] Clear localStorage
- [ ] Navigate to: http://localhost:5173/dashboard
- [ ] **Expected:** Redirect to /login
- [ ] Try API call without token: `GET /api/patients`
- [ ] **Expected:** HTTP 401 Unauthorized

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

## 🎨 UI/UX Tests

### Test Case 14: Responsive Design
**Priority:** Medium

- [ ] Open browser dev tools (F12)
- [ ] Toggle device toolbar (mobile view)
- [ ] Test iPhone SE (375x667)
- [ ] **Expected:** Sidebar becomes hamburger menu
- [ ] **Expected:** Tables scroll horizontally
- [ ] **Expected:** Forms stack vertically

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 15: Form Validation
**Priority:** High

Steps:
- [ ] Navigate to Create Patient
- [ ] Leave all fields empty
- [ ] Click "Create Patient"
- [ ] **Expected:** Validation errors displayed
- [ ] **Expected:** Required fields highlighted
- [ ] **Expected:** No API call made

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 16: Loading States
**Priority:** Medium

Steps:
- [ ] Open Network tab (F12)
- [ ] Throttle network to "Slow 3G"
- [ ] Navigate to Patients page
- [ ] **Expected:** Loading spinner displayed
- [ ] **Expected:** Table appears after data loads
- [ ] **Expected:** No "undefined" or error messages

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

## 🔌 API Tests (Swagger)

### Test Case 17: Swagger UI Accessible
**Priority:** Medium

- [ ] Navigate to https://localhost:5001/swagger
- [ ] **Expected:** Swagger UI loads
- [ ] **Expected:** All endpoints visible
- [ ] **Expected:** Authentication section present

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 18: Login via Swagger
**Priority:** High

Steps:
- [ ] Open Swagger UI
- [ ] Expand `POST /api/auth/login`
- [ ] Click "Try it out"
- [ ] Enter: `{"username":"admin","password":"Admin@123"}`
- [ ] Click "Execute"
- [ ] **Expected:** HTTP 200 response
- [ ] **Expected:** Token in response body
- [ ] Copy token

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 19: Authorized API Call via Swagger
**Priority:** High

Steps:
- [ ] In Swagger, click "Authorize" button (top right)
- [ ] Enter: `Bearer YOUR_TOKEN` (from Test Case 18)
- [ ] Click "Authorize"
- [ ] Expand `GET /api/patients`
- [ ] Click "Try it out" → "Execute"
- [ ] **Expected:** HTTP 200 response
- [ ] **Expected:** Array of patients returned

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 20: Duplicate Check Endpoints
**Priority:** High

Steps:
- [ ] Expand `GET /api/patients/check-duplicate-nationalid/{nationalId}`
- [ ] Enter a known National ID
- [ ] Click "Execute"
- [ ] **Expected:** `{"exists": true}` if duplicate
- [ ] Test with non-existent National ID
- [ ] **Expected:** `{"exists": false}`

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

## 🗄️ Database Tests

### Test Case 21: Verify Seeded Data
**Priority:** High

Connect to PostgreSQL (pgAdmin/psql):
```sql
-- Check roles
SELECT * FROM "Roles";
-- Expected: 5 roles

-- Check users
SELECT * FROM "Users";
-- Expected: 5 users

-- Check user roles
SELECT u."Username", r."Name" 
FROM "Users" u
JOIN "UserRoles" ur ON u."Id" = ur."UserId"
JOIN "Roles" r ON ur."RoleId" = r."Id";
-- Expected: 5 mappings

-- Check patients
SELECT COUNT(*) FROM "Patients";
-- Expected: At least 3
```

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 22: Unique Constraints
**Priority:** Critical

Try creating duplicate directly in database:
```sql
-- Should fail with unique constraint violation
INSERT INTO "Patients" ("Id", "NationalId", "PhoneNumber", "FirstName", "LastName", "DateOfBirth", "Gender", "IsActive", "CreatedAt")
VALUES (gen_random_uuid(), '1234567890123', '0501234567', 'Test', 'User', '1990-01-01', 'Male', true, NOW());
```

- [ ] **Expected:** Error: "duplicate key value violates unique constraint"

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

## 🛡️ Security Tests

### Test Case 23: Password Hashing
**Priority:** Critical

Check database:
```sql
SELECT "Username", "PasswordHash" FROM "Users" LIMIT 1;
```

- [ ] **Expected:** PasswordHash is NOT plain text
- [ ] **Expected:** Hash starts with `$2a$` or `$2b$` (BCrypt)
- [ ] **Expected:** Hash is 60 characters long

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 24: JWT Token Expiration
**Priority:** Medium

- [ ] Login and get token
- [ ] Note current time
- [ ] Wait 8+ hours (or modify ExpirationHours to 1 minute for testing)
- [ ] Make API call with expired token
- [ ] **Expected:** HTTP 401 Unauthorized
- [ ] **Expected:** Frontend redirects to login

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 25: SQL Injection Protection
**Priority:** Critical

Try SQL injection in National ID field:
```
'; DROP TABLE "Patients"; --
```

- [ ] Enter malicious input in Create Patient form
- [ ] Submit form
- [ ] **Expected:** Validation error or safe handling
- [ ] **Expected:** Database tables intact
- [ ] **Expected:** No SQL error message exposed

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

## 📊 Performance Tests

### Test Case 26: Load Time
**Priority:** Medium

- [ ] Open Network tab (F12)
- [ ] Hard refresh (Ctrl+Shift+R)
- [ ] Measure load time
- [ ] **Expected:** Frontend loads < 2 seconds
- [ ] **Expected:** API response < 100ms (local)

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested  
**Actual Load Time:** _________ ms

---

### Test Case 27: Large Dataset
**Priority:** Low

Create 100+ patients (use script or Postman):
- [ ] Navigate to Patients page
- [ ] **Expected:** Table renders without lag
- [ ] **Expected:** Pagination implemented (future feature)

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

## 🐛 Error Handling Tests

### Test Case 28: Backend Offline
**Priority:** High

- [ ] Stop backend API (Ctrl+C)
- [ ] Try to login in frontend
- [ ] **Expected:** Error message: "Cannot connect to server"
- [ ] **Expected:** No unhandled promise rejection

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

### Test Case 29: Database Connection Lost
**Priority:** High

- [ ] Stop PostgreSQL service
- [ ] Try to load patients
- [ ] **Expected:** HTTP 500 Internal Server Error
- [ ] **Expected:** Generic error message (no stack trace)

**Status:** ⬜ Pass | ⬜ Fail | ⬜ Not Tested

---

## 📱 Browser Compatibility

### Test Case 30: Cross-Browser Testing
**Priority:** Medium

Test in multiple browsers:
- [ ] Google Chrome (latest)
- [ ] Microsoft Edge (latest)
- [ ] Firefox (latest)
- [ ] Safari (if available)

For each browser:
- [ ] Login works
- [ ] Dashboard displays correctly
- [ ] Patient CRUD operations work
- [ ] No console errors

**Status:** 
- Chrome: ⬜ Pass | ⬜ Fail
- Edge: ⬜ Pass | ⬜ Fail
- Firefox: ⬜ Pass | ⬜ Fail
- Safari: ⬜ Pass | ⬜ Fail

---

## 📋 Test Summary

### Overall Test Results

| Category          | Total | Passed | Failed | Not Tested |
|-------------------|-------|--------|--------|------------|
| Authentication    | 4     |        |        |            |
| Patient Mgmt      | 6     |        |        |            |
| Authorization     | 3     |        |        |            |
| UI/UX             | 3     |        |        |            |
| API               | 4     |        |        |            |
| Database          | 2     |        |        |            |
| Security          | 3     |        |        |            |
| Performance       | 2     |        |        |            |
| Error Handling    | 2     |        |        |            |
| Browser Compat    | 1     |        |        |            |
| **TOTAL**         | **30**|        |        |            |

### Pass Rate: _____ %

---

## 🚨 Critical Issues Found

1. **Issue:** ________________________________
   - **Severity:** Critical | High | Medium | Low
   - **Steps to Reproduce:** ________________________________
   - **Expected:** ________________________________
   - **Actual:** ________________________________

2. **Issue:** ________________________________
   - **Severity:** Critical | High | Medium | Low
   - **Steps to Reproduce:** ________________________________
   - **Expected:** ________________________________
   - **Actual:** ________________________________

---

## ✅ Sign-Off

- **Tester Name:** ________________________________
- **Test Date:** ________________________________
- **Environment:** Development | Staging | Production
- **Overall Status:** ⬜ Ready for Production | ⬜ Needs Fixes

---

**Notes:**
- All critical tests must pass before production deployment
- Document any workarounds or known issues
- Retest after bug fixes
