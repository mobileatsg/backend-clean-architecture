using Notes.Core.DependencyInjection;
using Notes.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Notes") ?? "Data Source=notes.db";
builder.Services.AddNotesCore();
builder.Services.AddNotesInfrastructure(connectionString);
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();

public partial class Program;
