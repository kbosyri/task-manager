namespace TaskManager.Application.Authentication;

public sealed record AuthenticationResult(
    bool Succeeded,
    Guid? UserId,
    string? Token,
    IEnumerable<string> Errors
);
