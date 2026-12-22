using System;
using System.Globalization;
using System.Text;

class Program
{
    const int FlowerCapacity = 100;
    const int UserCapacity = 50;

    static int[] flowerIds = new int[FlowerCapacity];
    static string[] flowerNames = new string[FlowerCapacity];
    static string[] flowerColors = new string[FlowerCapacity];
    static decimal[] flowerPrices = new decimal[FlowerCapacity];
    static int[] flowerCounts = new int[FlowerCapacity];
    static int flowerCount = 0;
    static int nextFlowerId = 1;

    static int[] userIds = new int[UserCapacity];
    static string[] logins = new string[UserCapacity];
    static int[] hashes = new int[UserCapacity];
    static string[] fullNames = new string[UserCapacity];
    static string[] roles = new string[UserCapacity];
    static bool[] userActive = new bool[UserCapacity];
    static int userCount = 0;
    static int nextUserId = 1;

    static int currentUserIndex = -1;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        SeedDefaultAdmin();
        SeedFlowers();

        while (true)
        {
            if (currentUserIndex == -1)
            {
                ShowAuthMenu();
            }
            else
            {
                ShowMainMenu();
            }
        }
    }

    static void SeedDefaultAdmin()
    {
        if (userCount == 0)
        {
            userIds[0] = nextUserId++;
            logins[0] = "admin";
            hashes[0] = PasswordHash("admin1");
            fullNames[0] = "Головний Адміністратор";
            roles[0] = "адміністратор";
            userActive[0] = true;
            userCount = 1;
        }
    }

    static void SeedFlowers()
    {
        AddFlowerInternal("Троянда", "Червона", 75.50m, 40);
        AddFlowerInternal("Тюльпан", "Жовтий", 45.00m, 60);
        AddFlowerInternal("Орхідея", "Біла", 320.00m, 12);
        AddFlowerInternal("Півонія", "Рожева", 110.00m, 25);
    }

    static void AddFlowerInternal(string name, string color, decimal price, int count)
    {
        if (flowerCount == FlowerCapacity) return;
        flowerIds[flowerCount] = nextFlowerId++;
        flowerNames[flowerCount] = name;
        flowerColors[flowerCount] = color;
        flowerPrices[flowerCount] = price;
        flowerCounts[flowerCount] = count;
        flowerCount++;
    }

    static void ShowAuthMenu()
    {
        Console.WriteLine("\n=== КВІТКОВИЙ МАГАЗИН ===");
        Console.WriteLine("1. Увійти");
        Console.WriteLine("2. Зареєструватися");
        Console.WriteLine("0. Вихід");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                int idx = Login();
                if (idx != -1)
                {
                    currentUserIndex = idx;
                    Console.WriteLine($"Вхід виконано. Роль: {roles[currentUserIndex]}.");
                }
                break;
            case "2":
                Register();
                break;
            case "0":
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Невідомий пункт меню.");
                break;
        }
    }

    static void ShowMainMenu()
    {
        bool isAdmin = IsAdmin();
        Console.WriteLine($"\n=== МЕНЮ ({fullNames[currentUserIndex]} | {roles[currentUserIndex]}) ===");
        Console.WriteLine("1. Перегляд каталогу квітів");
        Console.WriteLine("2. Пошук квітів");
        Console.WriteLine("3. Зведена таблиця");
        if (isAdmin)
        {
            Console.WriteLine("4. Додати квітку");
            Console.WriteLine("5. Змінити квітку");
            Console.WriteLine("6. Видалити квітку");
            Console.WriteLine("7. Дослід кодів символів та UTF-8");
            Console.WriteLine("8. Змінити пароль");
        }
        else
        {
            Console.WriteLine("4. Змінити пароль");
        }
        Console.WriteLine("0. Вийти з акаунта");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        if (!isAdmin)
        {
            switch (choice)
            {
                case "1": ViewFlowers(); break;
                case "2": SearchFlowers(); break;
                case "3": SummaryTable(); break;
                case "4": ChangePassword(); break;
                case "0": currentUserIndex = -1; break;
                default: Console.WriteLine("Невідомий пункт меню або недостатньо прав."); break;
            }
        }
        else
        {
            switch (choice)
            {
                case "1": ViewFlowers(); break;
                case "2": SearchFlowers(); break;
                case "3": SummaryTable(); break;
                case "4": AddFlower(); break;
                case "5": EditFlower(); break;
                case "6": DeleteFlower(); break;
                case "7": AnalyzeTextCodes(); break;
                case "8": ChangePassword(); break;
                case "0": currentUserIndex = -1; break;
                default: Console.WriteLine("Невідомий пункт меню."); break;
            }
        }
    }

    static bool IsAdmin()
    {
        return currentUserIndex != -1 && roles[currentUserIndex] == "адміністратор";
    }

    static bool RequireAdmin()
    {
        if (!IsAdmin())
        {
            Console.WriteLine("Доступ заборонено. Потрібні права адміністратора.");
            return false;
        }
        return true;
    }

    static int PasswordHash(string password)
    {
        int hash = 7;
        for (int i = 0; i < password.Length; i++)
        {
            hash = hash * 31 + (int)password[i];
        }
        return hash;
    }

    static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        string password = "";
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
                continue;
            }
            password += key.KeyChar;
            Console.Write("*");
        }
    }

    static string ReadText(string prompt, int minLen, int maxLen)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            if (input.Length >= minLen && input.Length <= maxLen)
            {
                return input;
            }
            Console.WriteLine($"Введіть рядок довжиною від {minLen} до {maxLen} символів.");
        }
    }

    static bool Register()
    {
        if (userCount == UserCapacity)
        {
            Console.WriteLine("Більше користувачів додати не можна.");
            return false;
        }

        string login = ReadText("Логін: ", 3, 20);
        for (int i = 0; i < userCount; i++)
        {
            if (logins[i].ToLower() == login.ToLower())
            {
                Console.WriteLine("Такий логін уже зайнятий.");
                return false;
            }
        }

        string password = ReadPassword("Пароль: ");
        if (password.Length < 4)
        {
            Console.WriteLine("Пароль закороткий.");
            return false;
        }

        userIds[userCount] = nextUserId;
        logins[userCount] = login;
        hashes[userCount] = PasswordHash(password);
        fullNames[userCount] = ReadText("Прізвище та ім'я: ", 2, 40);
        roles[userCount] = "користувач";
        userActive[userCount] = true;
        userCount++;
        nextUserId++;

        Console.WriteLine($"Користувача {login} створено.");
        return true;
    }

    static int Login()
    {
        string login = ReadText("Логін: ", 1, 20);
        string password = ReadPassword("Пароль: ");
        int hash = PasswordHash(password);

        for (int i = 0; i < userCount; i++)
        {
            if (logins[i].ToLower() == login.ToLower()
                && hashes[i] == hash
                && userActive[i])
            {
                return i;
            }
        }

        Console.WriteLine("Неправильний логін або пароль.");
        return -1;
    }

    static void ChangePassword()
    {
        if (currentUserIndex == -1) return;

        string currentPassword = ReadPassword("Поточний пароль: ");
        if (PasswordHash(currentPassword) != hashes[currentUserIndex])
        {
            Console.WriteLine("Поточний пароль неправильний.");
            return;
        }

        string newPassword1 = ReadPassword("Новий пароль: ");
        if (newPassword1.Length < 4)
        {
            Console.WriteLine("Новий пароль закороткий (мінімум 4 символи).");
            return;
        }

        string newPassword2 = ReadPassword("Повторіть новий пароль: ");
        if (newPassword1 != newPassword2)
        {
            Console.WriteLine("Нові паролі не збігаються.");
            return;
        }

        hashes[currentUserIndex] = PasswordHash(newPassword1);
        Console.WriteLine("Пароль успішно змінено.");
    }

    static void AnalyzeTextCodes()
    {
        if (!RequireAdmin()) return;

        Console.Write("Введіть рядок для аналізу: ");
        string text = Console.ReadLine() ?? "";

        Console.WriteLine("\n{0,-8} | {1,-12} | {2,-10}", "Символ", "Код Unicode", "Байтів UTF-8");
        Console.WriteLine(new string('-', 36));

        int totalRunes = 0;
        int totalBytes = 0;

        for (int i = 0; i < text.Length; i++)
        {
            int codePoint;
            string display;
            if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                display = text.Substring(i, 2);
                i++;
            }
            else
            {
                codePoint = (int)text[i];
                display = text[i].ToString();
            }

            int byteCount = Encoding.UTF8.GetByteCount(display);
            totalRunes++;
            totalBytes += byteCount;
            Console.WriteLine("{0,-8} | {1,-12} | {2,-10}", display, codePoint, byteCount);
        }

        Console.WriteLine(new string('-', 36));
        Console.WriteLine($"Всього символів: {totalRunes}, у UTF-16 (Length): {text.Length}, байтів у UTF-8: {totalBytes}");
    }

    static void ViewFlowers()
    {
        if (currentUserIndex == -1) return;
        Console.WriteLine("\n{0,-4} | {1,-15} | {2,-12} | {3,10} | {4,8}", "ID", "Назва", "Колір", "Ціна, грн", "К-сть");
        Console.WriteLine(new string('-', 60));
        for (int i = 0; i < flowerCount; i++)
        {
            Console.WriteLine("{0,-4} | {1,-15} | {2,-12} | {3,10:F2} | {4,8}",
                flowerIds[i], flowerNames[i], flowerColors[i], flowerPrices[i], flowerCounts[i]);
        }
    }

    static void SearchFlowers()
    {
        if (currentUserIndex == -1) return;
        string query = ReadText("Пошук за назвою або кольором: ", 1, 30).ToLower();
        bool found = false;
        Console.WriteLine("\n{0,-4} | {1,-15} | {2,-12} | {3,10} | {4,8}", "ID", "Назва", "Колір", "Ціна, грн", "К-сть");
        Console.WriteLine(new string('-', 60));
        for (int i = 0; i < flowerCount; i++)
        {
            if (flowerNames[i].ToLower().Contains(query) || flowerColors[i].ToLower().Contains(query))
            {
                Console.WriteLine("{0,-4} | {1,-15} | {2,-12} | {3,10:F2} | {4,8}",
                    flowerIds[i], flowerNames[i], flowerColors[i], flowerPrices[i], flowerCounts[i]);
                found = true;
            }
        }
        if (!found)
        {
            Console.WriteLine("Нічого не знайдено.");
        }
    }

    static void SummaryTable()
    {
        if (currentUserIndex == -1) return;
        int totalQty = 0;
        decimal totalValue = 0m;
        for (int i = 0; i < flowerCount; i++)
        {
            totalQty += flowerCounts[i];
            totalValue += flowerPrices[i] * flowerCounts[i];
        }
        Console.WriteLine("\n=== ЗВЕДЕНА ТАБЛИЦЯ ===");
        Console.WriteLine($"Кількість позицій: {flowerCount}");
        Console.WriteLine($"Загальна кількість квітів: {totalQty}");
        Console.WriteLine($"Загальна вартість складу: {totalValue:F2} грн");
    }

    static void AddFlower()
    {
        if (!RequireAdmin()) return;
        if (flowerCount == FlowerCapacity)
        {
            Console.WriteLine("Склад переповнено.");
            return;
        }
        string name = ReadText("Назва квітки: ", 2, 30);
        string color = ReadText("Колір: ", 2, 20);
        Console.Write("Ціна: ");
        if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
        {
            Console.WriteLine("Некоректна ціна.");
            return;
        }
        Console.Write("Кількість: ");
        if (!int.TryParse(Console.ReadLine(), out int qty) || qty < 0)
        {
            Console.WriteLine("Некоректна кількість.");
            return;
        }
        AddFlowerInternal(name, color, price, qty);
        Console.WriteLine("Квітку додано.");
    }

    static void EditFlower()
    {
        if (!RequireAdmin()) return;
        ViewFlowers();
        Console.Write("Введіть ID квітки для зміни: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        int idx = -1;
        for (int i = 0; i < flowerCount; i++)
        {
            if (flowerIds[i] == id)
            {
                idx = i;
                break;
            }
        }
        if (idx == -1)
        {
            Console.WriteLine("Квітку не знайдено.");
            return;
        }

        flowerNames[idx] = ReadText($"Нова назва ({flowerNames[idx]}): ", 2, 30);
        flowerColors[idx] = ReadText($"Новий колір ({flowerColors[idx]}): ", 2, 20);
        Console.Write($"Нова ціна ({flowerPrices[idx]:F2}): ");
        if (decimal.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) && price > 0)
        {
            flowerPrices[idx] = price;
        }
        Console.Write($"Нова кількість ({flowerCounts[idx]}): ");
        if (int.TryParse(Console.ReadLine(), out int qty) && qty >= 0)
        {
            flowerCounts[idx] = qty;
        }
        Console.WriteLine("Дані оновлено.");
    }

    static void DeleteFlower()
    {
        if (!RequireAdmin()) return;
        ViewFlowers();
        Console.Write("Введіть ID квітки для видалення: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        int idx = -1;
        for (int i = 0; i < flowerCount; i++)
        {
            if (flowerIds[i] == id)
            {
                idx = i;
                break;
            }
        }
        if (idx == -1)
        {
            Console.WriteLine("Квітку не знайдено.");
            return;
        }

        for (int i = idx; i < flowerCount - 1; i++)
        {
            flowerIds[i] = flowerIds[i + 1];
            flowerNames[i] = flowerNames[i + 1];
            flowerColors[i] = flowerColors[i + 1];
            flowerPrices[i] = flowerPrices[i + 1];
            flowerCounts[i] = flowerCounts[i + 1];
        }
        flowerCount--;
        Console.WriteLine("Квітку видалено.");
    }
}


