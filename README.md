# Daily Task Planner

[![CI](https://github.com/NidzaKing/daily-task-planner/actions/workflows/ci.yml/badge.svg)](https://github.com/NidzaKing/daily-task-planner/actions/workflows/ci.yml)

A full-stack task planner with list, week and month views, task sharing between users, and an AI assistant that
runs locally on [Ollama](https://ollama.com), so your tasks are not sent to a cloud AI service.

Built with **ASP.NET Core (.NET 10)**, **EF Core**, **SQL Server** and **React + TypeScript**.

I rebuilt this project from scratch, based on an earlier internship project, to improve its security,
structure and code quality.

![Task list](docs/images/tasks.jpg)

| Week view | Month view |
| --- | --- |
| ![Week view](docs/images/week.jpg) | ![Month view](docs/images/month.jpg) |

## Features

- **Tasks:** create, search, mark as urgent and delete (soft delete)
- **Week and month views:** a task that lasts several days appears on every day it covers
- **Sharing:** share selected tasks with another user
- **AI assistant:** ask about your tasks in plain language, with saved chat history
- **Accounts:** registration, login, profile editing and password reset by email
- **Two languages:** English and Serbian

## Tech stack

| Part | Technologies |
| --- | --- |
| Backend | ASP.NET Core Web API (.NET 10), EF Core 10, JWT authentication, OpenAPI + Swagger UI |
| Frontend | React 19, TypeScript, Vite, React Router, i18next |
| Database | SQL Server (LocalDB by default) |
| Tests and CI | xUnit, `WebApplicationFactory`, in-memory SQLite, GitHub Actions |
| AI | Ollama with `gemma3:4b`, through OllamaSharp and `Microsoft.Extensions.AI` |

## Architecture

```mermaid
flowchart TB
    Browser["React app<br/>localhost:5173"] -->|"HTTP + JWT"| Api

    subgraph Backend["ASP.NET Core backend"]
        Api["Api: controllers<br/>localhost:3000"] --> Business["Business: services"]
        Business --> Data["Data: EF Core"]
    end

    Data --> Db[("SQL Server")]
    Data ~~~ Ollama
    Data ~~~ Smtp
    Business -->|"chat"| Ollama["Ollama<br/>localhost:11434"]
    Business -->|"emails"| Smtp["SMTP server"]
```

| Project | Responsibility |
| --- | --- |
| `DailyTaskPlanner.Api` | Controllers, authentication setup, OpenAPI |
| `DailyTaskPlanner.Business` | Business logic, settings, AI prompts |
| `DailyTaskPlanner.Data` | Entities, `AppDbContext`, migrations |
| `DailyTaskPlanner.Common` | DTOs, enums and the shared result type |
| `DailyTaskPlanner.Tests` | Integration tests |

Services return a `ResultPackage<T>` for expected failures instead of throwing exceptions, and controllers turn
those failures into standard `ProblemDetails` responses.

## Security decisions

- **Private by default.** Every endpoint requires a logged-in user unless it is explicitly marked as public.
- **The user id comes only from the token.** The API never trusts an id sent by the client to decide whose tasks to
  return, and another user's task looks the same as one that does not exist.
- **Short-lived access, rotating refresh.** Access tokens last 60 minutes. A refresh token works once and is replaced
  on every use.
- **Passwords are hashed** with ASP.NET Core Identity's `PasswordHasher`.
- **No secrets in the repository.** They live in .NET user-secrets, and the app refuses to start without a valid
  JWT key.
- **CORS** allows only the frontend's address.

## Getting started

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org) 24 or newer
- SQL Server LocalDB (Windows, included with Visual Studio) or another SQL Server instance
- [Ollama](https://ollama.com), only for the AI assistant

### 1. Backend

Run these commands from `backend/DailyTaskPlanner`:

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 10.*
dotnet user-secrets set "Jwt:Key" "<random text, at least 32 characters>" --project DailyTaskPlanner.Api
dotnet ef database update --project DailyTaskPlanner.Data --startup-project DailyTaskPlanner.Api
dotnet run --project DailyTaskPlanner.Api --launch-profile http
```

Swagger UI opens at <http://localhost:3000/swagger>.

If you do not use LocalDB, set your own connection string first:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>" --project DailyTaskPlanner.Api
```

### 2. Frontend

In a second terminal, from `frontend`:

```powershell
npm install
npm run dev
```

Open <http://localhost:5173> and create an account. If the API runs on another address, copy `.env.example` to `.env`
and change `VITE_API_URL`.

### 3. AI assistant (optional)

```powershell
ollama pull gemma3:4b
```

To use another model, change `Ollama:Model` in `appsettings.json`.

### 4. Password reset emails (optional)

```powershell
dotnet user-secrets set "Email:SenderEmail" "<address>" --project DailyTaskPlanner.Api
dotnet user-secrets set "Email:SenderPassword" "<app password>" --project DailyTaskPlanner.Api
```

The default server is Gmail, which needs an app password instead of the normal account password.

## Tests

From `backend/DailyTaskPlanner`:

```powershell
dotnet test
```

The tests start the real API in memory and call it over HTTP. They check the rules that matter most: a user cannot read
or change another user's tasks, a refresh token works only once, and multi-day tasks appear in every period they
overlap. SQL Server is replaced by in-memory SQLite, and the email server and the AI model by fakes, so no setup is
needed.

GitHub Actions runs the tests, the linter and both builds on every push to `main` and on every pull request.

## API overview

All routes start with `/api`. Everything except `Auth` needs a Bearer token.

| Area | Endpoints |
| --- | --- |
| `Auth` | `POST` register, login, logout, refresh-token, reset-password |
| `Users` | `GET` get-all, search, me, {id} · `PUT` {id} |
| `DailyTask` | `GET` get-all, get-all-date-range, search, {id}, get-all-shared · `POST` create, share · `PUT` {id}, deactivate/{id} · `DELETE` {id} |
| `Ai` | `POST` query-llm, clear-chat-history · `GET` history |

## Known limitations and next steps

- The AI assistant uses a small local model, so it can sometimes miss a task or list extra ones. It is more reliable in
  English than in Serbian.
- Tasks can be edited through the API, but the app has no edit form yet.
- Password reset emails a temporary password. A one-time link would be safer, and users cannot change their password
  in the app yet.
- If sending a reset email fails, the error can reveal that the account exists.
- Logged-in users can see the list of all users. A friends feature would limit that.
- Refresh tokens are stored unhashed, and there is no login rate limiting.
- The automated tests cover the API. The frontend has no tests yet, and the migrations are not tested against SQL Server.
