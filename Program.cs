// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main()
    {
        string name = GetValidName();
        int age = GetValidAge();

        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Hello {name}!");
        Console.WriteLine($"You are {age} years old.");
    }

    static string GetValidName()
    {
        while (true)
        {
            Console.WriteLine("Enter your name:");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Name cannot be empty. Please try again.");
                Console.WriteLine("----------------------------------");
                continue;
            }

            if (!input.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                Console.WriteLine("Name should contain only letters and spaces.");
                Console.WriteLine("----------------------------------");
                continue;
            }

            Console.WriteLine("----------------------------------");
            return input;
        }
    }

    static int GetValidAge()
    {
        while (true)
        {
            Console.WriteLine("Enter your age:");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int age))
            {
                Console.WriteLine("Please enter a valid number.");
                Console.WriteLine("----------------------------------");
                continue;
            }

            if (age < 1 || age > 120)
            {
                Console.WriteLine("Age must be between 1 and 120.");
                Console.WriteLine("----------------------------------");
                continue;
            }

            Console.WriteLine("----------------------------------");
            return age;
        }
    }
}
