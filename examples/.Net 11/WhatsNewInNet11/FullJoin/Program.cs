var expected = new[]
{
    new Parcel(1, "Books"),
    new Parcel(2, "Pens")
};

var scans = new[]
{
    new Scan(2, "A"),
    new Scan(3, "B")
};

var report = expected.FullJoin(scans,
    parcel => parcel.Id,
    scan => scan.Id,
    (parcel, scan) => new
    {
        Parcel = parcel,
        Scan = scan
    });

foreach (var row in report)
{
    Console.WriteLine($"{row.Parcel?.Name ?? "Unexpected parcel"} - {row.Scan?.Dock ?? "Not scanned"}");
}

record Parcel(int Id, string Name);

record Scan(int Id, string Dock);
