# Project Overview

This is a Tic-Tac-Toe (Noughts & Crosses) game with a .NET Minimal API backend and a React frontend. The project is designed to showcase a clean backend architecture using Dependency Injection (DI), services, and repositories, while providing a simple frontend for gameplay.

## Project Structure

The project is a monorepo with the following structure:
- **/Backend**: Contains the .NET Minimal API for the game logic.
- **/Frontend**: Contains the React application for the user interface.

## Backend

The backend is a .NET 10 web application. It's a simple "Hello World" style application that responds to GET requests at the root URL ("/").

### Building and Running the Backend

To build and run the backend, you will need the .NET 10 SDK installed.

**Running the backend:**
```bash
cd Backend
dotnet run
```

This will start the web server. You can then access the application at the following URLs:

*   HTTP: http://localhost:5114
*   HTTPS: https://localhost:7095

### Backend Development Conventions

The project uses the standard .NET web application structure. The main application logic is in `Program.cs`.

*   **`Services/`**: Contains the game logic, such as `GameService.cs`.
*   **`Repositories/`**: Contains the data access layer, such as `IGameRepository.cs`.
*   **`Models/`**: Contains the domain models, such as `Game.cs` and `Move.cs`.

## Frontend

The frontend is a React application built with Vite. It provides a simple 3x3 grid to display the game board.

### Building and Running the Frontend

To build and run the frontend, you will need Node.js and npm installed.

**Running the frontend:**
```bash
cd Frontend
npm install
npm run dev
```

This will start the Vite development server, and the application will be available at http://localhost:5173 (or the next available port).

### Frontend Development Conventions

The main application component is in `src/App.tsx`. Global styles are in `src/index.css`. The frontend is intentionally minimal to focus on the backend architecture.
