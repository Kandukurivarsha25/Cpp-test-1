using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Greatest_num
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b, c;
            Console.WriteLine("Enter First Number");
            a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Second Number");
            b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Third Number");
            c = Convert.ToInt32(Console.ReadLine());
            if (a > b && a > c)
            {
                Console.WriteLine("Greatest number is:" + a);
            }
            else if (b > c)
            {
                Console.WriteLine("Greatest number is:" + b);
            }
            else
            {
                Console.WriteLine("Greatest number is:" + c);
            }
            Console.ReadLine();
        }
    }
}
