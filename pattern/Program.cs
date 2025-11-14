using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i, j, n;
            Console.WriteLine("Enter a number : ");
            n= Convert.ToInt32(Console.ReadLine());
            /*  for (i = 1; i < n; i++)
              {
                  for (j = 1; j<=i; j++)
                  {
                      Console.Write(j);
                  }
                  Console.WriteLine();
              }*/
            i = 1;
            while (i < n)
            {
                j = 1;
                while (j <= i)
                {
                    Console.Write(j);
                    j++;
                }
                i++;
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}
