using Notes.Core.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Notes") ?? "Data Source=notes.db";
builder.Services.AddNotesCore(connectionString);
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();
