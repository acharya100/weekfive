using System;
using System.Reflection;

namespace Task3
{
    class Program
    {
        static void Main(string[] args)
        {
            // METHOD OVERLOADING
            Printer p = new Printer();
            p.Print("Hello World");
            p.Print(10);
            p.Print("Repeat", 3);

            Console.WriteLine();

            // METHOD OVERRIDING
            NepaliTeacher nt = new NepaliTeacher { Name = "Sita" };
            EnglishTeacher et = new EnglishTeacher { Name = "John" };

            nt.Teaching();     
            nt.SalaryInfo();    

            Console.WriteLine();

            et.Teaching();      
            et.SalaryInfo();    
        }
    }
}
