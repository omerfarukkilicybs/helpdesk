# helpdesk

An internal IT Helpdesk & Ticketing backend built incrementally in C# (.NET 10), evolving from a Console core to ASP.NET Core Web API, Docker, and SQL.

## Features (Phase 1)

- Ticket creation with priority (`Low`, `Medium`, `High`, `Critical`)
- Enforced status transitions (`Open -> InProgress -> Resolved -> Closed`)
- Filtering by status and local JSON persistence (`tickets.json`)

##Status Rules

| Rule | Behavior |
|---|---|
| Empty title | Throws `ArgumentException` |
| `Open -> Closed` directly | Forbidden (`InvalidOperationException`) |
| Updating a `Closed` ticket | Forbidden (`InvalidOperationException`) |

Lifecycle diagram: [docs/workflow.md](docs/workflow.md)

## Run Locally

## Run with Docker

```bash
docker build -t helpdesk-api:1.0 .
docker volume create helpdesk-data
docker run -d --name helpdesk -p 8080:8080 \
  -e HELPDESK_DATA_PATH=/data/tickets.json \
  -v helpdesk-data:/data \
  helpdesk-api:1.0
```

## API Endpoints

- `GET /api/health`
- `GET /api/tickets`
- `GET /api/tickets/{id}`
- `POST /api/tickets`
- `PATCH /api/tickets/{id}/status`


## Decisions

- [0001 - Start with JSON file storage before SQL](docs/adr/0001-json-storage.md)
