using Npgsql;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API v1");
    });
}

app.MapGet("/api/test-db", async (IConfiguration config) =>
{
    var connectionString = config.GetConnectionString("DefaultConnection");

    if (string.IsNullOrEmpty(connectionString))
    {
        return Results.Problem($"Connection string 'DefaultConnection' not configuration");
    }

    try
    {
        using var connection = new NpgsqlConnection(connectionString);

        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1;";
        await command.ExecuteScalarAsync();

        return Results.Ok(new
        {
            Status = "Success",
            Message = "Connection Database Success!",
            Timestamp = DateTime.UtcNow
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: 500,
            title: "Connection Database Failed"
        );
    }
}).WithName("TestDatabaseConnection");

app.UseHttpsRedirection();

app.Run();
