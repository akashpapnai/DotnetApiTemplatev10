<div align="center">

<!-- Banner -->
<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&color=0:0f172a,50:1e3a5f,100:0ea5e9&height=200&section=header&text=.NET%2010%20Auth%20Template&fontSize=52&fontColor=ffffff&fontAlignY=38&desc=Secure%20%7C%20Cookie-Based%20%7C%20Token%20Refresh%20Architecture&descAlignY=58&descSize=18" alt="banner"/>

<br/>

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-Latest-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-13.0-239120?style=for-the-badge&logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-22c55e?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Active-0ea5e9?style=for-the-badge)

<br/>

> **A production-ready .NET 10 Web API template** featuring a robust Authentication & Authorization system powered by short-lived Auth Tokens and long-lived Refresh Tokens — both securely managed via **HttpOnly cookies**.

<br/>

[Features](#-features) · [Architecture](#-architecture) · [Getting Started](#-getting-started) · [API Reference](#-api-endpoints) · [Token Flow](#-token-flow) · [Roadmap](#-roadmap)

</div>

---

## 📌 Overview

This template is designed to be a **clean, scalable starting point** for any .NET 10 Web API project that requires authentication and authorization out of the box. Rather than reinventing the wheel every time, simply clone, configure, and build on top of a solid foundation.

The authentication system is built around a **dual-token strategy**:

| Token | Lifespan | Storage | Purpose |
|---|---|---|---|
| **Auth Token** (Access) | Short-lived (e.g. 15 min) | HttpOnly Cookie | Authorizes API requests |
| **Refresh Token** | Long-lived (e.g. 7–30 days) | HttpOnly Cookie | Issues new Auth Tokens silently |

Both tokens are set **automatically by the backend** — the frontend never touches them directly. This removes the risk of XSS-based token theft from `localStorage` or `sessionStorage`.

---

## ✨ Features

- 🔐 **Cookie-Based Token Auth** — Auth & Refresh tokens live in secure HttpOnly cookies
- ♻️ **Silent Token Refresh** — Expired auth tokens are refreshed automatically on the next request
- 🧱 **Entity Framework Core** — Code-first approach with full migration support
- 🧩 **Clean Architecture Ready** — Structured for easy extension (services, repos, DTOs)
- 🛡️ **Authorization Middleware** — Role and policy-based access control baked in
- ⚙️ **Minimal API / Controller Support** — Works with both API styles
- 📦 **Dependency Injection** — All services registered cleanly at startup
- 🌍 **Environment-Based Config** — `appsettings.json` + environment variable overrides
- 📋 **Swagger / OpenAPI** — Documented and testable out of the box

---

## 🏗️ Architecture

```
📦 YourProjectName
 ┣ 📂 src
 ┃ ┣ 📂 API                  → Controllers / Minimal API endpoints
 ┃ ┃ ┣ 📂 Controllers
 ┃ ┃ ┗ 📂 Middleware          → Token validation, error handling
 ┃ ┣ 📂 Application           → Business logic, DTOs, interfaces
 ┃ ┃ ┣ 📂 Auth
 ┃ ┃ ┗ 📂 Common
 ┃ ┣ 📂 Domain                → Entities, enums, domain events
 ┃ ┃ ┗ 📂 Entities
 ┃ ┗ 📂 Infrastructure        → EF Core, repositories, token services
 ┃   ┣ 📂 Data
 ┃   ┃ ┣ 📂 Migrations
 ┃   ┃ ┗ 📜 AppDbContext.cs
 ┃   ┗ 📂 Services
 ┃     ┣ 📜 TokenService.cs
 ┃     ┗ 📜 AuthService.cs
 ┣ 📜 appsettings.json
 ┣ 📜 appsettings.Development.json
 ┗ 📜 Program.cs
```

---

## 🔄 Token Flow

```
┌─────────────┐         POST /auth/login          ┌─────────────────────┐
│             │ ───────────────────────────────►  │                     │
│   Client    │                                   │    Auth API         │
│  (Browser / │ ◄───────────────────────────────  │                     │
│   Mobile)   │  Set-Cookie: authToken (15min)    │  Validates creds    │
│             │  Set-Cookie: refreshToken (7d)    │  Issues both tokens │
└─────────────┘                                   └─────────────────────┘
       │
       │  [Auth Token expires]
       │
       ▼
┌─────────────┐        POST /auth/refresh          ┌─────────────────────┐
│             │ ───────────────────────────────►  │                     │
│   Client    │  Cookie: refreshToken (auto-sent) │    Auth API         │
│             │ ◄───────────────────────────────  │                     │
│             │  Set-Cookie: authToken (new 15min)│  Validates refresh  │
└─────────────┘                                   │  Issues new tokens  │
                                                  └─────────────────────┘
```

> **Key Design Decision:** Since cookies are sent automatically by the browser, the client-side code requires **zero token management** logic — no storing, attaching headers, or refreshing manually.

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A relational database (SQL Server / PostgreSQL / SQLite)
- Optional: [Docker](https://www.docker.com/) for containerized DB

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/your-repo-name.git
cd your-repo-name
```

### 2. Configure the Application

Update `appsettings.Development.json` with your settings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AuthTemplateDb;Trusted_Connection=True;"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-min-32-chars",
    "AuthTokenExpiryMinutes": 15,
    "RefreshTokenExpiryDays": 7,
    "Issuer": "YourApp",
    "Audience": "YourAppUsers"
  },
  "CookieSettings": {
    "HttpOnly": true,
    "Secure": true,
    "SameSite": "Strict"
  }
}
```

### 3. Apply Database Migrations

```bash
dotnet ef database update
```

Or if starting fresh:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The API will be available at:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger UI**: `https://localhost:5001/swagger`

---

## 📡 API Endpoints

### 🔓 Auth — `/api/auth`

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| `POST` | `/api/auth/register` | Register a new user | ❌ |
| `POST` | `/api/auth/login` | Login and receive token cookies | ❌ |
| `POST` | `/api/auth/refresh` | Refresh auth token using refresh cookie | ❌ |
| `POST` | `/api/auth/logout` | Clear auth cookies | ✅ |
| `GET` | `/api/auth/me` | Get current authenticated user info | ✅ |

---

### Register

**`POST /api/auth/register`**

```json
// Request Body
{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePass@123"
}
```

```json
// Response 201 Created
{
  "message": "User registered successfully.",
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

---

### Login

**`POST /api/auth/login`**

```json
// Request Body
{
  "email": "john@example.com",
  "password": "SecurePass@123"
}
```

```json
// Response 200 OK
{
  "message": "Login successful.",
  "user": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "username": "john_doe",
    "email": "john@example.com"
  }
}
// + Set-Cookie: authToken=...; HttpOnly; Secure; SameSite=Strict
// + Set-Cookie: refreshToken=...; HttpOnly; Secure; SameSite=Strict
```

---

### Refresh Token

**`POST /api/auth/refresh`**

> No request body needed. The `refreshToken` cookie is sent automatically by the browser.

```json
// Response 200 OK
{
  "message": "Token refreshed successfully."
}
// + Set-Cookie: authToken=...; (new short-lived token)
```

---

### Logout

**`POST /api/auth/logout`**

```json
// Response 200 OK
{
  "message": "Logged out successfully."
}
// Clears both authToken and refreshToken cookies
```

---

## 🗃️ Database Schema

### `Users` Table

| Column | Type | Notes |
|--------|------|-------|
| `Id` | `GUID` | Primary Key |
| `Username` | `string` | Unique |
| `Email` | `string` | Unique, required |
| `PasswordHash` | `string` | BCrypt hashed |
| `CreatedAt` | `DateTime` | UTC |
| `UpdatedAt` | `DateTime` | UTC |

### `RefreshTokens` Table

| Column | Type | Notes |
|--------|------|-------|
| `Id` | `GUID` | Primary Key |
| `UserId` | `GUID` | Foreign Key → Users |
| `Token` | `string` | Hashed token value |
| `ExpiresAt` | `DateTime` | UTC |
| `IsRevoked` | `bool` | Defaults to false |
| `CreatedAt` | `DateTime` | UTC |

---

## 🛡️ Security Highlights

- 🔒 **HttpOnly Cookies** — Tokens are inaccessible via JavaScript, mitigating XSS attacks
- 🔒 **Secure Flag** — Cookies only transmitted over HTTPS in production
- 🔒 **SameSite=Strict** — Prevents CSRF attacks by blocking cross-site cookie sending
- 🔒 **Refresh Token Rotation** — Each refresh issues a new refresh token and invalidates the old one
- 🔒 **Password Hashing** — BCrypt with salt rounds for secure password storage
- 🔒 **Token Revocation** — Refresh tokens stored in DB allowing server-side invalidation

---

## ⚙️ Tech Stack

| Layer | Technology |
|-------|------------|
| Framework | .NET 10 / ASP.NET Core |
| ORM | Entity Framework Core (Code-First) |
| Auth | JWT Bearer + HttpOnly Cookies |
| Password Hashing | BCrypt.Net |
| API Docs | Swagger / Swashbuckle |
| Database | SQL Server / PostgreSQL / SQLite |

---

## 📁 Key Files

```bash
Program.cs                        # App bootstrap, service registration
Infrastructure/Data/AppDbContext  # EF Core DbContext
Infrastructure/Services/
  ├── TokenService.cs             # JWT generation & validation
  └── AuthService.cs              # Register, Login, Refresh logic
API/Controllers/AuthController.cs # Auth HTTP endpoints
Domain/Entities/
  ├── User.cs                     # User entity
  └── RefreshToken.cs             # Refresh token entity
```

---

## 🗺️ Roadmap

- [x] User Registration & Login
- [x] Auth Token (short-lived, HttpOnly cookie)
- [x] Refresh Token (long-lived, HttpOnly cookie)
- [x] Token Rotation on Refresh
- [x] Logout with cookie clearing
- [x] Entity Framework Core with migrations
- [ ] Role-based Authorization (Admin / User)
- [ ] Email Verification on Registration
- [ ] Forgot Password / Reset Password flow
- [ ] Two-Factor Authentication (2FA)
- [ ] Rate Limiting on Auth endpoints
- [ ] Audit Logging
- [ ] Docker + docker-compose support
- [ ] Unit & Integration Tests

---

## 🤝 Contributing

Contributions are welcome! Here's how to get started:

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/your-feature-name`
3. Commit your changes: `git commit -m "feat: add your feature"`
4. Push to the branch: `git push origin feature/your-feature-name`
5. Open a Pull Request

Please follow the existing code style and add relevant tests where applicable.

---

## 📄 License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.

---

<div align="center">

Made with ❤️ using **.NET 10**

<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&color=0:0ea5e9,50:1e3a5f,100:0f172a&height=100&section=footer" alt="footer"/>

</div>