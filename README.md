# ACD Support Manager - Phase 1

## Overview
ASP.NET 8 MVC Deployment File Management System with 4-layer architecture using ADO.NET.

## Phase 1 Features
- ✅ User Authentication (Login/Register/Logout)
- ✅ Role-based access (Admin, Developer, User)
- ✅ Modern responsive UI with Bootstrap 5.3
- ✅ Cookie-based authentication with JWT support
- ✅ Password hashing with BCrypt
- ✅ 4-layer architecture (Core, Business, DataAccess, Web)

## Setup Instructions

### 1. Database Setup
```sql
-- Run the SQL script to create database and tables
-- File: AcdSupportManager.DataAccess/DatabaseScripts/01_CreateDatabase.sql

-- This will create:
-- - AcdSupportManager database
-- - Users table
-- - Default users: admin, developer, user
```

### 2. Connection String
Update `appsettings.json` in the Web project:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost;Initial Catalog=AcdSupportManager;Integrated Security=True;MultipleActiveResultSets=True;TrustedCertificate=True;Connection Timeout=300;"
  }
}
```

### 3. Client-Side Libraries
Install client-side libraries using LibMan:
```bash
cd AcdSupportManager.Web
libman restore
```

### 4. Build and Run
```bash
dotnet build
dotnet run --project AcdSupportManager.Web
```

## Test Accounts

| Username | Password | Role | Description |
|----------|----------|------|-------------|
| admin | Admin123! | Admin | Full system access |
| developer | Dev123! | Developer | Can upload/manage files |
| user | User123! | User | View/download access only |

## Testing Checklist

### ✓ Database Creation
- [ ] Run SQL script successfully
- [ ] Verify Users table created
- [ ] Verify default users inserted

### ✓ Application Launch
- [ ] Application starts without errors
- [ ] Navigate to homepage
- [ ] See modern responsive design

### ✓ Registration
- [ ] Go to Register page
- [ ] Create new account with valid data
- [ ] Verify validation messages for invalid data
- [ ] Successful registration redirects to login

### ✓ Authentication
- [ ] Login with admin account (admin/Admin123!)
- [ ] Login with developer account (developer/Dev123!)
- [ ] Login with user account (user/User123!)
- [ ] Verify invalid credentials show error
- [ ] Test "Remember Me" functionality

### ✓ Authorized Access
- [ ] After login, see username in navbar
- [ ] See personalized dashboard
- [ ] Role-specific content displays correctly
- [ ] Logout functionality works

### ✓ UI/UX
- [ ] Responsive design works on different screen sizes
- [ ] Color scheme matches specification (#D34776, #FFFFFF, #A0A2A3, #616567)
- [ ] Smooth animations and transitions
- [ ] Form validation styling

## Architecture Overview

```
┌─────────────────┐
│   AcdSupportManager.Web   │ ← Controllers, Views, Configuration
├─────────────────┤
│ AcdSupportManager.Business│ ← Services, DTOs, Validation
├─────────────────┤
│AcdSupportManager.DataAccess│ ← Repositories, SQL Scripts
├─────────────────┤
│  AcdSupportManager.Core   │ ← Entities, Interfaces
└─────────────────┘
```

## Key Technologies
- **ASP.NET 8 MVC** - Web framework
- **ADO.NET** - Data access (NO Entity Framework)
- **BCrypt.Net** - Password hashing
- **Bootstrap 5.3** - UI framework
- **Cookie Authentication** - Primary auth method
- **JWT** - API authentication support
- **SQL Server** - Database

## Next Phase
Phase 2 will add:
- Dynamic role-based menu system from database
- Menu items stored in database
- Role-permission management

## Project Structure
```
AcdSupportManager/
├── AcdSupportManager.sln
├── AcdSupportManager.Core/
│   ├── Entities/User.cs
│   ├── Interfaces/Repositories/IUserRepository.cs
│   ├── Interfaces/Services/IAuthenticationService.cs
│   └── Configuration/DatabaseSettings.cs
├── AcdSupportManager.Business/
│   ├── DTOs/LoginDto.cs, RegisterDto.cs, UserDto.cs
│   ├── Services/AuthenticationService.cs
│   └── Validation/LoginDtoValidator.cs, RegisterDtoValidator.cs
├── AcdSupportManager.DataAccess/
│   ├── DatabaseScripts/01_CreateDatabase.sql
│   ├── ConnectionFactory/SqlConnectionFactory.cs
│   ├── Repositories/BaseRepository.cs
│   └── Repositories/UserRepository.cs
└── AcdSupportManager.Web/
    ├── Controllers/AccountController.cs, HomeController.cs
    ├── Views/Account/, Views/Home/, Views/Shared/
    ├── wwwroot/css/site.css
    ├── Services/DatabaseInitializer.cs
    └── Program.cs
``` 