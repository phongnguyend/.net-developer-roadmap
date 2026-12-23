using Microsoft.EntityFrameworkCore;

await using var db = new ShippingContext();

await db.Database.OpenConnectionAsync();
await db.Database.EnsureCreatedAsync();

db.AddRange(
    new Parcel { Scans = [new Scan { Dock = "A" }, new Scan { Dock = "B" }] },
    new Parcel { Scans = [new Scan { Dock = "A" }] });
await db.SaveChangesAsync();

var matches = db.Parcels.Where(p => p.Scans.Exists(s => s.Dock == "B"));
Console.WriteLine(matches.ToQueryString());
Console.WriteLine($"Parcels scanned at B: {await matches.CountAsync()}");

class Parcel
{
    public int Id { get; set; }

    public List<Scan> Scans { get; set; } = [];
}

class Scan
{
    public int Id { get; set; }

    public required string Dock { get; set; }
}

class ShippingContext : DbContext
{
    public DbSet<Parcel> Parcels => Set<Parcel>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=:memory:");
}
