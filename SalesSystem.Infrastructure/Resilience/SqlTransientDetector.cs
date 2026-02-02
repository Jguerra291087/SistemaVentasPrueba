using Microsoft.Data.SqlClient;

namespace SalesSystem.Infrastructure.Resilience;

/// <summary>
/// Detecta errores transitorios de SQL Server que pueden reintentarse de forma segura.
/// Basado en la documentación de Microsoft para errores transitorios.
/// </summary>
public static class SqlTransientDetector
{
    private static readonly HashSet<int> TransientErrorNumbers = new()
    {
        -1,   // Connection broken
        -2,   // Timeout
        2,    // Connection closed
        20,   // Instance not found
        64,   // Network error
        233,  // Connection initializing
        10053, // Transport connection
        10054, // Connection reset
        10060, // Network timeout
        40197, // Service error (Azure)
        40501, // Throttled (Azure)
        40613, // Database unavailable (Azure)
        49918, // Connection limit (Azure)
        49919, // Operation in progress (Azure)
        49920, // Resource limit (Azure)
        12234  // Pre-login failure
    };

    /// <summary>
    /// Indica si la excepción es transitoria y puede reintentarse.
    /// </summary>
    public static bool IsTransient(Exception? ex)
    {
        if (ex == null) return false;

        // TimeoutException suele ser transitorio
        if (ex is TimeoutException) return true;

        // SqlException con códigos transitorios
        var sqlEx = ex as SqlException ?? ex.InnerException as SqlException;
        if (sqlEx != null)
        {
            foreach (SqlError error in sqlEx.Errors)
            {
                if (TransientErrorNumbers.Contains(error.Number))
                    return true;
            }
        }

        // DbUpdateException de EF suele envolver SqlException
        if (ex.InnerException != null)
            return IsTransient(ex.InnerException);

        return false;
    }
}
