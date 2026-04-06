# TaskTracker API

A lightweight task management REST API built with ASP.NET Core. Provides CRUD operations for tracking tasks with in-memory storage.

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- In-memory storage (no database required)
- xUnit for testing

## Project Structure

```
TaskTracker.Api/
├── Controllers/
│   └── TasksController.cs    # API endpoints
├── Models/
│   └── TaskItem.cs            # Task data model
├── Services/
│   └── TaskService.cs         # Business logic & in-memory store
├── Program.cs                 # Application entry point
└── TaskTracker.Api.csproj

TaskTracker.Api.Tests/
├── TaskServiceTests.cs        # Unit tests
└── TaskTracker.Api.Tests.csproj

TaskTracker.sln                # Solution file
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later

### Build & Run

```bash
# Build the solution
dotnet build

# Run the API
cd TaskTracker.Api
dotnet run

# Run the tests
dotnet test
```

The API will start at `https://localhost:5001` (or `http://localhost:5000`).

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks` | Get all tasks |
| GET | `/api/tasks/{id}` | Get task by ID |
| GET | `/api/tasks/completed` | Get completed tasks |
| POST | `/api/tasks` | Create a new task |
| PUT | `/api/tasks/{id}` | Update a task |
| DELETE | `/api/tasks/{id}` | Delete a task |

## Architecture

The API follows a simple layered architecture:

- **Controllers** handle HTTP requests and return responses
- **Services** contain business logic and manage data
- **Models** define the data structures

Data is stored in-memory via a singleton `TaskService` — no external database is needed. The service is pre-seeded with sample task data on startup.
