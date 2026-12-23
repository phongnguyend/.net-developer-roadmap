using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore;

// ToQueryString translates these queries without opening a database connection.
using var db = new ShippingContext();

Console.WriteLine("1. Entity query: EF Core 11 omits Embedding.");
Console.WriteLine(db.Parcels.OrderBy(p => p.Name).ToQueryString());

Console.WriteLine("\n2. Explicit projection: the result includes Embedding.");
Console.WriteLine(db.Parcels.Select(p => new { p.Id, p.Embedding }).ToQueryString());

Console.WriteLine("\n3. Similarity search: Embedding is used for sorting only.");
var target = new SqlVector<float>(new float[] { 0.1f, 0.2f, 0.3f });
var nearest = db.Parcels
    .OrderBy(p => EF.Functions.VectorDistance("cosine", p.Embedding, target))
    .Take(3);
Console.WriteLine(nearest.ToQueryString());

class Parcel
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public SqlVector<float> Embedding { get; set; }
}

class ShippingContext : DbContext
{
    public DbSet<Parcel> Parcels => Set<Parcel>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Parcel>().Property(p => p.Embedding).HasColumnType("vector(3)");

        // Append Metadata.IsAutoLoaded = true to include the vector in entity queries.
        // modelBuilder.Entity<Parcel>().Property(p => p.Embedding).HasColumnType("vector(3)").Metadata.IsAutoLoaded = true;
    }
}
