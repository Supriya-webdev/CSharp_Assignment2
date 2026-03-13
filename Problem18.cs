using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem18
    {
        static void Main()
        {
            string w1, w2;

            Console.Write("Enter first word: ");
            w1 = Console.ReadLine();

            Console.Write("Enter second word: ");
            w2 = Console.ReadLine();

            if (w1 == w2)
                Console.WriteLine("Both words are same");
            else
                Console.WriteLine("Words are different");
        }
    }
}
