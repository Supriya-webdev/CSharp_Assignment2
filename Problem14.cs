using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem14
    {
        static void Main()
        {
            int num, min;

            Console.Write("Enter number: ");
            min = int.Parse(Console.ReadLine());

            for (int i = 2; i <= 5; i++)
            {
                Console.Write("Enter number: ");
                num = int.Parse(Console.ReadLine());

                if (num < min)
                    min = num;
            }

            Console.WriteLine("Smallest = " + min);
        }
    }
}
