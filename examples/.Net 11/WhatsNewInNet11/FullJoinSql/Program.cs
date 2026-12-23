using Microsoft.EntityFrameworkCore;

await using var db = new ShippingContext();

await db.Database.OpenConnectionAsync();
await db.Database.EnsureCreatedAsync();

db.AddRange(new Parcel(1, "Books"), new Parcel(2, "Pens"),
    new Scan(2, "A"), new Scan(3, "B"));

await db.SaveChangesAsync();

var report = db.Parcels.FullJoin(db.Scans,
    parcel => parcel.Id,
    scan => scan.Id,
    (parcel, scan) => new { parcel!.Name, scan!.Dock });

Console.WriteLine(report.ToQueryString());
foreach (var row in await report.ToListAsync())
{
    Console.WriteLine($"{row.Name ?? "Unexpected parcel"} - {row.Dock ?? "Not scanned"}");
}

record Parcel(int Id, string Name);

record Scan(int Id, string Dock);

class ShippingContext : DbContext
{
    public DbSet<Parcel> Parcels => Set<Parcel>();

    public DbSet<Scan> Scans => Set<Scan>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=:memory:");
}
