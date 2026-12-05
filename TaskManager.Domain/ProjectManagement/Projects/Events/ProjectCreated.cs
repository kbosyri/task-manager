using TaskManager.Domain.Common;

namespace TaskManager.Domain.ProjectManagement.Projects.Events;

public sealed record ProjectCreated(
    Guid ProjectId,
    Guid OwnerId,
    DateTime OccurredOn
) : IDomainEvent;
