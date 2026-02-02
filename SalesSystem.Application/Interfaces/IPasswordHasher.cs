namespace SalesSystem.Application.Interfaces;

/// <summary>
/// Abstracción para hashear y verificar contraseñas (Clean Architecture: puerto en Application).
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Genera un hash seguro de la contraseña.</summary>
    string Hash(string password);

    /// <summary>Verifica si la contraseña en texto plano coincide con el hash almacenado.</summary>
    bool Verify(string password, string hash);
}
