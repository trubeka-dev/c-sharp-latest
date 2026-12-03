using System;
namespace cla
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("");
            int a = int.Parse(Console.ReadLine());
            ABAB gov = new ABAB(a);
            Console.WriteLine(gov.GetX);
            int ab = 5;
            bool isPos = ab.IsPositive();
        }
    }
    public class  ABAB
        {
        private readonly int _x = 0;
        public ABAB(int x)
        {
            _x = x;
        }
        public int GetX => _x;

        }
    static class IntExtensions
    {
        public static bool IsPositive(this int x) => 
            x >= 0;
    }
}