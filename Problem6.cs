using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem6
    {
        static void Main()
        {
            double f, c;

            Console.Write("Enter temperature in Fahrenheit: ");
            f = double.Parse(Console.ReadLine());

            c = (f - 32) * 5 / 9;

            Console.WriteLine("Temperature in Celsius: " + c);
        }
    }
}
