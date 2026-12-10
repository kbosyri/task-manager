using Microsoft.EntityFrameworkCore;
using TaskManager.Application.ProjectManagement.Abstractions;
using TaskManager.Domain.ProjectManagement.Projects;
using TaskManager.Infrastructure.Persistance;

namespace TaskManager.Infrastructure.Persistence.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;

    public ProjectRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Project?> GetByIdAsync(
        Guid projectId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Projects
            .Include(project => project.Memberships)
            .FirstOrDefaultAsync(
                project => project.Id == projectId,
                cancellationToken);
    }

    public void Add(Project project)
    {
        _context.Projects.Add(project);
    }
}