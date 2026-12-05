using System;
using TaskManager.Domain.Common;
using TaskManager.Domain.ProjectManagement.Projects.Events;

namespace TaskManager.Domain.ProjectManagement.Projects;

public sealed class Project : AggregateRoot
{
    private readonly List<ProjectMembership> _memberships = [];

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid OwnerId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public IReadOnlyCollection<ProjectMembership> Memberships =>
        _memberships.AsReadOnly();

    public bool IsDeleted => DeletedAt.HasValue;

    private Project()
    {
    }

    public Project(Guid ownerId, string name, string? description = null)
    {
        if (ownerId == Guid.Empty)
            throw new ArgumentException("Owner ID cannot be empty.", nameof(ownerId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Project name cannot be empty.", nameof(name));

        Id = Guid.NewGuid();
        OwnerId = ownerId;
        Name = name.Trim();
        Description = description?.Trim();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;

        _memberships.Add(new ProjectMembership(ownerId));

        RaiseDomainEvent(
            new ProjectCreated(
                Id,
                OwnerId,
                CreatedAt
            )
        );
    }

    private void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    private bool IsOwnerOrAdministrator(Guid userId)
    {
        if (userId == OwnerId)
            return true;

        return _memberships.Any(
            membership =>
                membership.UserId == userId &&
                membership.IsAdministrator
        );
    }

    private void EnsureNotDeleted()
    {
        if (IsDeleted)
            throw new InvalidOperationException(
                "Cannot perform operations on a deleted project.");
    }

    public void AddMember(Guid actorId, Guid userId)
    {
        EnsureNotDeleted();

        if (!IsOwnerOrAdministrator(actorId))
            throw new InvalidOperationException(
                "Only the project owner or an administrator can remove members.");

        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID cannot be empty.",
                nameof(userId));

        if (_memberships.Any(membership => membership.UserId == userId))
            throw new InvalidOperationException(
                "User is already a member of this project.");

        _memberships.Add(new ProjectMembership(userId));

        MarkAsUpdated();
    }

    public void PromoteToAdministrator(Guid actorId, Guid memberId)
    {
        EnsureNotDeleted();

        if (actorId != OwnerId)
            throw new InvalidOperationException(
                "Only the project owner can appoint administrators.");

        if (memberId == OwnerId)
            throw new InvalidOperationException(
                "The project owner cannot be appointed as an administrator.");

        var membership = _memberships.FirstOrDefault(
            membership => membership.UserId == memberId
        );

        if (membership is null)
            throw new InvalidOperationException(
                "The appointed user must already be a project member.");

        if (membership.IsAdministrator)
            throw new InvalidOperationException(
                "User is already a project administrator.");

        membership.PromoteToAdministrator();

        MarkAsUpdated();
    }

    public void DemoteAdministrator(Guid actorId, Guid memberId)
    {
        EnsureNotDeleted();

        if (actorId != OwnerId)
            throw new InvalidOperationException(
                "Only the project owner can remove administrator privileges.");

        var membership = _memberships.FirstOrDefault(
            membership => membership.UserId == memberId
        );

        if (membership is null)
            throw new InvalidOperationException(
                "User is not a member of this project.");

        if (!membership.IsAdministrator)
            throw new InvalidOperationException(
                "User is not a project administrator.");

        membership.DemoteFromAdministrator();

        MarkAsUpdated();
    }

    public void RemoveMember(Guid actorId, Guid memberId)
    {
        EnsureNotDeleted();

        if (!IsOwnerOrAdministrator(actorId))
            throw new InvalidOperationException(
                "Only the project owner or an administrator can remove members.");

        if (memberId == OwnerId)
            throw new InvalidOperationException(
                "The project owner cannot be removed.");

        var membership = _memberships.FirstOrDefault(
            membership => membership.UserId == memberId
        );

        if (membership is null)
            throw new InvalidOperationException(
                "User is not a member of this project.");

        if (actorId != OwnerId && membership.IsAdministrator)
            throw new InvalidOperationException(
                "Project administrators cannot remove other administrators.");

        _memberships.Remove(membership);

        MarkAsUpdated();

        RaiseDomainEvent(
            new ProjectMemberRemoved(
                Id,
                memberId,
                actorId,
                DateTime.UtcNow
            )
        );
    }

    public void Delete(Guid actorId)
    {
        if (IsDeleted)
            throw new InvalidOperationException(
                "Project is already deleted.");

        if (actorId != OwnerId)
            throw new InvalidOperationException(
                "Only the project owner can delete the project.");

        var now = DateTime.UtcNow;

        DeletedAt = now;
        UpdatedAt = now;

        RaiseDomainEvent(
            new ProjectDeleted(
                Id,
                actorId,
                now
            )
        );
    }

    public void UpdateDetails(Guid actorId, string name, string? description)
    {
        EnsureNotDeleted();

        if (OwnerId != actorId)
            throw new InvalidOperationException(
                "Only the project owner can update project details.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Project name cannot be empty.",
                nameof(name));

        Name = name.Trim();
        Description = description?.Trim();

        MarkAsUpdated();
    }

    public bool HasMember(Guid userId)
    {
        return _memberships.Any(
            membership => membership.UserId == userId
        );
    }

    public bool IsAdministrator(Guid userId)
    {
        return _memberships.Any(
            membership =>
                membership.UserId == userId &&
                membership.IsAdministrator
        );
    }

    public bool IsOwner(Guid userId)
    {
        return OwnerId == userId;
    }
}
