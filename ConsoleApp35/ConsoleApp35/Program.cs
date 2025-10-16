using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace WarehouseApp
{
    class Program
    {
        static SqlConnection conn = null;
        static string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=warehouse;Trusted_Connection=True;";

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== СИСТЕМА УПРАВЛЕНИЯ СКЛАДОМ ===");
                Console.WriteLine("1 - Подключиться к базе данных");
                Console.WriteLine("2 - Отключиться от базы данных");
                Console.WriteLine("3 - Просмотр информации");
                Console.WriteLine("4 - Добавление данных");
                Console.WriteLine("5 - Обновление данных");
                Console.WriteLine("6 - Удаление данных");
                Console.WriteLine("7 - Аналитика и отчеты");
                Console.WriteLine("0 - Выйти");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ConnectToDatabase();
                        break;
                    case "2":
                        DisconnectFromDatabase();
                        break;
                    case "3":
                        ShowViewMenu();
                        break;
                    case "4":
                        ShowInsertMenu();
                        break;
                    case "5":
                        ShowUpdateMenu();
                        break;
                    case "6":
                        ShowDeleteMenu();
                        break;
                    case "7":
                        ShowAnalyticsMenu();
                        break;
                    case "0":
                        DisconnectFromDatabase();
                        Console.WriteLine("Завершение работы программы.");
                        return;
                    default:
                        Console.WriteLine("Некорректная команда. Попробуйте снова.");
                        break;
                }
            }
        }

        static void ConnectToDatabase()
        {
            if (conn != null && conn.State == ConnectionState.Open)
            {
                Console.WriteLine("Уже подключены к базе данных.");
                return;
            }

            conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                Console.WriteLine(" Успешное подключение к базе данных «Склад».");
                InitializeDatabase();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(" Ошибка при подключении: " + ex.Message);
                conn = null;
            }
        }

        static void DisconnectFromDatabase()
        {
            if (conn != null && conn.State == ConnectionState.Open)
            {
                conn.Close();
                Console.WriteLine(" Подключение закрыто.");
            }
            else
            {
                Console.WriteLine(" Нет активного подключения.");
            }
        }

        static void InitializeDatabase()
        {
            if (conn == null || conn.State != ConnectionState.Open)
                return;

            try
            {
                string createTablesSql = @"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ProductTypes' and xtype='U')
                    CREATE TABLE ProductTypes (
                        TypeId INT IDENTITY(1,1) PRIMARY KEY,
                        TypeName NVARCHAR(100) NOT NULL
                    );

                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Suppliers' and xtype='U')
                    CREATE TABLE Suppliers (
                        SupplierId INT IDENTITY(1,1) PRIMARY KEY,
                        SupplierName NVARCHAR(100) NOT NULL,
                        ContactInfo NVARCHAR(200)
                    );

                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' and xtype='U')
                    CREATE TABLE Products (
                        ProductId INT IDENTITY(1,1) PRIMARY KEY,
                        ProductName NVARCHAR(100) NOT NULL,
                        TypeId INT FOREIGN KEY REFERENCES ProductTypes(TypeId),
                        SupplierId INT FOREIGN KEY REFERENCES Suppliers(SupplierId),
                        Quantity INT NOT NULL,
                        CostPrice DECIMAL(10,2) NOT NULL,
                        DeliveryDate DATE NOT NULL
                    );";

                using (var command = new SqlCommand(createTablesSql, conn))
                {
                    command.ExecuteNonQuery();
                }

                // Добавляем тестовые данные, если таблицы пустые
                string checkDataSql = "SELECT COUNT(*) FROM ProductTypes";
                using (var command = new SqlCommand(checkDataSql, conn))
                {
                    int count = (int)command.ExecuteScalar();
                    if (count == 0)
                    {
                        AddTestData();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при инициализации БД: " + ex.Message);
            }
        }

        static void AddTestData()
        {
            try
            {
                string insertTestData = @"
                    INSERT INTO ProductTypes (TypeName) VALUES 
                    ('Электроника'), ('Одежда'), ('Книги'), ('Мебель');

                    INSERT INTO Suppliers (SupplierName, ContactInfo) VALUES 
                    ('ООО ТехноМир', 'тел: 111-111'), 
                    ('ИП Иванов', 'тел: 222-222'),
                    ('Издательство Книга', 'тел: 333-333'),
                    ('МебельСтрой', 'тел: 444-444');

                    INSERT INTO Products (ProductName, TypeId, SupplierId, Quantity, CostPrice, DeliveryDate) VALUES 
                    ('Ноутбук', 1, 1, 10, 50000.00, '2024-01-15'),
                    ('Смартфон', 1, 1, 25, 25000.00, '2024-02-20'),
                    ('Футболка', 2, 2, 100, 800.00, '2024-03-10'),
                    ('Джинсы', 2, 2, 50, 1500.00, '2024-03-15'),
                    ('Война и мир', 3, 3, 30, 500.00, '2024-01-20'),
                    ('Стол офисный', 4, 4, 5, 7000.00, '2024-02-28');";

                using (var command = new SqlCommand(insertTestData, conn))
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine(" Добавлены тестовые данные.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при добавлении тестовых данных: " + ex.Message);
            }
        }

        #region Просмотр информации
        static void ShowViewMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- ПРОСМОТР ИНФОРМАЦИИ ---");
                Console.WriteLine("1 - Все товары");
                Console.WriteLine("2 - Все типы товаров");
                Console.WriteLine("3 - Все поставщики");
                Console.WriteLine("4 - Товар с максимальным количеством");
                Console.WriteLine("5 - Товар с минимальным количеством");
                Console.WriteLine("6 - Товар с минимальной себестоимостью");
                Console.WriteLine("7 - Товар с максимальной себестоимостью");
                Console.WriteLine("8 - Товары по категории");
                Console.WriteLine("9 - Товары по поставщику");
                Console.WriteLine("10 - Самый старый товар");
                Console.WriteLine("11 - Среднее количество по типам");
                Console.WriteLine("0 - Назад");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": ShowAllProducts(); break;
                    case "2": ShowAllProductTypes(); break;
                    case "3": ShowAllSuppliers(); break;
                    case "4": ShowProductWithMaxQuantity(); break;
                    case "5": ShowProductWithMinQuantity(); break;
                    case "6": ShowProductWithMinCost(); break;
                    case "7": ShowProductWithMaxCost(); break;
                    case "8": ShowProductsByCategory(); break;
                    case "9": ShowProductsBySupplier(); break;
                    case "10": ShowOldestProduct(); break;
                    case "11": ShowAverageQuantityByType(); break;
                    default: Console.WriteLine(" Некорректный выбор"); break;
                }
            }
        }

        static void ShowAllProducts()
        {
            string sql = @"
                SELECT p.ProductId, p.ProductName, t.TypeName, s.SupplierName, 
                       p.Quantity, p.CostPrice, p.DeliveryDate 
                FROM Products p 
                JOIN ProductTypes t ON p.TypeId = t.TypeId 
                JOIN Suppliers s ON p.SupplierId = s.SupplierId 
                ORDER BY p.ProductName";

            ExecuteAndDisplayQuery(sql, "СПИСОК ВСЕХ ТОВАРОВ");
        }

        static void ShowAllProductTypes()
        {
            string sql = "SELECT TypeId, TypeName FROM ProductTypes ORDER BY TypeName";
            ExecuteAndDisplayQuery(sql, "СПИСОК ТИПОВ ТОВАРОВ");
        }

        static void ShowAllSuppliers()
        {
            string sql = "SELECT SupplierId, SupplierName, ContactInfo FROM Suppliers ORDER BY SupplierName";
            ExecuteAndDisplayQuery(sql, "СПИСОК ПОСТАВЩИКОВ");
        }

        static void ShowProductWithMaxQuantity()
        {
            string sql = @"
                SELECT TOP 1 p.ProductName, t.TypeName, s.SupplierName, p.Quantity 
                FROM Products p 
                JOIN ProductTypes t ON p.TypeId = t.TypeId 
                JOIN Suppliers s ON p.SupplierId = s.SupplierId 
                ORDER BY p.Quantity DESC";

            ExecuteAndDisplayQuery(sql, "ТОВАР С МАКСИМАЛЬНЫМ КОЛИЧЕСТВОМ");
        }

        static void ShowProductWithMinQuantity()
        {
            string sql = @"
                SELECT TOP 1 p.ProductName, t.TypeName, s.SupplierName, p.Quantity 
                FROM Products p 
                JOIN ProductTypes t ON p.TypeId = t.TypeId 
                JOIN Suppliers s ON p.SupplierId = s.SupplierId 
                ORDER BY p.Quantity ASC";

            ExecuteAndDisplayQuery(sql, "ТОВАР С МИНИМАЛЬНЫМ КОЛИЧЕСТВОМ");
        }

        static void ShowProductWithMinCost()
        {
            string sql = @"
                SELECT TOP 1 p.ProductName, t.TypeName, s.SupplierName, p.CostPrice 
                FROM Products p 
                JOIN ProductTypes t ON p.TypeId = t.TypeId 
                JOIN Suppliers s ON p.SupplierId = s.SupplierId 
                ORDER BY p.CostPrice ASC";

            ExecuteAndDisplayQuery(sql, "ТОВАР С МИНИМАЛЬНОЙ СЕБЕСТОИМОСТЬЮ");
        }

        static void ShowProductWithMaxCost()
        {
            string sql = @"
                SELECT TOP 1 p.ProductName, t.TypeName, s.SupplierName, p.CostPrice 
                FROM Products p 
                JOIN ProductTypes t ON p.TypeId = t.TypeId 
                JOIN Suppliers s ON p.SupplierId = s.SupplierId 
                ORDER BY p.CostPrice DESC";

            ExecuteAndDisplayQuery(sql, "ТОВАР С МАКСИМАЛЬНОЙ СЕБЕСТОИМОСТЬЮ");
        }

        static void ShowProductsByCategory()
        {
            ShowAllProductTypes();
            Console.Write("Введите ID типа товара: ");
            if (int.TryParse(Console.ReadLine(), out int typeId))
            {
                string sql = @$"
                    SELECT p.ProductName, t.TypeName, s.SupplierName, p.Quantity, p.CostPrice 
                    FROM Products p 
                    JOIN ProductTypes t ON p.TypeId = t.TypeId 
                    JOIN Suppliers s ON p.SupplierId = s.SupplierId 
                    WHERE p.TypeId = {typeId}";

                ExecuteAndDisplayQuery(sql, $"ТОВАРЫ КАТЕГОРИИ ID: {typeId}");
            }
            else
            {
                Console.WriteLine("❌ Некорректный ID");
            }
        }

        static void ShowProductsBySupplier()
        {
            ShowAllSuppliers();
            Console.Write("Введите ID поставщика: ");
            if (int.TryParse(Console.ReadLine(), out int supplierId))
            {
                string sql = @$"
                    SELECT p.ProductName, t.TypeName, s.SupplierName, p.Quantity, p.CostPrice 
                    FROM Products p 
                    JOIN ProductTypes t ON p.TypeId = t.TypeId 
                    JOIN Suppliers s ON p.SupplierId = s.SupplierId 
                    WHERE p.SupplierId = {supplierId}";

                ExecuteAndDisplayQuery(sql, $"ТОВАРЫ ПОСТАВЩИКА ID: {supplierId}");
            }
            else
            {
                Console.WriteLine("❌ Некорректный ID");
            }
        }

        static void ShowOldestProduct()
        {
            string sql = @"
                SELECT TOP 1 p.ProductName, t.TypeName, s.SupplierName, p.DeliveryDate 
                FROM Products p 
                JOIN ProductTypes t ON p.TypeId = t.TypeId 
                JOIN Suppliers s ON p.SupplierId = s.SupplierId 
                ORDER BY p.DeliveryDate ASC";

            ExecuteAndDisplayQuery(sql, "САМЫЙ СТАРЫЙ ТОВАР НА СКЛАДЕ");
        }

        static void ShowAverageQuantityByType()
        {
            string sql = @"
                SELECT t.TypeName, AVG(p.Quantity) as AverageQuantity 
                FROM Products p 
                JOIN ProductTypes t ON p.TypeId = t.TypeId 
                GROUP BY t.TypeName";

            ExecuteAndDisplayQuery(sql, "СРЕДНЕЕ КОЛИЧЕСТВО ТОВАРОВ ПО ТИПАМ");
        }
        #endregion

        #region Добавление данных
        static void ShowInsertMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- ДОБАВЛЕНИЕ ДАННЫХ ---");
                Console.WriteLine("1 - Добавить товар");
                Console.WriteLine("2 - Добавить тип товара");
                Console.WriteLine("3 - Добавить поставщика");
                Console.WriteLine("0 - Назад");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": InsertProduct(); break;
                    case "2": InsertProductType(); break;
                    case "3": InsertSupplier(); break;
                    default: Console.WriteLine(" Некорректный выбор"); break;
                }
            }
        }

        static void InsertProduct()
        {
            try
            {
                Console.Write("Название товара: ");
                string name = Console.ReadLine();
                Console.Write("ID типа товара: ");
                int typeId = int.Parse(Console.ReadLine());
                Console.Write("ID поставщика: ");
                int supplierId = int.Parse(Console.ReadLine());
                Console.Write("Количество: ");
                int quantity = int.Parse(Console.ReadLine());
                Console.Write("Себестоимость: ");
                decimal cost = decimal.Parse(Console.ReadLine());
                Console.Write("Дата поставки (гггг-мм-дд): ");
                string date = Console.ReadLine();

                string sql = @$"
                    INSERT INTO Products (ProductName, TypeId, SupplierId, Quantity, CostPrice, DeliveryDate) 
                    VALUES ('{name}', {typeId}, {supplierId}, {quantity}, {cost}, '{date}')";

                ExecuteNonQuery(sql, " Товар успешно добавлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Ошибка при добавлении товара: " + ex.Message);
            }
        }

        static void InsertProductType()
        {
            try
            {
                Console.Write("Название типа товара: ");
                string typeName = Console.ReadLine();

                string sql = $"INSERT INTO ProductTypes (TypeName) VALUES ('{typeName}')";
                ExecuteNonQuery(sql, " Тип товара успешно добавлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Ошибка при добавлении типа товара: " + ex.Message);
            }
        }

        static void InsertSupplier()
        {
            try
            {
                Console.Write("Название поставщика: ");
                string supplierName = Console.ReadLine();
                Console.Write("Контактная информация: ");
                string contactInfo = Console.ReadLine();

                string sql = $"INSERT INTO Suppliers (SupplierName, ContactInfo) VALUES ('{supplierName}', '{contactInfo}')";
                ExecuteNonQuery(sql, " Поставщик успешно добавлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Ошибка при добавлении поставщика: " + ex.Message);
            }
        }
        #endregion

        #region Обновление данных
        static void ShowUpdateMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- ОБНОВЛЕНИЕ ДАННЫХ ---");
                Console.WriteLine("1 - Обновить товар");
                Console.WriteLine("2 - Обновить поставщика");
                Console.WriteLine("3 - Обновить тип товара");
                Console.WriteLine("0 - Назад");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": UpdateProduct(); break;
                    case "2": UpdateSupplier(); break;
                    case "3": UpdateProductType(); break;
                    default: Console.WriteLine(" Некорректный выбор"); break;
                }
            }
        }

        static void UpdateProduct()
        {
            try
            {
                ShowAllProducts();
                Console.Write("Введите ID товара для обновления: ");
                int productId = int.Parse(Console.ReadLine());

                Console.Write("Новое название товара: ");
                string name = Console.ReadLine();
                Console.Write("Новый ID типа товара: ");
                int typeId = int.Parse(Console.ReadLine());
                Console.Write("Новый ID поставщика: ");
                int supplierId = int.Parse(Console.ReadLine());
                Console.Write("Новое количество: ");
                int quantity = int.Parse(Console.ReadLine());
                Console.Write("Новая себестоимость: ");
                decimal cost = decimal.Parse(Console.ReadLine());
                Console.Write("Новая дата поставки (гггг-мм-дд): ");
                string date = Console.ReadLine();

                string sql = @$"
                    UPDATE Products 
                    SET ProductName = '{name}', TypeId = {typeId}, SupplierId = {supplierId}, 
                        Quantity = {quantity}, CostPrice = {cost}, DeliveryDate = '{date}'
                    WHERE ProductId = {productId}";

                ExecuteNonQuery(sql, " Товар успешно обновлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Ошибка при обновлении товара: " + ex.Message);
            }
        }

        static void UpdateSupplier()
        {
            try
            {
                ShowAllSuppliers();
                Console.Write("Введите ID поставщика для обновления: ");
                int supplierId = int.Parse(Console.ReadLine());

                Console.Write("Новое название поставщика: ");
                string name = Console.ReadLine();
                Console.Write("Новая контактная информация: ");
                string contactInfo = Console.ReadLine();

                string sql = $"UPDATE Suppliers SET SupplierName = '{name}', ContactInfo = '{contactInfo}' WHERE SupplierId = {supplierId}";
                ExecuteNonQuery(sql, " Поставщик успешно обновлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Ошибка при обновлении поставщика: " + ex.Message);
            }
        }

        static void UpdateProductType()
        {
            try
            {
                ShowAllProductTypes();
                Console.Write("Введите ID типа товара для обновления: ");
                int typeId = int.Parse(Console.ReadLine());

                Console.Write("Новое название типа: ");
                string typeName = Console.ReadLine();

                string sql = $"UPDATE ProductTypes SET TypeName = '{typeName}' WHERE TypeId = {typeId}";
                ExecuteNonQuery(sql, " Тип товара успешно обновлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Ошибка при обновлении типа товара: " + ex.Message);
            }
        }
        #endregion

        #region Удаление данных
        static void ShowDeleteMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- УДАЛЕНИЕ ДАННЫХ ---");
                Console.WriteLine("1 - Удалить товар");
                Console.WriteLine("2 - Удалить поставщика");
                Console.WriteLine("3 - Удалить тип товара");
                Console.WriteLine("0 - Назад");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": DeleteProduct(); break;
                    case "2": DeleteSupplier(); break;
                    case "3": DeleteProductType(); break;
                    default: Console.WriteLine(" Некорректный выбор"); break;
                }
            }
        }

        static void DeleteProduct()
        {
            try
            {
                ShowAllProducts();
                Console.Write("Введите ID товара для удаления: ");
                int productId = int.Parse(Console.ReadLine());

                string sql = $"DELETE FROM Products WHERE ProductId = {productId}";
                ExecuteNonQuery(sql, " Товар успешно удален");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Ошибка при удалении товара: " + ex.Message);
            }
        }

        static void DeleteSupplier()
        {
            try
            {
                ShowAllSuppliers();
                Console.Write("Введите ID поставщика для удаления: ");
                int supplierId = int.Parse(Console.ReadLine());

                string deleteProductsSql = $"DELETE FROM Products WHERE SupplierId = {supplierId}";
                ExecuteNonQuery(deleteProductsSql, "");

                string sql = "DELETE FROM Suppliers WHERE SupplierId = {supplierId}";
                ExecuteNonQuery(sql, "  Поставщик успешно удален");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" 27 Ошибка при удалении поставщика: " + ex.Message);
            }
        }

        static void DeleteProductType()
        {
            try
            {
                ShowAllProductTypes();
                Console.Write("Введите ID типа товара для удаления: ");
                int typeId = int.Parse(Console.ReadLine());

                string deleteProductsSql = $"DELETE FROM Products WHERE TypeId = {typeId}";
                ExecuteNonQuery(deleteProductsSql, "");

                string sql = $"DELETE FROM ProductTypes WHERE TypeId = {typeId}";
                ExecuteNonQuery(sql, " Тип товара успешно удален");
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Ошибка при удалении типа товара: " + ex.Message);
            }
        }
        #endregion

        #region Аналитика и отчеты
        static void ShowAnalyticsMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- АНАЛИТИКА И ОТЧЕТЫ ---");
                Console.WriteLine("1 - Поставщик с наибольшим количеством товаров");
                Console.WriteLine("2 - Поставщик с наименьшим количеством товаров");
                Console.WriteLine("3 - Тип товаров с наибольшим количеством");
                Console.WriteLine("4 - Тип товаров с наименьшим количеством");
                Console.WriteLine("5 - Товары по количеству дней с поставки");
                Console.WriteLine("0 - Назад");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": ShowSupplierWithMaxProducts(); break;
                    case "2": ShowSupplierWithMinProducts(); break;
                    case "3": ShowTypeWithMaxProducts(); break;
                    case "4": ShowTypeWithMinProducts(); break;
                    case "5": ShowProductsByDaysSinceDelivery(); break;
                    default: Console.WriteLine("❌ Некорректный выбор"); break;
                }
            }
        }

        static void ShowSupplierWithMaxProducts()
        {
            string sql = @"
                SELECT TOP 1 s.SupplierName, SUM(p.Quantity) as TotalQuantity 
                FROM Suppliers s 
                JOIN Products p ON s.SupplierId = p.SupplierId 
                GROUP BY s.SupplierName 
                ORDER BY TotalQuantity DESC";

            ExecuteAndDisplayQuery(sql, "ПОСТАВЩИК С НАИБОЛЬШИМ КОЛИЧЕСТВОМ ТОВАРОВ");
        }

        static void ShowSupplierWithMinProducts()
        {
            string sql = @"
                SELECT TOP 1 s.SupplierName, SUM(p.Quantity) as TotalQuantity 
                FROM Suppliers s 
                JOIN Products p ON s.SupplierId = p.SupplierId 
                GROUP BY s.SupplierName 
                ORDER BY TotalQuantity ASC";

            ExecuteAndDisplayQuery(sql, "ПОСТАВЩИК С НАИМЕНЬШИМ КОЛИЧЕСТВОМ ТОВАРОВ");
        }

        static void ShowTypeWithMaxProducts()
        {
            string sql = @"
                SELECT TOP 1 t.TypeName, SUM(p.Quantity) as TotalQuantity 
                FROM ProductTypes t 
                JOIN Products p ON t.TypeId = p.TypeId 
                GROUP BY t.TypeName 
                ORDER BY TotalQuantity DESC";

            ExecuteAndDisplayQuery(sql, "ТИП ТОВАРОВ С НАИБОЛЬШИМ КОЛИЧЕСТВОМ");
        }

        static void ShowTypeWithMinProducts()
        {
            string sql = @"
                SELECT TOP 1 t.TypeName, SUM(p.Quantity) as TotalQuantity 
                FROM ProductTypes t 
                JOIN Products p ON t.TypeId = p.TypeId 
                GROUP BY t.TypeName 
                ORDER BY TotalQuantity ASC";

            ExecuteAndDisplayQuery(sql, "ТИП ТОВАРОВ С НАИМЕНЬШИМ КОЛИЧЕСТВОМ");
        }

        static void ShowProductsByDaysSinceDelivery()
        {
            Console.Write("Введите количество дней: ");
            if (int.TryParse(Console.ReadLine(), out int days))
            {
                string sql = $@"
                    SELECT p.ProductName, t.TypeName, s.SupplierName, p.DeliveryDate, 
                           DATEDIFF(day, p.DeliveryDate, GETDATE()) as DaysSinceDelivery 
                    FROM Products p 
                    JOIN ProductTypes t ON p.TypeId = t.TypeId 
                    JOIN Suppliers s ON p.SupplierId = s.SupplierId 
                    WHERE DATEDIFF(day, p.DeliveryDate, GETDATE()) >= {days} 
                    ORDER BY DaysSinceDelivery DESC";

                ExecuteAndDisplayQuery(sql, "ТОВАРЫ С ПОСТАВКИ КОТОРЫХ ПРОШЛО {days} ДНЕЙ И БОЛЬШЕ");
            }
            else
            {
                Console.WriteLine(" Некорректное количество дней");
            }
        }
        #endregion

        #region Вспомогательные методы
        static void ExecuteAndDisplayQuery(string sql, string title)
        {
            if (conn == null || conn.State != ConnectionState.Open)
            {
                Console.WriteLine(" Нет подключения к базе данных");
                return;
            }

            try
            {
                using (var command = new SqlCommand(sql, conn))
                using (var reader = command.ExecuteReader())
                {
                    Console.WriteLine($"\n=== {title} ===");

                    if (!reader.HasRows)
                    {
                        Console.WriteLine("Данные не найдены");
                        return;
                    }

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        Console.Write($"{reader.GetName(i),-20} ");
                    }
                    Console.WriteLine();
                    Console.WriteLine(new string('-', reader.FieldCount * 20));

                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            Console.Write($"{reader[i],-20} ");
                        }
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Ошибка при выполнении запроса: {ex.Message}");
            }
        }

        static void ExecuteNonQuery(string sql, string successMessage)
        {
            if (conn == null || conn.State != ConnectionState.Open)
            {
                Console.WriteLine(" Нет подключения к базе данных");
                return;
            }

            try
            {
                using (var command = new SqlCommand(sql, conn))
                {
                    int rowsAffected = command.ExecuteNonQuery();
                    if (!string.IsNullOrEmpty(successMessage))
                    {
                        Console.WriteLine(successMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(" Ошибка при выполнении операции: {ex.Message}");
            }
        }
        #endregion
    }
}