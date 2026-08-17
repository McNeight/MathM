// <copyright file="MathM.Constants.cs" company="McNeight.MathM Contributors">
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

    /// <summary>
    /// MathM Constants and Internal Masks
    /// High-precision mathematical constants using System.Decimal
    /// Maximum precision: 28-29 significant decimal digits
    /// OEIS Sequence References: A001113 (E), A000796 (PI), A019692 (Tau).
    /// </summary>
    public static partial class MathM
    {
        /// <summary>
        /// Euler's number (e) - the base of natural logarithms
        /// OEIS A001113: 2.7182818284590452353602874713...
        /// Decimal precision: 28 digits (maximum for System.Decimal)
        /// Error vs. OEIS: &lt; 1e-28
        /// </summary>
        /// <remarks>
        /// According to <see href="https://oeis.org/A001113">The On-Line Encyclopedia of Integer Sequences</see>,
        /// the value of e (also called Euler's number or Napier's constant) to 100 decimal places is
        /// 2.7182818284590452353602874713526624977572470936999595749669676277240766303535475945713821785251664274.
        /// </remarks>
        public static readonly decimal E = 2.7182818284590452353602874714m;

        /// <summary>
        /// Pi (π) - ratio of circle's circumference to diameter
        /// OEIS A000796: 3.1415926535897932384626433832795...
        /// Decimal precision: 28 digits (maximum for System.Decimal)
        /// Error vs. OEIS: &lt; 1e-28
        /// </summary>
        /// <remarks>
        /// According to <see href="https://oeis.org/A000796">The On-Line Encyclopedia of Integer Sequences</see>,
        /// the value of π (also called Archimedes's constant) to 100 decimal places is
        /// 3.1415926535897932384626433832795028841971693993751058209749445923078164062862089986280348253421170679.
        /// </remarks>
        public static readonly decimal PI = 3.1415926535897932384626433833m;

        /// <summary>
        /// Tau (τ) - 2π, the ratio of circle's circumference to radius
        /// OEIS A019692: 6.2831853071795864769252867665590...
        /// Decimal precision: 28 digits (maximum for System.Decimal)
        /// Calculated as: 2 * PI
        /// Error vs. OEIS: &lt; 1e-28
        /// </summary>
        /// <remarks>
        /// According to <see href="https://tauday.com/tau-manifesto">The Tau Manifesto</see>,
        /// the value of τ to 100 decimal places is
        /// 6.2831853071795864769252867665590057683943387987502116419498891846156328125724179972560696506842341359.
        /// </remarks>
        public static readonly decimal Tau = 6.2831853071795864769252867666m;

        /// <summary>
        /// One full rotation in radians (alias for Tau)
        /// </summary>
        public static readonly decimal TwoPi = Tau;

        /// <summary>
        /// Internal: Mask to extract sign bit from decimal's flags component
        /// Decimal layout: [Low:int32][Mid:int32][High:int32][Flags:int32]
        /// Flags: [Reserved:16][Scale:8][Reserved:7][Sign:1]
        /// SignMask targets bit 31 of the Flags int32 (0x80000000u)
        /// </summary>
        internal static readonly uint SignMask = 0x80000000u;

        /// <summary>
        /// Internal: Mask to extract scale bits from decimal's flags component
        /// Scale occupies bits 16-23 (value 0-28 indicates decimal places)
        /// ScaleMask = 0x00FF0000u before shift, 0xFF after shifting right 16 bits
        /// </summary>
        internal static readonly uint ScaleMask = 0xFF0000u;

        /// <summary>
        /// Internal: Bit shift amount to align scale value
        /// Scale bits are at positions 16-23, so shift right by 16 to extract
        /// Usage: (flags &amp; ScaleMask) &gt;&gt; ScaleShift yields scale in range [0, 28]
        /// </summary>
        internal const int ScaleShift = 16;
    }
}
