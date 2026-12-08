using Microsoft.AspNetCore.Mvc;
using Notes.Core.Abstractions;

namespace Notes.Api.Controllers;

[ApiController]
[Route("api/v1/notes")]
public sealed class NotesController : ControllerBase
{
    private readonly INoteService _notes;

    public NotesController(INoteService notes)
    {
        _notes = notes;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NoteResponse>>> List(CancellationToken cancellationToken)
    {
        var notes = await _notes.ListAsync(cancellationToken);
        return Ok(notes.Select(NoteResponse.From).ToList());
    }

    [HttpPost]
    public async Task<ActionResult<NoteResponse>> Add(AddNoteRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var note = await _notes.AddAsync(request.Title, request.Body, cancellationToken);
            var response = NoteResponse.From(note);
            return Created($"/api/v1/notes/{response.Id}", response);
        }
        catch (ArgumentException ex)
        {
            return Problem(
                detail: ex.Message,
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid note");
        }
    }
}

public sealed class AddNoteRequest
{
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
}

public sealed class NoteResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = "";
    public string Body { get; init; } = "";
    public bool Published { get; init; }

    public static NoteResponse From(Notes.Core.Domain.Note note)
    {
        return new NoteResponse
        {
            Id = note.Id,
            Title = note.Title,
            Body = note.Body,
            Published = note.Published
        };
    }
}
