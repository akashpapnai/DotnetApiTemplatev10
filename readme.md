<div align="center">

<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&color=0:0f172a,50:1e3a5f,100:0ea5e9&height=200&section=header&text=DotnetApiTemplatev10&fontSize=48&fontColor=ffffff&fontAlignY=38&desc=.NET%2010%20%7C%20PostgreSQL%20%7C%20OTP-Based%20Auth%20%7C%20Cookie%20Tokens&descAlignY=58&descSize=17" alt="banner"/>

<br/>

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-Latest-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-13.0-239120?style=for-the-badge&logo=csharp&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![API Versioning](https://img.shields.io/badge/API-Versioned-0ea5e9?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-22c55e?style=for-the-badge)

<br/>

> **A production-ready .NET 10 Web API template** with OTP-based Authentication, cookie-managed Auth & Refresh Tokens, API versioning, and Entity Framework Core on PostgreSQL.

<br/>

[Features](#-features) · [Architecture](#-architecture) · [Auth Flow](#-auth--otp-flow) · [API Reference](#-api-reference) · [Getting Started](#-getting-started) · [Roadmap](#-roadmap)

</div>

---

## 📌 Overview

This template is a **clean, minimal, and extensible starting point** for any .NET 10 Web API. It ships with a fully working **OTP-based authentication system** — users log in or sign up via a mobile number, receive an OTP, verify it, and get issued both an **Auth Token** (short-lived) and a **Refresh Token** (long-lived), both set securely as **HttpOnly cookies** by the backend.

No token management on the frontend. No `localStorage`. No headers to set manually. The cookies handle everything automatically.

---

## ✨ Features

- 📱 **OTP-Based Authentication** — Login and SignUp via Mobile Number + OTP verification
- 🔐 **HttpOnly Cookie Tokens** — `AuthToken` and `RefToken` set automatically by the server
- ♻️ **Silent Token Refresh** — Expired `AuthToken` is silently renewed using `RefToken`
- 🔢 **API Versioning** — Routes versioned under `/api/v1/` via `Asp.Versioning`
- 🧱 **Entity Framework Core** — Code-first with full migration support on PostgreSQL
- 🛡️ **JWT Authorization** — All protected endpoints require a valid `AuthToken` cookie
- 👤 **Profile Management** — Get and update profile details for authenticated users
- ⚙️ **Clean Interface Pattern** — Business logic abstracted behind `IAuthorizedService`
- 🌐 **HTTPS-Aware Cookies** — `Secure` and `SameSite` flags set dynamically based on the request context
- 🧩 **Extension Methods** — Modular service registration and helper utilities
- 🚦 **Global Exception Handling** — Centralized error handling middleware
- ⏱️ **Request Timing Middleware** — Logs request duration for performance monitoring
- 🔍 **API Response Filter** — Unified response shaping via action filters

---

## 🏗️ Architecture

```
📦 DotnetApiTemplatev10
 ┣ 📂 Configurations
 ┃ ┗ 📜 JwtSettings.cs                     → JWT config binding model
 ┣ 📂 Context
 ┃ ┗ 📜 DatabaseContext.cs                 → EF Core DbContext
 ┣ 📂 Controllers
 ┃ ┗ 📂 v1
 ┃   ┗ 📜 AuthorizationController.cs       → All auth & profile endpoints
 ┣ 📂 Extensions
 ┃ ┣ 📜 AuthenticationExtensions.cs        → JWT auth setup
 ┃ ┣ 📜 DateTimeExtensions.cs              → DateTime helper methods
 ┃ ┣ 📜 NumberExtensions.cs                → Numeric helper methods
 ┃ ┣ 📜 OpenApiExtensions.cs               → Swagger/OpenAPI configuration
 ┃ ┣ 📜 ServiceCollectionExtensions.cs     → DI registration helpers
 ┃ ┗ 📜 StringExtensions.cs                → String helper methods
 ┣ 📂 Filters
 ┃ ┗ 📜 ApiResponseFilter.cs               → Unified API response shaping
 ┣ 📂 Interfaces
 ┃ ┗ 📂 v1
 ┃   ┗ 📜 IAuthorizedService.cs            → Service contract
 ┣ 📂 Logs                                 → Runtime log output directory
 ┣ 📂 Middlewares
 ┃ ┣ 📜 GlobalExceptionHandling.cs         → Centralized exception handler
 ┃ ┗ 📜 RequestTimingMiddleware.cs         → Request duration logging
 ┣ 📂 Models
 ┃ ┣ 📂 Exceptions                         → Custom exception types
 ┃ ┣ 📂 Requests
 ┃ ┃ ┣ 📜 LoginRequest.cs                  → { MobileNumber }
 ┃ ┃ ┣ 📜 SignUpRequest.cs                 → { MobileNumber, ... }
 ┃ ┃ ┣ 📜 VerifyOTPRequest.cs              → { MobileNumber, OTP }
 ┃ ┃ ┗ 📜 ProfileUpdateRequest.cs          → Profile fields
 ┃ ┣ 📂 Responses
 ┃ ┃ ┗ 📜 ProfileDetailsResponse.cs        → Profile data model
 ┃ ┣ 📜 CityMaster.cs
 ┃ ┣ 📜 CountryMaster.cs
 ┃ ┣ 📜 GenderMaster.cs
 ┃ ┣ 📜 LoginMaster.cs
 ┃ ┣ 📜 RefreshToken.cs
 ┃ ┣ 📜 RoleMaster.cs
 ┃ ┗ 📜 StateMaster.cs
 ┣ 📂 Services                             → IAuthorizedService implementation
 ┣ 📜 .gitignore
 ┣ 📜 appsettings.json                     → Config: DB, JWT, etc.
 ┗ 📜 Program.cs                           → App bootstrap & DI registration
```

---

## 🔄 Auth & OTP Flow

```
┌──────────────┐    POST /Login or /SignUp     ┌──────────────────────┐
│              │ ─────────────────────────►    │                      │
│    Client    │   { MobileNumber }            │   Authorization      │
│              │ ◄─────────────────────────    │   Controller         │
│              │   { Authorized: true,         │                      │
│              │     OTP: "123456" }           │   Generates OTP,     │
└──────────────┘                               │   stores it in DB    │
       │                                       └──────────────────────┘
       │  [User submits OTP]
       ▼
┌──────────────┐    POST /VerifyOTP            ┌──────────────────────┐
│              │ ─────────────────────────►    │                      │
│    Client    │   { MobileNumber, OTP }       │   Validates OTP      │
│              │ ◄─────────────────────────    │   Issues tokens      │
│              │   { Authorized: true }        │                      │
│              │   + Set-Cookie: AuthToken     └──────────────────────┘
│              │   + Set-Cookie: RefToken
└──────────────┘
       │
       │  [AuthToken expires, auto-call on next request]
       ▼
┌──────────────┐    POST /RefreshToken         ┌──────────────────────┐
│              │ ─────────────────────────►    │                      │
│    Client    │   Cookie: RefToken (auto)     │   Validates RefToken │
│              │ ◄─────────────────────────    │   Issues new         │
│              │   + Set-Cookie: AuthToken     │   AuthToken          │
└──────────────┘     (new short-lived)         └──────────────────────┘
```

---

## 🍪 Cookie Behaviour

Both tokens are set as **HttpOnly cookies** — never accessible via JavaScript.

| Cookie | Lifespan | Flag: HttpOnly | Flag: Secure | SameSite |
|--------|----------|---------------|--------------|----------|
| `AuthToken` | Short-lived | ✅ | ✅ (HTTPS only) | `None` (HTTPS) / `Lax` (HTTP) |
| `RefToken` | Long-lived | ✅ | ✅ (HTTPS only) | `None` (HTTPS) / `Lax` (HTTP) |

> Expiry is set using **Unix epoch milliseconds**, giving precise token lifetime control.

---

## 📡 API Reference

**Base URL:** `/api/v1/Authorization`

All endpoints are under `AuthorizationController` with `[ApiVersion("1.0")]`.

---

### 🔓 Public Endpoints (No Auth Required)

#### `POST /api/v1/Authorization/Login`
Initiate login for an existing user. Returns an OTP.

**Request Body:**
```json
{
  "mobileNumber": "9876543210"
}
```
**Response `200 OK`:**
```json
{
  "authorized": true,
  "otp": "483920"
}
```
**Response `400 Bad Request`:** User not found.

---

#### `POST /api/v1/Authorization/SignUp`
Register a new user. Returns an OTP for verification.

**Request Body:**
```json
{
  "mobileNumber": "9876543210"
}
```
**Response `200 OK`:**
```json
{
  "authorized": true,
  "mobileNumber": "9876543210",
  "otp": "193847"
}
```

---

#### `POST /api/v1/Authorization/VerifyOTP`
Verify the OTP. On success, sets `AuthToken` and `RefToken` as HttpOnly cookies.

**Request Body:**
```json
{
  "mobileNumber": "9876543210",
  "otp": "483920"
}
```
**Response `200 OK`:**
```json
{
  "authorized": true
}
```
> + `Set-Cookie: AuthToken=...; HttpOnly; Secure; SameSite=None`
> + `Set-Cookie: RefToken=...; HttpOnly; Secure; SameSite=None`

**Response `401 Unauthorized`:** OTP expired or invalid.

---

#### `POST /api/v1/Authorization/RefreshToken` 🔴 Critical
Silently refreshes the `AuthToken` using the `RefToken` cookie. Called automatically when the auth token expires.

> No request body. `RefToken` cookie is sent automatically by the browser.

**Response `200 OK`:**
> + `Set-Cookie: AuthToken=...; HttpOnly` (new short-lived token)

**Response `500`:** Token not found or invalid.

---

### 🔒 Protected Endpoints (Auth Token Required)

#### `POST /api/v1/Authorization/LogOut`
Logs out the current user. Clears both `AuthToken` and `RefToken` cookies.

**Response `200 OK`:**
```json
"Logged out successfully"
```
**Response `400 Bad Request`:**
```json
"Couldn't Log Out. Something went wrong"
```

---

#### `GET /api/v1/Authorization/GetProfileDetails`
Returns profile details of the currently authenticated user. User identity is resolved from the `UserId` claim in the `AuthToken`.

**Response `200 OK`:**
```json
{
  "userId": 1,
  "name": "John Doe",
  "mobileNumber": "9876543210"
}
```
**Response `401 Unauthorized`:** Invalid or missing token.

---

#### `PUT /api/v1/Authorization/ProfileUpdate`
Updates profile information for the currently authenticated user.

**Request Body:**
```json
{
  "name": "John Updated"
}
```
**Response `200 OK`:**
```json
"Profile Updated Successfully"
```
**Response `400 Bad Request`:**
```json
"Couldn't update profile. Something went wrong"
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) (v14+ recommended)
- Optional: [Docker](https://www.docker.com/) for a quick local DB

### 1. Clone the Repository

```bash
git clone https://github.com/akashpapnai/DotnetApiTemplatev10.git
cd DotnetApiTemplatev10
```

### 2. Configure the Application

Update `appsettings.json` (or `appsettings.Development.json`):

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "PostgresKawachDB": "YourPostgresConnectionString",
    "RedisDB": "localhost:6379,allowAdmin=true"
  },
  "Jwt": {
    "Issuer": "akashpapnai@gmail.com",
    "Audience": "akashpapnai@gmail.com",
    "Key": "YOUR-JWT-SECRET-KEY",
    "ExpirationInMinutes": 5,
    "RefreshTokenExpirationInDays": 90
  }
}
```

### 3. Set Up PostgreSQL

Using Docker (quickest option):

```bash
docker run --name dotnet-template-db \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=yourpassword \
  -e POSTGRES_DB=dotnet_template_db \
  -p 5432:5432 \
  -d postgres:latest
```

Or create the database manually in psql:

```sql
CREATE DATABASE dotnet_template_db;
```

### 4. Apply Migrations

```bash
dotnet ef database update
```

Starting fresh? Add the initial migration first:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Run the Application

```bash
dotnet run
```

| | URL                              |
|---|----------------------------------|
| HTTP | `http://localhost:5031`          |
| HTTPS | `https://localhost:7146`         |
| Swagger UI | `https://localhost:5001/swagger` |

---

## ⚙️ Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core (.NET 10) |
| Language | C# 13 |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| DB Driver | Npgsql EF Core Provider |
| Auth | JWT Bearer + HttpOnly Cookies |
| API Versioning | `Asp.Versioning` |
| API Docs | Swagger / Swashbuckle |

---

## 🛡️ Security Design

- **HttpOnly Cookies** — `AuthToken` and `RefToken` are never accessible via JavaScript, fully protecting against XSS token theft
- **Dynamic Secure Flag** — `Secure=true` is set only when the request is over HTTPS, making local development frictionless
- **Dynamic SameSite** — `SameSite=None` for HTTPS (cross-origin safe), `SameSite=Lax` for HTTP (local dev)
- **Epoch-based Expiry** — Token expiry set via Unix milliseconds for precise lifetime control
- **Claim-based Identity** — `UserId` is extracted directly from the JWT claim inside the token, never from the request body
- **Server-side Token Revocation** — Refresh tokens stored in DB; logout invalidates them immediately
- **Global Exception Handling** — `GlobalExceptionHandling` middleware prevents sensitive stack traces from leaking to clients
- **Request Timing** — `RequestTimingMiddleware` enables performance monitoring and anomaly detection

---

## 🗺️ Roadmap

- [x] OTP-based Login & SignUp (Mobile Number)
- [x] OTP Verification with Auth + Refresh token issuance
- [x] HttpOnly cookie token management
- [x] Silent token refresh via `RefToken` cookie
- [x] Secure logout with cookie clearing
- [x] Profile view & update endpoints
- [x] API Versioning (`v1`)
- [x] Entity Framework Core + PostgreSQL
- [x] Global Exception Handling Middleware
- [x] Request Timing Middleware
- [x] API Response Filter
- [x] Extension Methods (Auth, DateTime, Number, OpenApi, ServiceCollection, String)
- [ ] Email-based Login / SignUp
- [ ] Role-based Authorization (Admin / User)
- [ ] Rate limiting on OTP endpoints
- [ ] OTP expiry configuration via `appsettings`
- [ ] Unit & Integration Tests
- [ ] Docker + `docker-compose` support
- [ ] CI/CD pipeline (GitHub Actions)

---

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/your-feature`
3. Commit your changes: `git commit -m "feat: describe your change"`
4. Push: `git push origin feature/your-feature`
5. Open a Pull Request

---

## 📄 License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.

---

<div align="center">

Built with ❤️ using **.NET 10** · [GitHub](https://github.com/akashpapnai/DotnetApiTemplatev10)

<img width="100%" src="https://capsule-render.vercel.app/api?type=waving&color=0:0ea5e9,50:1e3a5f,100:0f172a&height=100&section=footer" alt="footer"/>

</div>