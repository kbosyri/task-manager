using System;

namespace TaskManager.Domain.TaskManagement.Tasks;

public sealed class Task
{
    private readonly List<TaskHistoryEntry> _history = [];

    public Guid Id { get; private set; }

    public Guid ProjectId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public TaskStatus Status { get; private set; }

    public TaskPriority Priority { get; private set; }

    public Guid CreatedBy { get; private set; }

    public Guid? AssignedUserId { get; private set; }

    public DateTime? DueDate { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public bool IsDeleted => DeletedAt.HasValue;

    public IReadOnlyCollection<TaskHistoryEntry> History =>
        _history.AsReadOnly();

    private Task()
    {
    }

    private void EnsureNotDeleted()
    {
        if (IsDeleted)
            throw new InvalidOperationException(
                "Cannot perform operations on a deleted task.");
    }

    private void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    private static void EnsureValidUserId(Guid userId, string parameterName)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID cannot be empty.",
                parameterName);
    }

    public Task(Guid projectId, string name, string? description, TaskPriority priority, Guid createdBy)
    {
        if (projectId == Guid.Empty)
            throw new ArgumentException(
                "Project ID cannot be empty.",
                nameof(projectId));

        if (createdBy == Guid.Empty)
            throw new ArgumentException(
                "Creator ID cannot be empty.",
                nameof(createdBy));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Task name cannot be empty.",
                nameof(name));

        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(
                nameof(priority),
                "Invalid task priority.");

        var now = DateTime.UtcNow;

        Id = Guid.NewGuid();
        ProjectId = projectId;
        Name = name.Trim();
        Description = description?.Trim();
        Status = TaskStatus.InProgress;
        Priority = priority;
        CreatedBy = createdBy;
        CreatedAt = now;
        UpdatedAt = now;

        AddHistory(TaskHistoryAction.Created, createdBy, now);
    }

    private void AddHistory(TaskHistoryAction action, Guid actorId, DateTime? occurredAt = null)
    {
        _history.Add(
            new TaskHistoryEntry(
                Id,
                action,
                actorId,
                occurredAt ?? DateTime.UtcNow
            )
        );
    }

    public void ChangeStatus(Guid actorId, TaskStatus newStatus)
    {
        EnsureNotDeleted();

        if (actorId == Guid.Empty)
            throw new ArgumentException(
                "Actor ID cannot be empty.",
                nameof(actorId));

        if (!Enum.IsDefined(newStatus))
            throw new ArgumentOutOfRangeException(
                nameof(newStatus),
                "Invalid task status.");

        if (Status == newStatus)
            return;

        Status = newStatus;
        MarkAsUpdated();

        AddHistory(TaskHistoryAction.StateChanged, actorId);
    }

    public void Assign(Guid actorId, Guid userId)
    {
        EnsureNotDeleted();
        EnsureValidUserId(actorId, nameof(actorId));
        EnsureValidUserId(userId, nameof(userId));

        if (AssignedUserId == userId)
            return;

        AssignedUserId = userId;

        MarkAsUpdated();
        AddHistory(TaskHistoryAction.Assigned, actorId);
    }

    public void Unassign(Guid actorId)
    {
        EnsureNotDeleted();
        EnsureValidUserId(actorId, nameof(actorId));

        if (AssignedUserId is null)
            return;

        AssignedUserId = null;

        MarkAsUpdated();
        AddHistory(TaskHistoryAction.Unassigned, actorId);
    }

    public void ChangeDueDate(Guid actorId, DateTime? dueDate)
    {
        EnsureNotDeleted();
        EnsureValidUserId(actorId, nameof(actorId));

        if (DueDate == dueDate)
            return;

        DueDate = dueDate;

        MarkAsUpdated();
        AddHistory(TaskHistoryAction.DueDateChanged, actorId);
    }

    public void UpdateDetails(
    Guid actorId,
    string name,
    string? description,
    TaskPriority priority)
    {
        EnsureNotDeleted();
        EnsureValidUserId(actorId, nameof(actorId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Task name cannot be empty.",
                nameof(name));

        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(
                nameof(priority),
                "Invalid task priority.");

        name = name.Trim();
        description = description?.Trim();

        if (Name == name &&
            Description == description &&
            Priority == priority)
            return;

        Name = name;
        Description = description;
        Priority = priority;

        MarkAsUpdated();
        AddHistory(TaskHistoryAction.Updated, actorId);
    }

    public void Delete(Guid actorId)
    {
        EnsureNotDeleted();
        EnsureValidUserId(actorId, nameof(actorId));

        var now = DateTime.UtcNow;

        DeletedAt = now;
        UpdatedAt = now;

        AddHistory(TaskHistoryAction.Deleted, actorId, now);
    }
}
