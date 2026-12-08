using Microsoft.Extensions.DependencyInjection;
using Notes.Core.Abstractions;
using Notes.Core.Infrastructure;
using Notes.Core.Services;

namespace Notes.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNotesCore(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<INoteStore>(_ => new SqliteNoteStore(connectionString));
        services.AddSingleton<NoteService>();
        services.AddSingleton<INoteSync, NoteSync>();
        return services;
    }
}
