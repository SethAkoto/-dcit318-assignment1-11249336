using System;

class Program
{
    static void Main()
    {
      
        Console.WriteLine("Enter your grade (0-100):");
        string input = Console.ReadLine(); 

        if (int.TryParse(input, out int grade))
        {
         
            string letterGrade = grade switch
            {
                >= 90 => "A",
                >= 80 => "B",
                >= 70 => "C",
                >= 60 => "D",
                _     => "F" 
            };

            Console.WriteLine($"Your letter grade is: {letterGrade}");
        }
        else
        {
            Console.WriteLine("Oops! Please enter a number (0-100).");
        }
    }
}

