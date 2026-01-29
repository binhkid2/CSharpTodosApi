namespace TodosApi.Models;

public class TodoTask
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Completed { get; set; }
    public DateTime CreatedAt { get; set; }
}
