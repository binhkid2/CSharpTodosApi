using TodosApi.DTOs;
using TodosApi.Infrastructure;
using TodosApi.Models;

namespace TodosApi.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/v1/tasks");

        api.MapGet("", GetTasks);
        api.MapPost("", CreateTask);
        api.MapGet("/{id:guid}", GetTask);
        api.MapPatch("/{id:guid}", UpdateTask);
        api.MapDelete("/{id:guid}", DeleteTask);
    }

    static async Task<IResult> GetTasks(
        int? page,
        int? size,
        TaskRepository repo)
    {
        var pageNumber = page ?? 0;
        var pageSize = size ?? 10;

        if (pageNumber < 0) pageNumber = 0;
        if (pageSize <= 0) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var offset = pageNumber * pageSize;

        var total = await repo.CountAsync();
        var tasks = await repo.FindPageAsync(pageSize, offset);

        var totalPages = total == 0
            ? 0
            : (int)Math.Ceiling(total / (double)pageSize);

        return Results.Ok(new PagedResponse<TodoTask>(
            tasks,
            total,
            totalPages,
            pageSize,
            pageNumber,
            pageNumber == 0,
            totalPages == 0 || pageNumber >= totalPages - 1,
            tasks.Count,
            tasks.Count == 0
        ));
    }

    static async Task<IResult> CreateTask(
        CreateTaskInput input,
        TaskRepository repo)
    {
        if (string.IsNullOrWhiteSpace(input.Title))
            return Results.BadRequest(new { error = "title is required" });

        var task = new TodoTask
        {
            Id = Guid.NewGuid(),
            Title = input.Title.Trim(),
            Description = input.Description?.Trim() ?? "",
            Completed = false
        };

        return Results.Created(
            $"/api/v1/tasks/{task.Id}",
            await repo.CreateAsync(task)
        );
    }

    static async Task<IResult> GetTask(Guid id, TaskRepository repo)
    {
        var task = await repo.FindByIdAsync(id);
        return task is null ? Results.NotFound() : Results.Ok(task);
    }

    static async Task<IResult> UpdateTask(
        Guid id,
        UpdateTaskInput input,
        TaskRepository repo)
    {
        var updates = new Dictionary<string, object>();

        if (input.Title != null)
        {
            var t = input.Title.Trim();
            if (t == "") return Results.BadRequest();
            updates["title"] = t;
        }

        if (input.Description != null)
            updates["description"] = input.Description.Trim();

        if (input.Completed != null)
            updates["completed"] = input.Completed;

        if (updates.Count == 0)
            return Results.BadRequest();

        var ok = await repo.UpdateAsync(id, updates);
        if (!ok) return Results.NotFound();

        return Results.Ok(await repo.FindByIdAsync(id));
    }

    static async Task<IResult> DeleteTask(Guid id, TaskRepository repo)
    {
        return await repo.DeleteAsync(id)
            ? Results.NoContent()
            : Results.NotFound();
    }
}
