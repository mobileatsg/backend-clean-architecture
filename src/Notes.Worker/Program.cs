using Notes.Core.DependencyInjection;
using Notes.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.Configure<HostOptions>(options =>
{
    options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore;
});
var connectionString = builder.Configuration.GetConnectionString("Notes") ?? "Data Source=notes.db";
builder.Services.AddNotesCore(connectionString);
builder.Services.AddHostedService<NoteSyncWorker>();

var host = builder.Build();
host.Run();
