using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.Write("Enter the radius of the circle: ");
        double radius = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\nChoose an option:");
        Console.WriteLine("A - Compute Area");
        Console.WriteLine("P - Compute Perimeter");
        Console.WriteLine("X - Exit");

        Console.Write("Your choice: ");
        char choice = Char.ToLower(Console.ReadKey().KeyChar);
        Console.WriteLine();

        if (choice == 'A')
        {
            double area = Math.PI * radius * radius;
            Console.WriteLine($"The area of the circle is {area:F2}");
        }
        else if (choice == 'P')
        {
            double perimeter = 2 * Math.PI * radius;
            Console.WriteLine($"The perimeter (circumference) of the circle is {perimeter:F2}");
        }
        else if (choice == 'X')
        {
            Console.WriteLine("Exiting the program...");
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }
}