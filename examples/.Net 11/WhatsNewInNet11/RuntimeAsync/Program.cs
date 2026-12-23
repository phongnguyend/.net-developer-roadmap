using System.Diagnostics;
using System.Runtime.CompilerServices;

await Tracking.TrackParcelAsync();

static class Tracking
{
    public static async Task TrackParcelAsync()
    {
        await Task.Yield();
        await ReadLastScanAsync();
    }

    static async Task ReadLastScanAsync()
    {
        PrintLiveStack();
        await Task.Yield();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void PrintLiveStack()
    {
        // StackTrace.ToString() hides some infrastructure. Inspect the raw frames instead.
        foreach (var frame in new StackTrace().GetFrames().Take(12))
        {
            var method = frame.GetMethod();
            Console.WriteLine($"{method?.DeclaringType?.Name}.{method?.Name}");
        }
    }
}
