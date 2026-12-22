using System;

class Program
{
    const int MaxItems = 100;

    static int[] ids = new int[MaxItems];
    static string[] names = new string[MaxItems];
    static string[] categories = new string[MaxItems];
    static string[] suppliers = new string[MaxItems];
    static decimal[] prices = new decimal[MaxItems];
    static int[] quantities = new int[MaxItems];

    static int count = 0;
    static int nextId = 1;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        SeedData();

        while (true)
        {
            Console.WriteLine("\n=== КВІТКОВИЙ МАГАЗИН «SHOPFLOWER» ===");
            Console.WriteLine("1. Показати всі товари");
            Console.WriteLine("2. Додати товар");
            Console.WriteLine("3. Змінити товар");
            Console.WriteLine("4. Видалити товар");
            Console.WriteLine("5. Пошук товарів");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть дію: ");

            string choice = Normalize(ReadLineSafe(""));

            switch (choice)
            {
                case "1":
                    ShowTable();
                    break;
                case "2":
                    AddItem();
                    break;
                case "3":
                    EditItem();
                    break;
                case "4":
                    DeleteItem();
                    break;
                case "5":
                    SearchAllFields();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невідомий пункт меню.");
                    break;
            }
        }
    }

    static string ReadLineSafe(string prompt)
    {
        if (prompt.Length > 0) Console.Write(prompt);
        string line = Console.ReadLine();
        return line == null ? "" : line;
    }

    static string Normalize(string input)
    {
        if (input == null) return "";
        string result = input.Trim();
        while (result.Contains("  "))
        {
            result = result.Replace("  ", " ");
        }
        return result;
    }

    static bool LooksLikeName(string value)
    {
        if (value.Length < 2) return false;
        int letterCount = 0;
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (char.IsLetter(c))
            {
                letterCount++;
            }
            else if (c != ' ' && c != '-' && c != '\'')
            {
                return false;
            }
        }
        return letterCount >= 2;
    }

    static string Fit(string value, int width)
    {
        if (value == null) value = "";
        if (value.Length <= width) return value.PadRight(width);
        return value.Substring(0, width - 1) + "…";
    }

    static string ReadText(string prompt, int minLength, int maxLength, bool checkNameContent)
    {
        while (true)
        {
            string value = Normalize(ReadLineSafe(prompt));
            if (value.Length < minLength)
            {
                Console.WriteLine($"Треба щонайменше {minLength} символи.");
                continue;
            }
            if (value.Length > maxLength)
            {
                Console.WriteLine($"Не більше {maxLength} символів.");
                continue;
            }
            if (checkNameContent && !LooksLikeName(value))
            {
                Console.WriteLine("Дозволені лише літери, пробіли, дефіс (-) і апостроф ('), щонайменше 2 літери.");
                continue;
            }
            return value;
        }
    }

    static decimal ReadDecimal(string prompt, decimal min, decimal max)
    {
        while (true)
        {
            string raw = Normalize(ReadLineSafe(prompt)).Replace(',', '.');
            decimal val;
            if (decimal.TryParse(raw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out val) && val >= min && val <= max)
            {
                return val;
            }
            Console.WriteLine($"Введіть число від {min} до {max}.");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            string raw = Normalize(ReadLineSafe(prompt));
            int val;
            if (int.TryParse(raw, out val) && val >= min && val <= max)
            {
                return val;
            }
            Console.WriteLine($"Введіть ціле число від {min} до {max}.");
        }
    }

    static int FindIndexById(int id)
    {
        for (int i = 0; i < count; i++)
        {
            if (ids[i] == id) return i;
        }
        return -1;
    }

    static void SeedData()
    {
        AddRecordInternal("Троянда", "Зрізані квіти", "Пилип'юк", 85.00m, 40);
        AddRecordInternal("Букет Королівський Ексклюзивний Весняний З Композицією Троянд І Півоній", "Букети", "Петренко-Коваль", 1850.00m, 5);
        AddRecordInternal("Тюльпан Голландський", "Зрізані квіти", "Коваль", 55.00m, 60);
        AddRecordInternal("Орхідея Фаленопсис", "Кімнатні", "Іванчук", 520.00m, 12);
    }

    static void AddRecordInternal(string name, string category, string supplier, decimal price, int qty)
    {
        if (count >= MaxItems) return;
        ids[count] = nextId++;
        names[count] = Normalize(name);
        categories[count] = Normalize(category);
        suppliers[count] = Normalize(supplier);
        prices[count] = price;
        quantities[count] = qty;
        count++;
    }

    static void ShowTable()
    {
        if (count == 0)
        {
            Console.WriteLine("Список товарів порожній.");
            return;
        }

        Console.WriteLine($"\n{"ID",4} | {Fit("Назва", 24)} | {Fit("Категорія", 14)} | {Fit("Постачальник", 18)} | {"Ціна",8} | {"К-сть",5}");
        Console.WriteLine(new string('-', 86));

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{ids[i],4} | {Fit(names[i], 24)} | {Fit(categories[i], 14)} | {Fit(suppliers[i], 18)} | {prices[i],8:F2} | {quantities[i],5}");
        }
    }

    static void AddItem()
    {
        if (count >= MaxItems)
        {
            Console.WriteLine("Довідник заповнений.");
            return;
        }

        string name = ReadText("Назва товару: ", 2, 40, true);
        string category = ReadText("Категорія: ", 2, 25, true);
        string supplier = ReadText("Постачальник: ", 2, 30, true);
        decimal price = ReadDecimal("Ціна (грн): ", 0.01m, 100000m);
        int qty = ReadInt("Кількість: ", 0, 10000);

        AddRecordInternal(name, category, supplier, price, qty);
        Console.WriteLine("Товар додано.");
    }

    static void EditItem()
    {
        int id = ReadInt("Введіть ID товару для зміни: ", 1, int.MaxValue);
        int idx = FindIndexById(id);
        if (idx == -1)
        {
            Console.WriteLine("Товар з таким ID не знайдено.");
            return;
        }

        Console.WriteLine($"Редагування: {names[idx]}");
        names[idx] = ReadText("Нова назва: ", 2, 40, true);
        categories[idx] = ReadText("Нова категорія: ", 2, 25, true);
        suppliers[idx] = ReadText("Новий постачальник: ", 2, 30, true);
        prices[idx] = ReadDecimal("Нова ціна (грн): ", 0.01m, 100000m);
        quantities[idx] = ReadInt("Нова кількість: ", 0, 10000);

        Console.WriteLine("Запис оновлено.");
    }

    static void DeleteItem()
    {
        int id = ReadInt("Введіть ID товару для видалення: ", 1, int.MaxValue);
        int idx = FindIndexById(id);
        if (idx == -1)
        {
            Console.WriteLine("Товар з таким ID не знайдено.");
            return;
        }

        for (int i = idx; i < count - 1; i++)
        {
            ids[i] = ids[i + 1];
            names[i] = names[i + 1];
            categories[i] = categories[i + 1];
            suppliers[i] = suppliers[i + 1];
            prices[i] = prices[i + 1];
            quantities[i] = quantities[i + 1];
        }
        count--;
        Console.WriteLine("Товар видалено.");
    }

    static bool MatchesQuery(string fieldValue, string query, bool startsWithOnly)
    {
        if (startsWithOnly)
        {
            return fieldValue.StartsWith(query, StringComparison.OrdinalIgnoreCase);
        }
        return fieldValue.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static string AppendMatch(string current, string fieldName)
    {
        if (current.Length == 0) return fieldName;
        return current + ", " + fieldName;
    }

    static void SearchAllFields()
    {
        string query = Normalize(ReadLineSafe("Введіть пошуковий запит: "));
        if (query.Length == 0)
        {
            Console.WriteLine("Нічого шукати.");
            return;
        }

        Console.Write("Режим пошуку (1 - будь-де в рядку, 2 - тільки з початку): ");
        string mode = Normalize(ReadLineSafe(""));
        bool startsWithOnly = mode == "2";

        int found = 0;
        for (int i = 0; i < count; i++)
        {
            string matchedIn = "";
            if (MatchesQuery(names[i], query, startsWithOnly))
                matchedIn = AppendMatch(matchedIn, "Назва");
            if (MatchesQuery(categories[i], query, startsWithOnly))
                matchedIn = AppendMatch(matchedIn, "Категорія");
            if (MatchesQuery(suppliers[i], query, startsWithOnly))
                matchedIn = AppendMatch(matchedIn, "Постачальник");

            if (matchedIn.Length > 0)
            {
                Console.WriteLine($"{ids[i],4} | {Fit(names[i], 24)} | {Fit(categories[i], 14)} | {Fit(suppliers[i], 18)} | {prices[i],8:F2} | Збіг: {matchedIn}");
                found++;
            }
        }

        if (found == 0)
        {
            Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
        }
        else
        {
            Console.WriteLine($"\nЗнайдено записів: {found}.");
        }
    }
}


