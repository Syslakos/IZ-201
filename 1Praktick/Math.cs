using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1Praktick
{
    public abstract class Math
    {
        public double Sum(double[] numbers)
        {
            var result = 0.0;
            foreach (var elm in numbers)
                result += elm;

            return result;
        }
        public double Factorial(int number)
        {
            var result = 1;

            for (var i = number; i > 1; i--)
                result *= i;

            return result;
        }
        public double max(double[] numbers)
        {
            var result = numbers[0];
            foreach (var elm in numbers)
                if (elm > result)
                    result = elm;

            return result;
        }
        public double min(double[] numbers)
        {
            var result = numbers[0];
            foreach (var elm in numbers)
                if (elm < result)
                    result = elm;

            return result;
        }
    }
}
