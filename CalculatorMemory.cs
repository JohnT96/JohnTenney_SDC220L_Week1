using System;
using System.Collections.Generic;

namespace JohnTenneyCalculatorPhase3
{
    /// <summary>
    /// Manages the single-value memory and integer collection
    /// used by the calculator application.
    /// </summary>
    internal class CalculatorMemory
    {
        /// <summary>
        /// The maximum number of integers allowed in collection memory.
        /// </summary>
        public const int MaximumIntegers = 10;

        private double? singleValue;
        private readonly List<int> integerValues;

        /// <summary>
        /// Initializes empty single-value and collection memory.
        /// </summary>
        public CalculatorMemory()
        {
            singleValue = null;
            integerValues = new List<int>();
        }

        /// <summary>
        /// Gets whether a single numeric value is currently stored.
        /// </summary>
        public bool HasSingleValue
        {
            get { return singleValue.HasValue; }
        }

        /// <summary>
        /// Gets the number of integers currently stored.
        /// </summary>
        public int IntegerCount
        {
            get { return integerValues.Count; }
        }

        /// <summary>
        /// Stores a numeric value in single-value memory.
        /// </summary>
        /// <param name="value">The value to store.</param>
        public void StoreSingleValue(double value)
        {
            singleValue = value;
        }

        /// <summary>
        /// Returns the numeric value currently stored.
        /// </summary>
        /// <returns>The stored numeric value.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when single-value memory is empty.
        /// </exception>
        public double RetrieveSingleValue()
        {
            if (!singleValue.HasValue)
            {
                throw new InvalidOperationException(
                    "Single-value memory is empty.");
            }

            return singleValue.Value;
        }

        /// <summary>
        /// Removes the current value from single-value memory.
        /// </summary>
        public void ClearSingleValue()
        {
            singleValue = null;
        }

        /// <summary>
        /// Replaces the current single-value memory.
        /// </summary>
        /// <param name="value">The replacement value.</param>
        public void ReplaceSingleValue(double value)
        {
            singleValue = value;
        }

        /// <summary>
        /// Adds an integer to collection memory.
        /// </summary>
        /// <param name="value">The integer to add.</param>
        /// <returns>
        /// True when the integer is added; otherwise, false.
        /// </returns>
        public bool AddInteger(int value)
        {
            if (integerValues.Count >= MaximumIntegers)
            {
                return false;
            }

            integerValues.Add(value);
            return true;
        }

        /// <summary>
        /// Gets an integer at a specified zero-based position.
        /// </summary>
        /// <param name="index">The zero-based list position.</param>
        /// <returns>The integer stored at that position.</returns>
        public int GetIntegerAt(int index)
        {
            return integerValues[index];
        }

        /// <summary>
        /// Removes an integer at a specified zero-based position.
        /// </summary>
        /// <param name="index">The zero-based position to remove.</param>
        /// <returns>
        /// True when a value is removed; otherwise, false.
        /// </returns>
        public bool RemoveIntegerAt(int index)
        {
            if (index < 0 || index >= integerValues.Count)
            {
                return false;
            }

            integerValues.RemoveAt(index);
            return true;
        }

        /// <summary>
        /// Calculates the sum of all integers stored in collection memory.
        /// </summary>
        /// <returns>The sum of the stored integers.</returns>
        public int GetIntegerSum()
        {
            int sum = 0;

            foreach (int value in integerValues)
            {
                sum += value;
            }

            return sum;
        }

        /// <summary>
        /// Calculates the average of all integers stored in collection memory.
        /// </summary>
        /// <returns>The average of the stored integers.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when collection memory is empty.
        /// </exception>
        public double GetIntegerAverage()
        {
            if (integerValues.Count == 0)
            {
                throw new InvalidOperationException(
                    "Collection memory is empty.");
            }

            return (double)GetIntegerSum() / integerValues.Count;
        }

        /// <summary>
        /// Subtracts the last stored integer from the first stored integer.
        /// </summary>
        /// <returns>The difference between the first and last integers.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when fewer than two integers are stored.
        /// </exception>
        public int GetFirstLastDifference()
        {
            if (integerValues.Count < 2)
            {
                throw new InvalidOperationException(
                    "At least two integers must be stored.");
            }

            int firstValue = integerValues[0];
            int lastValue = integerValues[integerValues.Count - 1];

            return firstValue - lastValue;
        }
    }
}