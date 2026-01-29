namespace TodosApi.DTOs;

public record UpdateTaskInput
{
    public string? Title { get; init; }
    public string? Description { get; init; }
    public bool? Completed { get; init; }
}
