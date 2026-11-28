using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mul_tbl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num, i = 1;
            Console.WriteLine("Enter a Number:");
            num=Convert.ToInt32(Console.ReadLine());
            do
            {
                Console.WriteLine(num + " * " + i + " = " + (num * i));
                i++;
            }
            while (i <= 10);
            Console.WriteLine();
            Console.ReadLine();
        }
    }
}
