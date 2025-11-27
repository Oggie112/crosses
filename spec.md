# Tic-Tac-Toe (Noughts & Crosses) Project Specification

## Project Overview

A small, modern C# backend project using **.NET Minimal APIs** with a minimal React/HTML frontend. The goal is to explore clean backend architecture including **Dependency Injection (DI), services, repositories, and domain logic**, while providing a simple frontend to interact with the game.

---

## Project Structure

**Monorepo layout:**

```
/tictactoe-monorepo
│
├─ /backend
│   ├─ Program.cs          # Minimal API endpoints and DI setup
│   ├─ Services/
│   │   └─ GameService.cs  # Handles game rules, move validation, win/draw logic
│   ├─ Repositories/
│   │   └─ IGameRepository.cs
│   │   └─ InMemoryGameRepository.cs
│   └─ Models/
│       ├─ Game.cs
│       └─ Move.cs
│
└─ /frontend
    ├─ index.html          # Minimal UI to display the 3x3 grid and controls
    ├─ app.js              # JS logic to interact with backend via fetch/axios
    └─ styles.css          # Optional styling
```

---

## Backend Requirements

### Entities

* **Game**

  * `Id`: Guid
  * `Board`: 3x3 grid (array)
  * `CurrentPlayer`: X or O
  * `Winner`: X, O, Draw, or null
* **Move**

  * `Row`: int (0-2)
  * `Col`: int (0-2)
  * `Player`: X or O

### Services

* **GameService**

  * `CreateGame()`: Create a new game and initialize the board.
  * `GetGame(Guid id)`: Retrieve game state.
  * `MakeMove(Guid id, Move move)`: Validate and apply a move, update winner if applicable.

### Repositories

* **IGameRepository** interface

  * `Add(Game game)`, `Get(Guid id)`, `Update(Game game)`
* **InMemoryGameRepository** implementation for simplicity.

### Endpoints (Minimal API)

* `POST /games` → Create a new game.
* `GET /games/{id}` → Get game state.
* `POST /games/{id}/moves` → Make a move.

### DI Setup

* `GameService` injected as scoped.
* `IGameRepository` injected as singleton.

---

## Frontend Requirements

* Display a **3x3 grid** for the board.
* Clickable cells to make moves.
* Fetch game state from backend and update UI.
* Display current player and winner.
* Minimal styling, can be HTML + JS or a small React app.

---

## Goals

* Explore **modern C# backend architecture** with:

  * Minimal APIs
  * Dependency Injection
  * Service and repository layers
  * Clean separation of concerns
* Keep frontend minimal to focus on backend architecture.
* Fully functional Tic-Tac-Toe playable in the browser.

---

## Optional Enhancements

* Support multiple simultaneous games.
* Persist games to **SQLite** instead of in-memory.
* Show move history.
* Add simple AI player.
