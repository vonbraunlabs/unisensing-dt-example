using Microsoft.EntityFrameworkCore;
using VBL.DigitalTwin.Api.Data.EfConfigurations;
using VBL.DigitalTwin.Api.Data.Entities;

namespace VBL.DigitalTwin.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<StoredEvent> StoredEvents => Set<StoredEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new StoredEventConfiguration());
    }
}