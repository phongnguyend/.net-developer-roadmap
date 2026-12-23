using Microsoft.EntityFrameworkCore;

await using var db = new ShippingContext();

await db.Database.OpenConnectionAsync();
await db.Database.EnsureCreatedAsync();

Console.WriteLine(db.Database.GenerateCreateScript());

var parcel = new Parcel { Name = "Books" };
var scan = new Scan { Dock = "B", Parcel = parcel };
db.Scans.Add(scan);
await db.SaveChangesAsync();
Console.WriteLine($"Tracked scan points to parcel {scan.ParcelId}.");

db.ChangeTracker.Clear();
var saved = await db.Scans.Include(s => s.Parcel).SingleAsync();
Console.WriteLine($"{saved.Parcel.Name} arrived at dock {saved.Dock}.");
