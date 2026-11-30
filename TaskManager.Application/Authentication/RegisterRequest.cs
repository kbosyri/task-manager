namespace TaskManager.Application.Authentication;

public sealed record RegisterRequest(
    string Email,
    string UserName,
    string Password
);
