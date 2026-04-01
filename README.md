# TaskTracker API — GitHub Copilot CLI Hands-On Lab

> **This is NOT a production application.** It is a deliberately imperfect codebase designed for a hands-on GitHub Copilot CLI training lab.

## 🎯 Purpose

This repository provides a realistic ASP.NET Core Web API project that participants will analyze, debug, and improve using GitHub Copilot CLI (`gh copilot`). The codebase simulates a scenario where engineers inherit a partially broken system.

## 🛠️ Tech Stack

- .NET 8
- ASP.NET Core Web API
- In-memory storage (no database required)
- xUnit for testing

## 📁 Project Structure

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

README.md                      # This file
LAB_GUIDE.md                   # Step-by-step exercises
TaskTracker.sln                # Solution file
```

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [GitHub CLI](https://cli.github.com/) with Copilot extension
- Git

### Setup

```bash
# Clone the repository
git clone <repo-url>
cd copilot-cli-training-demo

# Build the solution
dotnet build

# Run the API
cd TaskTracker.Api
dotnet run

# Run the tests
dotnet test
```

The API will start at `https://localhost:5001` (or `http://localhost:5000`).

### Available Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tasks` | Get all tasks |
| GET | `/api/tasks/{id}` | Get task by ID |
| GET | `/api/tasks/completed` | Get completed tasks |
| POST | `/api/tasks` | Create a new task |
| PUT | `/api/tasks/{id}` | Update a task |
| DELETE | `/api/tasks/{id}` | Delete a task |

## 🧪 Lab Overview

| Phase | Activity | Description |
|-------|----------|-------------|
| 1 | **Analyze** | Use Copilot CLI to understand the codebase |
| 2 | **Identify Bugs** | Find intentional issues using Copilot CLI |
| 3 | **Fix Issues** | Apply fixes with Copilot assistance |
| 4 | **Enhance** | Add missing features |
| 5 | **Pull Request** | Create a PR with your changes |
| 6 | **Review** | Use Copilot CLI to review PRs |

👉 **See [LAB_GUIDE.md](LAB_GUIDE.md) for detailed step-by-step exercises.**

## ⚠️ Known Issues

This codebase contains **intentional bugs and design issues** for learning purposes. Your job is to find and fix them!

## 📄 License

This project is for educational purposes only.
