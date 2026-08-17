// <copyright file="Program.cs" company="McNeight.MathM Contributors">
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

#if NET6_0_OR_GREATER

namespace McNeight.MathM.Benchmarks
{
    using System;

    using BenchmarkDotNet.Attributes;
    using BenchmarkDotNet.Running;

    using McNeight;

    /// <summary>
    /// Performance benchmarks for the MathM high-precision decimal mathematics library.
    /// 
    /// These benchmarks measure:
    /// 1. Execution time (milliseconds per operation)
    /// 2. Allocations (bytes allocated per operation)
    /// 3. Throughput (operations per second)
    /// 
    /// This benchmark suite is only compiled for .NET 6.0 and later,
    /// where BenchmarkDotNet has optimal support and performance overhead is minimized.
    /// 
    /// To run these benchmarks:
    ///   dotnet run --configuration Release -- [filter]
    /// 
    /// Example filters:
    ///   "MathM.Benchmarks.BasicOperationsBenchmarks" - Run only basic operations
    ///   "*Sin*" - Run all benchmarks with Sin in the name
    /// </summary>
    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 5, iterationCount: 10)]
    [RankColumn]
    public class BasicOperationsBenchmarks
    {
        [Benchmark(Description = "Abs")]
        public decimal Abs_Benchmark()
        {
            return MathM.Abs(-123.456789m);
        }

        [Benchmark(Description = "Max")]
        public decimal Max_Benchmark()
        {
            return MathM.Max(100.5m, 200.3m);
        }

        [Benchmark(Description = "Min")]
        public decimal Min_Benchmark()
        {
            return MathM.Min(100.5m, 200.3m);
        }

        [Benchmark(Description = "Sign")]
        public int Sign_Benchmark()
        {
            return MathM.Sign(-42.7m);
        }

        [Benchmark(Description = "Clamp")]
        public decimal Clamp_Benchmark()
        {
            return MathM.Clamp(150m, 100m, 200m);
        }

        [Benchmark(Description = "Sqrt(4)")]
        public decimal Sqrt_PerfectSquare_Benchmark()
        {
            return MathM.Sqrt(4m);
        }

        [Benchmark(Description = "Sqrt(2) - Irrational")]
        public decimal Sqrt_Irrational_Benchmark()
        {
            return MathM.Sqrt(2m);
        }

        [Benchmark(Description = "Sqrt(Large)")]
        public decimal Sqrt_Large_Benchmark()
        {
            return MathM.Sqrt(1000000m);
        }

        [Benchmark(Description = "Pow(2, 10)")]
        public decimal Pow_Integer_Exponent_Benchmark()
        {
            return MathM.Pow(2m, 10);
        }

        [Benchmark(Description = "Pow(2, -5)")]
        public decimal Pow_Negative_Exponent_Benchmark()
        {
            return MathM.Pow(2m, -5);
        }

        [Benchmark(Description = "Reciprocal")]
        public decimal Reciprocal_Benchmark()
        {
            return MathM.Reciprocal(3.14159m);
        }

        [Benchmark(Description = "Hypot(3, 4)")]
        public decimal Hypot_Benchmark()
        {
            return MathM.Hypot(3m, 4m);
        }

        [Benchmark(Description = "Round(decimal places)")]
        public decimal Round_Benchmark()
        {
            return MathM.Round(3.14159265358979323846m, 5);
        }

        [Benchmark(Description = "Floor")]
        public decimal Floor_Benchmark()
        {
            return MathM.Floor(3.7m);
        }

        [Benchmark(Description = "Ceiling")]
        public decimal Ceiling_Benchmark()
        {
            return MathM.Ceiling(3.2m);
        }

        [Benchmark(Description = "Truncate")]
        public decimal Truncate_Benchmark()
        {
            return MathM.Truncate(3.9999m);
        }
    }

    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 5, iterationCount: 10)]
    [RankColumn]
    public class TrigonometricBenchmarks
    {
        private decimal _smallAngle = 0.1m;
        private decimal _mediumAngle = 1m;
        private decimal _largeAngle = 10m;

        [Benchmark(Description = "Sin(0.1)")]
        public decimal Sin_SmallAngle_Benchmark()
        {
            return MathM.Sin(_smallAngle);
        }

        [Benchmark(Description = "Sin(1.0)")]
        public decimal Sin_MediumAngle_Benchmark()
        {
            return MathM.Sin(_mediumAngle);
        }

        [Benchmark(Description = "Sin(10)")]
        public decimal Sin_LargeAngle_Benchmark()
        {
            return MathM.Sin(_largeAngle);
        }

        [Benchmark(Description = "Cos(0.1)")]
        public decimal Cos_SmallAngle_Benchmark()
        {
            return MathM.Cos(_smallAngle);
        }

        [Benchmark(Description = "Cos(1.0)")]
        public decimal Cos_MediumAngle_Benchmark()
        {
            return MathM.Cos(_mediumAngle);
        }

        [Benchmark(Description = "Tan(π/4)")]
        public decimal Tan_QuarterPi_Benchmark()
        {
            return MathM.Tan(MathM.PI / 4m);
        }

        [Benchmark(Description = "Asin(0.5)")]
        public decimal Asin_Benchmark()
        {
            return MathM.Asin(0.5m);
        }

        [Benchmark(Description = "Acos(0.5)")]
        public decimal Acos_Benchmark()
        {
            return MathM.Acos(0.5m);
        }

        [Benchmark(Description = "Atan(1)")]
        public decimal Atan_Benchmark()
        {
            return MathM.Atan(1m);
        }

        [Benchmark(Description = "Atan(100) - Large")]
        public decimal Atan_Large_Benchmark()
        {
            return MathM.Atan(100m);
        }

        [Benchmark(Description = "Trig Identity: sin²+cos²")]
        public decimal TrigIdentity_Benchmark()
        {
            decimal sin = MathM.Sin(0.7m);
            decimal cos = MathM.Cos(0.7m);
            return sin * sin + cos * cos;
        }
    }

    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 5, iterationCount: 10)]
    [RankColumn]
    public class LogarithmicBenchmarks
    {
        [Benchmark(Description = "Ln(1)")]
        public decimal Ln_One_Benchmark()
        {
            return MathM.Ln(1m);
        }

        [Benchmark(Description = "Ln(e)")]
        public decimal Ln_E_Benchmark()
        {
            return MathM.Ln(MathM.E);
        }

        [Benchmark(Description = "Ln(2)")]
        public decimal Ln_Two_Benchmark()
        {
            return MathM.Ln(2m);
        }

        [Benchmark(Description = "Ln(10)")]
        public decimal Ln_Ten_Benchmark()
        {
            return MathM.Ln(10m);
        }

        [Benchmark(Description = "Ln(1000)")]
        public decimal Ln_Large_Benchmark()
        {
            return MathM.Ln(1000m);
        }

        [Benchmark(Description = "Log10(100)")]
        public decimal Log10_Benchmark()
        {
            return MathM.Log10(100m);
        }

        [Benchmark(Description = "Log(8, 2)")]
        public decimal Log_ArbitraryBase_Benchmark()
        {
            return MathM.Log(8m, 2m);
        }

        [Benchmark(Description = "Exp(0)")]
        public decimal Exp_Zero_Benchmark()
        {
            return MathM.Exp(0m);
        }

        [Benchmark(Description = "Exp(1)")]
        public decimal Exp_One_Benchmark()
        {
            return MathM.Exp(1m);
        }

        [Benchmark(Description = "Exp(2)")]
        public decimal Exp_Two_Benchmark()
        {
            return MathM.Exp(2m);
        }

        [Benchmark(Description = "Exp(-1)")]
        public decimal Exp_Negative_Benchmark()
        {
            return MathM.Exp(-1m);
        }

        [Benchmark(Description = "Pow(2, 10) - Decimal")]
        public decimal Pow_Decimal_Benchmark()
        {
            return MathM.Pow(2m, 10m);
        }

        [Benchmark(Description = "Pow(2, 0.5) - Sqrt")]
        public decimal Pow_SquareRoot_Benchmark()
        {
            return MathM.Pow(2m, 0.5m);
        }

        [Benchmark(Description = "Log Product Rule")]
        public decimal Log_ProductRule_Benchmark()
        {
            return MathM.Log10(2m) + MathM.Log10(50m);
        }

        [Benchmark(Description = "Inverse Chain: Ln→Exp")]
        public decimal InverseChain_Benchmark()
        {
            return MathM.Exp(MathM.Ln(2.718m));
        }
    }

    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 5, iterationCount: 10)]
    [RankColumn]
    public class AdvancedFunctionsBenchmarks
    {
        [Benchmark(Description = "Factorial(10)")]
        public decimal Factorial_Benchmark()
        {
            return MathM.Factorial(10);
        }

        [Benchmark(Description = "Factorial(20)")]
        public decimal Factorial_Large_Benchmark()
        {
            return MathM.Factorial(20);
        }

        [Benchmark(Description = "Gamma(1)")]
        public decimal Gamma_One_Benchmark()
        {
            return MathM.Gamma(1m);
        }

        [Benchmark(Description = "Gamma(2)")]
        public decimal Gamma_Two_Benchmark()
        {
            return MathM.Gamma(2m);
        }

        [Benchmark(Description = "Gamma(5)")]
        public decimal Gamma_Five_Benchmark()
        {
            return MathM.Gamma(5m);
        }

        [Benchmark(Description = "Gamma(0.5) - Special")]
        public decimal Gamma_Half_Benchmark()
        {
            return MathM.Gamma(0.5m);
        }

        [Benchmark(Description = "Beta(1, 1)")]
        public decimal Beta_Benchmark()
        {
            return MathM.Beta(1m, 1m);
        }

        [Benchmark(Description = "LogGamma(5)")]
        public decimal LogGamma_Benchmark()
        {
            return MathM.LogGamma(5m);
        }

        [Benchmark(Description = "Erf(0)")]
        public decimal Erf_Zero_Benchmark()
        {
            return MathM.Erf(0m);
        }

        [Benchmark(Description = "Erf(1)")]
        public decimal Erf_One_Benchmark()
        {
            return MathM.Erf(1m);
        }

        [Benchmark(Description = "Erf(0.5)")]
        public decimal Erf_Half_Benchmark()
        {
            return MathM.Erf(0.5m);
        }

        [Benchmark(Description = "Erfc(0.5)")]
        public decimal Erfc_Benchmark()
        {
            return MathM.Erfc(0.5m);
        }
    }

    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 5, iterationCount: 10)]
    [RankColumn]
    public class RoundingBenchmarks
    {
        [Benchmark(Description = "RoundToSignificantDigits(1234.5, 3)")]
        public decimal RoundToSignificantDigits_Benchmark()
        {
            return MathM.RoundToSignificantDigits(1234.5678m, 3);
        }

        [Benchmark(Description = "RoundAwayFromZero(2.5, 0)")]
        public decimal RoundAwayFromZero_Benchmark()
        {
            return MathM.RoundAwayFromZero(2.5m, 0);
        }

        [Benchmark(Description = "RoundTowardZero(2.9, 0)")]
        public decimal RoundTowardZero_Benchmark()
        {
            return MathM.RoundTowardZero(2.9m, 0);
        }

        [Benchmark(Description = "HasFractional(3.7)")]
        public bool HasFractional_Benchmark()
        {
            return MathM.HasFractional(3.7m);
        }

        [Benchmark(Description = "FractionalPart(3.7)")]
        public decimal FractionalPart_Benchmark()
        {
            return MathM.FractionalPart(3.7m);
        }

        [Benchmark(Description = "IntegerPart(3.7)")]
        public decimal IntegerPart_Benchmark()
        {
            return MathM.IntegerPart(3.7m);
        }
    }

    [MemoryDiagnoser]
    [SimpleJob(warmupCount: 10, iterationCount: 20)]
    [RankColumn]
    public class ComplexCalculationsBenchmarks
    {
        /// <summary>
        /// Simulates a realistic scientific calculation:
        /// (e^ln(2) + sqrt(4)) / sin(π/6) - cos(0)
        /// Expected: 7
        /// </summary>
        [Benchmark(Description = "Complex Calculation")]
        public decimal ComplexCalculation_Benchmark()
        {
            decimal expLn2 = MathM.Exp(MathM.Ln(2m));
            decimal sqrt4 = MathM.Sqrt(4m);
            decimal sinPiSix = MathM.Sin(MathM.PI / 6m);
            decimal cos0 = MathM.Cos(0m);

            return (expLn2 + sqrt4) / sinPiSix - cos0;
        }

        /// <summary>
        /// Tests repeated trigonometric composition across multiple angles.
        /// Measures cache locality and function call overhead.
        /// </summary>
        [Benchmark(Description = "Trigonometric Loop (10 iterations)")]
        public decimal TrigonometricLoop_Benchmark()
        {
            decimal result = 0m;
            for (int i = 0; i < 10; i++)
            {
                decimal angle = i * 0.1m;
                result += MathM.Sin(angle) + MathM.Cos(angle);
            }
            return result;
        }

        /// <summary>
        /// Tests logarithmic and exponential function chains.
        /// Measures numerical stability and accumulated rounding.
        /// </summary>
        [Benchmark(Description = "Log/Exp Chain (5 iterations)")]
        public decimal LogExpChain_Benchmark()
        {
            decimal result = 2m;
            for (int i = 0; i < 5; i++)
            {
                result = MathM.Exp(MathM.Ln(result) + 0.1m);
            }
            return result;
        }

        /// <summary>
        /// Tests a realistic mathematical computation:
        /// Computes several Gamma functions and combines them.
        /// </summary>
        [Benchmark(Description = "Gamma Function Chain")]
        public decimal GammaChain_Benchmark()
        {
            decimal g1 = MathM.Gamma(1m);
            decimal g2 = MathM.Gamma(2m);
            decimal g3 = MathM.Gamma(3m);
            decimal g4 = MathM.Gamma(4m);

            return (g1 + g2) * (g3 + g4);
        }

        /// <summary>
        /// Tests inverse trigonometric composition stability.
        /// Measures whether Sin(Asin(x)) ≈ x is maintained accurately.
        /// </summary>
        [Benchmark(Description = "Inverse Trig Composition")]
        public decimal InverseTrigComposition_Benchmark()
        {
            decimal x = 0.7m;
            decimal result = MathM.Sin(MathM.Asin(x));
            return result;
        }

        /// <summary>
        /// Tests the Pythagorean trigonometric identity across multiple angles.
        /// sin²(x) + cos²(x) should equal 1.
        /// </summary>
        [Benchmark(Description = "Pythagorean Identity Verification")]
        public decimal PythagoreanIdentity_Benchmark()
        {
            decimal result = 0m;
            for (int i = 0; i < 10; i++)
            {
                decimal angle = i * 0.314159m;  // Approximate pi/10 increments
                decimal sin = MathM.Sin(angle);
                decimal cos = MathM.Cos(angle);
                result += sin * sin + cos * cos;
            }
            return result / 10m;  // Should be very close to 1
        }
    }

    /// <summary>
    /// Entry point for running benchmarks.
    /// Run with: dotnet run --configuration Release
    /// </summary>
    public static class Program
    {
        public static void Main(string[] args)
        {
            var summary = BenchmarkRunner.Run(typeof(Program).Assembly);
        }
    }
}

#endif
