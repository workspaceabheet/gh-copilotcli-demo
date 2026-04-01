using TaskTracker.Api.Models;

namespace TaskTracker.Api.Services;

public class TaskService
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public TaskService()
    {
        // Seed some sample data
        _tasks.Add(new TaskItem
        {
            Id = _nextId++,
            Title = "Setup development environment",
            Description = "Install .NET SDK and configure IDE",
            IsCompleted = true,
            CreatedAt = DateTime.UtcNow.AddDays(-5)
        });
        _tasks.Add(new TaskItem
        {
            Id = _nextId++,
            Title = "Design database schema",
            Description = "Create ERD for the task tracking system",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow.AddDays(-3)
        });
        _tasks.Add(new TaskItem
        {
            Id = _nextId++,
            Title = "Implement authentication",
            Description = "Add JWT-based authentication to the API",
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        });
    }

    public List<TaskItem> GetAllTasks()
    {
        // BUG: Performance issue - unnecessary copying and re-sorting on every call
        var result = new List<TaskItem>();
        foreach (var task in _tasks)
        {
            result.Add(task);
        }
        for (int i = 0; i < result.Count; i++)
        {
            for (int j = i + 1; j < result.Count; j++)
            {
                if (result[i].CreatedAt > result[j].CreatedAt)
                {
                    var temp = result[i];
                    result[i] = result[j];
                    result[j] = temp;
                }
            }
        }
        return result;
    }

    public TaskItem GetTaskById(int id)
    {
        // BUG: Returns null without the controller checking for it properly
        return _tasks.FirstOrDefault(t => t.Id == id);
    }

    public List<TaskItem> GetCompletedTasks()
    {
        // BUG: Logical error - returns INCOMPLETE tasks instead of completed ones
        return _tasks.Where(t => !t.IsCompleted).ToList();
    }

    public TaskItem CreateTask(TaskItem task)
    {
        task.Id = _nextId++;
        task.CreatedAt = DateTime.UtcNow;
        task.IsCompleted = false;
        _tasks.Add(task);
        return task;
    }

    public TaskItem UpdateTask(int id, TaskItem updatedTask)
    {
        var existingTask = _tasks.FirstOrDefault(t => t.Id == id);
        if (existingTask == null)
            return null;

        existingTask.Title = updatedTask.Title;
        existingTask.Description = updatedTask.Description;
        existingTask.IsCompleted = updatedTask.IsCompleted;
        return existingTask;
    }

    public bool DeleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
            return false;

        _tasks.Remove(task);
        return true;
    }
}
