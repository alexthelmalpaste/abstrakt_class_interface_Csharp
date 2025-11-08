using System;
using System.Linq;

namespace InterfaceDemo
{
    // Завдання 1: IOutput
    interface IOutput
    {
        void Show();
        void Show(string info);
    }

    // Завдання 2: IMath
    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }

    // Завдання 3: ISort
    interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }

    // Клас MyArray реалізує всі три інтерфейси
    class MyArray : IOutput, IMath, ISort
    {
        private int[] array;

        public MyArray(int[] inputArray)
        {
            array = inputArray;
        }

        // Реалізація IOutput
        public void Show()
        {
            Console.WriteLine("Масив: " + string.Join(", ", array));
        }

        public void Show(string info)
        {
            Console.WriteLine(info);
            Show();
        }

        // Реалізація IMath
        public int Max()
        {
            return array.Max();
        }

        public int Min()
        {
            return array.Min();
        }

        public float Avg()
        {
            return (float)array.Average();
        }

        public bool Search(int valueToSearch)
        {
            return array.Contains(valueToSearch);
        }

        // Реалізація ISort
        public void SortAsc()
        {
            Array.Sort(array);
        }

        public void SortDesc()
        {
            Array.Sort(array);
            Array.Reverse(array);
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc)
                SortAsc();
            else
                SortDesc();
        }
    }

    // Тестування функціональності
    class Program
    {
        static void Main(string[] args)
        {
            int[] data = { 7, 2, 9, 4, 1 };
            MyArray myArray = new MyArray(data);

            Console.WriteLine("=== Вивід масиву ===");
            myArray.Show();
            myArray.Show("Інформаційне повідомлення: масив до сортування");

            Console.WriteLine("\n=== Математичні операції ===");
            Console.WriteLine("Максимум: " + myArray.Max());
            Console.WriteLine("Мінімум: " + myArray.Min());
            Console.WriteLine("Середнє: " + myArray.Avg());
            Console.WriteLine("Чи містить 4? " + myArray.Search(4));
            Console.WriteLine("Чи містить 100? " + myArray.Search(100));

            Console.WriteLine("\n=== Сортування ===");
            myArray.SortAsc();
            myArray.Show("Масив після сортування за зростанням");

            myArray.SortDesc();
            myArray.Show("Масив після сортування за спаданням");

            myArray.SortByParam(true);
            myArray.Show("Сортування за параметром: зростання");

            myArray.SortByParam(false);
            myArray.Show("Сортування за параметром: спадання");
        }
    }
}
