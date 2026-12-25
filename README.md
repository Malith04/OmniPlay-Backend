# OmniPlay-Backend (PlayVerse API)

.NET 9 Clean Architecture backend for **OmniPlay (PlayVerse)** — *"Mini-games for everyone, everywhere."*

## Structure

- `src/PlayVerse.Domain` — Core entities and enums (`UserRole`, `AudienceMode`, `GameCategory`, `SessionStatus`, `LetterState`, `Timeframe`, `Difficulty`)
- `src/PlayVerse.Application` — DTOs, interfaces (`IPlayVerseStore`, `IGameRoomManager`, `IPasswordHasher`, `ITokenService`), and server-side anti-cheat game engines (`WordleEngine`, `MemoryEngine`, `TriviaEngine`, `BoardGameEngine`)
- `src/PlayVerse.Infrastructure` — Thread-safe `GameRoomManager`, SignalR hubs (`/hubs/game`, `/hubs/lobby`), PBKDF2 password hashing, HMAC-SHA256 JWT token service, and seeded `InMemoryPlayVerseStore` (swap for EF Core + PostgreSQL later without changing business logic)
- `src/PlayVerse.Api` — REST controllers, CORS, JSON enum serialization, JWT auth, SignalR hub mapping

## Run Locally

```bash
dotnet run --project src/PlayVerse.Api
```

Runs on `http://localhost:5080`.

## Demo Accounts

| Role | Email | Password |
| :--- | :--- | :--- |
| Adult | `gamer@playverse.com` | `Gamer123!` |
| Kid | `kiddo@playverse.com` | `Kid123!` |
| Admin | `admin@playverse.com` | `Admin123!` |

Default Parent PIN (to exit Kids Mode): `1234`
