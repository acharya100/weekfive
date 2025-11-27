using System;

namespace Task5
{
    class Program
    {
        static void Main(string[] args)
        {
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop = new Laptop("Dell", 10000);
            Smartphone phone = new Smartphone("Samsung", 80000);

            store.AddDevice(laptop);
            store.AddDevice(phone);

            store.ShowAllDeviceDetails();
        }
    }
}
