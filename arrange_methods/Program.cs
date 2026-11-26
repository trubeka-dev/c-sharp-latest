using System;
namespace arrange_methods
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] array = null;
            while (true)
            {
                PrintInfo();
                int choice = int.Parse(Console.ReadLine());

                if (choice == 0)
                {
                    break;
                }
                else if (choice == 1)
                {
                    array = CreateArray();
                }
                else if (choice == 2)
                {
                    PrintArray(array);
                }
                else if (choice == 3)
                {
                    FindMinMax(array);
                }
                else if (choice == 4)
                {
                    SortArray(array);
                }
            }

        }
        static void PrintInfo()
        {
            Console.Write("\nВыберете действие: \n");
            Console.WriteLine("0 - завершить программму. ");
            Console.WriteLine("1 - создать массив со значениями от 1 до 10. ");
            Console.WriteLine("2 - вывести массив.  ");
            Console.WriteLine("3 - найти минимум и максимум массива. ");
            Console.WriteLine("4 - сортировать массив. \n");
        }
        static int[] CreateArray()
        {
            var rnd = new Random();
            Console.Write("\nВведите размер массива: ");
            int range = int.Parse(Console.ReadLine());
            int[] array = new int[range];
            for (int i = 0; i < range; i++)
            {
                array[i] = rnd.Next(1, 10);
            }
            Console.WriteLine("\nМассив создан!\n");
            return array;
        }
        static void PrintArray(int[] array)
        {
            Console.WriteLine("\n" + string.Join(" ", array) + "\n");
        }
        static void FindMinMax(int[] array)
        {
            int min = array[0];
            int max = array[0];
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < min) min = array[i];
                if (array[i] > max) max = array[i];
            }
            Console.WriteLine($"\nМаксимальное значение: [{max}]\nМинимальное значение: [{min}]\n");
        }
        static void SortArray(int[] array)
        {
            Array.Sort(array);
        }
    }
}