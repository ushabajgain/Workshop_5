namespace Workshop_5;

public class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }
    
    public void start()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed}");
    }

    public void stop()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed}");
    }
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed}");
    }

    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }
}