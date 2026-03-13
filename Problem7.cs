using System;
using System.Collections.Generic;
using System.Text;

namespace C__Assignment2
{
    internal class Problem7
    {
        static void Main()
        {
            double total = 0;
            int product, quantity;

            for (int i = 1; i <= 3; i++)
            {
                Console.Write("Enter product number (1-3): ");
                product = int.Parse(Console.ReadLine());

                Console.Write("Enter quantity: ");
                quantity = int.Parse(Console.ReadLine());

                if (product == 1)
                    total += 22.5 * quantity;
                else if (product == 2)
                    total += 44.5 * quantity;
                else if (product == 3)
                    total += 9.98 * quantity;
            }

            Console.WriteLine("Total Price: " + total);
        }

    }
}
