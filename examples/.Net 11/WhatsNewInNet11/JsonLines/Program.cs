using System.Text.Json;

await using var output = Console.OpenStandardOutput();
// Each event is a complete JSON value on its own line.
await JsonSerializer.SerializeAsyncEnumerable(output, TrackAsync(), topLevelValues: true);

static async IAsyncEnumerable<object> TrackAsync()
{
    yield return new { Id = 42, Status = "Packed" };
    await Task.Yield();
    await Task.Delay(5000);
    yield return new { Id = 42, Status = "Shipped" };
}
