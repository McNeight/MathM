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

using System;

namespace MachineEpsilon
{
    /// <summary>
    /// 
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// 
        /// </summary>
        /// <remarks>
        /// https://gist.github.com/AndrewBarfield/2557034
        /// </remarks>
        private static void Main()
        {
            // Print Banner
            Console.WriteLine(
                "\nUNCW - CSC 340 - Scientific Computing\n" +
                "Machine Epsilon Homework\nAndrew M. Barfield\n" +
                DateTime.Now.ToString() +
                "\n\n");

            // Functions that calclulate and print epsilon
            CalculateMachineEpsilonForFloat();
            Console.WriteLine("\n");
            CalculateMachineEpsilonForDouble();
            Console.WriteLine("\n");
            CalculateMachineEpsilonForDecimal();

            // Wait for key press
            Console.Read();
        }

        /// <summary>
        /// 
        /// </summary>
        private static void CalculateMachineEpsilonForFloat()
        {
            Console.WriteLine("Float:");

            var machineEpsilon = 1.0f;
            var x = 0.0f;
            var loopCount = 0;

            do
            {
                machineEpsilon /= 2.0f;
                x = 1.0f + machineEpsilon;
                loopCount++;
                Console.WriteLine("\t" + loopCount.ToString("00") + ") " + machineEpsilon.ToString());
            }
            while (x > 1.0);

            Console.WriteLine("\n\tMantissa Bit Count: " + loopCount);
            Console.WriteLine("\tMachine epsilon for float: " + (2 * machineEpsilon));
        }

        /// <summary>
        /// 
        /// </summary>
        private static void CalculateMachineEpsilonForDouble()
        {
            Console.WriteLine("Double:");

            var machineEpsilon = 1.0;
            var x = 0.0;
            var loopCount = 0;

            do
            {
                machineEpsilon /= 2.0;
                x = 1.0 + machineEpsilon;
                loopCount++;
                Console.WriteLine("\t" + loopCount.ToString("00") + ") " + machineEpsilon.ToString());
            }
            while (x > 1.0);

            Console.WriteLine("\n\tMantissa Bit Count: " + loopCount);
            Console.WriteLine("\tMachine epsilon for double: " + (2 * machineEpsilon));
        }

        /// <summary>
        /// 
        /// </summary>
        private static void CalculateMachineEpsilonForDecimal()
        {
            Console.WriteLine("Decimal:");

            var machineEpsilon = 1.0m;
            var x = 0.0m;
            var loopCount = 0;

            do
            {
                machineEpsilon /= 2.0m;
                x = 1.0m + machineEpsilon;
                loopCount++;
                Console.WriteLine("\t" + loopCount.ToString("00") + ") " + machineEpsilon.ToString());
            }
            while (x > 1.0m);

            Console.WriteLine("\n\tMantissa Bit Count: " + loopCount);
            Console.WriteLine("\tMachine epsilon for decimal: " + (2 * machineEpsilon));
        }
    }
}
