using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchnappRabatt.Api.Data;
using SchnappRabatt.Api.Email;
using Testcontainers.PostgreSql;

namespace SchnappRabatt.Api.Tests;

// One real Postgres for the whole test run, migrated like production.
public sealed class PostgresFixture : IAsyncLifetime
{
    readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:18").Build();
    public string ConnectionString => _db.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _db.StartAsync();
        await using var ctx = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(ConnectionString).Options);
        await ctx.Database.MigrateAsync();
    }

    public Task DisposeAsync() => _db.DisposeAsync().AsTask();
}

[CollectionDefinition(nameof(PostgresCollection))]
public class PostgresCollection : ICollectionFixture<PostgresFixture>;

public sealed class FakeMailer : IMailer
{
    public List<(string To, Uri Link)> Sent { get; } = [];
    public Task Send(string to, string subject, string text, string button, string link)
    {
        lock (Sent) Sent.Add((to, new Uri(link)));
        return Task.CompletedTask;
    }
}

// A fresh app per test (own rate-limit state) on the shared database.
public sealed class ApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    public FakeMailer Email { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", connectionString);
        builder.UseSetting("Smtp:Host", "unused");
        builder.UseSetting("Smtp:From", "noreply@schnapprabatt.de");
        builder.UseSetting("Web:BaseUrl", "https://schnapprabatt.de");
        builder.ConfigureServices(s => s.AddSingleton<IMailer>(Email));
    }

    // https so the Secure session cookie is kept and sent back, as in production.
    public HttpClient Client() => CreateClient(new() { BaseAddress = new Uri("https://localhost") });
}
