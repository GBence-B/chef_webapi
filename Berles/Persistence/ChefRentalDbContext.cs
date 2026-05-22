using Microsoft.EntityFrameworkCore;
using ChefRentalApi.Berles.Domain;



namespace ChefRentalApi.Berles.Persistence;

public class ChefRentalDbContext : DbContext
{
    public ChefRentalDbContext(DbContextOptions<ChefRentalDbContext> options) : base(options) { }

    public DbSet<ChefRentalApi.Berles.Domain.Berles> Berlesek => Set<ChefRentalApi.Berles.Domain.Berles>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChefRentalApi.Berles.Domain.Berles>(e =>

        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Uid).IsRequired();
            e.Property(x => x.ChefId).IsRequired();
            e.Property(x => x.DailyRate).IsRequired();
            e.Property(x => x.BaseFee).IsRequired();
        });
    }
}


