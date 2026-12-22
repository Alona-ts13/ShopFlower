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
            Console.WriteLine("9 - Експорт у CSV");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            if (choice == "9") ExportCsv();
            else if (choice == "0") break;
        }
    }
}