# Multi-Tenant Ticket Platform

A SaaS platform for organizations to manage work via tickets and communicate with external contacts.

## Tech Stack

- **Backend**: ASP.NET Core 10.0
- **Database**: PostgreSQL 16
- **ORM**: Entity Framework Core
- **Authentication**: JWT (Auth0 ready)
- **Logging**: Serilog
- **Containerization**: Docker & Docker Compose

## Getting Started

### Prerequisites

- .NET 10.0 SDK
- Docker & Docker Compose
- PostgreSQL (optional - provided via Docker)

### Running with Docker Compose

```bash
# Start all services (PostgreSQL + API)
docker-compose up -d

# Check health
curl http://localhost:5000/health
```

### Running Locally

```bash
# Start PostgreSQL
docker-compose up -d postgres

# Apply migrations
cd src/Platform.Infrastructure
dotnet ef database update --startup-project ../Platform.Api/Platform.Api.csproj

# Run API
cd ../Platform.Api
dotnet run
```

The API will be available at `http://localhost:5000`

## Project Structure

```
src/
├── Platform.Domain/          # Domain entities, enums, interfaces
├── Platform.Application/     # Application services, DTOs, commands
├── Platform.Infrastructure/  # EF Core, database, external services
├── Platform.Api/             # Web API controllers, middleware
└── Platform.Worker/          # Background jobs, outbox processor

tests/
├── Platform.Domain.Tests/    # Unit tests for domain logic
└── Platform.Api.Tests/       # Integration tests for API
```

## Domain Model

### Entities

- **Organisation** - The tenant (business/team)
- **User** - Global user identity (can belong to multiple orgs)
- **Member** - User membership in an organization (with role)
- **Contact** - External party (org-scoped)
- **Ticket** - Work item with state machine
- **Comment** - Communication thread on tickets
- **Invitation** - Member invitation system
- **OutboxMessage** - Reliable message processing

### Ticket Lifecycle

```
Open → In Progress → Resolved → Closed
           ↓
       On Hold
```

## Features

### Implemented
- ✅ Multi-tenant data isolation via EF Core global query filters
- ✅ Rich domain entities with behavior
- ✅ Ticket state machine with guards
- ✅ PostgreSQL database with migrations
- ✅ Docker support
- ✅ Health checks
- ✅ Structured logging with Serilog

### In Progress
- 🚧 API endpoints (Organizations, Members, Contacts, Tickets)
- 🚧 Auth0 JWT authentication
- 🚧 Tenant resolution middleware
- 🚧 Member invitation flow
- 🚧 Background worker service
- 🚧 SLA monitoring

## Database Migrations

```bash
# Create a new migration
cd src/Platform.Infrastructure
dotnet ef migrations add MigrationName --startup-project ../Platform.Api/Platform.Api.csproj

# Apply migrations
dotnet ef database update --startup-project ../Platform.Api/Platform.Api.csproj

# Remove last migration
dotnet ef migrations remove --startup-project ../Platform.Api/Platform.Api.csproj
```

## Development

### Build

```bash
dotnet build Platform.sln
```

### Test

```bash
dotnet test Platform.sln
```

### Lint

```bash
dotnet format Platform.sln
```

## License

MIT
