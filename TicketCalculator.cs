namespace TicketSystem
{
    using System;

class TicketCalculator
{
    static void Main()
    {
  
        Console.WriteLine("Enter your age:");
        string input = Console.ReadLine();

        if (int.TryParse(input, out int age))
        {
            if (age < 0)
            {
                Console.WriteLine("Age can't be negative!");
            }
            else
            {
                int price = (age <= 12 || age >= 65) ? 7 : 10;
                Console.WriteLine($"Your ticket price is: GHC{price}");
            }
        }
        else
        {
            Console.WriteLine("Invalid input! Please enter a number.");
        }
    }
}
}