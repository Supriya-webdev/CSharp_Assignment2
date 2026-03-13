using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem15
    {
        static void Main()
        {
            int[] marks = new int[10];
            int total = 0;

            for (int i = 0; i < 10; i++)
            {
                Console.Write("Enter mark: ");
                marks[i] = int.Parse(Console.ReadLine());
                total += marks[i];
            }

            Console.WriteLine("Total = " + total);
            Console.WriteLine("Average = " + total / 10);

            Console.WriteLine("Minimum = " + marks.Min());
            Console.WriteLine("Maximum = " + marks.Max());

            Array.Sort(marks);

            Console.WriteLine("Ascending:");
            foreach (int m in marks)
                Console.Write(m + " ");

            Console.WriteLine("\nDescending:");
            Array.Reverse(marks);
            foreach (int m in marks)
                Console.Write(m + " ");
        }
    }
}
