namespace Domain.Entities;

public class Comment
{
    public int Id { get; set; }
    public required string Content { get; set; }
    public int TaskItemId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public TaskItem TaskItem { get; set; } = null!;
    public User User { get; set; } = null!;
}
