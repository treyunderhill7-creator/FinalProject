using FinalProject.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddOpenApiDocument(settings => settings.Title = "Final Project API");

var app = builder.Build();

// Create or update the database from the Migrations folder on startup
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

// NSwag: OpenAPI document and Swagger UI at /swagger
app.UseOpenApi();
app.UseSwaggerUi();

app.MapControllers();

app.Run();
