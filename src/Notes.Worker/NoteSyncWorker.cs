using Notes.Core.Abstractions;

namespace Notes.Worker;

public sealed class NoteSyncWorker : BackgroundService
{
    private static readonly TimeSpan NormalDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan BaseBackoff = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan MaxBackoff = TimeSpan.FromMinutes(5);

    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<NoteSyncWorker> _logger;

    public NoteSyncWorker(IServiceScopeFactory scopes, ILogger<NoteSyncWorker> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var failures = 0;
        var delay = NormalDelay;

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopes.CreateScope();
                var sync = scope.ServiceProvider.GetRequiredService<INoteSync>();
                var result = await WorkerStep.RunAsync(
                    token => sync.RunOnceAsync(token),
                    failures,
                    NormalDelay,
                    BaseBackoff,
                    MaxBackoff,
                    stoppingToken);
                if (result.Error is not null)
                {
                    _logger.LogError(
                        result.Error,
                        "Note sync tick failed ({Failures} in a row); retrying in {Delay}",
                        result.Failures,
                        result.Delay);
                }
                failures = result.Failures;
                delay = result.Delay;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}
