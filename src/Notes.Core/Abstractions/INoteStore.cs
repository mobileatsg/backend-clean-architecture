using Notes.Core.Domain;

namespace Notes.Core.Abstractions;

public interface INoteStore
{
    Task AddAsync(Note note, CancellationToken cancellationToken);
    Task<IReadOnlyList<Note>> ListAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Note>> ListUnpublishedAsync(CancellationToken cancellationToken);
    Task MarkPublishedAsync(Guid id, CancellationToken cancellationToken);
}
