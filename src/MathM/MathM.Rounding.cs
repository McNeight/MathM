// <copyright file="MathM.Rounding.cs" company="McNeight.MathM Contributors">
// The MIT License (MIT)
//
// Copyright © 2015-2019 Nathan P Jones.
// Copyright © 2019-2026 Neil McNeight.
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
// </copyright>

namespace McNeight
{
    using System;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Rounding strategies and precision control for System.Decimal.
    /// Provides multiple rounding modes and precision adjustment methods.
    /// </summary>
    public static partial class MathM
    {
        /// <summary>
        /// Rounds a decimal value to a specified number of significant digits.
        /// 
        /// Algorithm: Determines the position of the most significant digit,
        /// then rounds to the specified number of digits from that position.
        /// For example, RoundToSignificantDigits(1234.5678, 4) = 1235.
        /// 
        /// Precision: The result has the specified number of significant digits.
        /// Trailing zeros are not preserved in decimal representation.
        /// </summary>
        /// <param name="m">The value to round.</param>
        /// <param name="digits">The number of significant digits to preserve (1-28).</param>
        /// <returns>The value rounded to the specified number of significant digits.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - O(1) operation: logarithm computation + rounding
        /// - No iteration or allocation
        /// 
        /// Examples:
        /// - RoundToSignificantDigits(1234.5678, 4) = 1235
        /// - RoundToSignificantDigits(0.001234, 3) = 0.00123
        /// - RoundToSignificantDigits(123456, 3) = 123000
        /// - RoundToSignificantDigits(1.999, 2) = 2
        /// 
        /// Edge Cases:
        /// - RoundToSignificantDigits(0, n) = 0 for any n
        /// - RoundToSignificantDigits(x, 0) is undefined; digits must be >= 1
        /// - RoundToSignificantDigits(x, 1) rounds to single leading digit
        /// </remarks>
        public static decimal RoundToSignificantDigits(decimal m, int digits)
        {
            // Step 1: Handle zero case
            if (m == 0)
            {
                return 0m;
            }

            // Step 2: Handle negative values by working with magnitude
            decimal absMValue = Abs(m);
            int sign = m < 0 ? -1 : 1;

            // Step 3: Find the order of magnitude
            // For value x, order of magnitude is floor(log10(|x|))
            decimal log10Value = Log10(absMValue);
            int orderOfMagnitude = (int)Floor(log10Value);

            // Step 4: Compute the scale factor to shift significant digits to integer positions
            // For n significant digits starting at position 10^k, round at 10^(k - n + 1)
            int decimalPlaces = digits - orderOfMagnitude - 1;

            // Step 5: Round to the computed decimal places
            decimal rounded = Round(absMValue, decimalPlaces);

            // Step 6: Apply original sign
            return sign * rounded;
        }

        /// <summary>
        /// Rounds away from zero to a specified number of decimal places.
        /// Unlike standard rounding, this always moves away from zero at the midpoint.
        /// 
        /// Algorithm: Adds or subtracts 0.5 (scaled to the desired precision) before truncating.
        /// This ensures that ties round away from zero rather than using banker's rounding.
        /// 
        /// Precision: The result has the specified scale (decimal places).
        /// </summary>
        /// <param name="m">The value to round.</param>
        /// <param name="decimals">The number of decimal places to round to (0-28).</param>
        /// <returns>The value rounded away from zero to the specified decimal places.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - O(1) operation: scaling + addition/subtraction + truncation
        /// 
        /// Examples:
        /// - RoundAwayFromZero(2.5, 0) = 3
        /// - RoundAwayFromZero(-2.5, 0) = -3
        /// - RoundAwayFromZero(1.235, 2) = 1.24
        /// - RoundAwayFromZero(-1.235, 2) = -1.24
        /// 
        /// Comparison to Round:
        /// - Round(2.5, 0) = 2 (banker's rounding, round to even)
        /// - RoundAwayFromZero(2.5, 0) = 3 (traditional rounding)
        /// </remarks>
        public static decimal RoundAwayFromZero(decimal m, int decimals)
        {
            // Step 1: Use system rounding with AwayFromZero mode
            return Round(m, decimals, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Rounds toward zero (truncates) to a specified number of decimal places.
        /// 
        /// Algorithm: Multiplies by 10^decimals, truncates to integer, then divides back.
        /// This method removes all digits beyond the specified precision without rounding.
        /// 
        /// Precision: The result has the specified scale.
        /// </summary>
        /// <param name="m">The value to round.</param>
        /// <param name="decimals">The number of decimal places to preserve (0-28).</param>
        /// <returns>The value truncated toward zero to the specified decimal places.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - O(1) operation: multiplication + truncation + division
        /// 
        /// Examples:
        /// - RoundTowardZero(2.7, 0) = 2
        /// - RoundTowardZero(-2.7, 0) = -2
        /// - RoundTowardZero(1.239, 2) = 1.23
        /// - RoundTowardZero(-1.239, 2) = -1.23
        /// 
        /// Comparison to Truncate:
        /// - Truncate(1.999) removes all decimals
        /// - RoundTowardZero(1.999, 2) removes decimals beyond 2 places
        /// </remarks>
        public static decimal RoundTowardZero(decimal m, int decimals)
        {
            // Step 1: Handle negative values
            decimal absMValue = Abs(m);
            int sign = m < 0 ? -1 : 1;

            // Step 2: Scale by 10^decimals to shift decimal places to integer position
            decimal scaleFactor = Pow(10m, decimals);
            decimal scaled = absMValue * scaleFactor;

            // Step 3: Truncate to integer
            decimal truncated = Truncate(scaled);

            // Step 4: Scale back and apply original sign
            decimal result = truncated / scaleFactor;
            return sign * result;
        }

        /// <summary>
        /// Adjusts the precision (scale) of a decimal value, padding or trimming decimal places.
        /// 
        /// Algorithm: If the desired scale is less than the current scale, rounds to the
        /// specified scale. If greater, the value is returned unchanged (decimal representation
        /// can have trailing zeros, but they may not be preserved in all contexts).
        /// 
        /// Precision: The result has approximately the specified scale.
        /// </summary>
        /// <param name="m">The value to adjust.</param>
        /// <param name="scale">The desired number of decimal places (0-28).</param>
        /// <returns>The value adjusted to the specified scale.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - O(1) operation
        /// 
        /// Examples:
        /// - SetScale(1.2, 3) = 1.200 (conceptually; representation may vary)
        /// - SetScale(1.235, 2) = 1.24 (rounded to 2 decimal places)
        /// - SetScale(1.2, 1) = 1.2
        /// </remarks>
        public static decimal SetScale(decimal m, int scale)
        {
            return Round(m, scale);
        }

        /// <summary>
        /// Tests whether a decimal value has a fractional part.
        /// 
        /// Algorithm: Compares the value against its truncated integer part.
        /// If they differ, a fractional component exists.
        /// 
        /// Precision: Returns exact boolean result.
        /// </summary>
        /// <param name="m">The value to test.</param>
        /// <returns>True if m has a fractional part; false if m is an integer.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - O(1) operation: truncation + comparison
        /// 
        /// Examples:
        /// - HasFractional(1.5) = true
        /// - HasFractional(2.0) = false
        /// - HasFractional(-3.7) = true
        /// - HasFractional(0) = false
        /// </remarks>
#if !NET20 && !NET35 && !NET40
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#endif
        public static bool HasFractional(decimal m)
        {
            return m != Truncate(m);
        }

        /// <summary>
        /// Extracts the fractional part of a decimal value.
        /// 
        /// Algorithm: Subtracts the truncated integer part from the original value.
        /// Result = m - Truncate(m); always in range [0, 1) for positive m.
        /// 
        /// Precision: Maintains full decimal precision of the fractional component.
        /// </summary>
        /// <param name="m">The value.</param>
        /// <returns>The fractional part, in range [0, 1) for positive m, or (-1, 0] for negative m.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - O(1) operation: truncation + subtraction
        /// 
        /// Examples:
        /// - FractionalPart(1.23) = 0.23
        /// - FractionalPart(-1.23) = -0.23
        /// - FractionalPart(5.0) = 0
        /// - FractionalPart(0.5) = 0.5
        /// </remarks>
#if !NET20 && !NET35 && !NET40
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#endif
        public static decimal FractionalPart(decimal m)
        {
            return m - Truncate(m);
        }

        /// <summary>
        /// Extracts the integer part of a decimal value.
        /// 
        /// Algorithm: Equivalent to <see cref="Truncate"/>.
        /// Removes all fractional digits, returning only the integer component.
        /// 
        /// Precision: Returns an integer as a decimal value.
        /// </summary>
        /// <param name="m">The value.</param>
        /// <returns>The integer part (toward zero).</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - O(1) operation via System.Decimal.Truncate
        /// 
        /// Examples:
        /// - IntegerPart(1.99) = 1
        /// - IntegerPart(-1.99) = -1
        /// - IntegerPart(5.0) = 5
        /// </remarks>
#if !NET20 && !NET35 && !NET40
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#endif
        public static decimal IntegerPart(decimal m)
        {
            return Truncate(m);
        }
    }
}
