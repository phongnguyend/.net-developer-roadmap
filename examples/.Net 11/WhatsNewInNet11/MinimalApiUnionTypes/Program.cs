using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Reserve JSON strings for carrier codes, including codes that look numeric.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);

var app = builder.Build();

app.MapPost("/labels", (Label label) => label switch
{
    int id => Results.Ok($"Internal ID {id}"),
    string code => Results.Ok($"Carrier code {code}")
});

app.Run();

public union Label(int, string);
