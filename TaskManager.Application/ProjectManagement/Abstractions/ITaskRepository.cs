using DomainTask = TaskManager.Domain.TaskManagement.Tasks.Task;

namespace TaskManager.Application.TaskManagement.Abstractions;

public interface ITaskRepository
{
    Task<DomainTask?> GetByIdAsync(
        Guid taskId,
        CancellationToken cancellationToken = default);

    IReadOnlyList<DomainTask> GetByProjectId(Guid projectId);

    void Add(DomainTask task);

    Task<IReadOnlyList<DomainTask>> GetAssignedToUserInProjectAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default);
}