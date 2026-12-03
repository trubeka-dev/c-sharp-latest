using System;
using System.Runtime.CompilerServices;
namespace Extentions
{
    class Program
    {
        static void Main(string[] args)
        {
            int num = 560;
            Console.WriteLine(num.NumCount());
            Console.WriteLine(num.IsPositive());
            Console.WriteLine(num.IsEven());
        }
    }
    static class IntExtentions
    {
        public static bool IsPositive(this int value) =>
            value >= 0;
        public static int NumCount(this int value)
        {
            int cnt = 0;
            while (value > 0)
            {
                value /= 10;
                cnt++;
            }
            return cnt;
        }
        public static bool IsEven(this int value) =>
            value % 2 == 0;

    }
}