using TaskManager.Domain.ProjectManagement.Projects;

namespace TaskManager.Application.ProjectManagement.Abstractions;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(
        Guid projectId,
        CancellationToken cancellationToken = default);

    void Add(Project project);
}