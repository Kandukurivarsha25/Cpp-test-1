using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace count_num
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num, count = 0;
            Console.WriteLine("Enter a number");
            num=Convert.ToInt32(Console.ReadLine());
            do
            {
                num = num / 10;
                count++;
            }
            while (num != 0);
            Console.WriteLine("Number of digits:" + count);
            Console.Read();
        }
    }
}
