using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem17
    {
        static void Main()
        {
            string word, reverse = "";

            Console.Write("Enter word: ");
            word = Console.ReadLine();

            for (int i = word.Length - 1; i >= 0; i--)
            {
                reverse += word[i];
            }

            Console.WriteLine("Reverse = " + reverse);
        }
    }
}
