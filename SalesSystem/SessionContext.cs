namespace SalesSystem;

/// <summary>
/// Contexto de sesión después del login con JWT.
/// </summary>
public static class SessionContext
{
    public static string? Token { get; set; }
    public static Guid? UserId { get; set; }
    public static string? Username { get; set; }

    public static bool IsAuthenticated => !string.IsNullOrEmpty(Token);

    /// <summary>
    /// True cuando el usuario eligió "Cerrar sesión" (volver al Login sin salir de la aplicación).
    /// </summary>
    public static bool ReopenLogin { get; set; }

    public static void Clear()
    {
        Token = null;
        UserId = null;
        Username = null;
    }
}
