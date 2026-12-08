namespace Notes.Core.Services;

public readonly record struct WorkerStepResult(int Failures, TimeSpan Delay);

public static class WorkerStep
{
    public static async Task<WorkerStepResult> RunAsync(
        Func<CancellationToken, Task> work,
        int failures,
        TimeSpan normalDelay,
        TimeSpan maxBackoff,
        CancellationToken cancellationToken)
    {
        try
        {
            await work(cancellationToken);
            return new WorkerStepResult(0, normalDelay);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            var next = failures + 1;
            var seconds = Math.Min(maxBackoff.TotalSeconds, 5 * Math.Pow(2, next - 1));
            return new WorkerStepResult(next, TimeSpan.FromSeconds(seconds));
        }
    }
}
