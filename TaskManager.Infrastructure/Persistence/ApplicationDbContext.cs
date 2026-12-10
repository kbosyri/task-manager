using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManager.Infrastructure.identity;
using TaskManager.Domain.ProjectManagement.Projects;
using TaskManager.Domain.TaskManagement.Tasks;
using DomainTask = TaskManager.Domain.TaskManagement.Tasks.Task;
using TaskManager.Application.Common.Abstractions;

namespace TaskManager.Infrastructure.Persistance;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {

    }

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<DomainTask> Tasks => Set<DomainTask>();

    public DbSet<TaskHistoryEntry> TaskHistoryEntries =>
        Set<TaskHistoryEntry>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
