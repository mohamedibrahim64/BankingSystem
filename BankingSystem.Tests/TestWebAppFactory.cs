using BankingSystem.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public class TestWebAppFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, configBuilder) =>
        {
            // Use appsettings.Test.json or just fallback to default config
            configBuilder.AddJsonFile("appsettings.Test.json", optional: true);
        });

        builder.ConfigureServices((context, services) =>
        {
            // ✅ No need to remove or replace anything if using same configuration
            // The Program.cs will pick up the SQL Server connection from appsettings

            // Optionally, ensure DB is created
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<BankDbContext>();
            db.Database.EnsureCreated();
        });
    }
}
