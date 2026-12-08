using Notes.Api.Controllers;
using Notes.Core.Domain;
using Notes.Infrastructure;
using Notes.Worker;
using Xunit;

namespace Notes.Api.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void Core_does_not_reference_infrastructure_hosts_or_sqlite()
    {
        var referenced = typeof(Note).Assembly
            .GetReferencedAssemblies()
            .Select(name => name.Name)
            .ToHashSet(StringComparer.Ordinal);

        Assert.DoesNotContain("Notes.Infrastructure", referenced);
        Assert.DoesNotContain("Notes.Api", referenced);
        Assert.DoesNotContain("Notes.Worker", referenced);
        Assert.DoesNotContain("Microsoft.Data.Sqlite", referenced);
    }

    [Fact]
    public void Infrastructure_does_not_reference_hosts()
    {
        var referenced = typeof(SqliteNoteStore).Assembly
            .GetReferencedAssemblies()
            .Select(name => name.Name)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Contains("Notes.Core", referenced);
        Assert.DoesNotContain("Notes.Api", referenced);
        Assert.DoesNotContain("Notes.Worker", referenced);
    }

    [Fact]
    public void Api_and_worker_do_not_reference_each_other()
    {
        var apiRefs = typeof(NotesController).Assembly
            .GetReferencedAssemblies()
            .Select(name => name.Name)
            .ToHashSet(StringComparer.Ordinal);

        var workerRefs = typeof(NoteSyncWorker).Assembly
            .GetReferencedAssemblies()
            .Select(name => name.Name)
            .ToHashSet(StringComparer.Ordinal);

        Assert.DoesNotContain("Notes.Worker", apiRefs);
        Assert.DoesNotContain("Notes.Api", workerRefs);
    }
}
