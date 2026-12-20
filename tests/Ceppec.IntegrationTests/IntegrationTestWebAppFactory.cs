using Ceppec.Infrastructure.Database;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Ceppec.Web.Api;

namespace Ceppec.IntegrationTests;

public sealed class IntegrationTestWebAppFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:17")
        .WithDatabase("ceppec")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Database", _db.GetConnectionString());

        builder.UseSetting("Jwt:Secret", "chave-secreta-desenvolvimento-nao-usar-em-producao");
        builder.UseSetting("Jwt:Issuer", "ceppec");
        builder.UseSetting("Jwt:Audience", "ceppec-app");
        builder.UseSetting("Jwt:ExpirationInMinutes", "60");

        builder.UseSetting("RateLimiting:Global:PermitLimit", "100000");
        builder.UseSetting("RateLimiting:Authentication:PermitLimit", "100000");

        builder.UseSetting("Storage:Raiz", "/tmp/ceppec-test-media");
        builder.UseSetting("Cors:Origem", "http://localhost:3000");
    }

    public async Task InitializeAsync()
    {
        await _db.StartAsync();

        using IServiceScope scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
    }

    public new async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        await base.DisposeAsync();
    }
}
