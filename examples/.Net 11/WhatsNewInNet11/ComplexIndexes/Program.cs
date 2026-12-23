using Microsoft.EntityFrameworkCore;

await using var db = new ShippingContext();

await db.Database.OpenConnectionAsync();
await db.Database.EnsureCreatedAsync();

Console.WriteLine(db.Database.GenerateCreateScript());

db.Parcels.Add(new Parcel { Destination = new Address("10110") });
await db.SaveChangesAsync();

Console.WriteLine(await db.Parcels.CountAsync(p => p.Destination.PostalCode == "10110"));

class Parcel
{
    public int Id { get; set; }

    public required Address Destination { get; set; }
}

record Address(string PostalCode);

class ShippingContext : DbContext
{
    public DbSet<Parcel> Parcels => Set<Parcel>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=:memory:");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var parcels = modelBuilder.Entity<Parcel>();
        parcels.ComplexProperty(p => p.Destination);
        parcels.HasIndex(p => p.Destination.PostalCode);
    }
}
