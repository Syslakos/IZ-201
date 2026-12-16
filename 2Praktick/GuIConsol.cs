using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2Praktick
{
    public class GuIConsol
    {
        HMath _element = new HMath();

        public void NoStoppedProgramm()
        {
            while (true)
            {
                Console.WriteLine("Введите: exit,max,min,sum,factorial: ");
                var input = Console.ReadLine();
                double[] numbers = null;
                if (input == "exit")
                {
                    break;
                }

                if (input == "max" || input == "min" || input == "sum")
                {
                    Console.WriteLine("Введите числа через пробел: ");
                    var line = Console.ReadLine();
                    numbers = Array.ConvertAll(line.Split(), double.Parse);
                   
                    if (input == "max")
                    {
                        Console.WriteLine(_element.max(numbers));
                    }
                    if (input == "min")
                    {
                        Console.WriteLine(_element.min(numbers));
                    }
                    if (input == "sum")
                    {
                        Console.WriteLine(_element.Sum(numbers));
                    }
                }
                else if(input == "factorial")
                {
                    Console.WriteLine("Введите число: ");
                    var line = Console.ReadLine();
                    Console.WriteLine(_element.Factorial(int.Parse(line)));
                }
            }
        }
    }
}
