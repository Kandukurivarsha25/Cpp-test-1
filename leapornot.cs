using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace leapornot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int year;
            Console.WriteLine("Enter a year");
            year=Convert.ToInt32(Console.ReadLine());
            if (year % 400 == 0)
            {
                Console.WriteLine("It is a Leap year");
            }
            else if (year % 100 == 0)
            {
                Console.WriteLine("It is not a Leap year");
            }
            else if(year % 4 == 0)
            {
                Console.WriteLine("It is a Leap Year");
            }
            else
            {
                Console.WriteLine("It is not a Leap year");
            }
            Console.ReadLine();
        }
    }
}
