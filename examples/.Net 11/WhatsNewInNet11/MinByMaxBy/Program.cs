using Microsoft.EntityFrameworkCore;

await using var db = new ShippingContext();

await db.Database.OpenConnectionAsync();
await db.Database.EnsureCreatedAsync();

db.AddRange(new Parcel(1, 850), new Parcel(2, 120), new Parcel(3, 400));
await db.SaveChangesAsync();

var lightest = await db.Parcels.MinByAsync(p => p.Grams);
var heaviest = await db.Parcels.MaxByAsync(p => p.Grams);

Console.WriteLine($"Lightest: {lightest}");
Console.WriteLine($"Heaviest: {heaviest}");

record Parcel(int Id, int Grams);

class ShippingContext : DbContext
{
    public DbSet<Parcel> Parcels => Set<Parcel>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=:memory:")
            .LogTo(Console.WriteLine, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
}
