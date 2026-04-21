using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> grades = new List<int>();

        Console.WriteLine("Enter 5 student grades:");

        for (int i = 0; i < 5; i++)
        {
            int grade;
            while (!int.TryParse(Console.ReadLine(), out grade))
            {
                Console.WriteLine("Invalid input. Enter a number:");
            }

            grades.Add(grade);
        }

        var passed = grades.Where(g => g >= 50);
        var average = grades.Average();
        var highest = grades.Max();

        Console.WriteLine("\n--- Results ---");

        Console.WriteLine("Passed Students:");
        foreach (var g in passed)
        {
            Console.WriteLine(g);
        }

        Console.WriteLine($"Average: {average}");
        Console.WriteLine($"Highest: {highest}");
    }
}