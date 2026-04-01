using Microsoft.AspNetCore.Mvc;
using TaskTracker.Api.Models;
using TaskTracker.Api.Services;

namespace TaskTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskService _taskService;

    public TasksController(TaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Get all tasks
    /// </summary>
    [HttpGet]
    public ActionResult<List<TaskItem>> GetAll()
    {
        return Ok(_taskService.GetAllTasks());
    }

    /// <summary>
    /// Get a specific task by ID
    /// </summary>
    [HttpGet("{id}")]
    public ActionResult<TaskItem> GetById(int id)
    {
        // BUG: Null reference risk - accessing .Title before checking if task is null
        var task = _taskService.GetTaskById(id);
        var title = task.Title; // Will throw NullReferenceException if task not found

        if (task == null)
            return NotFound();

        return Ok(task);
    }

    /// <summary>
    /// Get all completed tasks
    /// </summary>
    [HttpGet("completed")]
    public ActionResult<List<TaskItem>> GetCompleted()
    {
        return Ok(_taskService.GetCompletedTasks());
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    public ActionResult<TaskItem> Create(TaskItem task)
    {
        // BUG: API design issue - should return CreatedAtAction with 201, not Ok with 200
        // Also missing input validation
        var createdTask = _taskService.CreateTask(task);
        return Ok(createdTask);
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    [HttpPut("{id}")]
    public ActionResult<TaskItem> Update(int id, TaskItem task)
    {
        var updatedTask = _taskService.UpdateTask(id, task);
        if (updatedTask == null)
            return NotFound();

        return Ok(updatedTask);
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var result = _taskService.DeleteTask(id);
        if (!result)
            return NotFound();

        return NoContent();
    }
}
