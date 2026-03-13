using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem12
    {
        static void Main()
        {
            for (int i = 200; i <= 300; i++)
            {
                if (i % 7 == 0)
                    Console.Write(i + " ");
            }
        }
    }
}
