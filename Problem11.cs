using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem11
    {
        static void Main()
        {
            int n;

            Console.Write("Enter number: ");
            n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 20; i++)
            {
                Console.WriteLine(n + " x " + i + " = " + (n * i));
            }
        }
    }
}
