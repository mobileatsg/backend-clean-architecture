using Notes.Worker;
using Xunit;

namespace Notes.Core.Tests;

public sealed class WorkerStepTests
{
    private static readonly TimeSpan NormalDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan BaseBackoff = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan MaxBackoff = TimeSpan.FromMinutes(5);

    [Fact]
    public async Task Success_resets_the_failure_count_and_uses_the_normal_delay()
    {
        var result = await WorkerStep.RunAsync(
            _ => Task.CompletedTask,
            failures: 3,
            NormalDelay,
            BaseBackoff,
            MaxBackoff,
            CancellationToken.None);

        Assert.Equal(0, result.Failures);
        Assert.Equal(NormalDelay, result.Delay);
        Assert.Null(result.Error);
    }

    [Fact]
    public async Task A_thrown_tick_keeps_going_with_exponential_backoff_and_captures_error()
    {
        var first = await WorkerStep.RunAsync(
            _ => throw new InvalidOperationException("tick failed"),
            failures: 0,
            NormalDelay,
            BaseBackoff,
            MaxBackoff,
            CancellationToken.None);

        var second = await WorkerStep.RunAsync(
            _ => throw new InvalidOperationException("tick failed again"),
            failures: first.Failures,
            NormalDelay,
            BaseBackoff,
            MaxBackoff,
            CancellationToken.None);

        Assert.Equal(1, first.Failures);
        Assert.Equal(TimeSpan.FromSeconds(5), first.Delay);
        Assert.IsType<InvalidOperationException>(first.Error);

        Assert.Equal(2, second.Failures);
        Assert.Equal(TimeSpan.FromSeconds(10), second.Delay);
    }

    [Fact]
    public async Task Backoff_is_capped_at_max_backoff()
    {
        var result = await WorkerStep.RunAsync(
            _ => throw new InvalidOperationException("still failing"),
            failures: 100,
            NormalDelay,
            BaseBackoff,
            MaxBackoff,
            CancellationToken.None);

        Assert.Equal(101, result.Failures);
        Assert.Equal(MaxBackoff, result.Delay);
    }

    [Fact]
    public async Task Cancellation_is_propagated()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            WorkerStep.RunAsync(
                token => Task.FromCanceled(token),
                failures: 0,
                NormalDelay,
                BaseBackoff,
                MaxBackoff,
                cts.Token));
    }
}
