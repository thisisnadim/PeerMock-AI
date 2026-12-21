using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using PeerMock.API.Extensions;
using PeerMock.BLL;


using Microsoft.AspNetCore.Identity;
using PeerMock.DAL.Data;
using PeerMock.DAL.Models;
using PeerMock.DAL.Seeders;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddPeerMockAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

builder.Services.AddBusinessLogic(connectionString);

var app = builder.Build();

//for data seeding

if (app.Configuration.GetValue<bool>("seed-demo"))
{
    if (!app.Environment.IsDevelopment())
    {
        throw new InvalidOperationException(
            "Demo seeding is only allowed in Development.");
    }

    var password = Environment.GetEnvironmentVariable(
        "DEMO_SEED_PASSWORD");

    if (string.IsNullOrWhiteSpace(password) ||
        password.Length < 12)
    {
        throw new InvalidOperationException(
            "A demo password of at least 12 characters is required.");
    }

    await using var scope = app.Services.CreateAsyncScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    var hasher = new PasswordHasher<User>();

    await DemoDataSeeder.SeedAsync(
        context,
        user => hasher.HashPassword(user, password));

    Console.WriteLine("Demo database seeding completed.");

    return;
}


// end data seeding


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        await context.Response.WriteAsJsonAsync(new
        {
            status = report.Status == HealthStatus.Healthy
                ? "ready"
                : "unhealthy"
        });
    }
});

app.Run();