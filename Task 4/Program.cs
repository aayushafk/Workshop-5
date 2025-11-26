using System;

// Abstract base class
public abstract class Vehicle
{
    // Abstract methods
    public abstract void StartEngine();
    public abstract void StopEngine();

    // Concrete method
    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}

// Derived class Car
public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped.");
    }
}

// Derived class Bike
public class Bike : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stopped.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create objects
        Car car = new Car();
        Bike bike = new Bike();

        Console.WriteLine("=== Car Info ===");
        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        Console.WriteLine("=== Bike Info ===");
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();

        Console.ReadLine();
    }
}
