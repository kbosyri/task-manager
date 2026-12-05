using TaskManager.Domain.Common;

namespace TaskManager.Domain.ProjectManagement.Projects.Events;

public sealed record ProjectMemberRemoved(
    Guid ProjectId,
    Guid MemberId,
    Guid RemovedBy,
    DateTime OccurredOn
) : IDomainEvent;
