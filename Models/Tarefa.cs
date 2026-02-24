namespace MinhaApiCrud.Models;

public class Tarefa
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Done { get; set; }
    public DateTime CreatedAt{get; init;}
    public DateTime UpdatedAt{get; init;}
}