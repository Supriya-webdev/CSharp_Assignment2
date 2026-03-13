using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem4
    {
        static void Main()
        {
            int num;

            Console.Write("Enter a number: ");
            num = int.Parse(Console.ReadLine());

            if (num % 2 == 0)
                Console.WriteLine("Even number");
            else
                Console.WriteLine("Odd number");
        }

    }
}
