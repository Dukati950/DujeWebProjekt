using Application.DTOs;

namespace Application.Services.Interfaces;

public interface ICommentService
{
    Task<IReadOnlyList<CommentResponse>> ListByTaskAsync(int taskItemId, CancellationToken cancellationToken = default);
    Task<CommentResponse> CreateAsync(CreateCommentRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
