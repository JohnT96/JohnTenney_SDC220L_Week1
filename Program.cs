/*
 * SDC220L Week 1 Project
 * User Interactions and I/O
 * Author: John Tenney
 */

Console.WriteLine("John Tenney - SDC220L Week 1 Project: User Interactions and I/O");
Console.WriteLine();

Console.WriteLine("Welcome to the Calculator Project.");
Console.WriteLine("This program demonstrates basic user input and output.");
Console.WriteLine("You will enter two integers and two floating-point values.");
Console.WriteLine();

// Integer section
Console.Write("Enter the first integer: ");
int firstInteger = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the second integer: ");
int secondInteger = Convert.ToInt32(Console.ReadLine());

int integerSum = firstInteger + secondInteger;

Console.WriteLine();
Console.WriteLine($"{firstInteger} + {secondInteger} = {integerSum}");
Console.WriteLine();

// Floating-point section
Console.Write("Enter the first decimal value: ");
double firstDouble = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter the second decimal value: ");
double secondDouble = Convert.ToDouble(Console.ReadLine());

double difference = secondDouble - firstDouble;

Console.WriteLine();
Console.WriteLine($"{secondDouble:F2} - {firstDouble:F2} = {difference:F2}");
Console.WriteLine();

Console.WriteLine("Thank you for using the calculator.");