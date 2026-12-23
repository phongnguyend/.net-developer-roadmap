#!/usr/bin/env dotnet
#:property PublishAot=false
#:package Microsoft.EntityFrameworkCore.Sqlite@11.0.0
#:package Microsoft.EntityFrameworkCore.Design@11.0.0
#:include Migrations/**/*.cs

using Microsoft.EntityFrameworkCore;

// Run these commands from the EfTools directory:
// cd EfTools
// dotnet tool restore
// dotnet restore Dispatch.cs
// dotnet ef dbcontext info --file Dispatch.cs --startup-file Dispatch.cs
// dotnet ef dbcontext info
// dotnet ef migrations script
// dotnet run --file Dispatch.cs
//
// The two info commands find the same context. The shorter command reads
// project and startupProject from .config/dotnet-ef.json.

await using var db = new DispatchContext();
await db.Database.OpenConnectionAsync();
await db.Database.MigrateAsync();

db.Parcels.Add(new Parcel { Dock = "B" });
await db.SaveChangesAsync();
Console.WriteLine($"Parcels at dock B: {await db.Parcels.CountAsync(p => p.Dock == "B")}");

public class DispatchContext : DbContext
{
    public DbSet<Parcel> Parcels => Set<Parcel>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=:memory:");
}

public class Parcel
{
    public int Id { get; set; }
    public required string Dock { get; set; }
}
