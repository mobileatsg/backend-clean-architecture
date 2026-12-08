using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Notes.Api.Controllers;
using Notes.Core.Abstractions;
using Notes.Core.Domain;
using Xunit;

namespace Notes.Api.Tests;

public sealed class NotesApiTests
{
    [Fact]
    public async Task Health_returns_ok()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Post_creates_note_and_get_lists_it()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var postResponse = await client.PostAsJsonAsync("/api/v1/notes", new { title = "Hello", body = "World" });
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var created = await postResponse.Content.ReadFromJsonAsync<NoteResponse>();
        Assert.NotNull(created);
        Assert.Equal("Hello", created.Title);
        Assert.False(created.Published);

        var listed = await client.GetFromJsonAsync<List<NoteResponse>>("/api/v1/notes");
        Assert.NotNull(listed);
        Assert.Contains(listed, note => note.Id == created.Id);
    }

    [Fact]
    public async Task Post_rejects_blank_title_with_problem_details()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/notes", new { title = "   ", body = "Body" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal("Invalid note", problem.Title);
    }

    private sealed class TestApiFactory : WebApplicationFactory<Program>
    {
        private readonly InMemoryNoteStore _store = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<INoteStore>();
                services.AddSingleton<INoteStore>(_store);
            });
        }
    }

    private sealed class InMemoryNoteStore : INoteStore
    {
        private readonly List<Note> _notes = [];

        public Task AddAsync(Note note, CancellationToken cancellationToken)
        {
            _notes.Add(note);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Note>> ListAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Note>>(_notes.ToList());
        }

        public Task<IReadOnlyList<Note>> ListUnpublishedAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Note>>(_notes.Where(note => !note.Published).ToList());
        }

        public Task MarkPublishedAsync(Guid id, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
