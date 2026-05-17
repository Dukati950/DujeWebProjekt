namespace Application.DTOs;

public record CommentResponse(
    int Id,
    string Content,
    int TaskItemId,
    int UserId,
    string? Username,
    DateTime CreatedAt);

public record CreateCommentRequest(
    string Content,
    int TaskItemId);
