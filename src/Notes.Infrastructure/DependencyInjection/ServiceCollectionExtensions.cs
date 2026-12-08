using Microsoft.Extensions.DependencyInjection;
using Notes.Core.Abstractions;

namespace Notes.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNotesInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<INoteStore>(_ => new SqliteNoteStore(connectionString));
        return services;
    }
}
