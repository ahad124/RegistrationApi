# RUNNING.md — Run & Test Instructions

This document describes how to run, test, and verify the `RegistrationApi` Web API locally.

## Prerequisites
- .NET 8 SDK installed: https://dotnet.microsoft.com
- Optional: `dotnet-ef` tool for managing EF Core migrations

---

## 1. Quickstart & Building

Restore and build the solution:

```bash
dotnet restore
dotnet build
```

---

## 2. Running Unit Tests

To run the xUnit test suite (`RegistrationApi.Tests/AuthControllerTests.cs`):

```bash
dotnet test
```

Expected Output:
```
Passed!  - Failed: 0, Passed: 5, Skipped: 0, Total: 5
```

---

## 3. Database Setup & Running the API

Apply EF Core migrations (creates SQLite `registration.db`):

```bash
dotnet ef database update
```

Run the API:

```bash
dotnet run --urls "http://localhost:5000"
```

### Testing Endpoints

1. **Register User**:
```bash
curl -i -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"alice","email":"alice@example.com","password":"P@ssw0rd"}'
```

2. **Get User by ID**:
```bash
curl http://localhost:5000/api/auth/<user-id-guid>
```

---

## 4. Comparing Original vs. Refactored Codebase

- **Branch Comparison**:
  ```bash
  git diff main..ai-refactoring
  ```

- **Side-by-Side File Comparison**:
  Compare files in `OriginalCodebase/` against `Controllers/AuthController.cs`, `Data/AppDbContext.cs`, and `Program.cs`.
  See `BEFORE_AFTER_DIFF.md` for a documented line-by-line diff.
