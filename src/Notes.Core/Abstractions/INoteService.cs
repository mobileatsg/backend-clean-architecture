using Notes.Core.Domain;

namespace Notes.Core.Abstractions;

public interface INoteService
{
    Task<Note> AddAsync(string title, string body, CancellationToken cancellationToken);
    Task<IReadOnlyList<Note>> ListAsync(CancellationToken cancellationToken);
}
