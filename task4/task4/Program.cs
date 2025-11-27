using System;
using System.Runtime.ConstrainedExecution;

namespace Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            Vehicle car = new Car();
            Vehicle bike = new Bike();

            car.Display();
            car.StartEngine();
            car.StopEngine();

            Console.WriteLine();

            bike.Display();
            bike.StartEngine();
            bike.StopEngine();
        }
    }
}
