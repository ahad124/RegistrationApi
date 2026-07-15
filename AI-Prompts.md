# AI Prompts Used

## Prompt 1 – Code Review

Review the following ASP.NET Core Web API project for Clean Code violations.
Identify code smells such as:
- Long methods
- Duplicate code
- Poor naming
- Magic strings
- Mixed responsibilities
- SRP violations
- Readability issues

Do not change the application's behaviour.

---

## Prompt 2 – Refactoring

Refactor the following C# controller according to Clean Code principles.

Requirements:
- Preserve behaviour
- Improve readability
- Remove duplicate code
- Replace magic strings with constants
- Extract reusable methods
- Improve variable naming

---

## Prompt 3 – Entity Framework

Review the DbContext implementation.

Suggest improvements that improve readability and maintainability without changing database behaviour.

---

## Prompt 4 – Program.cs

Refactor Program.cs to improve readability and organization.

Separate service registrations into logical methods while preserving behaviour.

---

## Prompt 5 – Unit Tests

Generate xUnit unit tests using EF Core InMemory database and ASP.NET Core PasswordHasher to verify:

- Register succeeds
- Duplicate username returns Conflict
- Duplicate email returns Conflict
- Invalid model returns ValidationProblem
- GetById returns Ok
- GetById returns NotFound