using System;

namespace TaskManager.Application.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(Guid userId, string email);
}
