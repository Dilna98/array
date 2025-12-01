using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace array
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // prime numbers

            int[] arr1 = new int[] { 4, 10, 7,2,9,20,11 };
            int i = 0, n, r, p = 0;
            foreach (var item in arr1)
            {
                p = 0;
                for (i = 2; i < item; i++)
                {
                    if (item % i == 0)
                    {
                        p = 1;
                    }
                }
                if (p == 0)
                {
                    Console.Write($"{item} ");
                }
            }
        }
    }
}
