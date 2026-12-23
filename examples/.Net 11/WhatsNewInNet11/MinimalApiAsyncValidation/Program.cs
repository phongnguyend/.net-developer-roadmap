using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();
var app = builder.Build();

app.MapPost("/dispatch", (DispatchRequest request) => Results.Ok(request));
app.Run();

public record DispatchRequest([property: Required, OpenDock] string Dock);

#if NET10_0
public sealed class OpenDockAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not string dock || string.IsNullOrWhiteSpace(dock))
            return ValidationResult.Success; // Required handles missing values.

        // .NET 10 validates synchronously, so the request thread waits for the file read.
        var file = Path.Combine(AppContext.BaseDirectory, "docks.json");
        using var stream = File.OpenRead(file);
        var openDocks = System.Text.Json.JsonSerializer.Deserialize<string[]>(stream);

        return openDocks?.Contains(dock, StringComparer.OrdinalIgnoreCase) == true
            ? ValidationResult.Success
            : new ValidationResult($"Dock {dock} is closed.");
    }
}
#else
public sealed class OpenDockAttribute : AsyncValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context)
        => throw new InvalidOperationException("Dock validation requires asynchronous I/O.");

    protected override async Task<ValidationResult?> IsValidAsync(
        object? value, ValidationContext context, CancellationToken cancellationToken)
    {
        if (value is not string dock || string.IsNullOrWhiteSpace(dock))
            return ValidationResult.Success; // Required handles missing values.

        var file = Path.Combine(AppContext.BaseDirectory, "docks.json");
        await using var stream = File.OpenRead(file);
        var openDocks = await System.Text.Json.JsonSerializer.DeserializeAsync<string[]>(
            stream, cancellationToken: cancellationToken);

        return openDocks?.Contains(dock, StringComparer.OrdinalIgnoreCase) == true
            ? ValidationResult.Success
            : new ValidationResult($"Dock {dock} is closed.");
    }
}
#endif
