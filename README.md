# Registration API (ASP.NET Core 8)

A simple ASP.NET Core 8 Web API for user registration using Entity Framework Core and SQLite.

This project was refactored using AI to improve code quality while preserving the original behavior. Unit tests were added to verify that the functionality remains unchanged.

---

## Features

- User registration
- Password hashing using ASP.NET Core Identity
- SQLite database with Entity Framework Core
- Retrieve registered user by ID
- AI-assisted clean code refactoring
- Unit testing with xUnit and EF Core InMemory

---

## Technologies Used

- ASP.NET Core 8
- Entity Framework Core 8
- SQLite
- xUnit
- EF Core InMemory
- ASP.NET Core Identity Password Hasher

---

## Project Structure

```
RegistrationApi/
│
├── Controllers/
├── Data/
├── DTOs/
├── Models/
├── Migrations/
├── Program.cs
├── RegistrationApi.csproj
│
├── RegistrationApi.Tests/
│   ├── AuthControllerTests.cs
│   └── RegistrationApi.Tests.csproj
│
├── AI-Prompts.md
├── Refactoring-Changes.md
└── README.md
```

---

## Getting Started

### 1. Restore packages

```bash
dotnet restore
```

### 2. Update the database

```bash
dotnet ef database update
```

If no migration exists, create one first:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. Run the application

```bash
dotnet run
```

---

## API Endpoint

### Register User

**POST**

```
/api/auth/register
```

Request Body

```json
{
  "username": "alice",
  "email": "alice@example.com",
  "password": "P@ssw0rd"
}
```

---

### Get User by ID

**GET**

```
/api/auth/{id}
```

---

## Running Unit Tests

Run all tests using:

```bash
dotnet test
```

---

## AI-Assisted Refactoring

The following improvements were made without changing application behavior:

- Removed duplicate code
- Improved variable naming
- Extracted helper methods
- Replaced magic strings with constants
- Improved DbContext organization
- Improved Program.cs readability
- Added unit tests to verify existing behavior

See:

- **AI-Prompts.md** – AI prompts used during refactoring.
- **Refactoring-Changes.md** – Summary of all improvements.

---

## Repository

- **Original Code:** GitHub `main` branch
- **Refactored Code:** `ai-refactoring` branch

---

## Author

Abdul Ahad