/*
 * Name: John Tenney
 * Date: July 20, 2026
 * Assignment: SDC220L Project Phase 4 - Exception Handling
 *
 * Description:
 * This class contains the mathematical operations used by the
 * calculator application. The Divide method throws an exception
 * when division by zero is attempted.
 */

using System;

namespace EmployeeCalculator
{
    internal class Calculator
    {
        public decimal Divide(
            decimal firstNumber,
            decimal secondNumber)
        {
            if (secondNumber == 0)
            {
                throw new DivideByZeroException(
                    "Division by zero is not allowed.");
            }

            return firstNumber / secondNumber;
        }
    }
}