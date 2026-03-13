using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem9
    {
        static void Main()
        {
            int n, fact = 1;

            Console.Write("Enter number: ");
            n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                fact = fact * i;
            }

            Console.WriteLine("Factorial = " + fact);
        }
    }
}
