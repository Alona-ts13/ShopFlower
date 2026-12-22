using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        const int capacity = 100;
        double[] flowerPrices = new double[capacity];
        int count = 0;

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== Квітковий магазин: Облік цін на квіти та букети ===");
            Console.WriteLine("1. Додати ціну (AddValue з ref-лічильником)");
            Console.WriteLine("2. Показати таблицю цін");
            Console.WriteLine("3. Знайти найдорожчий букет (out-параметри)");
            Console.WriteLine("4. Видалити позицію за номером (RemoveAt)");
            Console.WriteLine("5. Показати статистику (сума та середня ціна)");
            Console.WriteLine("6. Демонстрація: значимий (int) vs посилальний (масив)");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть пункт меню: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введіть ціну квітки/букета (грн): ");
                    if (double.TryParse(Console.ReadLine(), out double newPrice) && newPrice > 0)
                    {
                        int beforeCount = count;
                        AddValue(flowerPrices, ref count, newPrice, capacity);
                        Console.WriteLine($"Кількість позицій у Main: до = {beforeCount}, після = {count}");
                    }
                    else
                    {
                        Console.WriteLine("Помилка: введіть додатне число.");
                    }
                    break;

                case "2":
                    PrintTable(flowerPrices, count);
                    break;

                case "3":
                    FindMax(flowerPrices, count, out double maxPrice, out int maxIndex);
                    if (maxIndex >= 0)
                    {
                        Console.WriteLine($"Найдорожчий товар: {maxPrice:F2} грн (позиція №{maxIndex + 1})");
                    }
                    else
                    {
                        Console.WriteLine("Список порожній, максимум визначити неможливо.");
                    }
                    break;

                case "4":
                    if (count == 0)
                    {
                        Console.WriteLine("Список порожній, нічого видаляти.");
                        break;
                    }
                    PrintTable(flowerPrices, count);
                    Console.Write("Введіть номер позиції для видалення: ");
                    if (int.TryParse(Console.ReadLine(), out int position))
                    {
                        RemoveAt(flowerPrices, ref count, position - 1);
                    }
                    else
                    {
                        Console.WriteLine("Помилка: введіть ціле число.");
                    }
                    break;

                case "5":
                    Statistics(flowerPrices, count, out double totalSum, out double averagePrice);
                    if (count > 0)
                    {
                        Console.WriteLine($"Кількість позицій: {count}");
                        Console.WriteLine($"Загальна вартість: {totalSum:F2} грн");
                        Console.WriteLine($"Середня ціна: {averagePrice:F2} грн");
                    }
                    else
                    {
                        Console.WriteLine("Список порожній. Статистика недоступна.");
                    }
                    break;

                case "6":
                    int stockQuantity = 10;
                    Console.WriteLine($"[int без ref] До виклику методу: stockQuantity = {stockQuantity}");
                    TryIncreaseQuantity(stockQuantity);
                    Console.WriteLine($"[int без ref] Після виклику методу: stockQuantity = {stockQuantity}");

                    double[] demoPrices = { 150.0, 250.0, 400.0 };
                    Console.WriteLine($"\n[Масив] До виклику методу: demoPrices[0] = {demoPrices[0]:F2} грн");
                    ApplyDiscountToFirst(demoPrices);
                    Console.WriteLine($"[Масив] Після виклику методу: demoPrices[0] = {demoPrices[0]:F2} грн");
                    break;

                case "0":
                    running = false;
                    Console.WriteLine("Роботу завершено.");
                    break;

                default:
                    Console.WriteLine("Невідомий пункт меню. Спробуйте ще раз.");
                    break;
            }
        }
    }

    static void AddValue(double[] values, ref int count, double newValue, int capacity)
    {
        if (count >= capacity)
        {
            Console.WriteLine("Місця більше немає.");
            return;
        }
        values[count] = newValue;
        count++;
        Console.WriteLine($"Додано позицію №{count}: {newValue:F2} грн.");
    }

    static void PrintTable(double[] values, int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Список цін порожній.");
            return;
        }

        Console.WriteLine("+-----+------------------+");
        Console.WriteLine("|  №  |   Ціна (грн)     |");
        Console.WriteLine("+-----+------------------+");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"| {i + 1,3} | {values[i],16:F2} |");
        }
        Console.WriteLine("+-----+------------------+");
    }

    static void FindMax(double[] values, int count, out double maxValue, out int maxIndex)
    {
        if (count == 0)
        {
            maxValue = 0;
            maxIndex = -1;
            return;
        }

        maxValue = values[0];
        maxIndex = 0;
        for (int i = 1; i < count; i++)
        {
            if (values[i] > maxValue)
            {
                maxValue = values[i];
                maxIndex = i;
            }
        }
    }

    static void RemoveAt(double[] values, ref int count, int index)
    {
        if (index < 0 || index >= count)
        {
            Console.WriteLine("Помилка: неправильний номер позиції.");
            return;
        }

        double removed = values[index];
        for (int i = index; i < count - 1; i++)
        {
            values[i] = values[i + 1];
        }
        count--;
        Console.WriteLine($"Позицію №{index + 1} ({removed:F2} грн) видалено. Залишилось позицій: {count}.");
    }

    static void Statistics(double[] values, int count, out double sum, out double average)
    {
        sum = 0;
        for (int i = 0; i < count; i++)
        {
            sum += values[i];
        }
        average = count > 0 ? sum / count : 0;
    }

    static void TryIncreaseQuantity(int quantity)
    {
        quantity = quantity + 5;
        Console.WriteLine($"  Усередині методу TryIncreaseQuantity: quantity = {quantity}");
    }

    static void ApplyDiscountToFirst(double[] prices)
    {
        prices[0] = prices[0] - 25.0;
        Console.WriteLine($"  Усередині методу ApplyDiscountToFirst: prices[0] = {prices[0]:F2} грн");
    }
}


