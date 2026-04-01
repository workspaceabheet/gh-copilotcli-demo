# 📘 Lab Guide — GitHub Copilot CLI Hands-On Training

Welcome! In this lab, you'll use **GitHub Copilot CLI** to analyze, debug, and improve a real ASP.NET Core Web API codebase. The project contains intentional bugs and missing features — your mission is to find and fix them.

---

## ✅ Prerequisites

Before starting, ensure you have:

1. .NET 8 SDK installed (`dotnet --version`)
2. GitHub CLI installed (`gh --version`)
3. Copilot CLI extension installed (`gh copilot --version`)
4. This repository cloned locally

---

## 🔬 Exercise 1: Analyze the Repository

**Goal:** Understand the codebase structure and purpose using Copilot CLI.

### Tasks

1. Explore the project structure:
   ```bash
   gh copilot explain "What does this repository do? Look at the project structure, models, services, and controllers."
   ```

2. Understand the architecture:
   ```bash
   gh copilot explain "Explain the architecture of the TaskTracker.Api project. How is the code organized?"
   ```

3. Review the API endpoints:
   ```bash
   gh copilot explain "What API endpoints are available in TasksController.cs?"
   ```

### 💡 Try These Prompts

```bash
gh copilot explain "What design patterns are used in this codebase?"
gh copilot explain "How is data stored in this application?"
gh copilot explain "What testing framework is being used and what tests exist?"
```

---

## 🐛 Exercise 2: Identify Bugs

**Goal:** Use Copilot CLI to find bugs in the codebase.

### Tasks

1. Ask Copilot to review for bugs:
   ```bash
   gh copilot explain "Review TaskService.cs for any logical bugs or issues."
   ```

2. Check the controller for problems:
   ```bash
   gh copilot explain "Are there any null reference risks in TasksController.cs?"
   ```

3. Analyze the tests:
   ```bash
   gh copilot explain "Review the unit tests in TaskServiceTests.cs. Are any of the assertions incorrect?"
   ```

### 🔍 Bugs to Find

There are several intentional issues. Try to identify:

- [ ] A logical bug in a method that returns the wrong data
- [ ] A null reference risk that will crash on invalid input
- [ ] An API design issue with HTTP status codes
- [ ] A performance issue with unnecessary operations
- [ ] A test that passes but has incorrect assertions

---

## 🔧 Exercise 3: Fix the Issues

**Goal:** Use Copilot CLI to help fix the bugs you identified.

### Task 3a: Fix the Logical Bug

```bash
gh copilot explain "The GetCompletedTasks method in TaskService.cs returns incorrect results. What's wrong and how do I fix it?"
```

**Hint:** Look at the boolean condition in the LINQ `Where` clause.

### Task 3b: Fix the Null Reference

```bash
gh copilot suggest "Fix the null reference risk in the GetById action method in TasksController.cs"
```

**Hint:** The controller accesses a property before checking if the object is null.

### Task 3c: Fix the API Design Issue

```bash
gh copilot suggest "Change the POST endpoint in TasksController.cs to return a proper 201 Created response following REST best practices"
```

**Hint:** Use `CreatedAtAction` instead of `Ok`.

### Task 3d: Fix the Performance Issue

```bash
gh copilot suggest "Optimize the GetAllTasks method in TaskService.cs. Remove unnecessary manual sorting and copying."
```

### Task 3e: Fix the Failing Test

```bash
gh copilot explain "The GetCompletedTasks_ReturnsOnlyCompletedTasks test in TaskServiceTests.cs has an incorrect assertion. What should it be?"
```

---

## 🚀 Exercise 4: Add Missing Features

**Goal:** Enhance the API with missing functionality.

### Task 4a: Add "Mark as Complete" Endpoint

```bash
gh copilot suggest "Add a PATCH endpoint to TasksController.cs that marks a task as completed by ID"
```

Expected: `PATCH /api/tasks/{id}/complete`

### Task 4b: Add Pagination

```bash
gh copilot suggest "Add pagination support to the GetAll endpoint in TasksController.cs with page and pageSize query parameters"
```

Expected: `GET /api/tasks?page=1&pageSize=10`

### Task 4c: Add Input Validation

```bash
gh copilot suggest "Add input validation to the Create endpoint in TasksController.cs. Title should be required and not empty."
```

### Task 4d: Add Search

```bash
gh copilot suggest "Add a search endpoint to filter tasks by title containing a search term"
```

Expected: `GET /api/tasks/search?q=setup`

---

## 📝 Exercise 5: Create a Pull Request

**Goal:** Commit your changes and create a PR using the CLI.

### Tasks

1. Create a feature branch:
   ```bash
   git checkout -b fix/bugs-and-enhancements
   ```

2. Stage and commit your changes:
   ```bash
   git add .
   git commit -m "Fix bugs and add missing features"
   ```

3. Push and create a PR:
   ```bash
   git push -u origin fix/bugs-and-enhancements
   gh pr create --title "Fix bugs and add enhancements" --body "Fixes identified bugs and adds missing features to the TaskTracker API"
   ```

---

## 🔍 Exercise 6: Review a Pull Request

**Goal:** Use Copilot CLI to review code changes.

### Tasks

1. View the PR diff:
   ```bash
   gh pr diff
   ```

2. Ask Copilot to review:
   ```bash
   gh copilot explain "Review the changes in this pull request. Are there any remaining issues?"
   ```

3. Check for test coverage:
   ```bash
   gh copilot explain "Are the new features properly tested? What tests should be added?"
   ```

### 💡 Review Prompts to Try

```bash
gh copilot explain "Does this PR follow REST API best practices?"
gh copilot explain "Are there any security concerns in these changes?"
gh copilot explain "What edge cases might be missing from the implementation?"
```

---

## 🏁 Wrap-Up Checklist

By the end of this lab, you should have:

- [x] Used Copilot CLI to analyze an unfamiliar codebase
- [x] Identified and fixed at least 3 bugs
- [x] Added at least 2 new features
- [x] Created a pull request
- [x] Used Copilot CLI to review code

## 📚 Useful Copilot CLI Commands

| Command | Description |
|---------|-------------|
| `gh copilot explain "..."` | Ask Copilot to explain code or concepts |
| `gh copilot suggest "..."` | Get code suggestions from Copilot |

---

**Happy coding! 🚀**
