namespace Notes.Worker;

public readonly record struct WorkerStepResult(int Failures, TimeSpan Delay, Exception? Error = null);

public static class WorkerStep
{
    public static async Task<WorkerStepResult> RunAsync(
        Func<CancellationToken, Task> work,
        int failures,
        TimeSpan normalDelay,
        TimeSpan baseBackoff,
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
        catch (Exception ex)
        {
            var next = failures + 1;
            var exponent = Math.Min(next - 1, 30);
            var seconds = Math.Min(maxBackoff.TotalSeconds, baseBackoff.TotalSeconds * Math.Pow(2, exponent));
            return new WorkerStepResult(next, TimeSpan.FromSeconds(seconds), ex);
        }
    }
}
