using System;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
namespace notrhing
{
    class Program
    {
        static void Main(string[] args)
        {
            //задача: сделать приведение базового типа к дочернему (down cast)
            Figure obj = new Circle();
            Circle obj1 = (Circle)obj;
            obj1.X = 1;

            //дочеренего к базовому (up cast)
            Figure obj2 = obj1;
            obj2.Color = "aa";

            //использование переопределненой функции
            Figure figure = new Figure();
            figure.GetDescription(); // figure - класс фигура
            obj1.GetDescription(); // obj1 - класс круг

            string type = Enum.GetName(typeof(Season), -1);
            Console.WriteLine(type);
        }
    }
    enum Season
    {
        Winter,
        Spring,
        Summer,
        Autumn
    }
    public class Figure
    {
        private string _color = string.Empty;
        public string Color
        {
            get => _color;
            set => _color = value;
        }
        public virtual void GetDescription()
        {
            Console.WriteLine($"Цвет: {Color}");
        }
    }
    public class Circle:Figure
    {
        private int _x;
        public int X
        {
            get => _x;
            set => _x = value;
        }
        private int _y;
        public int Y
        {
            get => _y;
            set => _y = value;
        }
        public override void GetDescription()
        {
            Console.WriteLine($"Цвет: {Color}, x: {X}, y: {Y}");
        }
    }
}