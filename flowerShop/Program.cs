using System;
using System.Text;

class Program
{
    const int MaxItems = 100;

    static int[] ids = new int[MaxItems];
    static string[] names = new string[MaxItems];
    static string[] categories = new string[MaxItems];
    static double[] prices = new double[MaxItems];
    static int[] quantities = new int[MaxItems];
    static DateTime[] dates = new DateTime[MaxItems];
    static int nextId = 1;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        int count = 0;
        SeedData(ref count);

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== КВІТКОВИЙ МАГАЗИН ===");
            Console.WriteLine("1. Додати товар");
            Console.WriteLine("2. Вивести таблицю");
            Console.WriteLine("3. Пошук за умовою");
            Console.WriteLine("4. Змінити запис");
            Console.WriteLine("5. Видалити запис");
            Console.WriteLine("6. Підсумки");
            Console.WriteLine("0. Вихід");
            int choice = ReadInt("Ваш вибір: ", 0, 6);

            if (choice == 1) AddItem(ref count);
            else if (choice == 2) PrintTable(count);
            else if (choice == 3) SearchMenu(count);
            else if (choice == 4) EditItem(count);
            else if (choice == 5) DeleteItem(ref count);
            else if (choice == 6) ShowSummary(count);
            else if (choice == 0) break;
        }
    }

    static void SeedData(ref int count)
    {
        AddDirect(ref count, "Троянди червоні", "Букети", 450.0, 10, new DateTime(2026, 12, 18));
        AddDirect(ref count, "Тюльпани білі", "Букети", 320.0, 15, new DateTime(2026, 12, 19));
        AddDirect(ref count, "Лілії рожеві", "Квіти поштучно", 120.0, 20, new DateTime(2026, 12, 20));
        AddDirect(ref count, "Півонії мікс", "Букети", 680.0, 5, new DateTime(2026, 12, 21));
        AddDirect(ref count, "Орхідея фаленопсис", "Кімнатні", 550.0, 7, new DateTime(2026, 12, 22));
    }

    static void AddDirect(ref int count, string name, string category, double price, int qty, DateTime date)
    {
        ids[count] = nextId++;
        names[count] = name;
        categories[count] = category;
        prices[count] = price;
        quantities[count] = qty;
        dates[count] = date;
        count++;
    }

    static int FindIndexById(int[] arrIds, int count, int id)
    {
        for (int i = 0; i < count; i++)
        {
            if (arrIds[i] == id) return i;
        }
        return -1;
    }

    static void AddItem(ref int count)
    {
        if (count >= MaxItems)
        {
            Console.WriteLine("Сховище заповнене.");
            return;
        }
        Console.Write("Назва товару: ");
        string name = Console.ReadLine().Trim();
        Console.Write("Категорія: ");
        string category = Console.ReadLine().Trim();
        double price = ReadDouble("Ціна (грн): ", 0.01, 1000000);
        int qty = ReadInt("Кількість (шт): ", 1, 100000);
        AddDirect(ref count, name, category, price, qty, DateTime.Today);
        Console.WriteLine($"Запис №{ids[count - 1]} додано.");
    }

    static void PrintTable(int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє.");
            return;
        }
        PrintHeader();
        for (int i = 0; i < count; i++)
        {
            PrintRow(i);
        }
    }

    static void PrintHeader()
    {
        Console.WriteLine($"{"№",-4} | {"Назва",-22} | {"Категорія",-16} | {"Ціна",10} | {"К-сть",6} | {"Дата",-10}");
        Console.WriteLine(new string('-', 80));
    }

    static void PrintRow(int i)
    {
        Console.WriteLine($"{ids[i],-4} | {names[i],-22} | {categories[i],-16} | {prices[i],10:F2} | {quantities[i],6} | {dates[i]:dd.MM.yyyy}");
    }

    static void SearchMenu(int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє.");
            return;
        }
        Console.WriteLine("1. Пошук за частиною назви");
        Console.WriteLine("2. Пошук за діапазоном ціни");
        int mode = ReadInt("Оберіть режим: ", 1, 2);
        if (mode == 1) SearchByName(count);
        else SearchByPriceRange(count);
    }

    static void SearchByName(int count)
    {
        Console.Write("Введіть частину назви: ");
        string query = Console.ReadLine().Trim();
        int found = 0;
        for (int i = 0; i < count; i++)
        {
            if (names[i].Contains(query))
            {
                if (found == 0) PrintHeader();
                PrintRow(i);
                found++;
            }
        }
        if (found == 0) Console.WriteLine("Нічого не знайдено.");
        else Console.WriteLine($"Знайдено записів: {found}");
    }

    static void SearchByPriceRange(int count)
    {
        double from = ReadDouble("Ціна від: ", 0, 1000000);
        double to = ReadDouble("Ціна до: ", 0, 1000000);
        if (from > to)
        {
            Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
            return;
        }
        int found = 0;
        for (int i = 0; i < count; i++)
        {
            if (prices[i] >= from && prices[i] <= to)
            {
                if (found == 0) PrintHeader();
                PrintRow(i);
                found++;
            }
        }
        if (found == 0) Console.WriteLine("Записів у вказаному діапазоні немає.");
        else Console.WriteLine($"Знайдено записів: {found}");
    }

    static void EditItem(int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє.");
            return;
        }
        int id = ReadInt("Номер запису для зміни: ", 1, int.MaxValue);
        int index = FindIndexById(ids, count, id);
        if (index == -1)
        {
            Console.WriteLine($"Запису №{id} немає.");
            return;
        }

        Console.WriteLine("Порожній Enter лишає поле без змін.");

        Console.Write($"Назва [{names[index]}]: ");
        string input = Console.ReadLine().Trim();
        if (input.Length > 0) names[index] = input;

        Console.Write($"Категорія [{categories[index]}]: ");
        input = Console.ReadLine().Trim();
        if (input.Length > 0) categories[index] = input;

        Console.Write($"Ціна [{prices[index]:F2}]: ");
        input = Console.ReadLine().Trim();
        if (input.Length > 0 && double.TryParse(input, out double newPrice) && newPrice > 0)
            prices[index] = newPrice;

        Console.Write($"Кількість [{quantities[index]}]: ");
        input = Console.ReadLine().Trim();
        if (input.Length > 0 && int.TryParse(input, out int newQty) && newQty > 0)
            quantities[index] = newQty;

        Console.WriteLine($"Запис №{id} оновлено.");
    }

    static void DeleteItem(ref int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє.");
            return;
        }
        int id = ReadInt("Номер запису для видалення: ", 1, int.MaxValue);
        int index = FindIndexById(ids, count, id);
        if (index == -1)
        {
            Console.WriteLine($"Запису №{id} немає.");
            return;
        }

        Console.Write($"Видалити запис №{id} ({names[index]})? (так/ні): ");
        if (Console.ReadLine().Trim().ToLower() != "так")
        {
            Console.WriteLine("Скасовано.");
            return;
        }

        for (int i = index; i < count - 1; i++)
        {
            ids[i] = ids[i + 1];
            names[i] = names[i + 1];
            categories[i] = categories[i + 1];
            prices[i] = prices[i + 1];
            quantities[i] = quantities[i + 1];
            dates[i] = dates[i + 1];
        }
        count--;
        Console.WriteLine($"Запис №{id} видалено. Лишилося записів: {count}.");
    }

    static void CalculateSummary(
        int count,
        out int totalRecords,
        out double totalValue,
        out double minPrice,
        out int minId,
        out double maxPrice,
        out int maxId,
        out double avgPrice)
    {
        totalRecords = count;
        totalValue = 0;
        double sumPrices = 0;
        minPrice = prices[0];
        minId = ids[0];
        maxPrice = prices[0];
        maxId = ids[0];

        for (int i = 0; i < count; i++)
        {
            totalValue += prices[i] * quantities[i];
            sumPrices += prices[i];

            if (prices[i] < minPrice)
            {
                minPrice = prices[i];
                minId = ids[i];
            }
            if (prices[i] > maxPrice)
            {
                maxPrice = prices[i];
                maxId = ids[i];
            }
        }
        avgPrice = sumPrices / count;
    }

    static void ShowSummary(int count)
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище порожнє. Підсумки недоступні.");
            return;
        }
        CalculateSummary(count, out int totalRecords, out double totalValue,
            out double minPrice, out int minId, out double maxPrice, out int maxId, out double avgPrice);

        Console.WriteLine("=== ПІДСУМКИ ===");
        Console.WriteLine($"Кількість записів: {totalRecords}");
        Console.WriteLine($"Загальна вартість складу: {totalValue:F2} грн");
        Console.WriteLine($"Найнижча ціна: {minPrice:F2} грн (запис №{minId})");
        Console.WriteLine($"Найвища ціна: {maxPrice:F2} грн (запис №{maxId})");
        Console.WriteLine($"Середня ціна: {avgPrice:F2} грн");
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int val) && val >= min && val <= max)
                return val;
            Console.WriteLine($"Введіть ціле число від {min} до {max}.");
        }
    }

    static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double val) && val >= min && val <= max)
                return val;
            Console.WriteLine($"Введіть число від {min} до {max}.");
        }
    }
}


