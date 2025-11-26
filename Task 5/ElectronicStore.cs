using System;
using System.Collections.Generic;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to store.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Remove(device))
            Console.WriteLine($"{device.Brand} removed from store.");
        else
            Console.WriteLine("Device not found in store.");
    }

    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n=== All Device Details ===");

        foreach (var device in devices)
        {
            device.ShowInfo();

            // Downcasting for child-specific methods
            if (device is Laptop l)
                l.TurnOnBattery();

            if (device is Smartphone s)
                s.EnableCamera();

            Console.WriteLine();
        }
    }
}
