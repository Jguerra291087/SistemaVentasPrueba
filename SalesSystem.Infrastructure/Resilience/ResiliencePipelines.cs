using Polly;
using Polly.Retry;

namespace SalesSystem.Infrastructure.Resilience;

/// <summary>
/// Pipelines de resiliencia reutilizables (reintentos para operaciones de base de datos).
/// </summary>
public static class ResiliencePipelines
{
    private static ResiliencePipeline? _saveChangesPipeline;

    /// <summary>
    /// Pipeline de reintentos para SaveChanges: reintenta hasta 3 veces en errores transitorios
    /// con backoff exponencial y jitter.
    /// </summary>
    public static ResiliencePipeline SaveChangesPipeline =>
        _saveChangesPipeline ??= new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = static args => ValueTask.FromResult(
                    args.Outcome.Exception != null && SqlTransientDetector.IsTransient(args.Outcome.Exception)),
                MaxRetryAttempts = 3,
                BackoffType = DelayBackoffType.Exponential,
                Delay = TimeSpan.FromSeconds(1),
                MaxDelay = TimeSpan.FromSeconds(10),
                UseJitter = true,
                OnRetry = static _ => ValueTask.CompletedTask
            })
            .Build();
}
