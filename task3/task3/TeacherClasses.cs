using System;

namespace Task3
{
    // BASE CLASS
    class Teacher
    {
        public string Name { get; set; }

        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English.");
        }

        // Cannot be overridden
        public void SalaryInfo()
        {
            Console.WriteLine("Salary info cannot be overridden.");
        }
    }

    // CHILD CLASS 1
    class NepaliTeacher : Teacher
    {
        public override void Teaching()
        {
            Console.WriteLine("Nepali Teacher teaches in Nepali.");
        }
    }

    // CHILD CLASS 2
    class EnglishTeacher : Teacher
    {
        
    }
}
