using Microsoft.EntityFrameworkCore;
using DomainTask = TaskManager.Domain.TaskManagement.Tasks.Task;
using TaskManager.Application.TaskManagement.Abstractions;
using TaskManager.Infrastructure.Persistance;

namespace TaskManager.Infrastructure.Persistence.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DomainTask?> GetByIdAsync(
        Guid taskId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(task => task.History)
            .FirstOrDefaultAsync(
                task => task.Id == taskId,
                cancellationToken);
    }

    public IReadOnlyList<DomainTask> GetByProjectId(Guid projectId)
    {
        return _context.Tasks
            .Include(task => task.History)
            .Where(task => task.ProjectId == projectId)
            .ToList();
    }

    public void Add(DomainTask task)
    {
        _context.Tasks.Add(task);
    }

    public async Task<IReadOnlyList<DomainTask>> GetAssignedToUserInProjectAsync(Guid projectId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .Include(task => task.History)
            .Where(task =>
                task.ProjectId == projectId &&
                task.AssignedUserId == userId &&
                task.DeletedAt == null)
            .ToListAsync(cancellationToken);
    }
}