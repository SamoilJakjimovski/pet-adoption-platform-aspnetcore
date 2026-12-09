# Pet Adoption Platform (ASP.NET Core)

A web application where animal shelters list pets for adoption and adopters apply for them, answer a screening questionnaire, and pay the adoption fee online.

> **Origin:** University team project (Ss. Cyril and Methodius University, Skopje). It was built in two stages: an Internet Services course project (2024, with Sandra Georgiev and Andrej Vlahovski) and a follow-up team project with Branko Georgiev (2025) that added cloud deployment on AWS and user ratings. It is kept here as an example of a layered ASP.NET Core application, not as production software.

## Features

- **Two roles** using ASP.NET Core Identity: `Shelter` and `Adopter`, seeded at startup.
- **Pet listings:** shelters create, edit and remove pets with type, breed, age, photo, requirements and an adoption fee.
- **Adoption workflow:**
  - An adopter applies for a pet and answers a 10-question form.
  - The shelter reviews the applications and accepts one.
  - The adopter pays the fee.
  - Status moves `PENDING` → `PENDING_FOR_PAYEMENT` → `APPROVED`.
- **Payments:** Stripe Checkout (test mode) creates a customer and a charge in EUR.
- **Ratings:** signed-in users can rate other users, and the running average is stored on the user profile.
- **Exports:**
  - A pet details PDF generated from a Word template (GemBox.Document).
  - An Excel export of a shelter's pets (ClosedXML).
- **Read-only JSON API** (`/api/PacAdmin/...`), used by a separate admin client.

## Architecture

The solution is split into four projects, with dependencies pointing inward toward the domain:

```
PetAdoptionCenter.Web         ASP.NET Core MVC, Razor views, Identity UI, controllers, DI composition
        │
        ▼
PetAdoptionCenter.Service     application services (IPetService, IAdoptionApplicationService, ...)
        │
        ▼
PetAdoptionCenter.Repository  EF Core DbContext, generic IRepository<T>, specific repositories, migrations
        │
        ▼
PetAdoptionCenter.Domain      entities (Pet, AdoptionApplication, Agency), Identity user, enums, settings
```

Key points:
- Controllers depend only on service interfaces, and services depend on repository interfaces. Everything is wired in `Program.cs`.
- Persistence uses EF Core 8 with SQL Server, code-first, with 14 migrations. The SQL connection is registered with a retry-on-failure policy.
- Configuration (connection string, Stripe keys) comes from `appsettings.json`, overridden by User Secrets in development and by environment variables in hosted environments. No secrets are stored in the repository.

This is a classic **N-tier** layout. Repository interfaces live in the Repository project rather than in the domain, so this isn't a strict Onion or Clean Architecture.

## Tech stack

.NET 8 · ASP.NET Core MVC · ASP.NET Core Identity · Entity Framework Core 8 · SQL Server · Stripe.net · ClosedXML · GemBox.Document · Bootstrap

## Running locally

Prerequisites: the .NET 8 SDK, plus SQL Server LocalDB (Windows) or any SQL Server instance.

```bash
git clone https://github.com/SamoilJakjimovski/pet-adoption-platform-aspnetcore.git
cd pet-adoption-platform-aspnetcore

# Optional: point at your own SQL Server instead of LocalDB
dotnet user-secrets --project Aud8 set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=PetAdoptionCenter;User Id=sa;Password=<password>;TrustServerCertificate=True"

# Stripe test keys (only needed for the payment step)
dotnet user-secrets --project Aud8 set "Stripe:SecretKey" "sk_test_..."
dotnet user-secrets --project Aud8 set "Stripe:PublishableKey" "pk_test_..."

# Create the database
dotnet tool install --global dotnet-ef
dotnet ef database update --project repository --startup-project Aud8

dotnet run --project Aud8
```

`Aud8/appsettings.Development.example.json` shows the expected configuration shape.

## Deployment

In 2025 the application ran on **AWS Elastic Beanstalk** (Windows / IIS platform) with **Amazon RDS for SQL Server**. An earlier version ran on Azure App Service with Azure SQL. Both environments have since been shut down.

## Known limitations

- **No automated tests.**
- **Authorization is role-based only.** Shelters and adopters are restricted to their own actions by role, but most actions don't check ownership. For example, any shelter can accept an application for another shelter's pet.
- **The JSON API is unauthenticated** and returns domain entities directly instead of DTOs.
- **Payment uses Stripe's legacy Charges API**, and the outcome is applied synchronously. There's no webhook.
- **Questionnaire answers are stored as ten fixed columns** instead of a question/answer model.
- **GemBox.Document runs in free mode**, which limits document size.

## Documentation

The original project report and presentation (in Macedonian) are in [`docs/`](docs/).
