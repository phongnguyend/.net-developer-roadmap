using Microsoft.Extensions.Hosting;

namespace BlazorWebAssemblyHostedService;

public sealed class ScanService(ParcelFeed feed) : IHostedService, IDisposable
{
    private Timer? timer;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var interval = TimeSpan.FromSeconds(3);
        timer = new Timer(_ => feed.ScanNext(), null, interval, interval);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        Dispose();
        return Task.CompletedTask;
    }

    public void Dispose() => timer?.Dispose();
}

public sealed class ParcelFeed
{
    public int Count { get; private set; }
    public event Action? Changed;

    public void ScanNext()
    {
        Count++;
        Changed?.Invoke();
    }
}
