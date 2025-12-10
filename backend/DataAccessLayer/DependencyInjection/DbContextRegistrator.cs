using DAL.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DAL.DependencyInjection;

public static class DbContextRegistrator
{
    public static IServiceCollection AddStockHustlerDbContext(this IServiceCollection services,
        IConfiguration configuration)
    {
        var sqlSource = configuration.GetConnectionString("SqliteConnection");
        var dbPath = Path.Combine(AppContext.BaseDirectory, "data", sqlSource ?? "StockHustlerDb.db");


        services.AddDbContextFactory<StockHustlerDbContext>(options =>
        {
            options.UseSqlite($"Data Source={dbPath}",
                x => x.MigrationsAssembly("DAL.SQLite.Migrations"));
        });

        return services;
    }
}