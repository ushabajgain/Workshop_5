namespace Workshop_5;

internal class Car:Vehicle
{
    public Car(string brand, int speed, int seats) : base(brand, speed)
    {
        seats = seats;
    }

    public int seats {get; set;}

    public override void DisplayInfo()
    {
        base.DisplayInfo(); 
        Console.WriteLine($"Seats: {seats}");
    }
}