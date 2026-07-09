# RegistrationApi (ASP.NET Core 8)

Minimal Web API for user registration with EF Core (SQLite).

Quick start

1. Install dotnet-ef if you need migrations:

```bash
dotnet tool install --global dotnet-ef
```

2. From workspace root, restore and add migration:

```bash
cd RegistrationApi
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

The app listens on the default ports. Use POST /api/auth/register with JSON body:

```json
{
  "username": "alice",
  "email": "alice@example.com",
  "password": "P@ssw0rd"
}
```
