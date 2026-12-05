using System;

namespace TaskManager.Domain.ProjectManagement.Projects;

public sealed class ProjectMembership
{
    public Guid UserId { get; private set; }

    public bool IsAdministrator { get; private set; }

    public DateTime JoinedAt { get; private set; }

    private ProjectMembership()
    {
    }

    internal ProjectMembership(Guid userId)
    {
        UserId = userId;
        JoinedAt = DateTime.UtcNow;
        IsAdministrator = false;
    }

    internal void PromoteToAdministrator()
    {
        IsAdministrator = true;
    }

    internal void DemoteFromAdministrator()
    {
        IsAdministrator = false;
    }
}
