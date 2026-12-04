using System.Text.Json.Serialization;
using CampusDirectory.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("CampusDirectory")
    ?? throw new InvalidOperationException("Configure the CampusDirectory connection string.");

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(allowIntegerValues: false));
});
builder.Services.AddDbContext<CampusDirectoryContext>(options => options
    .UseSqlite(connectionString)
    .UseSeeding(DemoData.Seed)
    .UseAsyncSeeding(DemoData.SeedAsync));
builder.Services.AddOpenApiDocument(settings =>
{
    settings.Title = "Campus Directory API";
    settings.Version = "v1";
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<CampusDirectoryContext>();
    await database.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
}

app.MapControllers();
app.Run();
