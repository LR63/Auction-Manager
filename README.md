# Auction Manager


An auction management application built with **.NET 11**, following a layered **Domain-Driven / Clean Architecture** structure with a **Blazor Interactive Server** web interface and **SQLite** persistence via Entity Framework Core.


## Architecture & Project Structure


The solution (`AuctionManager.slnx`) is organized into multiple projects:


```text
auction-manager/
├── Domain/ # Entities, Value Objects, and Domain Events
│   ├── Models/ # Auction, Item, Transaction, User
│   ├── ValueObjects/ # AuctionDuration, Email, Money
│   └── DomainEvents/ # IDomainEvent, AuctionCreated, BidPlaced, AuctionClosed, AuctionCancelled, TransactionCreated
├── Application/ # Application layer (use cases and orchestration)
├── Infrastructure/ # EF Core DbContext (SQLite), migrations, and DI setup
├── Web/ # Blazor Web App (Interactive Server)
├── Tests/ # xUnit unit tests
└── docs/decisions/ # Architecture Decision Records (ADRs)
```


### Domain Highlights

- **Models**: `Auction`, `Item`, `Transaction`, `User`
- **Value Objects**:
  - `Money`: multi-currency support (`USD`, `EUR`, `JPY`, `GBP`, `CAD`, `CHF`), currency conversion, and addition with currency validation.
  - `Email`: regex-validated email address parsing (`User`, `Host`, `Address`) with case-insensitive equality.
  - `AuctionDuration`: duration handling and end-date calculation.
- **Domain Events**: `AuctionCreated`, `BidPlaced`, `AuctionClosed`, `AuctionCancelled`, `TransactionCreated`.


## Tech Stack

- **Runtime & SDK**: .NET 11 (`net11.0`)
- **Front-end**: ASP.NET Core Blazor (Interactive Server Components)
- **Database**: SQLite with Entity Framework Core 11 (`Microsoft.EntityFrameworkCore.Sqlite`)
- **Testing**: xUnit + Coverlet
- **Code Quality**: Built-in Roslyn analyzers (`AnalysisLevel: latest-recommended`), `.editorconfig`, `EnforceCodeStyleInBuild`, `TreatWarningsAsErrors`, and `SonarAnalyzer.CSharp` (configured centrally in `Directory.Build.props`)
- **CI/CD**: GitLab CI (`.gitlab-ci.yml`) & Docker (`Dockerfile`)


## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/)
- [Docker](https://www.docker.com/) *(optional, for containerized builds)*



### Code Formatting & Quality Checks


Warnings are treated as errors during builds, and CI enforces formatting rules from `.editorconfig`:


```bash
dotnet format AuctionManager.slnx --verify-no-changes --verbosity diagnostic
```


To automatically fix formatting issues locally:


```bash
dotnet format AuctionManager.slnx
```


## Database


Persistence is handled by `AuctionDbContext` in `Infrastructure/Persistence/AuctionDbContext.cs`, using SQLite configured via `ConnectionStrings:DefaultConnection` in `Web/appsettings.json` (default: `Data Source=BDD.db`) and passed to `AddInfrastructure(...)` from `Web/Program.cs`.


To apply or add Entity Framework Core migrations:


```bash
dotnet ef database update --project Infrastructure/Infrastructure.csproj --startup-project Web/Web.csproj
```


You can override the connection string with the `ConnectionStrings__DefaultConnection` environment variable (or in `Web/appsettings.Development.json` for local development).


## Docker

The multi-stage `Dockerfile` restores, runs the unit tests in `Release` mode, publishes `Web/Web.csproj`, and packages it into the ASP.NET 11 runtime image:


```bash
docker build -t auction-manager .
docker run --rm -p 8080:8080 -e ConnectionStrings__DefaultConnection="Data Source=/app/data/BDD.db" -v "$(pwd)/data:/app/data" auction-manager
```


## CI Pipeline

The GitLab CI pipeline (`.gitlab-ci.yml`) runs three stages using `mcr.microsoft.com/dotnet/sdk:11.0`:

- **`lint`** (`code_quality`): verifies formatting with `dotnet format --verify-no-changes`.
- **`build`**: builds the solution in `Release` configuration.
- **`test`**: runs the xUnit test suite in `Release` configuration.


## Architecture Decision Records (ADRs)

Design decisions are documented in `docs/decisions/`:

- [0000 - Back-end technology choices](docs/decisions/0000-back-end-technology-choices.md)
- [0001 - Front-end technology choices](docs/decisions/0001-front-end-technology-choices.md)
- [0002 - Linters & formatters technology choices](docs/decisions/0002-linters-formatters-technology-choices.md)


## Authors

- Aurélie Bariller
- Lucie Rolland