# helpdesk

[![CI](https://github.com/omerfarukkilicybs/helpdesk/actions/workflows/ci.yml/badge.svg)](https://github.com/omerfarukkilicybs/helpdesk/actions/workflows/ci.yml)

An internal IT Helpdesk & Ticketing backend built with **C# (.NET 10)**, **ASP.NET Core Web API**, **PostgreSQL (Npgsql)**, **Docker Compose**, and **GitHub Actions CI/CD**.

**Live Demo:** https://asksomeonewhoknows.onrender.com *(Web UI + REST API · Render free tier — first request may take ~45s to wake up)*

## Architecture

- `Helpdesk.Core` — Domain model (`Ticket`, status/priority enums), `ITicketService`, JSON & PostgreSQL (`Npgsql` parameterized SQL) implementations
- `Helpdesk.Api` — ASP.NET Core Minimal API with JSON string enums and `.http` request suite
- `Helpdesk.Console` — Interactive CLI client sharing the same core library
- `Helpdesk.Tests` — Automated `xUnit` domain tests

## Status Rules

| Rule | Behavior |
|---|---|
| Empty title | Throws `ArgumentException` |
| `Open -> Closed` directly | Forbidden (`InvalidOperationException`) |
| Updating a `Closed` ticket | Forbidden (`InvalidOperationException`) |

Lifecycle diagram: [docs/workflow.md](docs/workflow.md)

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/health` | Service health check |
| `GET` | `/api/tickets` | List tickets (optional `?status=InProgress`) |
| `GET` | `/api/tickets/{id}` | Get ticket by ID |
| `POST` | `/api/tickets` | Create a new ticket |
| `PATCH` | `/api/tickets/{id}/status` | Update ticket status |

## Run with Docker Compose (API + PostgreSQL)

```bash
cp .env.example .env
docker compose up -d --build
```

## Run Locally (.NET 10)

```bash
# Run automated tests
dotnet test Helpdesk.Tests

# Run Web API (JSON fallback when DATABASE_URL is not set)
dotnet run --project Helpdesk.Api

# Run Console app
dotnet run --project Helpdesk.Console
```

## Architecture Decisions

- [0001 - Start with JSON file storage before SQL](docs/adr/0001-json-storage.md)
- [0002 - Persist tickets in PostgreSQL via Npgsql and Docker Compose](docs/adr/0002-postgres-with-npgsql.md)
