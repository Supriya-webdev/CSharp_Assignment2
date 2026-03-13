using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem3
    {
        static void Main()
        {
            int num1, num2;

            Console.Write("Enter first number: ");
            num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            num2 = int.Parse(Console.ReadLine());

            for (int i = num1 + 1; i < num2; i++)
            {
                Console.Write(i + " ");
            }
        }

    }
}
