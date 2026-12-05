# Ticket Lifecycle

```mermaid
flowchart LR
    A[Open] --> B[InProgress]
    B --> C[Resolved]
    C --> D[Closed]
    A -. forbidden .-> D
```
