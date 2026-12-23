using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi(options => options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_2);
var app = builder.Build();

app.MapOpenApi();
app.MapGet("/parcels/{id}", (int id) => new Parcel(id, "Packed"));

app.Run();

record Parcel(int Id, string Status);
