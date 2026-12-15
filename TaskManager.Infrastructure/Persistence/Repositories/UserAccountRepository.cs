using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Identity.Abstractions;
using TaskManager.Infrastructure.Persistance;

namespace TaskManager.Infrastructure.Persistence.Repositories;

public sealed class UserAccountRepository : IUserAccountRepository
{
    private readonly ApplicationDbContext _context;

    public UserAccountRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users.AnyAsync(
            user => user.Id == userId,
            cancellationToken);
    }
}