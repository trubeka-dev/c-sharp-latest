using System;
namespace Eenum
{
    class Program
    {
        static void Main(string[] args)
        {
            var seasons = Enum.GetNames(typeof(Seasons));
            Console.WriteLine(string.Join(" ", seasons));
            Seasons WinterSpring = Seasons.Winter | Seasons.Spring;
            Seasons all = WinterSpring | Seasons.Summer | Seasons.Autumn;
            Console.WriteLine(all);
            Console.WriteLine(WinterSpring);
            Console.WriteLine($"SummerAutumn: {all ^ WinterSpring}");
        }
    }

    [Flags]
    enum Seasons
    {
        Winter = 2,
        Spring = 4,
        Summer = 8,
        Autumn = 16
    }
}