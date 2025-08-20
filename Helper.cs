using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    internal class Helper
    {
        public static int VaildInputInt(string prompt)
        {
            int number;
            string input;

            do
            {
                Console.WriteLine($"{prompt}");
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out number))
                {
                    Console.WriteLine("Enter a valid number!");
                }
                else
                {
                    return Math.Abs(number);
                }

            } while (true);
        }
        public static string VaildInputString(string prompt)
        {
            string? input;
            do
            {
                Console.WriteLine(prompt);
                input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Enter Invaild Text");
                }
            } while (string.IsNullOrWhiteSpace(input));
            return input;

        }

    }
}
