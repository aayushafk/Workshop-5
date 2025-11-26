using System;

public class Vehicle
{
    public string Brand { get; set; } = "";   // Default value added
    public int Speed { get; set; }

    public void Start()
    {
        Console.WriteLine($"{Brand} is starting...");
    }

    public void Stop()
    {
        Console.WriteLine($"{Brand} is stopping...");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Speed: {Speed} km/h");
    }
}

public class Car : Vehicle
{
    public int Seats { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Seats: {Seats}");
    }
}

public class Motorcycle : Vehicle
{
    public bool HasCarrier { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has Carrier: {HasCarrier}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create Car object
        Car car = new Car()
        {
            Brand = "Toyota",
            Speed = 180,
            Seats = 5
        };

        // Create Motorcycle object
        Motorcycle bike = new Motorcycle()
        {
            Brand = "Honda",
            Speed = 120,
            HasCarrier = true
        };

        Console.WriteLine("=== Car Info ===");
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        Console.WriteLine("=== Motorcycle Info ===");
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();

        Console.ReadLine();
    }
}
