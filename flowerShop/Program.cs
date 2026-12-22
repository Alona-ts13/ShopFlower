using System;
using System.Text;

namespace FlowerShop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Квітковий магазин ===");
                Console.WriteLine("1 - Довідка про програму");
                Console.WriteLine("2 - Табулювання вартості букету (від кількості)");
                Console.WriteLine("3 - Таблиця продажів (категорії квітів за днями)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowPriceTabulation();
                        Pause();
                        break;
                    case "3":
                        ShowSalesTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб продовжити...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка про проєкт ===");
            Console.WriteLine("Тема: Квітковий магазин");
            Console.WriteLine("Головна сутність: Товар (Квітка / Букет)");
            Console.WriteLine("Місткість сховища: 100 записів");
            Console.WriteLine("Підсумкова величина: Загальна вартість товару на складі (грн)\n");
            Console.WriteLine("Перелік полів запису:");
            Console.WriteLine("1. Номер запису (id)          - int");
            Console.WriteLine("2. Назва (name)               - string");
            Console.WriteLine("3. Категорія (category)       - string");
            Console.WriteLine("4. Колір (color)              - string");
            Console.WriteLine("5. Ціна за одиницю (price)    - double");
            Console.WriteLine("6. Кількість (quantity)       - int");
            Console.WriteLine("7. Дата поставки (supplyDate) - DateTime");
            Console.WriteLine("8. Днів до списання (daysLeft)- int");
        }

        static void ShowPriceTabulation()
        {
            Console.WriteLine("=== Розрахунок вартості квітів зі знижкою за обсяг ===");
            Console.WriteLine("Базова ціна 1 упаковки: 85.00 грн.");
            Console.WriteLine("Діапазон: від 1.0 до 5.0 уп. (крок 0.5 уп.)");
            Console.WriteLine("Знижка: 4% за кожну додаткову упаковку понад першу.\n");

            double basePrice = 85.0;
            double from = 1.0;
            double to = 5.0;
            double step = 0.5;

            Console.WriteLine($"{"К-сть (уп.)",12} | {"Ціна/уп. (грн)",16} | {"Разом (грн)",14}");
            Console.WriteLine(new string('-', 48));

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double discountFactor = 1.0 - (x - 1.0) * 0.04;
                double unitPrice = basePrice * discountFactor;
                double totalPrice = x * unitPrice;

                Console.WriteLine($"{x,12:F2} | {unitPrice,16:F2} | {totalPrice,14:F2}");
            }
        }

        static void ShowSalesTable()
        {
            Console.WriteLine("=== Звіт продажів: Категорії квітів по днях ===");

            Console.Write("Введіть кількість категорій (рядків, > 0): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка! Кількість рядків має бути додатним цілим числом.");
                return;
            }

            Console.Write("Введіть кількість днів (стовпців, > 0): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка! Кількість стовпців має бути додатним цілим числом.");
                return;
            }

            Console.WriteLine();

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            Console.Write($"{"Категорія",-14}|");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{"День " + col,8}");
            }
            Console.WriteLine($" | {"Разом",8}");

            Console.WriteLine(new string('-', 15 + cols * 8 + 11));

            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0;
                Console.Write($"{"Кат. #" + row,-14}|");

                for (int col = 1; col <= cols; col++)
                {
                    int sold = row * 3 + col * 2;
                    Console.Write($"{sold,8}");

                    rowTotal += sold;
                    colTotals[col - 1] += sold;
                }

                grandTotal += rowTotal;
                Console.WriteLine($" | {rowTotal,8}");
            }

            Console.WriteLine(new string('-', 15 + cols * 8 + 11));

            Console.Write($"{"Підсумок",-14}|");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colTotals[col],8}");
            }
            Console.WriteLine($" | {grandTotal,8}");
        }
    }
}





