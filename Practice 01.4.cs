// Online C# Editor for free
// Write, Edit and Run your C# code using C# Online Compiler

using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.Write("Enter your score: ");
        int score = Convert.ToInt32(Console.ReadLine());

        string result = (score >= 50) ? "You've Passed" : "You've Failed";
        Console.WriteLine(result);
    }
}