# RUNNING.md — Run & Test Instructions

This document describes how to run and test the `RegistrationApi` Web API locally on macOS.

**Prerequisites**
- .NET 8 SDK installed: https://dotnet.microsoft.com
- Optional: `dotnet-ef` tool for managing EF Core migrations

**Quick steps**

1. Restore and build:

```bash
cd RegistrationApi
dotnet restore
dotnet build
```

2. Install `dotnet-ef` (if you plan to add migrations):

```bash
dotnet tool install --global dotnet-ef
# Add the tools folder to your PATH for the current session (zsh):
export PATH="$PATH:$HOME/.dotnet/tools"
```

3. Create and apply EF Core migrations (SQLite DB will be created in the project root as `registration.db`):

```bash
# Create an initial migration (only if migrations not already present)
PATH="$PATH:$HOME/.dotnet/tools" dotnet ef migrations add InitialCreate -o Migrations
# Apply migrations to create/update the SQLite DB
PATH="$PATH:$HOME/.dotnet/tools" dotnet ef database update
```

4. Run the API (bind to port 5000):

```bash
dotnet run --project RegistrationApi.csproj --urls "http://localhost:5000"
```

5. Test the registration endpoint

Register a new user:

```bash
curl -i -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"alice","email":"alice@example.com","password":"P@ssw0rd"}'
```

On success the API returns `201 Created` with a JSON body similar to:

```json
{
  "id": "<guid>",
  "username": "alice",
  "email": "alice@example.com",
  "createdAt": "2026-07-09T...Z"
}
```

Get the user by id:

```bash
curl http://localhost:5000/api/auth/<id>
```

**Where files live**
- Project root: `RegistrationApi/`
- EF migrations: `RegistrationApi/Migrations/`
- SQLite DB: `RegistrationApi/registration.db`
- Controller: `RegistrationApi/Controllers/AuthController.cs`

**Troubleshooting**
- If `dotnet ef` is not found after installing the tool, ensure `~/.dotnet/tools` is on your PATH. Example (zsh):

```bash
cat << 'EOF' >> ~/.zprofile
# Add .NET Core SDK tools
export PATH="$PATH:$HOME/.dotnet/tools"
EOF
exec zsh -l
```

- If you see warnings about HTTPS redirection (Failed to determine the https port for redirect), run with `--urls "http://localhost:5000"` as shown above or configure `ASPNETCORE_URLS`.
- If the project restore fails for a package reference (e.g. Identity), the project already uses a trimmed set of package references and should restore after removing that package (this has been applied in the current codebase).

**Notes & next steps**
- Swagger/Swashbuckle was removed from the minimal template to keep dependencies minimal. To re-enable API docs, add `Swashbuckle.AspNetCore` to the project and restore the `AddSwaggerGen` / `UseSwagger` / `UseSwaggerUI` calls in `Program.cs`.
- This repo is pushed to GitHub: https://github.com/ahad124/RegistrationApi
- A demo feature PR was created: https://github.com/ahad124/RegistrationApi/pull/1

If you want, I can add simple integration tests or a Postman collection next.
