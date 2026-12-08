using Notes.Core.Services;
using Xunit;

namespace Notes.Core.Tests;

public sealed class WorkerStepTests
{
    [Fact]
    public async Task Success_resets_the_failure_count_and_uses_the_normal_delay()
    {
        var result = await WorkerStep.RunAsync(
            _ => Task.CompletedTask,
            failures: 3,
            normalDelay: TimeSpan.FromSeconds(30),
            maxBackoff: TimeSpan.FromMinutes(5),
            CancellationToken.None);

        Assert.Equal(0, result.Failures);
        Assert.Equal(TimeSpan.FromSeconds(30), result.Delay);
    }

    [Fact]
    public async Task A_thrown_tick_keeps_going_with_a_longer_delay()
    {
        var result = await WorkerStep.RunAsync(
            _ => throw new InvalidOperationException("tick failed"),
            failures: 0,
            normalDelay: TimeSpan.FromSeconds(30),
            maxBackoff: TimeSpan.FromMinutes(5),
            CancellationToken.None);

        Assert.Equal(1, result.Failures);
        Assert.Equal(TimeSpan.FromSeconds(5), result.Delay);
    }
}
