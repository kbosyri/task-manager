namespace TaskManager.Application.Identity.Abstractions;

public interface IUserAccountRepository
{
    Task<bool> ExistsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}