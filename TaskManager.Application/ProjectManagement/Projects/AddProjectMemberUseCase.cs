using TaskManager.Application.Common.Abstractions;
using TaskManager.Application.Identity.Abstractions;
using TaskManager.Application.ProjectManagement.Abstractions;

namespace TaskManager.Application.ProjectManagement.Projects;

public sealed class AddProjectMemberUseCase
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserAccountRepository _userAccountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddProjectMemberUseCase(
        IProjectRepository projectRepository,
        IUserAccountRepository userAccountRepository,
        IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _userAccountRepository = userAccountRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AddProjectMemberResult> ExecuteAsync(
        Guid projectId,
        Guid actorId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetByIdAsync(
            projectId,
            cancellationToken);

        if (project is null || project.IsDeleted)
            return AddProjectMemberResult.ProjectNotFound;

        // Hide projects from users who cannot manage their membership.
        if (!project.IsOwner(actorId) &&
            !project.IsAdministrator(actorId))
        {
            return AddProjectMemberResult.ProjectNotFound;
        }

        if (!await _userAccountRepository.ExistsAsync(
                userId,
                cancellationToken))
        {
            return AddProjectMemberResult.UserNotFound;
        }

        if (project.HasMember(userId))
            return AddProjectMemberResult.AlreadyMember;

        project.AddMember(actorId, userId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return AddProjectMemberResult.Added;
    }
}