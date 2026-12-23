foreach (int id in new[] { 42, 99 })
{
    Lookup result = Find(id);
    Console.WriteLine(result switch
    {
        Located parcel => $"Collect at dock {parcel.Dock}.",
        Missing parcel => $"No scan for parcel {parcel.Id}.",
#if NET10_0
        // The base record can have other subclasses.
        _ => throw new InvalidOperationException("Unexpected lookup result.")
#endif
    });
}

static Lookup Find(int id) => id == 42 ? new Located("B") : new Missing(id);

#if NET10_0
abstract record Lookup;

sealed record Located(string Dock) : Lookup;

sealed record Missing(int Id) : Lookup;
#else
union Lookup(Located, Missing);

record Located(string Dock);

record Missing(int Id);
#endif
