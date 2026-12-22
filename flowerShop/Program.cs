using System;
using System.Globalization;
using System.IO;
using System.Text;

class Program
{
    const int Capacity = 100;

    static int[] recIds = new int[Capacity];
    static string[] recNames = new string[Capacity];
    static int[] recCatIds = new int[Capacity];
    static double[] recPrices = new double[Capacity];
    static int[] recQuantities = new int[Capacity];
    static DateTime[] recDates = new DateTime[Capacity];
    static int recCount = 0;

    static int[] catIds = new int[Capacity];
    static string[] catNames = new string[Capacity];
    static int catCount = 0;

    static int[] userIds = new int[Capacity];
    static string[] userLogins = new string[Capacity];
    static string[] userPasswords = new string[Capacity];
    static string[] userRoles = new string[Capacity];
    static int userCount = 0;

    static bool hasUnsavedChanges = false;
    static string currentRole = "";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine($"Робоча папка файлів даних: {AppContext.BaseDirectory}");
        LoadAll();

        if (!Login())
        {
            Console.WriteLine("Вхід не виконано. Завершення роботи.");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n--- КВІТКОВИЙ МАГАЗИН (ShopFlower) ---");
            Console.WriteLine("1. Показати всі квіти");
            Console.WriteLine("2. Додати квітку");
            Console.WriteLine("3. Редагувати квітку");
            Console.WriteLine("4. Видалити квітку");
            Console.WriteLine("5. Показати категорії");
            Console.WriteLine("6. Додати категорію");
            Console.WriteLine("7. Зберегти всі дані у файли");
            Console.WriteLine("8. Завантажити всі дані з файлів");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть дію: ");

            string choice = Console.ReadLine();

            if (choice == "1") ShowRecords();
            else if (choice == "2") AddRecord();
            else if (choice == "3") EditRecord();
            else if (choice == "4") DeleteRecord();
            else if (choice == "5") ShowCategories();
            else if (choice == "6") AddCategory();
            else if (choice == "7") SaveAll();
            else if (choice == "8") LoadAll();
            else if (choice == "0")
            {
                if (hasUnsavedChanges)
                {
                    Console.Write("Є незбережені зміни. Зберегти перед виходом? (т/н): ");
                    string ans = Console.ReadLine();
                    if (ans != null && (ans.Trim().ToLower() == "т" || ans.Trim().ToLower() == "y"))
                    {
                        SaveAll();
                    }
                }
                break;
            }
            else
            {
                Console.WriteLine("Невірний пункт меню.");
            }
        }
    }

    static string PathTo(string name)
    {
        return Path.Combine(AppContext.BaseDirectory, name);
    }

    static bool Login()
    {
        for (int attempt = 0; attempt < 3; attempt++)
        {
            Console.Write("Логін: ");
            string login = Console.ReadLine();
            Console.Write("Пароль: ");
            string password = Console.ReadLine();

            for (int i = 0; i < userCount; i++)
            {
                if (userLogins[i] == login && userPasswords[i] == password)
                {
                    currentRole = userRoles[i];
                    Console.WriteLine($"Вітаємо, {login} ({currentRole})!");
                    return true;
                }
            }
            Console.WriteLine("Невірний логін або пароль.");
        }
        return false;
    }

    static string GetCategoryName(int id)
    {
        for (int i = 0; i < catCount; i++)
        {
            if (catIds[i] == id) return catNames[i];
        }
        return "Невідомо";
    }

    static bool CategoryExists(int id)
    {
        for (int i = 0; i < catCount; i++)
        {
            if (catIds[i] == id) return true;
        }
        return false;
    }

    static void ShowCategories()
    {
        if (catCount == 0)
        {
            Console.WriteLine("Список категорій порожній.");
            return;
        }
        for (int i = 0; i < catCount; i++)
        {
            Console.WriteLine($"ID: {catIds[i]} | Назва: {catNames[i]}");
        }
    }

    static void AddCategory()
    {
        if (catCount == Capacity)
        {
            Console.WriteLine("Довідник категорій переповнений.");
            return;
        }
        Console.Write("Назва нової категорії: ");
        string name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Назва не може бути порожньою.");
            return;
        }
        int newId = 1;
        for (int i = 0; i < catCount; i++)
        {
            if (catIds[i] >= newId) newId = catIds[i] + 1;
        }
        catIds[catCount] = newId;
        catNames[catCount] = name.Trim().Replace(";", ",");
        catCount++;
        hasUnsavedChanges = true;
        Console.WriteLine("Категорію додано.");
    }

    static void ShowRecords()
    {
        if (recCount == 0)
        {
            Console.WriteLine("Список квітів порожній.");
            return;
        }
        for (int i = 0; i < recCount; i++)
        {
            Console.WriteLine($"ID: {recIds[i]} | Назва: {recNames[i]} | Категорія: {GetCategoryName(recCatIds[i])} | Ціна: {recPrices[i].ToString("F2", CultureInfo.InvariantCulture)} грн | К-сть: {recQuantities[i]} | Дата: {recDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}");
        }
    }

    static void AddRecord()
    {
        if (recCount == Capacity)
        {
            Console.WriteLine("Сховище переповнене.");
            return;
        }
        Console.Write("Назва квітки/букета: ");
        string name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Назва не може бути порожньою.");
            return;
        }
        ShowCategories();
        Console.Write("Код категорії: ");
        if (!int.TryParse(Console.ReadLine(), out int catId) || !CategoryExists(catId))
        {
            Console.WriteLine("Невірний код категорії.");
            return;
        }
        Console.Write("Ціна (крапка як роздільник): ");
        if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || price < 0)
        {
            Console.WriteLine("Невірна ціна.");
            return;
        }
        Console.Write("Кількість: ");
        if (!int.TryParse(Console.ReadLine(), out int qty) || qty < 0)
        {
            Console.WriteLine("Невірна кількість.");
            return;
        }

        int newId = 1;
        for (int i = 0; i < recCount; i++)
        {
            if (recIds[i] >= newId) newId = recIds[i] + 1;
        }

        recIds[recCount] = newId;
        recNames[recCount] = name.Trim().Replace(";", ",");
        recCatIds[recCount] = catId;
        recPrices[recCount] = price;
        recQuantities[recCount] = qty;
        recDates[recCount] = DateTime.Now;
        recCount++;
        hasUnsavedChanges = true;
        Console.WriteLine("Запис додано.");
    }

    static void EditRecord()
    {
        Console.Write("Введіть ID запису для редагування: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Невірний ID.");
            return;
        }
        int idx = -1;
        for (int i = 0; i < recCount; i++)
        {
            if (recIds[i] == id)
            {
                idx = i;
                break;
            }
        }
        if (idx == -1)
        {
            Console.WriteLine("Запис не знайдено.");
            return;
        }

        Console.Write($"Нова назва ({recNames[idx]}): ");
        string name = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(name))
        {
            recNames[idx] = name.Trim().Replace(";", ",");
        }
        Console.Write($"Нова ціна ({recPrices[idx].ToString(CultureInfo.InvariantCulture)}): ");
        string priceStr = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(priceStr) && double.TryParse(priceStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double price) && price >= 0)
        {
            recPrices[idx] = price;
        }
        Console.Write($"Нова кількість ({recQuantities[idx]}): ");
        string qtyStr = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(qtyStr) && int.TryParse(qtyStr, out int qty) && qty >= 0)
        {
            recQuantities[idx] = qty;
        }
        hasUnsavedChanges = true;
        Console.WriteLine("Запис оновлено.");
    }

    static void DeleteRecord()
    {
        Console.Write("Введіть ID запису для видалення: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Невірний ID.");
            return;
        }
        int idx = -1;
        for (int i = 0; i < recCount; i++)
        {
            if (recIds[i] == id)
            {
                idx = i;
                break;
            }
        }
        if (idx == -1)
        {
            Console.WriteLine("Запис не знайдено.");
            return;
        }
        for (int i = idx; i < recCount - 1; i++)
        {
            recIds[i] = recIds[i + 1];
            recNames[i] = recNames[i + 1];
            recCatIds[i] = recCatIds[i + 1];
            recPrices[i] = recPrices[i + 1];
            recQuantities[i] = recQuantities[i + 1];
            recDates[i] = recDates[i + 1];
        }
        recCount--;
        hasUnsavedChanges = true;
        Console.WriteLine("Запис видалено.");
    }

    static void SaveCategories()
    {
        string path = PathTo("categories.txt");
        string[] lines = new string[catCount];
        for (int i = 0; i < catCount; i++)
        {
            lines[i] = catIds[i] + ";" + catNames[i];
        }
        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено категорій: {catCount}.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося зберегти категорії: {e.Message}");
        }
    }

    static void LoadCategories()
    {
        string path = PathTo("categories.txt");
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл категорій не знайдено, створюємо базовий довідник.");
            catCount = 0;
            catIds[catCount] = 1; catNames[catCount] = "Букети"; catCount++;
            catIds[catCount] = 2; catNames[catCount] = "Кімнатні рослини"; catCount++;
            catIds[catCount] = 3; catNames[catCount] = "Зрізані квіти"; catCount++;
            return;
        }
        try
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            catCount = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (catCount == Capacity) break;
                string[] parts = lines[i].Split(';');
                if (parts.Length != 2) continue;
                if (!int.TryParse(parts[0], out int id)) continue;
                catIds[catCount] = id;
                catNames[catCount] = parts[1];
                catCount++;
            }
            Console.WriteLine($"Завантажено категорій: {catCount}.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Помилка читання категорій: {e.Message}");
        }
    }

    static void SaveUsers()
    {
        string path = PathTo("users.txt");
        string[] lines = new string[userCount];
        for (int i = 0; i < userCount; i++)
        {
            lines[i] = userIds[i] + ";" + userLogins[i] + ";" + userPasswords[i] + ";" + userRoles[i];
        }
        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено користувачів: {userCount}.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
        }
    }

    static void LoadUsers()
    {
        string path = PathTo("users.txt");
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл користувачів не знайдено, створюємо базового адміністратора.");
            userCount = 0;
            userIds[userCount] = 1;
            userLogins[userCount] = "admin";
            userPasswords[userCount] = "admin123";
            userRoles[userCount] = "admin";
            userCount++;
            return;
        }
        try
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            userCount = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (userCount == Capacity) break;
                string[] parts = lines[i].Split(';');
                if (parts.Length != 4) continue;
                if (!int.TryParse(parts[0], out int id)) continue;
                userIds[userCount] = id;
                userLogins[userCount] = parts[1];
                userPasswords[userCount] = parts[2];
                userRoles[userCount] = parts[3];
                userCount++;
            }
            Console.WriteLine($"Завантажено користувачів: {userCount}.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Помилка читання користувачів: {e.Message}");
        }
    }

    static void SaveRecords()
    {
        string path = PathTo("records.txt");
        string[] lines = new string[recCount];
        for (int i = 0; i < recCount; i++)
        {
            lines[i] = recIds[i] + ";" + recNames[i] + ";" + recCatIds[i] + ";"
                + recPrices[i].ToString(CultureInfo.InvariantCulture) + ";"
                + recQuantities[i] + ";"
                + recDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
        }
        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
            Console.WriteLine($"Збережено записів: {recCount}.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Не вдалося зберегти записи: {e.Message}");
        }
    }

    static void LoadRecords()
    {
        string path = PathTo("records.txt");
        if (!File.Exists(path))
        {
            Console.WriteLine("Файл даних не знайдено, починаємо з порожнього сховища.");
            recCount = 0;
            return;
        }
        try
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            recCount = 0;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue;
                if (recCount == Capacity) break;
                string[] parts = lines[i].Split(';');
                if (parts.Length != 6) continue;
                if (!int.TryParse(parts[0], out int id)) continue;
                if (!int.TryParse(parts[2], out int catId)) continue;
                if (!double.TryParse(parts[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double price)) continue;
                if (!int.TryParse(parts[4], out int qty)) continue;
                if (!DateTime.TryParseExact(parts[5], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt)) continue;
                recIds[recCount] = id;
                recNames[recCount] = parts[1];
                recCatIds[recCount] = catId;
                recPrices[recCount] = price;
                recQuantities[recCount] = qty;
                recDates[recCount] = dt;
                recCount++;
            }
            Console.WriteLine($"Завантажено записів: {recCount}.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Помилка читання записів: {e.Message}");
        }
    }

    static void SaveAll()
    {
        SaveCategories();
        SaveUsers();
        SaveRecords();
        hasUnsavedChanges = false;
    }

    static void LoadAll()
    {
        LoadCategories();
        LoadUsers();
        LoadRecords();
        hasUnsavedChanges = false;
    }
}


