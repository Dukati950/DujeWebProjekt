using Application.Auth;
using Application.DTOs;
using Application.Exceptions;
using Application.Mappings;
using Application.Repositories;
using Application.Services.Interfaces;

namespace Application.Services.Implementations;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projects;
    private readonly ICurrentUser _currentUser;

    public ProjectService(IProjectRepository projects, ICurrentUser currentUser)
    {
        _projects = projects;
        _currentUser = currentUser;
    }

    public async Task<ProjectDetailResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _projects.GetByIdWithTasksAsync(id, cancellationToken);
        return project?.ToDetailResponse();
    }

    public async Task<IReadOnlyList<ProjectResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var projects = await _projects.ListAsync(cancellationToken);
        return projects.Select(p => p.ToResponse()).ToList();
    }

    public async Task<ProjectResponse> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var ownerId = _currentUser.RequireUserId();

        request = request with
        {
            Name = ValidateName(request.Name),
            Description = ValidateDescription(request.Description)
        };

        var project = request.ToEntity(ownerId);
        project.CreatedAt = DateTime.UtcNow;

        await _projects.AddAsync(project, cancellationToken);
        await _projects.SaveChangesAsync(cancellationToken);

        return project.ToResponse();
    }

    public async Task<ProjectResponse> UpdateAsync(int id, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var project = await _projects.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Project {id} not found.");

        _currentUser.EnsureOwnerOrAdmin(project.OwnerId, "Only the project owner or an admin may perform this action.");

        request = request with
        {
            Name = ValidateName(request.Name),
            Description = ValidateDescription(request.Description)
        };

        request.ApplyTo(project);
        _projects.Update(project);
        await _projects.SaveChangesAsync(cancellationToken);

        return project.ToResponse();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _projects.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Project {id} not found.");

        _currentUser.EnsureOwnerOrAdmin(project.OwnerId, "Only the project owner or an admin may perform this action.");

        _projects.Remove(project);
        await _projects.SaveChangesAsync(cancellationToken);
    }

    private static string ValidateName(string? name)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length < 3 || trimmed.Length > 30)
            throw new ValidationException("Project name must be between 3 and 30 characters.");
        return trimmed;
    }

    private static string? ValidateDescription(string? description)
    {
        var trimmed = description?.Trim();
        if (string.IsNullOrEmpty(trimmed)) return null;
        if (trimmed.Length > 500)
            throw new ValidationException("Project description must be at most 500 characters.");
        return trimmed;
    }
}
