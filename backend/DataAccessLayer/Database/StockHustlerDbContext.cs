
using DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL.Database;

public class StockHustlerDbContext : DbContext
{
    public DbSet<Dataset> Datasets { get; set; }
    public DbSet<FundHolding> FundHoldings { get; set; }
    public DbSet<Company> Companies { get; set; }

    public StockHustlerDbContext(DbContextOptions<StockHustlerDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
