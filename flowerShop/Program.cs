using System;

class Program
{
    const int CatCapacity = 20;
    static int[] catIds = new int[CatCapacity];
    static string[] catNames = new string[CatCapacity];
    static bool[] catActive = new bool[CatCapacity];
    static int catCount = 0;
    static int nextCatId = 1;

    const int MaxOrders = 100;
    static int[] orderIds = new int[MaxOrders];
    static string[] orderNames = new string[MaxOrders];
    static int[] orderCategoryIds = new int[MaxOrders];
    static int[] orderQuantities = new int[MaxOrders];
    static double[] orderPrices = new double[MaxOrders];
    static double[] orderTotals = new double[MaxOrders];
    static DateTime[] orderDates = new DateTime[MaxOrders];
    static int count = 0;
    static int nextOrderId = 1;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        SeedData();

        while (true)
        {
            Console.WriteLine("\n=== КВІТКОВИЙ МАГАЗИН ===");
            Console.WriteLine("1. Додати замовлення");
            Console.WriteLine("2. Переглянути замовлення");
            Console.WriteLine("3. Пошук замовлення");
            Console.WriteLine("4. Редагувати замовлення");
            Console.WriteLine("5. Видалити замовлення");
            Console.WriteLine("6. Зведена таблиця");
            Console.WriteLine("7. Довідник категорій");
            Console.WriteLine("0. Вихід");

            int choice = ReadInt("Ваш вибір: ");
            switch (choice)
            {
                case 1: AddOrder(); break;
                case 2: ShowOrders(); break;
                case 3: SearchOrders(); break;
                case 4: EditOrder(); break;
                case 5: DeleteOrder(); break;
                case 6: ShowPivotMenu(); break;
                case 7: ShowCategoryMenu(); break;
                case 0: return;
                default: Console.WriteLine("Невірний пункт меню."); break;
            }
        }
    }

    static void SeedData()
    {
        AddCategoryInternal("Троянди", true);
        AddCategoryInternal("Тюльпани", true);
        AddCategoryInternal("Букети", true);
        AddCategoryInternal("Кімнатні рослини", true);
        AddCategoryInternal("Орхідеї", false);

        AddOrderInternal("Червоні троянди", 1, 2, 850, new DateTime(2026, 1, 12));
        AddOrderInternal("Білі тюльпани", 2, 1, 450, new DateTime(2026, 2, 25));
        AddOrderInternal("Весняний мікс", 3, 1, 1200, new DateTime(2026, 3, 8));
        AddOrderInternal("Орхідея біла", 5, 1, 950, new DateTime(2026, 3, 15));
        AddOrderInternal("Фікус Бенджаміна", 4, 1, 700, new DateTime(2026, 4, 20));
        AddOrderInternal("Рожеві троянди", 1, 1, 900, new DateTime(2026, 5, 10));
    }

    static void AddCategoryInternal(string name, bool active)
    {
        catIds[catCount] = nextCatId++;
        catNames[catCount] = name;
        catActive[catCount] = active;
        catCount++;
    }

    static void AddOrderInternal(string name, int catId, int qty, double price, DateTime date)
    {
        orderIds[count] = nextOrderId++;
        orderNames[count] = name;
        orderCategoryIds[count] = catId;
        orderQuantities[count] = qty;
        orderPrices[count] = price;
        orderTotals[count] = qty * price;
        orderDates[count] = date;
        count++;
    }

    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.WriteLine("Поле не може бути порожнім.");
        }
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int val)) return val;
            Console.WriteLine("Введіть ціле число.");
        }
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double val) && val > 0) return val;
            Console.WriteLine("Введіть додатне число.");
        }
    }

    static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParse(Console.ReadLine(), out DateTime dt)) return dt;
            Console.WriteLine("Невірний формат дати (рррр-мм-дд).");
        }
    }

    static string CategoryName(int id)
    {
        for (int i = 0; i < catCount; i++)
        {
            if (catIds[i] == id) return catNames[i];
        }
        return "(невідома)";
    }

    static int CategoryIndex(int id)
    {
        for (int i = 0; i < catCount; i++)
        {
            if (catIds[i] == id) return i;
        }
        return -1;
    }

    static void ShowCategoryMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== ДОВІДНИК КАТЕГОРІЙ ===");
            Console.WriteLine("1. Переглянути всі категорії");
            Console.WriteLine("2. Додати категорію");
            Console.WriteLine("3. Вимкнути категорію");
            Console.WriteLine("0. Назад");

            int choice = ReadInt("Ваш вибір: ");
            switch (choice)
            {
                case 1: ShowCategories(); break;
                case 2: AddCategory(); break;
                case 3: DeactivateCategory(); break;
                case 0: return;
                default: Console.WriteLine("Невірний пункт меню."); break;
            }
        }
    }

    static void ShowCategories()
    {
        if (catCount == 0)
        {
            Console.WriteLine("Довідник категорій порожній.");
            return;
        }
        Console.WriteLine($"\n{"Код",-5}{"Назва",-22}{"Статус"}");
        for (int i = 0; i < catCount; i++)
        {
            string status = catActive[i] ? "Активна" : "Вимкнена";
            Console.WriteLine($"{catIds[i],-5}{catNames[i],-22}{status}");
        }
    }

    static void AddCategory()
    {
        if (catCount == CatCapacity)
        {
            Console.WriteLine("Довідник заповнений.");
            return;
        }
        string name = ReadText("Назва категорії: ");
        for (int i = 0; i < catCount; i++)
        {
            if (catNames[i].ToLower() == name.ToLower())
            {
                Console.WriteLine("Така категорія вже є.");
                return;
            }
        }
        catIds[catCount] = nextCatId;
        catNames[catCount] = name;
        catActive[catCount] = true;
        catCount++;
        nextCatId++;
        Console.WriteLine("Категорію додано.");
    }

    static void DeactivateCategory()
    {
        ShowCategories();
        if (catCount == 0) return;
        int id = ReadInt("Код категорії для вимкнення: ");
        int idx = CategoryIndex(id);
        if (idx == -1)
        {
            Console.WriteLine("Категорію не знайдено.");
            return;
        }
        if (!catActive[idx])
        {
            Console.WriteLine("Категорія вже вимкнена.");
            return;
        }
        catActive[idx] = false;
        Console.WriteLine("Категорію вимкнено.");
    }

    static int ChooseActiveCategory()
    {
        int activeCount = 0;
        Console.WriteLine("\nДоступні категорії:");
        for (int i = 0; i < catCount; i++)
        {
            if (catActive[i])
            {
                Console.WriteLine($"{catIds[i]}. {catNames[i]}");
                activeCount++;
            }
        }
        if (activeCount == 0)
        {
            Console.WriteLine("Немає активних категорій.");
            return -1;
        }
        while (true)
        {
            int id = ReadInt("Оберіть код категорії: ");
            int idx = CategoryIndex(id);
            if (idx >= 0 && catActive[idx]) return id;
            Console.WriteLine("Категорія не існує або вимкнена.");
        }
    }

    static void AddOrder()
    {
        if (count == MaxOrders)
        {
            Console.WriteLine("Сховище замовлень заповнене.");
            return;
        }
        int catId = ChooseActiveCategory();
        if (catId == -1) return;

        string name = ReadText("Назва товару: ");
        int qty = ReadInt("Кількість: ");
        if (qty <= 0)
        {
            Console.WriteLine("Кількість має бути більшою за 0.");
            return;
        }
        double price = ReadDouble("Ціна за одиницю: ");
        DateTime date = ReadDate("Дата (рррр-мм-дд): ");

        AddOrderInternal(name, catId, qty, price, date);
        Console.WriteLine("Замовлення додано.");
    }

    static void ShowOrders()
    {
        if (count == 0)
        {
            Console.WriteLine("Сховище замовлень порожнє.");
            return;
        }
        Console.WriteLine($"\n{"ID",-5}{"Товар",-20}{"Категорія",-18}{"К-сть",-7}{"Ціна",-10}{"Сума",-10}{"Дата"}");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{orderIds[i],-5}{orderNames[i],-20}{CategoryName(orderCategoryIds[i]),-18}{orderQuantities[i],-7}{orderPrices[i],-10:0.00}{orderTotals[i],-10:0.00}{orderDates[i]:dd.MM.yyyy}");
        }
    }

    static void SearchOrders()
    {
        string query = ReadText("Пошук за назвою товару: ").ToLower();
        bool found = false;
        for (int i = 0; i < count; i++)
        {
            if (orderNames[i].ToLower().Contains(query))
            {
                Console.WriteLine($"{orderIds[i]} | {orderNames[i]} | {CategoryName(orderCategoryIds[i])} | {orderTotals[i]:0.00} грн | {orderDates[i]:dd.MM.yyyy}");
                found = true;
            }
        }
        if (!found) Console.WriteLine("Записів не знайдено.");
    }

    static int FindOrderIndex(int id)
    {
        for (int i = 0; i < count; i++)
        {
            if (orderIds[i] == id) return i;
        }
        return -1;
    }

    static void EditOrder()
    {
        ShowOrders();
        if (count == 0) return;
        int id = ReadInt("ID замовлення для редагування: ");
        int idx = FindOrderIndex(id);
        if (idx == -1)
        {
            Console.WriteLine("Замовлення не знайдено.");
            return;
        }
        int catId = ChooseActiveCategory();
        if (catId != -1) orderCategoryIds[idx] = catId;
        orderNames[idx] = ReadText("Нова назва товару: ");
        orderQuantities[idx] = ReadInt("Нова кількість: ");
        orderPrices[idx] = ReadDouble("Нова ціна: ");
        orderTotals[idx] = orderQuantities[idx] * orderPrices[idx];
        orderDates[idx] = ReadDate("Нова дата (рррр-мм-дд): ");
        Console.WriteLine("Замовлення оновлено.");
    }

    static void DeleteOrder()
    {
        ShowOrders();
        if (count == 0) return;
        int id = ReadInt("ID замовлення для видалення: ");
        int idx = FindOrderIndex(id);
        if (idx == -1)
        {
            Console.WriteLine("Замовлення не знайдено.");
            return;
        }
        for (int i = idx; i < count - 1; i++)
        {
            orderIds[i] = orderIds[i + 1];
            orderNames[i] = orderNames[i + 1];
            orderCategoryIds[i] = orderCategoryIds[i + 1];
            orderQuantities[i] = orderQuantities[i + 1];
            orderPrices[i] = orderPrices[i + 1];
            orderTotals[i] = orderTotals[i + 1];
            orderDates[i] = orderDates[i + 1];
        }
        count--;
        Console.WriteLine("Замовлення видалено.");
    }

    static void ShowPivotMenu()
    {
        Console.WriteLine("\n1. Зведена таблиця: кількість замовлень");
        Console.WriteLine("2. Зведена таблиця: сума продажів (грн)");
        int mode = ReadInt("Оберіть режим: ");
        if (mode == 1) PrintPivotTable(false);
        else if (mode == 2) PrintPivotTable(true);
        else Console.WriteLine("Невірний вибір.");
    }

    static double[,] BuildGrid(bool byAmount)
    {
        double[,] grid = new double[catCount, 12];
        for (int k = 0; k < count; k++)
        {
            int row = CategoryIndex(orderCategoryIds[k]);
            int col = orderDates[k].Month - 1;
            if (row >= 0 && col >= 0 && col < 12)
            {
                if (byAmount)
                    grid[row, col] += orderTotals[k];
                else
                    grid[row, col] += 1;
            }
        }
        return grid;
    }

    static void PrintPivotTable(bool byAmount)
    {
        if (catCount == 0)
        {
            Console.WriteLine("Довідник категорій порожній.");
            return;
        }
        if (count == 0)
        {
            Console.WriteLine("Сховище замовлень порожнє.");
            return;
        }
        double[,] grid = BuildGrid(byAmount);
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        string mode = byAmount ? "СУМА (грн)" : "КІЛЬКІСТЬ ЗАМОВЛЕНЬ";
        Console.WriteLine($"\n=== ЗВЕДЕНА ТАБЛИЦЯ: {mode} ===");
        Console.Write($"{"Категорія",-18}");
        for (int m = 1; m <= 12; m++)
            Console.Write($"{m,6}");
        Console.WriteLine($"{"Разом",9}");

        double[] colTotals = new double[cols];
        double sumRowTotals = 0;
        for (int i = 0; i < rows; i++)
        {
            double rowTotal = 0;
            Console.Write($"{catNames[i],-18}");
            for (int j = 0; j < cols; j++)
            {
                rowTotal += grid[i, j];
                colTotals[j] += grid[i, j];
                if (byAmount)
                    Console.Write($"{grid[i, j],6:0}");
                else
                    Console.Write($"{(int)grid[i, j],6}");
            }
            sumRowTotals += rowTotal;
            if (byAmount)
                Console.WriteLine($"{rowTotal,9:0.00}");
            else
                Console.WriteLine($"{(int)rowTotal,9}");
        }

        double sumColTotals = 0;
        Console.Write($"{"Разом",-18}");
        for (int j = 0; j < cols; j++)
        {
            sumColTotals += colTotals[j];
            if (byAmount)
                Console.Write($"{colTotals[j],6:0}");
            else
                Console.Write($"{(int)colTotals[j],6}");
        }
        if (byAmount)
            Console.WriteLine($"{sumColTotals,9:0.00}");
        else
            Console.WriteLine($"{(int)sumColTotals,9}");

        Console.WriteLine($"\nПеревірка: сума рядків = {sumRowTotals}, сума стовпців = {sumColTotals}");
        if (Math.Abs(sumRowTotals - sumColTotals) < 0.0001)
            Console.WriteLine("Підсумки збігаються.");
        else
            Console.WriteLine("Увага: виявлено розбіжність!");
    }
}


