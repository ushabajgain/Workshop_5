// See https://aka.ms/new-console-template for more information

using Workshop_5;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("------------------ Task 1 --------------------");
        BankAccount acc = new BankAccount("12345678", 1000);
        Console.WriteLine("Account:" + acc.AccountNumber);
        acc.Deposit(200);
        acc.Withdraw(100);
        Console.WriteLine("Balance: " + acc.Balance);
        
        
        Console.WriteLine("------------------ Task 2 ---------------------");
        Car car = new Car("Toyota", 300,12);
        Motorcycle moto = new Motorcycle("Shakira", 30, true);
        Console.WriteLine("\nCar Info:");
        car.DisplayInfo();
        Console.WriteLine("\nMotorcycle Info:");
        moto.DisplayInfo();
        
        
        Console.WriteLine("-------------------- Task 3-A (Overloading) --------------------");
        Printer printer = new Printer();
        printer.Print("Hello");
        printer.Print(30);
        printer.Print("Repeat",5);
        
        Console.WriteLine("------------------- Task 3-B (Overriding)------------------------");
        NepaliTeacher nt = new NepaliTeacher();
        EnglishTeacher et = new EnglishTeacher();
        nt.Teaching();
        et.Teaching();
        nt.SalaryInfo();
        
        
        Console.WriteLine("------------------- Task 4 ------------------------");
        AbsVehicle avCar = new AbsCar();
        AbsVehicle avBike = new AbsBike();
        avCar.Display();
        avCar.StartEngine();
        avCar.StopEngine();
        avBike.Display();
        avBike.StartEngine();
        avBike.StopEngine();
        
        Console.WriteLine("------------------- Task 5 ------------------------");
        ElectronicsStore store = new ElectronicsStore();
        store.AddDevice(new Laptop("Dell", 1200));
        store.AddDevice(new Smartphone("Samsung", 900));
        store.ShowAllDeviceDetails();
    }
}

