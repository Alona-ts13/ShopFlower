using System;
using System.Globalization;

namespace FlowerShopApp
{
    internal class Program
    {
        const int Capacity = 100;

        static int[] ids = new int[Capacity];
        static string[] names = new string[Capacity];
        static int[] categoryIds = new int[Capacity];
        static double[] prices = new double[Capacity];
        static int[] quantities = new int[Capacity];
        static bool[] inStock = new bool[Capacity];

        static int count = 0;
        static int nextId = 1;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== КВІТКОВИЙ МАГАЗИН ===");
                Console.WriteLine("1. Додати запис");
                Console.WriteLine("2. Показати всі записи");
                Console.WriteLine("3. Заповнити тестовими даними (6 записів)");
                Console.WriteLine("0. Вихід");

                int choice = ReadInt("Оберіть пункт меню: ", 0, 3);

                switch (choice)
                {
                    case 1:
                        AddFlower();
                        break;
                    case 2:
                        ShowAllFlowers();
                        break;
                    case 3:
                        SeedSampleData();
                        break;
                    case 0:
                        Console.WriteLine("Роботу програми завершено.");
                        return;
                }
            }
        }

        static void AddFlower()
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            string name = ReadText("Назва квітки або букета: ");
            int categoryId = ReadInt("Код категорії (1-4): ", 1, 4);
            double price = ReadDouble("Ціна за одиницю (грн): ", 0.01, 100000);
            int quantity = ReadInt("Кількість на складі: ", 0, 10000);
            bool available = ReadBool("В наявності (так/ні): ");

            ids[count] = nextId;
            names[count] = name;
            categoryIds[count] = categoryId;
            prices[count] = price;
            quantities[count] = quantity;
            inStock[count] = available;

            count++;
            nextId++;

            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        static void ShowAllFlowers()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"№",4} {"Назва",-26} {"Кат.",6} {"Ціна",10} {"К-сть",7} {"Наявність",11}");
            Console.WriteLine(new string('-', 69));

            for (int i = 0; i < count; i++)
            {
                string mark = inStock[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4} {names[i],-26} {categoryIds[i],6} {prices[i],10:F2} {quantities[i],7} {mark,11}");
            }

            Console.WriteLine(new string('-', 69));
            Console.WriteLine($"Записів: {count}.");

            double totalValue = CalculateTotalValue(prices, quantities, count);
            Console.WriteLine($"Загальна вартість товару на складі: {totalValue:F2} грн.");
        }

        static double CalculateTotalValue(double[] itemPrices, int[] itemQuantities, int currentCount)
        {
            if (currentCount == 0)
            {
                return 0;
            }

            double sum = 0;
            for (int i = 0; i < currentCount; i++)
            {
                sum += itemPrices[i] * itemQuantities[i];
            }

            return sum;
        }

        static void SeedSampleData()
        {
            string[] sampleNames = {
                "Троянда червона",
                "Тюльпан жовтий",
                "Букет Весняний",
                "Орхідея Фаленопсис",
                "Півонія рожева",
                "Хризантема біла"
            };
            int[] sampleCategories = { 1, 1, 2, 3, 1, 4 };
            double[] samplePrices = { 85.00, 45.50, 950.00, 620.00, 120.00, 70.00 };
            int[] sampleQuantities = { 50, 80, 12, 8, 30, 45 };
            bool[] sampleInStock = { true, true, true, true, false, true };

            int added = 0;
            for (int i = 0; i < sampleNames.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене під час додавання тестових даних.");
                    break;
                }

                ids[count] = nextId;
                names[count] = sampleNames[i];
                categoryIds[count] = sampleCategories[i];
                prices[count] = samplePrices[i];
                quantities[count] = sampleQuantities[i];
                inStock[count] = sampleInStock[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}.");
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Рядок не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input != null)
                {
                    input = input.Replace(',', '.');
                }

                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input != null)
                {
                    string normalized = input.Trim().ToLower();
                    if (normalized == "так")
                    {
                        return true;
                    }
                    if (normalized == "ні")
                    {
                        return false;
                    }
                }

                Console.WriteLine("Введіть «так» або «ні».");
            }
        }
    }
}


