using System;

namespace JohnTenneyCalculatorPhase3
{
    /// <summary>
    /// Runs the user interface for the Week 3 calculator memory project.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Creates the calculator memory object and displays the main menu.
        /// </summary>
        private static void Main()
        {
            CalculatorMemory memory = new CalculatorMemory();
            bool running = true;

            PrintHeading();
            PrintWelcomeMessage();

            while (running)
            {
                DisplayMainMenu();
                int choice = GetIntegerInput("Enter your selection: ");

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        SingleValueMenu(memory);
                        break;

                    case 2:
                        CollectionMenu(memory);
                        break;

                    case 3:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid selection. Please choose 1, 2, or 3.");
                        break;
                }

                Console.WriteLine();
            }

            Console.WriteLine("Thank you for using John's Calculator Memory Application!");
            Console.WriteLine("Have a great day!");
            Console.WriteLine();
            Console.WriteLine($"Program closed: {DateTime.Now:F}");
        }

        /// <summary>
        /// Prints the required project heading and current system date and time.
        /// </summary>
        private static void PrintHeading()
        {
            Console.WriteLine("======================================================");
            Console.WriteLine("Project Week 3 - Arrays and Lists");
            Console.WriteLine("Calculator Memory Application");
            Console.WriteLine("Created by: John Tenney");
            Console.WriteLine($"System date and time: {DateTime.Now:F}");
            Console.WriteLine("======================================================");
            Console.WriteLine();
        }

        /// <summary>
        /// Gives the user basic instructions for using the program.
        /// </summary>
        private static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Calculator Memory Application!");
            Console.WriteLine("This program allows you to store one numeric value");
            Console.WriteLine("or maintain a collection containing up to 10 integers.");
            Console.WriteLine("Select an option from each menu by entering its number.");
            Console.WriteLine();
        }

        /// <summary>
        /// Displays the main application menu.
        /// </summary>
        private static void DisplayMainMenu()
        {
            Console.WriteLine("MAIN MENU");
            Console.WriteLine("1. Single-value memory");
            Console.WriteLine("2. Integer collection memory");
            Console.WriteLine("3. Quit");
        }

        /// <summary>
        /// Controls the menu for the single numeric memory value.
        /// </summary>
        /// <param name="memory">The calculator memory object.</param>
        private static void SingleValueMenu(CalculatorMemory memory)
        {
            bool returnToMainMenu = false;

            while (!returnToMainMenu)
            {
                Console.WriteLine("SINGLE-VALUE MEMORY");
                Console.WriteLine("1. Store a value");
                Console.WriteLine("2. Retrieve the stored value");
                Console.WriteLine("3. Clear the stored value");
                Console.WriteLine("4. Replace the stored value");
                Console.WriteLine("5. Return to the main menu");

                int choice = GetIntegerInput("Enter your selection: ");
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        if (memory.HasSingleValue)
                        {
                            Console.WriteLine(
                                "Memory already contains a value. " +
                                "Use the replace option to change it.");
                        }
                        else
                        {
                            double value = GetDoubleInput(
                                "Enter the numeric value to store: ");

                            memory.StoreSingleValue(value);
                            Console.WriteLine($"{value} was stored in memory.");
                        }

                        break;

                    case 2:
                        if (memory.HasSingleValue)
                        {
                            Console.WriteLine(
                                $"Stored value: {memory.RetrieveSingleValue()}");
                        }
                        else
                        {
                            Console.WriteLine("Single-value memory is empty.");
                        }

                        break;

                    case 3:
                        if (memory.HasSingleValue)
                        {
                            memory.ClearSingleValue();
                            Console.WriteLine("The stored value was cleared.");
                        }
                        else
                        {
                            Console.WriteLine("Single-value memory is already empty.");
                        }

                        break;

                    case 4:
                        if (memory.HasSingleValue)
                        {
                            double replacementValue = GetDoubleInput(
                                "Enter the replacement value: ");

                            memory.ReplaceSingleValue(replacementValue);

                            Console.WriteLine(
                                $"The stored value was replaced with " +
                                $"{replacementValue}.");
                        }
                        else
                        {
                            Console.WriteLine(
                                "No value is currently stored. " +
                                "Use the store option first.");
                        }

                        break;

                    case 5:
                        returnToMainMenu = true;
                        break;

                    default:
                        Console.WriteLine(
                            "Invalid selection. Please choose an option from 1 to 5.");
                        break;
                }

                Console.WriteLine();
            }
        }

        /// <summary>
        /// Controls the menu for the integer collection.
        /// </summary>
        /// <param name="memory">The calculator memory object.</param>
        private static void CollectionMenu(CalculatorMemory memory)
        {
            bool returnToMainMenu = false;

            while (!returnToMainMenu)
            {
                Console.WriteLine("INTEGER COLLECTION MEMORY");
                Console.WriteLine("1. Add an integer");
                Console.WriteLine("2. Display all stored integers");
                Console.WriteLine("3. Display the number of stored integers");
                Console.WriteLine("4. Remove an integer");
                Console.WriteLine("5. Calculate the sum");
                Console.WriteLine("6. Calculate the average");
                Console.WriteLine("7. Calculate first value minus last value");
                Console.WriteLine("8. Return to the main menu");

                int choice = GetIntegerInput("Enter your selection: ");
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddInteger(memory);
                        break;

                    case 2:
                        DisplayStoredIntegers(memory);
                        break;

                    case 3:
                        Console.WriteLine(
                            $"Number of values stored: {memory.IntegerCount}");
                        break;

                    case 4:
                        RemoveInteger(memory);
                        break;

                    case 5:
                        if (memory.IntegerCount > 0)
                        {
                            Console.WriteLine(
                                $"Sum of all stored values: " +
                                $"{memory.GetIntegerSum()}");
                        }
                        else
                        {
                            Console.WriteLine("No integers are currently stored.");
                        }

                        break;

                    case 6:
                        if (memory.IntegerCount > 0)
                        {
                            Console.WriteLine(
                                $"Average of all stored values: " +
                                $"{memory.GetIntegerAverage():F2}");
                        }
                        else
                        {
                            Console.WriteLine("No integers are currently stored.");
                        }

                        break;

                    case 7:
                        if (memory.IntegerCount >= 2)
                        {
                            Console.WriteLine(
                                $"First value minus last value: " +
                                $"{memory.GetFirstLastDifference()}");
                        }
                        else
                        {
                            Console.WriteLine(
                                "At least two integers must be stored " +
                                "to calculate the difference.");
                        }

                        break;

                    case 8:
                        returnToMainMenu = true;
                        break;

                    default:
                        Console.WriteLine(
                            "Invalid selection. Please choose an option from 1 to 8.");
                        break;
                }

                Console.WriteLine();
            }
        }

        /// <summary>
        /// Gets and stores an integer if fewer than 10 values are stored.
        /// </summary>
        /// <param name="memory">The calculator memory object.</param>
        private static void AddInteger(CalculatorMemory memory)
        {
            if (memory.IntegerCount >= CalculatorMemory.MaximumIntegers)
            {
                Console.WriteLine(
                    "The collection is full. A maximum of 10 integers may be stored.");
                return;
            }

            int value = GetIntegerInput("Enter an integer to store: ");

            memory.AddInteger(value);

            Console.WriteLine($"{value} was added to the collection.");
            Console.WriteLine(
                $"{memory.IntegerCount} of " +
                $"{CalculatorMemory.MaximumIntegers} spaces are currently used.");
        }

        /// <summary>
        /// Displays all integers and their numbered positions.
        /// </summary>
        /// <param name="memory">The calculator memory object.</param>
        private static void DisplayStoredIntegers(CalculatorMemory memory)
        {
            if (memory.IntegerCount == 0)
            {
                Console.WriteLine("No integers are currently stored.");
                return;
            }

            Console.WriteLine("Stored integers:");

            for (int index = 0; index < memory.IntegerCount; index++)
            {
                Console.WriteLine(
                    $"{index + 1}. {memory.GetIntegerAt(index)}");
            }
        }

        /// <summary>
        /// Allows the user to remove an integer by its displayed position.
        /// </summary>
        /// <param name="memory">The calculator memory object.</param>
        private static void RemoveInteger(CalculatorMemory memory)
        {
            if (memory.IntegerCount == 0)
            {
                Console.WriteLine("No integers are available to remove.");
                return;
            }

            DisplayStoredIntegers(memory);

            int position = GetIntegerInput(
                "Enter the position of the value to remove: ");

            bool valueRemoved = memory.RemoveIntegerAt(position - 1);

            if (valueRemoved)
            {
                Console.WriteLine("The selected integer was removed.");
            }
            else
            {
                Console.WriteLine("That position does not exist.");
            }
        }

        /// <summary>
        /// Repeatedly requests input until the user enters a valid integer.
        /// </summary>
        /// <param name="prompt">The message shown to the user.</param>
        /// <returns>A valid integer entered by the user.</returns>
        private static int GetIntegerInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Invalid input. Please enter a whole number.");
            }
        }

        /// <summary>
        /// Repeatedly requests input until the user enters a valid number.
        /// </summary>
        /// <param name="prompt">The message shown to the user.</param>
        /// <returns>A valid numeric value entered by the user.</returns>
        private static double GetDoubleInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (double.TryParse(input, out double value))
                {
                    return value;
                }

                Console.WriteLine("Invalid input. Please enter a numeric value.");
            }
        }
    }
}
