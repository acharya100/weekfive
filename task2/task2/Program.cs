using System;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car { Brand = "Scorpio", Speed = 80, Seats = 4 };
            Motorcycle bike = new Motorcycle { Brand = "Yamaha", Speed = 90, HasCarrier = true };

            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            bike.Start();
            bike.DisplayInfo();
            bike.Stop();
        }
    }
}
