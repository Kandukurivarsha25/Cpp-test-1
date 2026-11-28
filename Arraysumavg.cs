using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arraysumaverage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = { 10, 20, 30, 40, 50 };
            int sum = 0;
            float avg;
            for (int i = 0; i < a.Length; i++)
            {
                sum = sum + a[i];
            }
            avg = sum / a.Length;
            Console.WriteLine("Sum = " + sum);
            Console.WriteLine("Average = " + avg);
            Console.ReadLine();
        }
    }
}
