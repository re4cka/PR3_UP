using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int a = 0;
            int b = 0;
            int c = 0;
            Console.WriteLine("Введите первое число:");
            a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите второе число:");
            b = Convert.ToInt32(Console.ReadLine());
            c = a + b;
            Console.Write("сумма:");
            Console.WriteLine(c);

            Console.Write("разница:");
            Console.WriteLine(a-b);

            Console.Write("Произведение:");
            Console.WriteLine(a * b);

            Console.ReadKey();
        }
    }
}
