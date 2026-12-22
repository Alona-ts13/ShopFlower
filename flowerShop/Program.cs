using System;
using System.Globalization;
using System.IO;
using System.Text;

class Program
{
    const string Separator = ";";
    const int MaxRecords = 100;

    static int[] ids = new int[MaxRecords];
    static string[] clients = new string[MaxRecords];
    static string[] products = new string[MaxRecords];
    static DateTime[] orderDates = new DateTime[MaxRecords];
    static double[] prices = new double[MaxRecords];
    static int[] statusIds = new int[MaxRecords];
    static int count = 0;

    static string PathTo(string fileName)
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
    }

    static string Escape(string value)
    {
        if (value == null) return "";
        bool needQuotes = value.Contains(Separator)
            || value.Contains("\"")
            || value.Contains("\n");
        if (!needQuotes) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    static void ExportCsv()
    {
        string path = PathTo("flowers.csv");
        string[] lines = new string[count + 1];
        lines[0] = string.Join(Separator,
            "Номер", "Клієнт", "Товар", "Дата", "Вартість", "Статус");

        for (int i = 0; i < count; i++)
        {
            lines[i + 1] = string.Join(Separator,
                ids[i].ToString(),
                Escape(clients[i]),
                Escape(products[i]),
                orderDates[i].ToString("dd.MM.yyyy"),
                prices[i].ToString("F2", CultureInfo.InvariantCulture),
                statusIds[i].ToString());
        }

        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Вивантажено записів: {count}");
            Console.WriteLine($"Файл: {path}");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("Папку для збереження файлу не знайдено.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Немає прав на запис у цей файл або папку.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося записати: {e.Message}");
            Console.WriteLine("Можливо, файл відкритий в Excel.");
        }
    }

    static void ImportCsv()
    {
        string path = PathTo("flowers.csv");
        string[] lines;

        try
        {
            lines = File.ReadAllLines(path, Encoding.UTF8);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл не знайдено.");
            return;
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("Вказану папку не знайдено.");
            return;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Немає прав доступу для читання файлу.");
            return;
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося прочитати файл: {e.Message}");
            Console.WriteLine("Можливо, файл відкритий іншою програмою.");
            return;
        }

        if (lines.Length == 0)
        {
            Console.WriteLine("Файл порожній.");
            return;
        }

        Console.WriteLine("Оберіть режим імпорту:");
        Console.WriteLine("1 - Додати до наявних записів");
        Console.WriteLine("2 - Замінити все сховище");
        Console.Write("Ваш вибір: ");
        string mode = Console.ReadLine();

        if (mode == "2")
        {
            count = 0;
        }
        else if (mode != "1")
        {
            Console.WriteLine("Невірний вибір. Імпорт скасовано.");
            return;
        }

        int startIndex = 0;
        string[] firstParts = lines[0].Split(Separator[0]);
        if (firstParts.Length > 0 && !int.TryParse(firstParts[0], out _))
        {
            startIndex = 1;
        }

        int readCount = 0;
        int acceptedCount = 0;
        int rejectedCount = 0;
        int overflowCount = 0;
        string[] errors = new string[lines.Length];
        int errorCount = 0;

        for (int i = startIndex; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            readCount++;

            if (count >= MaxRecords)
            {
                overflowCount++;
                rejectedCount++;
                errors[errorCount++] = $"рядок {i + 1}: переповнення сховища (ліміт {MaxRecords})";
                continue;
            }

            string[] parts = lines[i].Split(Separator[0]);
            if (parts.Length != 6)
            {
                rejectedCount++;
                errors[errorCount++] = $"рядок {i + 1}: полів {parts.Length} замість 6";
                continue;
            }

            if (!int.TryParse(parts[0], out int id))
            {
                rejectedCount++;
                errors[errorCount++] = $"рядок {i + 1}: «{parts[0]}» не є числом";
                continue;
            }

            if (!DateTime.TryParseExact(parts[3], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime orderDate))
            {
                rejectedCount++;
                errors[errorCount++] = $"рядок {i + 1}: дата «{parts[3]}» не існує";
                continue;
            }

            if (!double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double price))
            {
                rejectedCount++;
                errors[errorCount++] = $"рядок {i + 1}: вартість «{parts[4]}» не є числом";
                continue;
            }

            if (!int.TryParse(parts[5], out int statusId))
            {
                rejectedCount++;
                errors[errorCount++] = $"рядок {i + 1}: статус «{parts[5]}» не є числом";
                continue;
            }

            ids[count] = id;
            clients[count] = parts[1];
            products[count] = parts[2];
            orderDates[count] = orderDate;
            prices[count] = price;
            statusIds[count] = statusId;
            count++;
            acceptedCount++;
        }

        Console.WriteLine($"Прочитано рядків: {readCount}");
        Console.WriteLine($"Прийнято: {acceptedCount}");
        Console.WriteLine($"Відкинуто: {rejectedCount}");
        if (overflowCount > 0)
        {
            Console.WriteLine($"Не вмістилося через переповнення сховища: {overflowCount}");
        }
        for (int i = 0; i < errorCount; i++)
        {
            Console.WriteLine(errors[i]);
        }
    }

    static void CsvMenu()
    {
        Console.WriteLine("9. Обмін даними (CSV)");
        Console.WriteLine("1 - Експорт у CSV");
        Console.WriteLine("2 - Імпорт з CSV");
        Console.Write("Оберіть дію: ");
        string choice = Console.ReadLine();

        if (choice == "1") ExportCsv();
        else if (choice == "2") ImportCsv();
        else Console.WriteLine("Невірний вибір.");
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        ids[0] = 1;
        clients[0] = "Коваль Олена";
        products[0] = "Букет Троянд; 15 шт";
        orderDates[0] = new DateTime(2026, 12, 20);
        prices[0] = 1850.00;
        statusIds[0] = 3;

        ids[1] = 2;
        clients[1] = "Дідик Роман";
        products[1] = "Тюльпани \"Весна\"";
        orderDates[1] = new DateTime(2026, 12, 21);
        prices[1] = 1240.50;
        statusIds[1] = 1;
        count = 2;

        while (true)
        {
            Console.WriteLine("\n--- КВІТКОВИЙ МАГАЗИН ---");
            Console.WriteLine("9 - Експорт / Імпорт CSV");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            if (choice == "9") CsvMenu();
            else if (choice == "0") break;
        }
    }
}