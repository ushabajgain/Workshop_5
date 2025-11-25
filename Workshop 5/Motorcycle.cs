namespace Workshop_5;

internal class Motorcycle: Vehicle
{
    public Motorcycle(string brand, int speed, bool hasCarrier) : base(brand, speed)
    {
        this.hasCarrier = hasCarrier;
    }

    public bool hasCarrier {get; set;}

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Carrier: {hasCarrier}");
    }
}