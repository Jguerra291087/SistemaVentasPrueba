namespace SalesSystem.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResult> LoginAsync(string username, string password, CancellationToken ct = default);
    bool ValidateToken(string? token);
}

public record AuthResult(bool Success, string? Token, Guid? UserId, string? Username, string? Message);
