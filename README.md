# Student Management System

A full-stack Student Management System built using ASP.NET Core Web API (backend) and React + Vite (frontend).

## Features
- Complete Authentication system (Register / Login) using JWT Bearer Tokens.
- Full CRUD functionalities for managing students.
- Backend Layered Architecture (Controllers, Services, Repositories).
- Global Exception Handling built into the middleware.
- Full logging setup with Serilog.
- Entity Framework Core using SQL Server.
- Modern, dynamic, dark-mode styling for the frontend using Vanilla CSS.

## Setup Instructions

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)
- [Node.js](https://nodejs.org/en)
- SQL Server (LocalDB or Docker)

### 1. Backend Setup

1. Open a terminal and navigate to the API project folder:
   ```bash
   cd StudentManagementSystem.Api
   ```
2. Update the Database Connection String in `appsettings.json` if needed. (By default it uses `(localdb)\localDB1`).
3. Apply database migrations:
   ```bash
   dotnet build
   dotnet ef database update
   ```
4. Run the API:
   ```bash
   dotnet run
   ```
The robust API will be hosted at `http://localhost:5144`.
You can visit the interactive Swagger UI API documentation at `http://localhost:5144/swagger`.

### 2. Frontend Setup

1. Open another terminal and navigate to the frontend folder:
   ```bash
   cd frontend
   ```
2. Install dependencies:
   ```bash
   npm install
   ```
3. Run the Vite development server:
   ```bash
   npm run dev
   ```
The beautifully designed, responsive UI will be accessible at `http://localhost:5173`. 

### 3. Docker (Bonus)
To run the entire stack (SQL Server, .NET API, React App) via Docker Compose:
```bash
docker-compose up --build
```
This automatically spins up the database, API (port `8080`), and Web app (port `5173`).

## Unit Testing
We have included Unit tests for the Backend Services using xUnit and Moq.
To execute tests:
```bash
cd StudentManagementSystem.Tests
dotnet test
```
