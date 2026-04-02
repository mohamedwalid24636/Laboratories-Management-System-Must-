# Architecture Boundaries

This repository uses a layered structure with a single web API host.

## Canonical layers

- Core
  - Domain: entities, enums, repository abstractions.
  - Services.Abstractions: service contracts.
  - Services: service implementations.
- Infrastructure
  - Persistence: EF Core contexts, repositories, unit of work.
- API Host
  - Laboratories.Management.System: ASP.NET Core host, controllers, middleware, composition root.
- Shared
  - DTOs and cross-layer contracts.

## Enforced decisions

- The only presentation host is `Laboratories.Management.System/Presentation.APi.csproj`.
- `Infrastructure/Presentation` is removed and not part of runtime architecture.
- Root-level `Services/Services.csproj` is removed and not part of the solution.

## Build and run

- Build: `dotnet build Laboratories.Management.System.sln`
- Run API: `dotnet run --project Laboratories.Management.System/Presentation.APi.csproj`
