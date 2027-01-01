using System.Net.Http.Headers;
using System.Net.Http.Json;
using DailyTaskPlanner.Business.Services.Interfaces;
using DailyTaskPlanner.Common.DTOs;
using DailyTaskPlanner.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DailyTaskPlanner.Tests.Infrastructure;

/// <summary>
/// Runs the real API in memory. Only the outside world is replaced: SQL Server by an in-memory SQLite
/// database, and the email server and the AI model by fakes.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string Password = "Test-password-1";

    // An in-memory SQLite database lives only as long as its connection is open.
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public FakeEmailService Emails { get; } = new();
    public FakeChatClient Chat { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Not "Development", so the developer's own user-secrets are never loaded.
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:Key", "key-used-only-by-the-automated-tests-0123456789");

        builder.ConfigureTestServices(services =>
        {
            _connection.Open();

            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));

            services.RemoveAll<IEmailService>();
            services.AddSingleton<IEmailService>(Emails);
            services.RemoveAll<IChatClient>();
            services.AddSingleton<IChatClient>(Chat);

            using ServiceProvider provider = services.BuildServiceProvider();
            using IServiceScope scope = provider.CreateScope();
            scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
        });
    }

    /// <summary>Registers a user, logs in and returns a client that sends the user's token.</summary>
    public async Task<TestUser> CreateUserAsync(string username)
    {
        HttpClient client = CreateClient();

        HttpResponseMessage registered = await client.PostAsJsonAsync("/api/Auth/register", new
        {
            username,
            email = $"{username}@example.test",
            password = Password
        });
        registered.EnsureSuccessStatusCode();

        LoginResponseDto session = await LoginAsync(client, username);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.AccessToken);

        return new TestUser(client, session);
    }

    private static async Task<LoginResponseDto> LoginAsync(HttpClient client, string username)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/Auth/login", new { username, password = Password });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LoginResponseDto>())!;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
