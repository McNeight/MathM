// <copyright file="MathM.cs" company="McNeight.MathM Contributors">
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
    /// Provides constants and static methods for trigonometric, logarithmic,
    /// and other common mathematical functions using System.Decimal.
    /// </summary>
    /// <remarks>
    /// The static fields and methods of the <see cref="MathM"/> class
    /// correspond to those of the <c>System.Math</c> class, except that their
    /// parameters are of type <see cref="decimal"/> rather than
    /// <see cref="double"/>, and they return <see cref="decimal"/> rather
    /// than <see cref="double"/> values.
    /// 
    /// Design Philosophy:
    /// - Thread-safe: Entirely static; no instance state
    /// - Precision-focused: All operations maintain maximum decimal precision (28-29 significant digits)
    /// - Cross-version compatible: Compiles seamlessly from .NET Framework 2.0 through .NET 11
    /// - Performance-optimized: Uses efficient algorithms (Taylor series, Newton-Raphson, etc.)
    /// 
    /// Architecture:
    /// The MathM library is organized into logical partial classes:
    /// - MathM.Constants.cs: Mathematical constants (E, PI, TAU) and internal masks
    /// - MathM.Basic.cs: Basic operations (Abs, Min, Max, Round, Sqrt, Pow, Hypot, etc.)
    /// - MathM.Trigonometric.cs: Trig functions (Sin, Cos, Tan, Asin, Acos, Atan)
    /// - MathM.Logarithmic.cs: Logarithmic and exponential functions (Ln, Log10, Log, Exp, Pow)
    /// - MathM.Rounding.cs: Rounding strategies and precision control
    /// - MathM.Advanced.cs: Special functions (Gamma, Beta, Factorial, Erf, Erfc)
    /// 
    /// Usage:
    /// <code>
    /// // Constants
    /// decimal pi = MathM.PI;
    /// decimal e = MathM.E;
    /// 
    /// // Basic operations
    /// decimal abs = MathM.Abs(-3.5m);           // 3.5
    /// decimal max = MathM.Max(2.1m, 3.5m);      // 3.5
    /// decimal sqrt = MathM.Sqrt(16m);           // 4
    /// 
    /// // Trigonometric
    /// decimal sin = MathM.Sin(MathM.PI / 2m);   // 1
    /// decimal cos = MathM.Cos(0m);              // 1
    /// 
    /// // Logarithmic
    /// decimal ln = MathM.Ln(MathM.E);           // 1
    /// decimal log10 = MathM.Log10(100m);        // 2
    /// 
    /// // Advanced
    /// decimal fact = MathM.Factorial(5);        // 120
    /// decimal gamma = MathM.Gamma(0.5m);        // sqrt(π)
    /// </code>
    /// </remarks>
    public static partial class MathM
    {
        /// <summary>
        /// Convergence threshold for Taylor series and iterative algorithms.
        /// Used to determine when successive terms or iterations cease to improve results.
        /// For System.Decimal with ~28-29 digit precision, convergence is achieved
        /// when terms fall below 1e-30 relative to the accumulator.
        /// </summary>
        private const decimal ConvergenceThreshold = 1e-30m;

        /// <summary>
        /// Safety threshold to prevent stack overflow in recursive implementations.
        /// Set to 1000 as an upper bound on meaningful iterations.
        /// </summary>
        private const int MaxIterations = 1000;

        /// <summary>
        /// Convergence threshold for Taylor series expansions.
        /// Used to determine when additional terms cease to improve the result.
        /// For System.Decimal with ~28-29 digit precision, convergence is achieved
        /// when the absolute value of a term falls below 1e-30 relative to the accumulator.
        /// This ensures we extract maximum precision without redundant iterations.
        /// </summary>
        // private const decimal ConvergenceThreshold = 1e-30m;

        /// <summary>
        /// Safety threshold for preventing stack overflow in recursive implementations.
        /// Though our implementations are iterative (preferred for .NET 2.0 compatibility),
        /// this constant remains for potential future optimization paths or validation checks.
        /// Set to 1000 as an upper bound on meaningful iterations.
        /// </summary>
        // private const int MaxIterations = 1000;
    }
}
