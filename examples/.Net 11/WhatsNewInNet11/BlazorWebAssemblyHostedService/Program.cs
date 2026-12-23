using BlazorWebAssemblyHostedService;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

// Blazor starts the service in the browser. The component observes the shared feed.
builder.Services.AddSingleton<ParcelFeed>();
builder.Services.AddHostedService<ScanService>();

await builder.Build().RunAsync();
