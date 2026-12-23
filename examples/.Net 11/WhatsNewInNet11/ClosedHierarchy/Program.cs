Shipment[] shipments = [new Packed(42), new InTransit(43, "B"), new Delivered(44, "Alex")];

foreach (var shipment in shipments)
{
    var status = shipment switch
    {
        Packed => "Ready for pickup",
        InTransit transit => $"Left dock {transit.Dock}",
        Delivered delivery => $"Signed by {delivery.Recipient}"
    };

    Console.WriteLine($"{shipment.Id}: {status}");
}

// Direct subclasses must live in this assembly. Add another to test the switch.
public closed record Shipment(int Id);

public sealed record Packed(int Id) : Shipment(Id);

public sealed record InTransit(int Id, string Dock) : Shipment(Id);

public sealed record Delivered(int Id, string Recipient) : Shipment(Id);
