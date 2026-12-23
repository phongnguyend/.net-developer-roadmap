using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
{
    ["Shipping:MaxKg"] = "20",
    ["Shipping:Carrier"] = "Override"
}).Build();

var services = new ServiceCollection();
services.AddSingleton(new CarrierLimits(30));
services.AddOptions<ShippingOptions>()
    .Bind(config.GetSection("Shipping"))
    .Validate<WeightValidator>();

using var provider = services.BuildServiceProvider();
try
{
    var options = provider.GetRequiredService<IOptions<ShippingOptions>>().Value;
    Console.WriteLine($"{options.Carrier} accepts up to {options.MaxKg} kg.");
}
catch (OptionsValidationException error)
{
    Console.WriteLine(error.Message);
}

class ShippingOptions
{
    public int MaxKg { get; set; }

    [ConfigurationIgnore]
    public string Carrier { get; set; } = "Local Express";
}

record CarrierLimits(int MaxKg);

class WeightValidator(CarrierLimits limits) : IValidateOptions<ShippingOptions>
{
    public ValidateOptionsResult Validate(string? name, ShippingOptions options)
        => options.MaxKg > 0 && options.MaxKg <= limits.MaxKg
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail($"Weight must be between 1 and {limits.MaxKg} kg.");
}
