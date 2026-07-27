# Registration API (ASP.NET Core 8)

A simple ASP.NET Core 8 Web API for user registration using Entity Framework Core and SQLite.

This project was refactored using AI to improve code quality while preserving original behavior. Unit tests are included in `RegistrationApi.Tests` to verify that functionality remains unchanged.

---

## Features

- User registration (`POST /api/auth/register`)
- Password hashing using ASP.NET Core Identity `PasswordHasher<T>`
- SQLite database with Entity Framework Core
- Retrieve registered user by ID (`GET /api/auth/{id}`)
- AI-assisted clean code refactoring
- Unit testing with xUnit and EF Core InMemory (`RegistrationApi.Tests`)

---

## Technologies Used

- ASP.NET Core 8
- Entity Framework Core 8
- SQLite
- xUnit & EF Core InMemory
- ASP.NET Core Identity Password Hasher

---

## Project Structure

```
RegistrationApi/
│
├── RegistrationApi.sln                  # Visual Studio / .NET Solution File
├── RegistrationApi.csproj               # Web API Project File
├── Program.cs                           # App Entry Point & Startup Config
│
├── Controllers/
│   └── AuthController.cs                # Auth API Controller (Refactored)
├── Data/
│   └── AppDbContext.cs                  # EF Core DbContext
├── DTOs/
│   ├── RegisterRequest.cs               # Registration Request DTO
│   └── UserResponse.cs                  # User Response DTO
├── Models/
│   └── User.cs                          # User Entity Model
├── Migrations/                          # EF Core Database Migrations
│
├── RegistrationApi.Tests/               # Unit Test Project
│   ├── AuthControllerTests.cs          # xUnit Test Suite (5 Tests)
│   └── RegistrationApi.Tests.csproj     # Test Project File
│
├── OriginalCodebase/                    # Pre-refactored Original Files (Reference)
│   ├── Controllers/AuthController.cs
│   ├── Data/AppDbContext.cs
│   ├── Models/User.cs
│   └── Program.cs
│
├── BEFORE_AFTER_DIFF.md                 # Detailed Side-by-Side Code Diffs & Analysis
├── AI-Prompts.md                        # AI Prompts Used During Refactoring
├── Refactoring-Changes.md               # Refactoring Report & Issues Addressed
├── RUNNING.md                           # Quickstart & Execution Instructions
└── README.md                            # Project Readme
```

---

## Getting Started

### 1. Restore Packages & Build

```bash
dotnet restore
dotnet build
```

### 2. Update Database

```bash
dotnet ef database update
```

### 3. Run the API

```bash
dotnet run
```

---

## Running Unit Tests

Run all unit tests using:

```bash
dotnet test
```

All 5 unit tests in `RegistrationApi.Tests/AuthControllerTests.cs` test registration success, duplicate username conflict handling, duplicate email conflict handling, and user retrieval logic.

---

## Original vs. Refactored Code Comparison

The project provides two easy methods to inspect and verify before/after changes:

1. **Git Branch Comparison**:
   - `main` branch contains the original codebase.
   - `ai-refactoring` branch contains the refactored code and test suite.
   ```bash
   git diff main..ai-refactoring
   ```

2. **On-Disk Direct Comparison**:
   - Inspect `OriginalCodebase/` folder alongside `Controllers/`, `Data/`, and `Program.cs`.
   - Read `BEFORE_AFTER_DIFF.md` for a comprehensive side-by-side line diff and rationale.

---

## Author

Abdul Ahad