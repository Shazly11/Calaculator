using System;

class Calculator
{
    static void Main()
    {
        Console.WriteLine("Welcome to Calculator!\n");

        while (true)
        {
            Console.WriteLine("\nChoose an Option:");
            Console.WriteLine("1. Addition" +
                "\n2. Subtraction" +
                "\n3. Multiplication" +
                "\n4. Division" +
                "\n5. Modulus" +
                "\n6. Exit");

            Console.Write("\nEnter your choice (1-6): ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 6)
            {
                Console.WriteLine("Exiting the calculator Goodbye!");
                break;
            }

            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());

            double result = 0;

            switch (choice)
            {
                case 1: result = Add(num1, num2); break;
                case 2: result = Subtract(num1, num2); break;
                case 3: result = Multiply(num1, num2); break;
                case 4: result = Divide(num1, num2); break;
                case 5: result = Modulus(num1, num2); break;
                default:
                    Console.WriteLine("Invalid choice Please select a valid option.");
                    continue;
            }

            Console.WriteLine($"Result: {result}");
            Console.WriteLine("-----------------------------------");

        }
    }

    static double Add(double a, double b) => a + b;
    static double Subtract(double a, double b) => a - b;
    static double Multiply(double a, double b) => a * b;
    static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: Division by zero is not allowed.");
            return double.NaN;
        }
        return a / b;
    }
    static double Modulus(double a, double b) => a % b;
}
