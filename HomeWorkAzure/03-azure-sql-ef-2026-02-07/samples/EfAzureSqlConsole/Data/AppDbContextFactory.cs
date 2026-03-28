using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EfAzureSqlConsole.Data;

/// <summary>Потрібно для команди <c>dotnet ef migrations add</c> у консолі.</summary>
/// <remarks>RU: У режимі design-time не запускається Program.cs — EF викликає лише цю фабрику.</remarks>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();
        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var cs = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Задайте ConnectionStrings:DefaultConnection у appsettings.json");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer(cs);
        return new AppDbContext(optionsBuilder.Options);
    }
}
