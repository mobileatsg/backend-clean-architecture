using Notes.Core.DependencyInjection;
using Notes.Infrastructure.DependencyInjection;
using Notes.Worker;

var builder = Host.CreateApplicationBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Notes") ?? "Data Source=notes.db";
builder.Services.AddNotesCore();
builder.Services.AddNotesInfrastructure(connectionString);
builder.Services.AddHostedService<NoteSyncWorker>();

var host = builder.Build();
host.Run();
