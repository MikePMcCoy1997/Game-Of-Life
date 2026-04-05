# GameOfLife API

[Conway's Game of Life — Wikipedia](https://en.wikipedia.org/wiki/Conway%27s_Game_of_Life) — small ASP.NET Core Web API that persists board states and computes generations.

This repository contains three projects:
- `GameOfLife.Api` — REST API (controllers, middleware, DI).
- `GameOfLife.Core` — deterministic Game of Life logic (`IGameOfLifeService`, `GameOfLifeService`).
- `GameOfLife.Infrastructure` — EF Core `DbContext`, `BoardRepository`, and entities.

## Prerequisites
- .NET 8 SDK
- (Optional) SQLite (the API uses a local SQLite file by default)

## Quickstart
1. Build:

   dotnet build

2. Run API (from repo root):

   dotnet run --project GameOfLife.Api

   The app creates `gameoflife.db` in the working directory by default.

## Run tests

dotnet test

## Endpoints
- `POST /api/boards` — create a board. Body: JSON `{ "cells": [[true,false],[false,true]] }`. Returns `BoardResponse` with `id` and `cells`.
- `GET /api/boards/{id}/next` — returns the next generation for the stored board.
- `GET /api/boards/{id}/future?n={N}` — returns the board after `N` generations (`n` must be >= 0).
- `GET /api/boards/{id}/final` — returns the final stable state. If a cycle is detected or max iterations are exceeded an RFC 7807 `ProblemDetails` response is returned.

## Sample curl
- Create board:

  curl -s -X POST http://localhost:5000/api/boards \
    -H "Content-Type: application/json" \
    -d '{"cells":[[true,true],[true,true]]}'

- Get next:

  curl -s http://localhost:5000/api/boards/{id}/next

- Get future:

  curl -s "http://localhost:5000/api/boards/{id}/future?n=3"

- Get final (inspect headers/body):

  curl -i http://localhost:5000/api/boards/{id}/final

## Error handling & observability
- The API uses a global exception middleware that returns `ProblemDetails` (`application/problem+json`) for errors.
- A response header `X-Correlation-Id` is included to correlate client responses with server logs.
- Known domain exceptions are mapped to friendly HTTP responses:
  - `CycleDetectedException` -> 400 Bad Request (`errorCode`: `game.cycle_detected`)
  - `MaxIterationsExceededException` -> 408 Request Timeout (`errorCode`: `game.max_iterations_exceeded`)
- Unexpected exceptions return 500 Internal Server Error; full details are logged but not returned to clients.

## Design notes
- Separation of concerns: API / Core / Infrastructure projects improve testability and maintainability.
- Boards are persisted as JSON in the database (`BoardEntity.StateJson`) for simplicity.
- Validation is implemented with FluentValidation to enforce non-null, rectangular boards and reasonable size limits.

## Recommended next steps
- Move the SQLite connection string into configuration (appsettings / environment).
- Add cancellation support for long-running `GetFinal` operations.
- Add structured logging and metrics (OpenTelemetry) for production readiness.
