using System;
using System.Collections.Generic;

namespace Task5
{
    abstract class ElectronicDevice
    {
        private string brand;
        private double price;

        public string Brand
        {
            get => brand;
            set => brand = value;
        }

        public double Price
        {
            get => price;
            set => price = value;
        }

        public ElectronicDevice(string brand, double price)
        {
            Brand = brand;
            Price = price;
        }

        public abstract void ShowInfo();
    }

    class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price) { }

        public void TurnOnBattery()
        {
            Console.WriteLine("Laptop battery turned on.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop Brand: {Brand}, Price: {Price}");
        }
    }

    class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price) { }

        public void EnableCamera()
        {
            Console.WriteLine("Smartphone camera enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone Brand: {Brand}, Price: {Price}");
        }
    }

    class ElectronicsStore
    {
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            devices.Remove(device);
        }

        public void ShowAllDeviceDetails()
        {
            foreach (var device in devices)
            {
                device.ShowInfo();

                if (device is Laptop l)
                    l.TurnOnBattery();

                if (device is Smartphone s)
                    s.EnableCamera();

                Console.WriteLine();
            }
        }
    }
}
