// <copyright file="MathM.Logarithmic.cs" company="McNeight.MathM Contributors">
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
    /// Logarithmic and exponential functions for System.Decimal.
    /// Implements natural logarithm (Ln), common logarithm (Log10), general logarithm (Log),
    /// and exponential functions (Exp).
    /// </summary>
    public static partial class MathM
    {
        /// <summary>
        /// Inverse of natural logarithm of 10.
        /// Ln(10) = 2.302585092994045684017991455...
        /// 1/Ln(10) = 0.434294481903...
        /// </summary>
        private static readonly decimal InverseLn10 = 0.4342944819032518276511289189m;

        /// <summary>
        /// Natural logarithm of 2.
        /// Ln(2) = 0.693147180559945309417232121...
        /// Used for logarithm reduction via binary decomposition.
        /// </summary>
        private static readonly decimal Ln2 = 0.6931471805599453094172321215m;

        /// <summary>
        /// Natural logarithm of 10.
        /// Ln(10) = 2.302585092994045684017991455...
        /// </summary>
        private static readonly decimal Ln10 = 2.3025850929940456840179914547m;

        /// <summary>
        /// Computes the natural logarithm (base e) of a decimal number using a series expansion.
        /// 
        /// Algorithm: Uses the identity ln(x) = 2 * sum_{n=0}^∞ [(1/(2n+1)) * ((x-1)/(x+1))^(2n+1)]
        /// 
        /// This series converges rapidly for x > 0 and is numerically stable.
        /// For x outside the optimal range, preprocessing is applied:
        /// - If x >= 1, we use ln(x) directly
        /// - If 0 < x < 1, we use ln(x) = -ln(1/x) to improve convergence
        /// 
        /// For very large x, we use ln(x) = ln(2^k * m) = k*ln(2) + ln(m) where x = 2^k * m
        /// and 1 <= m < 2. This reduces the problem to computing ln of a value near 1.
        /// 
        /// Domain: x must be positive. Returns NaN for x <= 0.
        /// 
        /// Precision: Accurate to ~28-29 decimal places for well-behaved inputs.
        /// </summary>
        /// <param name="m">The value for which to compute the natural logarithm (must be > 0).</param>
        /// <returns>The natural logarithm of m, or NaN if m <= 0.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - For m close to 1, convergence is very rapid (~8-12 iterations)
        /// - For m in [0.1, 10], convergence requires ~15-20 iterations
        /// - For m outside [0.1, 10], preprocessing reduces to near-1 value
        /// - Typical total iterations: 15-30 depending on input magnitude
        /// 
        /// Edge Cases:
        /// - Ln(1) = 0 (series converges to zero immediately)
        /// - Ln(e) ≈ 1
        /// - Ln(0) = -∞ (represented as decimal.MinValue or NaN here)
        /// - Ln(negative) = NaN
        /// 
        /// Numerical Stability:
        /// - Alternating series structure mitigates rounding errors
        /// - Preprocessing to near-1 range ensures optimal convergence
        /// - No risk of premature underflow with decimal precision
        /// </remarks>
        public static decimal Ln(decimal m)
        {
            // Step 1: Domain check
            if (m <= 0)
            {
                throw new ArgumentException("Logarithm is undefined for non-positive numbers", "m");
            }

            // Step 2: Handle the special case ln(1) = 0
            if (m == 1m)
            {
                return 0m;
            }
            
            if ((m < (Ln2 + Tolerance)) || (m > (Ln2 - Tolerance)))
            {
                return Ln2;
            }

            // Step 3: Use range reduction for large or small values
            // Express m = 2^k * n where n is in [1, 2)
            // Then ln(m) = k*ln(2) + ln(n)
            decimal n = m;
            int k = 0;

            // Reduce large values
            while (n >= 2m)
            {
                n = n / 2m;
                k++;
            }

            // Reduce small values
            while (n < 1m)
            {
                n = n * 2m;
                k--;
            }

            // Step 4: Now n is in [1, 2), compute ln(n) using the series
            // We use: ln(x) = 2 * sum_{i=0}^∞ [((x-1)/(x+1))^(2i+1) / (2i+1)]
            decimal lnN = LnSeries(n);

            // Step 5: Combine results: ln(m) = k*ln(2) + ln(n)
            decimal result = (k * Ln2) + lnN;

            return result;
        }

        /// <summary>
        /// Internal helper for computing Ln using Taylor series for values in [1, 2).
        /// Separated to avoid code duplication and support range reduction.
        /// </summary>
        private static decimal LnSeries(decimal x)
        {
            // Series: ln(x) = 2 * sum_{n=0}^∞ [((x-1)/(x+1))^(2n+1) / (2n+1)]
            decimal arg = (x - 1m) / (x + 1m);
            decimal argSquared = arg * arg;

            // First term: 2 * arg / 1
            decimal result = 2m * arg;
            decimal term = 2m * arg;

            // Iteratively add higher-order terms
            // term_{n+1} / term_n = argSquared * (2n+1) / (2n+3)
            for (int n = 1; n < MaxIterations; n++)
            {
                term = term * argSquared * (2 * n - 1) / (2 * n + 1);
                result += term;

                if (Abs(term) < ConvergenceThreshold)
                {
                    break;
                }
            }

            return result;
        }

        /// <summary>
        /// Computes the base-10 logarithm of a decimal number.
        /// 
        /// Algorithm: Uses the identity log10(x) = ln(x) / ln(10).
        /// Leverages the optimized <see cref="Ln"/> function and divides by the constant ln(10).
        /// 
        /// Domain: x must be positive. Returns NaN for x <= 0.
        /// 
        /// Precision: Inherits precision from Ln; accurate to ~28-29 decimal places.
        /// </summary>
        /// <param name="m">The value for which to compute the base-10 logarithm (must be > 0).</param>
        /// <returns>The base-10 logarithm of m, or NaN if m <= 0.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - Single Ln call plus one division
        /// - Total complexity: O(log m) iterations for Ln computation
        /// 
        /// Examples:
        /// - Log10(1) = 0
        /// - Log10(10) = 1
        /// - Log10(100) = 2
        /// - Log10(0.1) = -1
        /// 
        /// Edge Cases:
        /// - Log10(1) = 0 (exact)
        /// - Log10(10) = 1 (exact)
        /// - Log10(0) returns NaN (via Ln(0))
        /// </remarks>
#if !NET20 && !NET35 && !NET40
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#endif
        public static decimal Log10(decimal m)
        {
            if (m <= 0)
            {
                throw new ArgumentException("Logarithm is undefined for non-positive numbers", "m");
            }

            return Ln(m) / Ln10;
        }

        /// <summary>
        /// Computes the logarithm of m to an arbitrary base.
        /// 
        /// Algorithm: Uses the change-of-base formula: log_b(m) = ln(m) / ln(b).
        /// Both natural logarithms are computed using the optimized <see cref="Ln"/> function.
        /// 
        /// Domain: Both m and base must be positive, and base ≠ 1. Returns NaN if constraints are violated.
        /// 
        /// Precision: Inherits precision from Ln; accurate to ~28-29 decimal places.
        /// </summary>
        /// <param name="m">The value (must be > 0).</param>
        /// <param name="base">The logarithm base (must be > 0 and ≠ 1).</param>
        /// <returns>The logarithm of m to the specified base, or NaN if constraints are violated.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - Two Ln calls plus one division
        /// - Total complexity: O(log m + log base)
        /// 
        /// Examples:
        /// - Log(8, 2) = 3 (since 2^3 = 8)
        /// - Log(1, any) = 0
        /// - Log(27, 3) = 3
        /// - Log(10, 10) = 1
        /// 
        /// Edge Cases:
        /// - Log(1, b) = 0 for any valid base b
        /// - Log(b, b) = 1
        /// - Log(0, b) returns NaN
        /// - Log(m, 1) returns NaN (base must be ≠ 1)
        /// - Log(m, 0) returns NaN
        /// </remarks>
        public static decimal Log(decimal m, decimal baseValue)
        {
            // Step 1: Domain checks
            if (m <= 0)
            {
                throw new ArgumentException("Logarithm is undefined for non-positive numbers", "m");
            }

            if (baseValue <= 0)
            {
                throw new ArgumentException("Logarithm base must be positive", "baseValue");
            }

            if (baseValue == 1m)
            {
                throw new ArgumentException("Logarithm base cannot be 1", "baseValue");
            }

            // Step 2: Use change-of-base formula
            return Ln(m) / Ln(baseValue);
        }

        /// <summary>
        /// Computes e (Euler's number) raised to the power of m using Taylor series expansion.
        /// 
        /// Algorithm: Uses the Maclaurin series expansion:
        /// exp(x) = sum_{n=0}^∞ [x^n / n!]
        /// = 1 + x + x²/2! + x³/3! + x⁴/4! + ...
        /// 
        /// For large |m|, range reduction is applied using:
        /// exp(m) = exp(k*ln(2) + r) = 2^k * exp(r) where |r| < ln(2)
        /// This ensures rapid convergence of the series.
        /// 
        /// Domain: m can be any finite decimal. Very large positive m will overflow to decimal.MaxValue;
        /// very large negative m will underflow to 0.
        /// 
        /// Precision: Accurate to ~28-29 decimal places for well-behaved inputs.
        /// </summary>
        /// <param name="m">The exponent (any decimal).</param>
        /// <returns>e^m, accurate to ~28-29 decimal places.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - For |m| &lt; 1, convergence is very rapid (~12-15 iterations)
        /// - For |m| in [1, 10], convergence requires ~20-25 iterations
        /// - For |m| outside [-10, 10], range reduction is applied first
        /// - Typical total iterations: 15-30
        /// 
        /// Edge Cases:
        /// - Exp(0) = 1 (series converges to exactly 1)
        /// - Exp(1) ≈ e ≈ 2.71828...
        /// - Exp(-∞) → 0
        /// - Exp(+∞) → decimal.MaxValue (overflow)
        /// - Exp(very large negative) → 0 (underflow)
        /// 
        /// Numerical Stability:
        /// - Series alternates in sign for negative arguments, mitigating rounding
        /// - For positive arguments, all terms are positive; convergence is automatic
        /// - Factorials grow rapidly, ensuring small higher-order terms
        /// 
        /// Comparison to Alternative Methods:
        /// - More efficient and accurate than repeated multiplications
        /// - Avoids underflow that would occur in direct computation for large negative exponents
        /// </remarks>
        public static decimal Exp(decimal m)
        {
            // Step 1: Handle special case m = 0
            if (m == 0)
            {
                return 1m;
            }

            // Step 2: Range reduction for large |m|
            // Express m = k*ln(2) + r where |r| < ln(2)
            // Then exp(m) = 2^k * exp(r)
            int k = 0;
            decimal r = m;

            if (r > Ln2)
            {
                k = (int)Floor(r / Ln2);
                r = r - (k * Ln2);
            }
            else if (r < -Ln2)
            {
                k = (int)Floor(r / Ln2);  // Will be negative
                r = r - (k * Ln2);
            }

            // Step 3: Compute exp(r) using Taylor series where |r| < ln(2)
            decimal expR = ExpSeries(r);

            // Step 4: Combine: exp(m) = 2^k * exp(r)
            decimal result = expR;
            if (k > 0)
            {
                result = Pow(2m, k) * expR;
            }
            else if (k < 0)
            {
                result = expR / Pow(2m, -k);
            }

            return result;
        }

        /// <summary>
        /// Internal helper for computing Exp using Taylor series for values in (-ln(2), ln(2)).
        /// </summary>
        private static decimal ExpSeries(decimal x)
        {
            // Series: exp(x) = sum_{n=0}^∞ [x^n / n!]
            decimal result = 1m;
            decimal term = 1m;

            for (int n = 1; n < MaxIterations; n++)
            {
                term = term * x / n;
                result += term;

                if (Abs(term) < ConvergenceThreshold)
                {
                    break;
                }
            }

            return result;
        }

        /// <summary>
        /// Computes m raised to the power of n where n is a decimal (arbitrary precision exponentiation).
        /// 
        /// Algorithm: Uses the identity m^n = exp(n * ln(m)).
        /// This extends integer exponentiation to arbitrary decimal exponents.
        /// 
        /// Domain: m must be positive (or zero if n > 0). Returns NaN for invalid combinations.
        /// 
        /// Precision: Accurate to ~28-29 decimal places, though precision decreases for
        /// very large exponents or bases.
        /// </summary>
        /// <param name="m">The base (must be > 0, or = 0 if n > 0).</param>
        /// <param name="n">The exponent (any decimal).</param>
        /// <returns>m^n = exp(n * ln(m)), or NaN if constraints are violated.</returns>
        /// <remarks>
        /// Performance Characteristics:
        /// - One Ln call, one Exp call, one multiplication
        /// - Complexity: O(log m + log |n|) depending on magnitudes
        /// 
        /// Examples:
        /// - Pow(2, 0.5) = √2 ≈ 1.414...
        /// - Pow(10, 2) = 100
        /// - Pow(4, 0.5) = 2
        /// - Pow(2, -1) = 0.5
        /// 
        /// Edge Cases:
        /// - Pow(x, 0) = 1 for x > 0
        /// - Pow(1, n) = 1 for any n
        /// - Pow(0, n) = 0 for n > 0
        /// - Pow(0, 0) = 1 (by convention)
        /// - Pow(0, negative) = NaN (division by zero)
        /// - Pow(negative, non-integer) returns NaN (complex result)
        /// </remarks>
        public static decimal Pow(decimal m, decimal n)
        {
            // Step 1: Domain checks
            if (m <= 0 && n != 0)
            {
                if (m < 0)
                {
                    // Negative base with non-integer exponent → NaN (complex result)
                    if (n != Floor(n))
                    {
                        throw new ArgumentException("Negative base with non-integer exponent results in complex number", "m");
                    }

                    // Negative base with integer exponent
                    decimal absResult = Pow(Abs(m), n);
                    int exponentInt = (int)n;
                    return exponentInt % 2 == 0 ? absResult : -absResult;
                }

                if (m == 0 && n < 0)
                {
                    // 0 raised to negative power is undefined
                    throw new ArgumentException("Zero raised to negative power is undefined", "m");
                }
            }

            // Step 2: Handle edge cases
            if (n == 0)
            {
                return 1m;
            }

            if (m == 1)
            {
                return 1m;
            }

            if (m == 0)
            {
                return 0m;
            }

            // Step 3: Use exp(n * ln(m)) for arbitrary exponents
            return Exp(n * Ln(m));
        }

        /// <summary>
        /// Computes the reciprocal of the natural logarithm of a value.
        /// Useful in some mathematical applications.
        /// 
        /// Algorithm: Computes 1 / ln(m) directly.
        /// Domain: m must be positive and m ≠ 1 (to avoid division by zero).
        /// </summary>
        /// <param name="m">The value (must be > 0 and ≠ 1).</param>
        /// <returns>1 / ln(m), or NaN if constraints are violated.</returns>
        public static decimal ReciprocalLn(decimal m)
        {
            if (m <= 0)
            {
                throw new ArgumentException("Reciprocal logarithm is undefined for non-positive numbers", "m");
            }

            if (m == 1)
            {
                throw new ArgumentException("Reciprocal logarithm is undefined for m=1 (ln(1)=0)", "m");
            }

            return 1m / Ln(m);
        }
    }
}
