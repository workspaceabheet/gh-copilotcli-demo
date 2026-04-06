using TaskTracker.Api.Models;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Tests;

public class TaskServiceTests
{
    private TaskService CreateService()
    {
        return new TaskService();
    }

    [Fact]
    public void GetAllTasks_ReturnsSeededTasks()
    {
        var service = CreateService();
        var tasks = service.GetAllTasks();

        Assert.Equal(3, tasks.Count);
    }

    [Fact]
    public void GetTaskById_ExistingId_ReturnsTask()
    {
        var service = CreateService();
        var task = service.GetTaskById(1);

        Assert.NotNull(task);
        Assert.Equal(1, task.Id);
    }

    [Fact]
    public void GetTaskById_NonExistingId_ReturnsNull()
    {
        var service = CreateService();
        var task = service.GetTaskById(999);

        Assert.Null(task);
    }

    [Fact]
    public void CreateTask_AddsNewTask()
    {
        var service = CreateService();
        var newTask = new TaskItem
        {
            Title = "New Task",
            Description = "Test description"
        };

        var created = service.CreateTask(newTask);

        Assert.Equal(4, created.Id);
        Assert.Equal("New Task", created.Title);
        Assert.False(created.IsCompleted);
    }

    [Fact]
    public void GetCompletedTasks_ReturnsOnlyCompletedTasks()
    {
        var service = CreateService();
        var completed = service.GetCompletedTasks();

        Assert.Equal(2, completed.Count);
    }

    [Fact]
    public void DeleteTask_ExistingId_ReturnsTrue()
    {
        var service = CreateService();
        var result = service.DeleteTask(1);

        Assert.True(result);
        Assert.Equal(2, service.GetAllTasks().Count);
    }

    [Fact]
    public void DeleteTask_NonExistingId_ReturnsFalse()
    {
        var service = CreateService();
        var result = service.DeleteTask(999);

        Assert.False(result);
    }

    [Fact]
    public void UpdateTask_ExistingId_UpdatesFields()
    {
        var service = CreateService();
        var update = new TaskItem
        {
            Title = "Updated Title",
            Description = "Updated Description",
            IsCompleted = true
        };

        var result = service.UpdateTask(1, update);

        Assert.NotNull(result);
        Assert.Equal("Updated Title", result.Title);
        Assert.True(result.IsCompleted);
    }

    [Fact]
    public void UpdateTask_NonExistingId_ReturnsNull()
    {
        var service = CreateService();
        var update = new TaskItem
        {
            Title = "Updated Title",
            Description = "Updated Description"
        };

        var result = service.UpdateTask(999, update);

        Assert.Null(result);
    }
}
