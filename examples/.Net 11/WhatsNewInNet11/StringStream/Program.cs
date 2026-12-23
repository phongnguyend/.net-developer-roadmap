using System.Text;
using System.Text.Json;

const string manifest = """
    {"Id":42,"Destination":"Montréal"}
    """;

#if NET10_0
// Encode the entire string before the reader starts.
var bytes = Encoding.UTF8.GetBytes(manifest);
using var input = new MemoryStream(bytes, writable: false);
#else
// .NET 11 encodes text as the reader requests bytes.
using var input = new StringStream(manifest, Encoding.UTF8);
#endif

await PrintLabelAsync(input);

static async Task PrintLabelAsync(Stream input)
{
    var parcel = await JsonSerializer.DeserializeAsync<Parcel>(input)
        ?? throw new InvalidDataException("A parcel is required.");

    Console.WriteLine($"Parcel {parcel.Id} goes to {parcel.Destination}.");
}

record Parcel(int Id, string Destination);
