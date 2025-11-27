using System;

namespace Task3
{
    // METHOD OVERLOADING
    class Printer
    {
        public void Print(string message)
        {
            Console.WriteLine("Message: " + message);
        }

        public void Print(int number)
        {
            Console.WriteLine("Number: " + number);
        }

        public void Print(string message, int count)
        {
            Console.WriteLine($"{message} printed {count} times.");
        }
    }
}

