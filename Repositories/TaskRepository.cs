using Dapper;
using Npgsql;
using TodosApi.Models;

namespace TodosApi.Infrastructure;

public class TaskRepository
{
    private readonly NpgsqlConnection _db;

    public TaskRepository(NpgsqlConnection db)
    {
        _db = db;
    }

    public async Task<long> CountAsync()
        => await _db.ExecuteScalarAsync<long>("SELECT COUNT(*) FROM tasks");

    public async Task<List<TodoTask>> FindPageAsync(int size, int offset)
    {
        var sql = """
            SELECT id, title, description, completed, created_at AS "CreatedAt"
            FROM tasks
            ORDER BY created_at DESC
            LIMIT @size OFFSET @offset
            """;

        return (await _db.QueryAsync<TodoTask>(sql, new { size, offset })).ToList();
    }

    public async Task<TodoTask?> FindByIdAsync(Guid id)
    {
        return await _db.QuerySingleOrDefaultAsync<TodoTask>(
            """
            SELECT id, title, description, completed, created_at AS "CreatedAt"
            FROM tasks WHERE id = @id
            """,
            new { id });
    }

    public async Task<TodoTask> CreateAsync(TodoTask task)
    {
        await _db.ExecuteAsync(
            """
            INSERT INTO tasks (id, title, description, completed)
            VALUES (@Id, @Title, @Description, @Completed)
            """, task);

        task.CreatedAt = await _db.ExecuteScalarAsync<DateTime>(
            "SELECT created_at FROM tasks WHERE id = @Id", task);

        return task;
    }

    public async Task<bool> UpdateAsync(Guid id, Dictionary<string, object> updates)
    {
        var set = string.Join(", ", updates.Keys.Select(k => $"{k} = @{k}"));
        updates["id"] = id;

        var sql = $"UPDATE tasks SET {set} WHERE id = @id";
        return await _db.ExecuteAsync(sql, updates) > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
        => await _db.ExecuteAsync("DELETE FROM tasks WHERE id = @id", new { id }) > 0;
}
