/*
 * Name: John Tenney
 * Date: July 20, 2026
 * Assignment: SDC220L Project Phase 4 - Exception Handling
 *
 * Description:
 * This class controls the calculator application's user interface.
 * It collects two numbers, handles invalid input and division by zero,
 * displays the division result, and allows the user to continue or quit.
 */

using System;

namespace EmployeeCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            bool continueProgram = true;

            DisplayHeader();
            DisplayWelcomeMessage();

            while (continueProgram)
            {
                decimal firstNumber = GetNumber(
                    "Enter the first number: ");

                decimal secondNumber = GetValidDivisor(
                    calculator,
                    firstNumber);

                decimal result = calculator.Divide(
                    firstNumber,
                    secondNumber);

                Console.WriteLine();
                Console.WriteLine(
                    $"{firstNumber} divided by {secondNumber} = {result:F2}");

                continueProgram = AskToContinue();
            }

            DisplayClosingMessage();
        }

        static void DisplayHeader()
        {
            Console.WriteLine(
                "John Tenney - Project Week 4 - Exception Handling");
            Console.WriteLine(
                "--------------------------------------------------");
        }

        static void DisplayWelcomeMessage()
        {
            Console.WriteLine(
                "Welcome to the division calculator!");

            Console.WriteLine(
                "Enter two numbers, and the program will divide");
            Console.WriteLine(
                "the first number by the second number.");

            Console.WriteLine(
                "The second number cannot be zero.");
            Console.WriteLine();
        }

        static decimal GetNumber(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string? userInput = Console.ReadLine();

                    decimal number = decimal.Parse(
                        userInput ?? string.Empty);

                    return number;
                }
                catch (FormatException)
                {
                    Console.WriteLine(
                        "Invalid input. Please enter a numeric value.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine(
                        "That number is too large or too small.");
                }
            }
        }

        static decimal GetValidDivisor(
            Calculator calculator,
            decimal firstNumber)
        {
            while (true)
            {
                decimal secondNumber = GetNumber(
                    "Enter the second number: ");

                try
                {
                    calculator.Divide(
                        firstNumber,
                        secondNumber);

                    return secondNumber;
                }
                catch (DivideByZeroException exception)
                {
                    Console.WriteLine(exception.Message);
                    Console.WriteLine(
                        "Please enter a different second number.");
                }
            }
        }

        static bool AskToContinue()
        {
            while (true)
            {
                Console.WriteLine();
                Console.Write(
                    "Would you like to perform another division? (Y/N): ");

                string choice = Console.ReadLine()?.Trim().ToUpper()
                    ?? string.Empty;

                if (choice == "Y")
                {
                    Console.WriteLine();
                    return true;
                }

                if (choice == "N")
                {
                    return false;
                }

                Console.WriteLine(
                    "Invalid selection. Please enter Y or N.");
            }
        }

        static void DisplayClosingMessage()
        {
            Console.WriteLine();
            Console.WriteLine(
                "Thank you for using the division calculator!");
        }
    }
}