using Microsoft.EntityFrameworkCore;

public class ShippingContext : DbContext
{
    public DbSet<Parcel> Parcels => Set<Parcel>();

    public DbSet<Scan> Scans => Set<Scan>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=:memory:");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Scan>()
            .HasOne(s => s.Parcel)
            .WithMany()
            .HasForeignKey(s => s.ParcelId);
    }
}

public class Parcel
{
    public int Id { get; set; }

    public required string Name { get; set; }
}

public class Scan
{
    public int Id { get; set; }

    public required string Dock { get; set; }

    public int ParcelId { get; set; }

    public required Parcel Parcel { get; set; }
}
