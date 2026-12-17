using TaskManager.Application.Common.Abstractions;
using TaskManager.Application.ProjectManagement.Abstractions;
using TaskManager.Application.TaskManagement.Abstractions;
using TaskManager.Domain.ProjectManagement.Projects.Events;

namespace TaskManager.Application.ProjectManagement.Projects;

public sealed class RemoveProjectMemberUseCase
{
    private readonly IProjectRepository _projectRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveProjectMemberUseCase(
        IProjectRepository projectRepository,
        ITaskRepository taskRepository,
        IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RemoveProjectMemberResult> ExecuteAsync(Guid projectId, Guid actorId, Guid memberId, CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(projectId,cancellationToken);

        if (project is null || project.DeletedAt is not null)
            return RemoveProjectMemberResult.ProjectNotFound;

        var isOwner = project.IsOwner(actorId);
        var isAdministrator = project.IsAdministrator(actorId);

        if (!isOwner && !isAdministrator)
            return RemoveProjectMemberResult.Forbidden;

        if (!project.HasMember(memberId))
            return RemoveProjectMemberResult.MemberNotFound;

        if (project.IsOwner(memberId))
            return RemoveProjectMemberResult.CannotRemoveOwner;

        if (!isOwner && project.IsAdministrator(memberId))
            return RemoveProjectMemberResult.CannotRemoveAdministrator;

        project.RemoveMember(actorId, memberId);

        var removalEvent = project.DomainEvents
            .OfType<ProjectMemberRemoved>()
            .Single();

        var assignedTasks =
            await _taskRepository.GetAssignedToUserInProjectAsync(
                removalEvent.ProjectId,
                removalEvent.MemberId,
                cancellationToken);

        foreach (var task in assignedTasks)
        {
            task.Unassign(removalEvent.RemovedBy);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        project.ClearDomainEvents();

        return RemoveProjectMemberResult.Removed;
    }
}