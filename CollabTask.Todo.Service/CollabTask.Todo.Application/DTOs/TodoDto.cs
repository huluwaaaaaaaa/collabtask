using CollabTask.Todo.Domain.Entities;

namespace CollabTask.Todo.Application.DTOs;

/// <summary>
/// Todo DTO
/// </summary>
public class TodoDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public TodoStatus Status { get; set; }
    public Priority? Priority { get; set; }
    public List<string> Tags { get; set; } = new();
    public Guid? UserId { get; set; }
    public Guid? TeamId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

