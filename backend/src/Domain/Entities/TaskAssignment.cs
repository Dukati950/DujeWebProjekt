namespace Domain.Entities;

public class TaskAssignment
{
    public int UserId { get; set; }
    public int TaskItemId { get; set; }
    public DateTime AssignedAt { get; set; }

    public User User { get; set; } = null!;
    public TaskItem TaskItem { get; set; } = null!;
}
