using System;

public class Program
{
    public static void Main()
    {
        // Create store object
        ElectronicsStore store = new ElectronicsStore();

        // Create devices
        Laptop laptop = new Laptop("Dell", 1200);
        Smartphone phone = new Smartphone("Samsung", 999);

        // Add devices to store
        store.AddDevice(laptop);
        store.AddDevice(phone);

        // Show all device details
        store.ShowAllDeviceDetails();

        Console.ReadLine();
    }
}
