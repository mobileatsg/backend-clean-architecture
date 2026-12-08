namespace Notes.Core.Abstractions;

public interface INoteSync
{
    Task RunOnceAsync(CancellationToken cancellationToken);
}
