using Microsoft.Extensions.DependencyInjection;
using Notes.Core.Abstractions;
using Notes.Core.Services;

namespace Notes.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNotesCore(this IServiceCollection services)
    {
        services.AddScoped<INoteService, NoteService>();
        services.AddScoped<INoteSync, NoteSync>();
        return services;
    }
}
