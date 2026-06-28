using System;

namespace Phase2Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            bool keepRunning = true;

            DisplayHeader();
            DisplayWelcomeMessage();

            while (keepRunning)
            {
                DisplayMenu();
                string choice = GetUserChoice();

                switch (choice)
                {
                    case "1":
                        PerformAddition(calculator);
                        break;

                    case "2":
                        PerformSubtraction(calculator);
                        break;

                    case "3":
                        PerformMultiplication(calculator);
                        break;

                    case "4":
                        PerformDivision(calculator);
                        break;

                    case "5":
                        keepRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please choose a number from the menu.");
                        break;
                }

                Console.WriteLine();
            }

            DisplayClosingMessage();
        }

        static void DisplayHeader()
        {
            Console.WriteLine("=======================================");
            Console.WriteLine("Project Week 2 - Calculator Application");
            Console.WriteLine("Student Name: John Tenney");
            Console.WriteLine("=======================================");
            Console.WriteLine();
        }

        static void DisplayWelcomeMessage()
        {
            Console.WriteLine("Welcome to the calculator application.");
            Console.WriteLine("Choose an option from the menu to perform a basic math operation.");
            Console.WriteLine("You can add, subtract, multiply, divide, or quit the program.");
            Console.WriteLine();
        }

        static void DisplayMenu()
        {
            Console.WriteLine("Calculator Menu");
            Console.WriteLine("1. Add two numbers");
            Console.WriteLine("2. Subtract two numbers");
            Console.WriteLine("3. Multiply two numbers");
            Console.WriteLine("4. Divide two numbers");
            Console.WriteLine("5. Quit");
            Console.Write("Enter your choice: ");
        }

        static string GetUserChoice()
        {
            return Console.ReadLine()!;
        }

        static decimal GetNumber(string prompt)
        {
            decimal number;
            bool validInput = false;

            do
            {
                Console.Write(prompt);
                string input = Console.ReadLine()!;

                if (decimal.TryParse(input, out number))
                {
                    validInput = true;
                }
                else
                {
                    Console.WriteLine("Invalid number. Please try again.");
                }

            } while (!validInput);

            return number;
        }

        static void PerformAddition(Calculator calculator)
        {
            decimal firstNumber = GetNumber("Enter the first number: ");
            decimal secondNumber = GetNumber("Enter the second number: ");

            decimal result = calculator.Add(firstNumber, secondNumber);

            Console.WriteLine($"Result: {firstNumber} + {secondNumber} = {result:F2}");
        }

        static void PerformSubtraction(Calculator calculator)
        {
            decimal firstNumber = GetNumber("Enter the first number: ");
            decimal secondNumber = GetNumber("Enter the second number: ");

            decimal result = calculator.Subtract(firstNumber, secondNumber);

            Console.WriteLine($"Result: {firstNumber} - {secondNumber} = {result:F2}");
        }

        static void PerformMultiplication(Calculator calculator)
        {
            decimal firstNumber = GetNumber("Enter the first number: ");
            decimal secondNumber = GetNumber("Enter the second number: ");

            decimal result = calculator.Multiply(firstNumber, secondNumber);

            Console.WriteLine($"Result: {firstNumber} * {secondNumber} = {result:F2}");
        }

        static void PerformDivision(Calculator calculator)
        {
            decimal firstNumber = GetNumber("Enter the first number: ");
            decimal secondNumber = GetNumber("Enter the second number: ");

            if (secondNumber == 0)
            {
                Console.WriteLine("Error: Cannot divide by zero.");
            }
            else
            {
                decimal result = calculator.Divide(firstNumber, secondNumber);
                Console.WriteLine($"Result: {firstNumber} / {secondNumber} = {result:F2}");
            }
        }

        static void DisplayClosingMessage()
        {
            Console.WriteLine("Thank you for using the calculator application.");
            Console.WriteLine("Goodbye!");
        }
    }

    class Calculator
    {
        public decimal Add(decimal firstNumber, decimal secondNumber)
        {
            return firstNumber + secondNumber;
        }

        public decimal Subtract(decimal firstNumber, decimal secondNumber)
        {
            return firstNumber - secondNumber;
        }

        public decimal Multiply(decimal firstNumber, decimal secondNumber)
        {
            return firstNumber * secondNumber;
        }

        public decimal Divide(decimal firstNumber, decimal secondNumber)
        {
            return firstNumber / secondNumber;
        }
    }
}