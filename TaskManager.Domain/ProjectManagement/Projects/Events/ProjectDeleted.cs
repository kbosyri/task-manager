using TaskManager.Domain.Common;

namespace TaskManager.Domain.ProjectManagement.Projects.Events;

public sealed record ProjectDeleted(
    Guid ProjectId,
    Guid DeletedBy,
    DateTime OccurredOn
) : IDomainEvent;
