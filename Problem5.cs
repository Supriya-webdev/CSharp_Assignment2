using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem5
    {
        static void Main()
        {
            int n, num, even = 0, odd = 0;

            Console.Write("How many numbers: ");
            n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.Write("Enter number: ");
                num = int.Parse(Console.ReadLine());

                if (num % 2 == 0)
                    even++;
                else
                    odd++;
            }

            Console.WriteLine("Even numbers: " + even);
            Console.WriteLine("Odd numbers: " + odd);
        }
    }
}
