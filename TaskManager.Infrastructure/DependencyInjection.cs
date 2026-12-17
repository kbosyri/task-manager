using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.Authentication;
using TaskManager.Application.Common.Abstractions;
using TaskManager.Application.Identity.Abstractions;
using TaskManager.Application.ProjectManagement.Abstractions;
using TaskManager.Application.ProjectManagement.Projects;
using TaskManager.Application.TaskManagement.Abstractions;
using TaskManager.Infrastructure.Authentication;
using TaskManager.Infrastructure.identity;
using TaskManager.Infrastructure.Persistance;
using TaskManager.Infrastructure.Persistence.Repositories;

namespace TaskManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddScoped<IAuthenticationService, AuthenticationService>();

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();

        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<CreateProjectUseCase>();
        services.AddScoped<GetUserProjectsUseCase>();
        services.AddScoped<GetProjectDetailsUseCase>();
        services.AddScoped<UpdateProjectUseCase>();

        services.AddScoped<IUserAccountRepository, UserAccountRepository>();
        services.AddScoped<AddProjectMemberUseCase>();

        services.AddScoped<RemoveProjectMemberUseCase>();

        return services;
    }
}
