# 0002 - Persist tickets in PostgreSQL via Npgsql and Docker Compose

## Context

JSON file storage cannot handle concurrent writes or relational queries. Phase 4 introduces a real relatoinal database while keeping local JSON fallback working.

## Decision

Introduce `ITicketService` and implement `PostgresTicketService` with parameterized SQL queries (`Npgsql`).
Select PostgreSQL automatically when `DATABASE_URL` is set, and orchestrate `api` + `db` via `compose.yaml`.

## Consequences

- Real SQL persistence with parameterized queries (SQL injection safe) and one-command `docker compose up --build`.
- Table schema is initialized automatically (`CREATE TABLE IF NOT EXİSTS`); future schema changes will need migrations.

