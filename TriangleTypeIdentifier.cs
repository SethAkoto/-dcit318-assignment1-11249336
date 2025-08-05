namespace TriangleSystem
{
    using System;

class TriangleTypeIdentifier
{
    static void Main()
    {
        Console.WriteLine("Triangle Type Identifier");
        Console.WriteLine("Enter three side lengths:");
        
      
        Console.Write("Side 1: ");
        string side1Input = Console.ReadLine();
        
        Console.Write("Side 2: ");
        string side2Input = Console.ReadLine();
        
        Console.Write("Side 3: ");
        string side3Input = Console.ReadLine();

        
        if (!double.TryParse(side1Input, out double side1) || 
            !double.TryParse(side2Input, out double side2) || 
            !double.TryParse(side3Input, out double side3))
        {
            Console.WriteLine("Error: All sides must be numbers.");
            return;
        }

        if (side1 <= 0 || side2 <= 0 || side3 <= 0)
        {
            Console.WriteLine("Error: All sides must be positive numbers.");
            return;
        }

        if (side1 + side2 <= side3 || 
            side1 + side3 <= side2 || 
            side2 + side3 <= side1)
        {
            Console.WriteLine("Error: These sides do not form a valid triangle.");
            return;
        }

      
        if (side1 == side2 && side2 == side3)
        {
            Console.WriteLine("This is an equilateral triangle.");
        }
        else if (side1 == side2 || side1 == side3 || side2 == side3)
        {
            Console.WriteLine("This is an isosceles triangle.");
        }
        else
        {
            Console.WriteLine("This is a scalene triangle.");
        }
    }
}
}