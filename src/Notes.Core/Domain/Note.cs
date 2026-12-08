namespace Notes.Core.Domain;

public sealed class Note
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Body { get; init; }
    public bool Published { get; init; }
}
