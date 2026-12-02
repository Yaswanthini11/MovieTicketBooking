using System.Data.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MovieTicketBooking.Data;

namespace MovieTicketBooking.Tests.Infrastructure;

public sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly string? _previousJwtKey;
    private readonly string? _previousAdminEmail;
    private readonly string? _previousAdminPassword;

    public TestWebApplicationFactory()
    {
        _previousJwtKey = Environment.GetEnvironmentVariable("Jwt__Key");
        _previousAdminEmail = Environment.GetEnvironmentVariable("Admin__Email");
        _previousAdminPassword = Environment.GetEnvironmentVariable("Admin__Password");

        Environment.SetEnvironmentVariable(
            "Jwt__Key",
            "test-jwt-key-that-is-at-least-32-characters-long");
        Environment.SetEnvironmentVariable("Admin__Email", "admin@test.local");
        Environment.SetEnvironmentVariable("Admin__Password", "Test!Password123");
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.Sources.Clear();
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-jwt-key-that-is-at-least-32-characters-long",
                ["Jwt:Issuer"] = "MovieTicketBookingAPI",
                ["Jwt:Audience"] = "MovieTicketBookingClient",
                ["Admin:Email"] = "admin@test.local",
                ["Admin:Password"] = "Test!Password123"
            });
        });

        builder.ConfigureServices(services =>
        {
            var contextOptions = services
                .Where(descriptor =>
                    descriptor.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                    descriptor.ServiceType == typeof(DbContextOptions) ||
                    descriptor.ServiceType ==
                    typeof(IDbContextOptionsConfiguration<ApplicationDbContext>))
                .ToList();

            foreach (var descriptor in contextOptions)
            {
                services.Remove(descriptor);
            }

            services.AddSingleton<DbConnection>(_connection);
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(_connection));

            using var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            dbContext.Database.EnsureCreated();
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Environment.SetEnvironmentVariable("Jwt__Key", _previousJwtKey);
            Environment.SetEnvironmentVariable("Admin__Email", _previousAdminEmail);
            Environment.SetEnvironmentVariable("Admin__Password", _previousAdminPassword);
            _connection.Dispose();
        }

        base.Dispose(disposing);
    }
}
