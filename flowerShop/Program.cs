using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool running = true;
        while (running)
        {
            Console.Clear();
            ShowMenu();
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": ShowAbout(); Pause(); break;
                case "2": ShowSingleBouquetCalculation(); Pause(); break;
                case "3": RunPriceTabulation(); Pause(); break;
                case "0": running = false; break;
                default: Console.WriteLine("Немає такого пункту."); Pause(); break;
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("=== Квітковий магазин ===");
        Console.WriteLine("1 - Про програму");
        Console.WriteLine("2 - Розрахунок вартості букета");
        Console.WriteLine("3 - Таблиця вартості букетів за кількістю квітів");
        Console.WriteLine("0 - Вихід");
        Console.Write("Ваш вибір: ");
    }

    static void Pause()
    {
        Console.WriteLine();
        Console.Write("Натисніть Enter для продовження...");
        Console.ReadLine();
    }

    static void ShowAbout()
    {
        Console.WriteLine("Тема: Квітковий магазин");
        Console.WriteLine("Сутність: Букет");
        Console.WriteLine("Поля:");
        Console.WriteLine("- назва квітки (string)");
        Console.WriteLine("- кількість квітів (int)");
        Console.WriteLine("- ціна за одну квітку (double)");
        Console.WriteLine("- вартість пакування (double)");
    }

    static double CalculateBouquetCost(int quantity, double pricePerFlower, double wrappingCost)
    {
        return quantity * pricePerFlower + wrappingCost;
    }

    static void ShowSingleBouquetCalculation()
    {
        int quantity = ReadInt("Введіть кількість квітів (1-101): ", 1, 101);
        double price = ReadDouble("Введіть ціну за одну квітку (10-1000): ", 10, 1000);
        double wrapping = ReadDouble("Введіть вартість пакування (0-500): ", 0, 500);

        double total = CalculateBouquetCost(quantity, price, wrapping);
        Console.WriteLine($"Вартість букета: {total:F2} грн");
    }

    static void RunPriceTabulation()
    {
        int start = ReadInt("Початкова кількість квітів (1-50): ", 1, 50);
        int end = ReadInt("Кінцева кількість квітів (1-101): ", start, 101);
        int step = ReadInt("Крок (1-20): ", 1, 20);

        Console.WriteLine();
        ShowPriceTable(start, end, step);
    }

    static void ShowPriceTable(int start, int end, int step)
    {
        double pricePerFlower = 85.0;
        double wrappingCost = 60.0;

        Console.WriteLine($"Ціна за квітку: {pricePerFlower:F2} грн, пакування: {wrappingCost:F2} грн");
        Console.WriteLine("------------------------------");
        Console.WriteLine($"{"Кількість",-12} | {"Вартість (грн)",14}");
        Console.WriteLine("------------------------------");

        for (int qty = start; qty <= end; qty += step)
        {
            double cost = CalculateBouquetCost(qty, pricePerFlower, wrappingCost);
            Console.WriteLine($"{qty,-12} | {cost,14:F2}");
        }

        Console.WriteLine("------------------------------");
    }

    static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!double.TryParse(input, out double value))
            {
                Console.WriteLine("Помилка: введено не число.");
                continue;
            }

            if (value < min || value > max)
            {
                Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                continue;
            }

            return value;
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int value))
            {
                Console.WriteLine("Помилка: введено не ціле число.");
                continue;
            }

            if (value < min || value > max)
            {
                Console.WriteLine($"Помилка: значення має бути в межах від {min} до {max}.");
                continue;
            }

            return value;
        }
    }
}


