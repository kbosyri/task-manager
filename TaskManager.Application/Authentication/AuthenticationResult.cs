namespace TaskManager.Application.Authentication;

public sealed record AuthenticationResult(
    bool Succeeded,
    Guid? UserId,
    IEnumerable<string> Errors
);
