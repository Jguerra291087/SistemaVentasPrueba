using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Data;

/// <summary>
/// Carga inicial de datos: crea un usuario administrador si no existe ninguno.
/// </summary>
public static class DbSeed
{
    public const string DefaultAdminUsername = "admin";
    public const string DefaultAdminPassword = "admin";

    public static async Task EnsureAdminUserAsync(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, CancellationToken ct = default)
    {
        var existing = await unitOfWork.Users.GetFirstAsync(ct);
        if (existing != null)
            return;

        var admin = new User
        {
            Id = Guid.NewGuid(),
            Username = DefaultAdminUsername,
            Password = passwordHasher.Hash(DefaultAdminPassword)
        };
        await unitOfWork.Users.AddAsync(admin, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
