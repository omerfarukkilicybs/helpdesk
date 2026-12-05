# 0001 - Start with JSON file storage before SQL

## Context

Phase 1 focuses on C# domain rules and service structure without database setup overhead.
Keeping tickets only in memory loses all data when the console app exits.

## Decision

Store tickets in a local `tickets.json` file (ignored by Git) using `System.Text.Json`,
encapsulated inside `TicketService`.

## Consequences

- Proje böyle yapıldığı için başlangıçta hızlı olacak bu artı
- Ama SQL barındırmadığı için kapsamlı olmayacak bu eksi
