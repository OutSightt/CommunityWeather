# Community Weather Monitoring and Disaster Information System
**Project Development Increment 1: User Accounts and Authentication**

ASP.NET Core MVC (.NET 8), MySQL (Entity Framework Core with Pomelo), cookie authentication with role-based authorization.
Also includes the weather dashboard (OpenWeather), advisories, evacuation map (Google Maps), preparedness guides and email alerts (SendGrid) from the project proposal.

## Account features (this increment)
| Requirement | Where |
|---|---|
| Registration with validation, duplicate prevention, hashed passwords, role assignment | `Services/AccountService.cs`, `Controllers/AccountController.cs`, `Views/Account/Register.cshtml` |
| Login, error messages, lockout, secure session, logout | `AccountController`, `Program.cs` (cookie options), `Views/Account/Login.cshtml` |
| Role dashboards, redirect after login, role-based menus | `Controllers/ResidentController.cs`, `Controllers/AdminController.cs`, `Views/Shared/_Layout.cshtml` |
| Role-based access control (backend) | `[Authorize(Roles = ...)]` on controllers, checked again on every request in `Program.cs` |
| Admin user and role management | `AdminController.Users`, `Views/Admin/Users.cshtml` |

Details and manual test cases: `docs/ACCOUNT-FEATURE.md`.

## Requirements
- .NET 8 SDK
- MySQL Server 8 and MySQL Workbench
- VS Code with the C# Dev Kit extension


## First run
- The first administrator is created in the database from `SeedAdmin` (the password is hashed before it is stored).
- Residents create their own accounts on the Register page.
- Administrators promote other users on **Manage > Users and roles**.

## Project structure
```
Controllers/  Account, Resident, Admin, Home, Advisories, Centers, Guides
Services/     AccountService, PasswordHelper, WeatherService, GeocodingService, EmailService
Models/       User, Roles, Advisory, EvacuationCenter, PreparednessGuide, view models
Data/         AppDbContext, DbSeeder
Views/        Razor views
database/     MySQL schema script
docs/         Feature notes, test cases, Git workflow, completion report draft
```
