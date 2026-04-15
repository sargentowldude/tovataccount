using System.Data.SQLite;
using TovarAccounting.Models;

namespace TovarAccounting.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        public DatabaseHelper(string dbPath)
        {
            _connectionString = $"Data Source={dbPath};Version=3;";
            CreateTables();
        }

        private SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(_connectionString);
        }

        private void CreateTables()
        {
            using var connection = GetConnection();
            connection.Open();

            var createCategories = @"
                CREATE TABLE IF NOT EXISTS Categories (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT UNIQUE NOT NULL,
                    Color TEXT DEFAULT '#CCCCCC'
                )";

            var createBrands = @"
                CREATE TABLE IF NOT EXISTS Brands (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT UNIQUE NOT NULL,
                    CategoryId INTEGER,
                    Color TEXT DEFAULT '#CCCCCC',
                    FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
                )";

            var createProducts = @"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Category TEXT NOT NULL,
                    Brand TEXT NOT NULL,
                    Flavor TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    PurchasePrice REAL NOT NULL,
                    RetailPrice REAL DEFAULT 0,
                    WholesalePrice REAL DEFAULT 0
                )";

            var createPriceList = @"
                CREATE TABLE IF NOT EXISTS PriceList (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Label TEXT NOT NULL,
                    Price REAL NOT NULL
                )";

            var createSales = @"
                CREATE TABLE IF NOT EXISTS Sales (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ProductId INTEGER NOT NULL,
                    ProductName TEXT NOT NULL,
                    SaleDate TEXT NOT NULL,
                    SalePrice REAL NOT NULL,
                    Profit REAL NOT NULL
                )";

            using var cmd = new SQLiteCommand(connection);
            cmd.CommandText = createCategories;
            cmd.ExecuteNonQuery();

            cmd.CommandText = createBrands;
            cmd.ExecuteNonQuery();

            cmd.CommandText = createProducts;
            cmd.ExecuteNonQuery();

            cmd.CommandText = createPriceList;
            cmd.ExecuteNonQuery();

            cmd.CommandText = createSales;
            cmd.ExecuteNonQuery();

            // Миграции: добавляем колонки если их нет в старой базе
            AddColumnIfNotExists(connection, "Categories", "Color", "TEXT DEFAULT '#CCCCCC'");
            AddColumnIfNotExists(connection, "Brands", "CategoryId", "INTEGER");
            AddColumnIfNotExists(connection, "Brands", "Color", "TEXT DEFAULT '#CCCCCC'");
            AddColumnIfNotExists(connection, "Products", "RetailPrice", "REAL DEFAULT 0");
            AddColumnIfNotExists(connection, "Products", "WholesalePrice", "REAL DEFAULT 0");

            // Автоматическая привязка брендов к категориям на основе существующих товаров (улучшенная C# версия)
            try
            {
                // 1. Получаем все уникальные связки Категория -> Бренд из товаров
                var productLinksCmd = new SQLiteCommand("SELECT DISTINCT TRIM(Category), TRIM(Brand) FROM Products", connection);
                var reader = productLinksCmd.ExecuteReader();
                var links = new List<(string Category, string Brand)>();
                while (reader.Read())
                {
                    links.Add((reader.GetString(0), reader.GetString(1)));
                }
                reader.Close();

                // 2. Получаем все существующие категории
                var catCmd = new SQLiteCommand("SELECT Id, Name FROM Categories", connection);
                var catReader = catCmd.ExecuteReader();
                var categories = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                while (catReader.Read())
                {
                    categories[catReader.GetString(1).Trim()] = catReader.GetInt32(0);
                }
                catReader.Close();

                // 3. Добавляем недостающие категории
                foreach (var link in links)
                {
                    if (!categories.ContainsKey(link.Category))
                    {
                        var insCat = new SQLiteCommand("INSERT INTO Categories (Name, Color) VALUES (@name, '#CCCCCC'); SELECT last_insert_rowid();", connection);
                        insCat.Parameters.AddWithValue("@name", link.Category);
                        int newCatId = Convert.ToInt32(insCat.ExecuteScalar());
                        categories[link.Category] = newCatId;
                    }
                }

                // 4. Обновляем или добавляем бренды
                var allBrandsCmd = new SQLiteCommand("SELECT Id, Name, CategoryId FROM Brands", connection);
                var allBrandsReader = allBrandsCmd.ExecuteReader();
                var brandsDict = new Dictionary<string, (int Id, int? CatId)>(StringComparer.OrdinalIgnoreCase);
                while (allBrandsReader.Read())
                {
                    int bId = allBrandsReader.GetInt32(0);
                    string bName = allBrandsReader.GetString(1).Trim();
                    int? cId = allBrandsReader.IsDBNull(2) ? (int?)null : allBrandsReader.GetInt32(2);
                    brandsDict[bName] = (bId, cId);
                }
                allBrandsReader.Close();

                foreach (var link in links)
                {
                    if (!categories.ContainsKey(link.Category)) continue;
                    int catId = categories[link.Category];
                    string brandName = link.Brand.Trim();

                    if (brandsDict.ContainsKey(brandName))
                    {
                        var brandInfo = brandsDict[brandName];
                        if (brandInfo.CatId == null)
                        {
                            var updBrand = new SQLiteCommand("UPDATE Brands SET CategoryId = @catId WHERE Id = @id", connection);
                            updBrand.Parameters.AddWithValue("@catId", catId);
                            updBrand.Parameters.AddWithValue("@id", brandInfo.Id);
                            updBrand.ExecuteNonQuery();
                            brandsDict[brandName] = (brandInfo.Id, catId); // Обновляем локальный словарь
                        }
                    }
                    else
                    {
                        var insBrand = new SQLiteCommand("INSERT INTO Brands (Name, CategoryId, Color) VALUES (@name, @catId, '#CCCCCC'); SELECT last_insert_rowid();", connection);
                        insBrand.Parameters.AddWithValue("@name", brandName);
                        insBrand.Parameters.AddWithValue("@catId", catId);
                        int newBrandId = Convert.ToInt32(insBrand.ExecuteScalar());
                        brandsDict[brandName] = (newBrandId, catId);
                    }
                }
            }
            catch { /* Игнорируем ошибки при миграции */ }
        }

        private void AddColumnIfNotExists(SQLiteConnection connection, string tableName, string columnName, string columnType)
        {
            try
            {
                var checkCmd = new SQLiteCommand($"PRAGMA table_info({tableName})", connection);
                var reader = checkCmd.ExecuteReader();
                bool exists = false;
                while (reader.Read())
                {
                    var name = reader.GetString(1);
                    if (name.Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
                reader.Close();

                if (!exists)
                {
                    var alterCmd = new SQLiteCommand($"ALTER TABLE {tableName} ADD COLUMN {columnName} {columnType}", connection);
                    alterCmd.ExecuteNonQuery();
                }
            }
            catch { /* игнорируем */ }
        }

        // Categories
        public List<(int Id, string Name, string Color)> GetCategoriesWithDetails()
        {
            var categories = new List<(int Id, string Name, string Color)>();
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT Id, Name, Color FROM Categories ORDER BY Name", connection);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                categories.Add((reader.GetInt32(0), reader.GetString(1), reader.IsDBNull(2) ? "#CCCCCC" : reader.GetString(2)));
            }
            return categories;
        }

        public List<string> GetCategories()
        {
            var categories = new List<string>();
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT Name FROM Categories ORDER BY Name", connection);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                categories.Add(reader.GetString(0));
            }
            return categories;
        }

        public void AddCategory(string name, string color = "#CCCCCC")
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("INSERT INTO Categories (Name, Color) VALUES (@name, @color)", connection);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@color", color);
            cmd.ExecuteNonQuery();
        }

        public void UpdateCategory(int id, string name, string color)
        {
            using var connection = GetConnection();
            connection.Open();

            // Сначала проверяем, не занято ли имя другим записью
            var checkCmd = new SQLiteCommand("SELECT COUNT(*) FROM Categories WHERE Name = @name AND Id != @id", connection);
            checkCmd.Parameters.AddWithValue("@name", name);
            checkCmd.Parameters.AddWithValue("@id", id);
            var exists = Convert.ToInt32(checkCmd.ExecuteScalar());
            if (exists > 0)
            {
                throw new Exception($"Категория с именем '{name}' уже существует");
            }

            var cmd = new SQLiteCommand("UPDATE Categories SET Name = @name, Color = @color WHERE Id = @id", connection);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@color", color);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteCategory(int id)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("DELETE FROM Categories WHERE Id = @id", connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteCategory(string name)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("DELETE FROM Categories WHERE Name = @name", connection);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.ExecuteNonQuery();
        }

        public string GetCategoryColor(string name)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT Color FROM Categories WHERE Name = @name", connection);
            cmd.Parameters.AddWithValue("@name", name);
            var result = cmd.ExecuteScalar();
            return result != null ? result.ToString() : "#CCCCCC";
        }

        public void SetCategoryColor(string name, string color)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("UPDATE Categories SET Color = @color WHERE Name = @name", connection);
            cmd.Parameters.AddWithValue("@color", color);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.ExecuteNonQuery();
        }

        // Products
        public List<Product> GetProducts()
        {
            var products = new List<Product>();
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT * FROM Products ORDER BY Category, Brand, Flavor", connection);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Category = reader.GetString(1),
                    Brand = reader.GetString(2),
                    Flavor = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    PurchasePrice = (decimal)reader.GetDouble(5),
                    RetailPrice = reader.IsDBNull(6) ? 0 : (decimal)reader.GetDouble(6),
                    WholesalePrice = reader.IsDBNull(7) ? 0 : (decimal)reader.GetDouble(7)
                });
            }
            return products;
        }

        public void AddProduct(Product product)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand(@"
                INSERT INTO Products (Category, Brand, Flavor, Quantity, PurchasePrice, RetailPrice, WholesalePrice)
                VALUES (@category, @brand, @flavor, @quantity, @purchasePrice, @retailPrice, @wholesalePrice)", connection);
            cmd.Parameters.AddWithValue("@category", product.Category);
            cmd.Parameters.AddWithValue("@brand", product.Brand);
            cmd.Parameters.AddWithValue("@flavor", product.Flavor);
            cmd.Parameters.AddWithValue("@quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@purchasePrice", product.PurchasePrice);
            cmd.Parameters.AddWithValue("@retailPrice", product.RetailPrice);
            cmd.Parameters.AddWithValue("@wholesalePrice", product.WholesalePrice);
            cmd.ExecuteNonQuery();
        }

        public void UpdateProduct(Product product)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand(@"
                UPDATE Products
                SET Category = @category, Brand = @brand, Flavor = @flavor,
                    Quantity = @quantity, PurchasePrice = @purchasePrice,
                    RetailPrice = @retailPrice, WholesalePrice = @wholesalePrice
                WHERE Id = @id", connection);
            cmd.Parameters.AddWithValue("@category", product.Category);
            cmd.Parameters.AddWithValue("@brand", product.Brand);
            cmd.Parameters.AddWithValue("@flavor", product.Flavor);
            cmd.Parameters.AddWithValue("@quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@purchasePrice", product.PurchasePrice);
            cmd.Parameters.AddWithValue("@retailPrice", product.RetailPrice);
            cmd.Parameters.AddWithValue("@wholesalePrice", product.WholesalePrice);
            cmd.Parameters.AddWithValue("@id", product.Id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteProduct(int id)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("DELETE FROM Products WHERE Id = @id", connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void UpdateProductQuantity(int id, int quantity)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("UPDATE Products SET Quantity = @quantity WHERE Id = @id", connection);
            cmd.Parameters.AddWithValue("@quantity", quantity);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // Sales
        public List<Sale> GetSales(DateTime? startDate = null, DateTime? endDate = null)
        {
            var sales = new List<Sale>();
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT * FROM Sales WHERE 1=1", connection);
            
            if (startDate.HasValue)
            {
                cmd.CommandText += " AND SaleDate >= @startDate";
                cmd.Parameters.AddWithValue("@startDate", startDate.Value.ToString("yyyy-MM-dd"));
            }
            if (endDate.HasValue)
            {
                cmd.CommandText += " AND SaleDate <= @endDate";
                cmd.Parameters.AddWithValue("@endDate", endDate.Value.ToString("yyyy-MM-dd"));
            }
            cmd.CommandText += " ORDER BY SaleDate DESC";
            
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                sales.Add(new Sale
                {
                    Id = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    ProductName = reader.GetString(2),
                    SaleDate = DateTime.Parse(reader.GetString(3)),
                    SalePrice = (decimal)reader.GetDouble(4),
                    Profit = (decimal)reader.GetDouble(5)
                });
            }
            return sales;
        }

        public void AddSale(Sale sale)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand(@"
                INSERT INTO Sales (ProductId, ProductName, SaleDate, SalePrice, Profit) 
                VALUES (@productId, @productName, @saleDate, @salePrice, @profit)", connection);
            cmd.Parameters.AddWithValue("@productId", sale.ProductId);
            cmd.Parameters.AddWithValue("@productName", sale.ProductName);
            cmd.Parameters.AddWithValue("@saleDate", sale.SaleDate.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@salePrice", sale.SalePrice);
            cmd.Parameters.AddWithValue("@profit", sale.Profit);
            cmd.ExecuteNonQuery();
        }

        public decimal GetTotalSales()
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT COALESCE(SUM(SalePrice), 0) FROM Sales", connection);
            return (decimal)cmd.ExecuteScalar();
        }

        public decimal GetTotalProfit()
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT COALESCE(SUM(Profit), 0) FROM Sales", connection);
            return (decimal)cmd.ExecuteScalar();
        }

        // Brands
        public List<(int Id, string Name, int? CategoryId, string Color)> GetBrandsWithDetails()
        {
            var brands = new List<(int Id, string Name, int? CategoryId, string Color)>();
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT Id, Name, CategoryId, Color FROM Brands ORDER BY Name", connection);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var catId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2);
                var color = reader.IsDBNull(3) ? "#CCCCCC" : reader.GetString(3);
                brands.Add((reader.GetInt32(0), reader.GetString(1), catId, color));
            }
            return brands;
        }

        public List<string> GetBrands()
        {
            var brands = new List<string>();
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT Name FROM Brands ORDER BY Name", connection);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                brands.Add(reader.GetString(0));
            }
            return brands;
        }

        public List<string> GetBrandsByCategoryId(int? categoryId)
        {
            var brands = new List<string>();
            using var connection = GetConnection();
            connection.Open();
            SQLiteCommand cmd;
            if (categoryId == null)
            {
                cmd = new SQLiteCommand("SELECT Name FROM Brands WHERE CategoryId IS NULL ORDER BY Name", connection);
            }
            else
            {
                // Показываем бренды привязанные к категории + непривязанные (CategoryId IS NULL)
                cmd = new SQLiteCommand("SELECT Name FROM Brands WHERE CategoryId = @categoryId OR CategoryId IS NULL ORDER BY Name", connection);
                cmd.Parameters.AddWithValue("@categoryId", categoryId.Value);
            }
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                brands.Add(reader.GetString(0));
            }
            return brands;
        }

        public void AddBrand(string name, int? categoryId = null, string color = "#CCCCCC")
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("INSERT INTO Brands (Name, CategoryId, Color) VALUES (@name, @categoryId, @color)", connection);
            cmd.Parameters.AddWithValue("@name", name);
            if (categoryId.HasValue)
                cmd.Parameters.AddWithValue("@categoryId", categoryId.Value);
            else
                cmd.Parameters.AddWithValue("@categoryId", DBNull.Value);
            cmd.Parameters.AddWithValue("@color", color);
            cmd.ExecuteNonQuery();
        }

        public void UpdateBrand(int id, string name, int? categoryId, string color)
        {
            using var connection = GetConnection();
            connection.Open();

            // 1. Получаем старое имя бренда, чтобы обновить товары
            string oldName = "";
            var getOldCmd = new SQLiteCommand("SELECT Name FROM Brands WHERE Id = @id", connection);
            getOldCmd.Parameters.AddWithValue("@id", id);
            var result = getOldCmd.ExecuteScalar();
            if (result != null) oldName = result.ToString() ?? "";

            // 2. Начинаем транзакцию для безопасности (чтобы обновилось либо всё, либо ничего)
            using var transaction = connection.BeginTransaction();
            try
            {
                // 3. Обновляем сам бренд
                var cmd = new SQLiteCommand("UPDATE Brands SET Name = @name, CategoryId = @categoryId, Color = @color WHERE Id = @id", connection);
                cmd.Parameters.AddWithValue("@name", name);
                if (categoryId.HasValue)
                    cmd.Parameters.AddWithValue("@categoryId", categoryId.Value);
                else
                    cmd.Parameters.AddWithValue("@categoryId", DBNull.Value);
                cmd.Parameters.AddWithValue("@color", color);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();

                // 4. Если имя бренда изменилось, обновляем его во всех товарах
                if (!string.IsNullOrEmpty(oldName) && !oldName.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    var updProducts = new SQLiteCommand("UPDATE Products SET Brand = @newName WHERE Brand = @oldName", connection);
                    updProducts.Parameters.AddWithValue("@newName", name);
                    updProducts.Parameters.AddWithValue("@oldName", oldName);
                    updProducts.ExecuteNonQuery();
                }

                // 5. Если категория изменилась, обновляем категорию во всех товарах этого бренда
                if (categoryId.HasValue)
                {
                    var getCatNameCmd = new SQLiteCommand("SELECT Name FROM Categories WHERE Id = @catId", connection);
                    getCatNameCmd.Parameters.AddWithValue("@catId", categoryId.Value);
                    var catNameResult = getCatNameCmd.ExecuteScalar();
                    if (catNameResult != null)
                    {
                        string newCatName = catNameResult.ToString() ?? "";
                        var updProdCats = new SQLiteCommand("UPDATE Products SET Category = @newCatName WHERE Brand = @brandName", connection);
                        updProdCats.Parameters.AddWithValue("@newCatName", newCatName);
                        updProdCats.Parameters.AddWithValue("@brandName", name); // Используем новое имя бренда
                        updProdCats.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void DeleteBrand(int id)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("DELETE FROM Brands WHERE Id = @id", connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteBrand(string name)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("DELETE FROM Brands WHERE Name = @name", connection);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.ExecuteNonQuery();
        }

        public string GetBrandColor(string name)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT Color FROM Brands WHERE Name = @name", connection);
            cmd.Parameters.AddWithValue("@name", name);
            var result = cmd.ExecuteScalar();
            return result != null ? result.ToString() : "#CCCCCC";
        }

        public int? GetBrandCategoryId(string name)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT CategoryId FROM Brands WHERE Name = @name", connection);
            cmd.Parameters.AddWithValue("@name", name);
            var result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? (int?)Convert.ToInt32(result) : null;
        }

        // Price List (глобальный список цен)
        public void AddPriceListItem(string label, decimal price)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand(@"
                INSERT INTO PriceList (Label, Price)
                VALUES (@label, @price)", connection);
            cmd.Parameters.AddWithValue("@label", label);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.ExecuteNonQuery();
        }

        public List<(int Id, string Label, decimal Price)> GetPriceList()
        {
            var items = new List<(int Id, string Label, decimal Price)>();
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT Id, Label, Price FROM PriceList ORDER BY Id", connection);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                items.Add((reader.GetInt32(0), reader.GetString(1), (decimal)reader.GetDouble(2)));
            }
            return items;
        }

        public void UpdatePriceListItem(int id, string label, decimal price)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand(@"
                UPDATE PriceList SET Label = @label, Price = @price WHERE Id = @id", connection);
            cmd.Parameters.AddWithValue("@label", label);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void DeletePriceListItem(int id)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("DELETE FROM PriceList WHERE Id = @id", connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // Filter products by category
        public List<Product> GetProductsByCategory(string category)
        {
            var products = new List<Product>();
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand(
                "SELECT * FROM Products WHERE Category = @category ORDER BY Brand, Flavor", connection);
            cmd.Parameters.AddWithValue("@category", category);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Category = reader.GetString(1),
                    Brand = reader.GetString(2),
                    Flavor = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    PurchasePrice = (decimal)reader.GetDouble(5),
                    RetailPrice = reader.IsDBNull(6) ? 0 : (decimal)reader.GetDouble(6),
                    WholesalePrice = reader.IsDBNull(7) ? 0 : (decimal)reader.GetDouble(7)
                });
            }
            return products;
        }

        // Search products
        public List<Product> SearchProducts(string searchTerm)
        {
            var products = new List<Product>();
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand(
                "SELECT * FROM Products WHERE Category LIKE @term COLLATE NOCASE OR Brand LIKE @term COLLATE NOCASE OR Flavor LIKE @term COLLATE NOCASE ORDER BY Category, Brand, Flavor", connection);
            cmd.Parameters.AddWithValue("@term", "%" + searchTerm + "%");
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Category = reader.GetString(1),
                    Brand = reader.GetString(2),
                    Flavor = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    PurchasePrice = (decimal)reader.GetDouble(5),
                    RetailPrice = reader.IsDBNull(6) ? 0 : (decimal)reader.GetDouble(6),
                    WholesalePrice = reader.IsDBNull(7) ? 0 : (decimal)reader.GetDouble(7)
                });
            }
            return products;
        }

        // Clear all sales
        public void ClearAllSales()
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("DELETE FROM Sales", connection);
            cmd.ExecuteNonQuery();
        }

        // Get total quantity of sold items
        public int GetTotalSoldQuantity(DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("SELECT ProductName FROM Sales WHERE 1=1", connection);

            if (startDate.HasValue)
            {
                cmd.CommandText += " AND SaleDate >= @startDate";
                cmd.Parameters.AddWithValue("@startDate", startDate.Value.ToString("yyyy-MM-dd"));
            }
            if (endDate.HasValue)
            {
                cmd.CommandText += " AND SaleDate <= @endDate";
                cmd.Parameters.AddWithValue("@endDate", endDate.Value.ToString("yyyy-MM-dd"));
            }

            var reader = cmd.ExecuteReader();
            int total = 0;
            while (reader.Read())
            {
                var name = reader.GetString(0);
                // Parse quantity from "Brand - Flavor (xN)" format
                var openParen = name.LastIndexOf("(x");
                var closeParen = name.LastIndexOf(")");
                if (openParen >= 0 && closeParen > openParen)
                {
                    var qtyStr = name.Substring(openParen + 2, closeParen - openParen - 2);
                    if (int.TryParse(qtyStr, out int qty))
                    {
                        total += qty;
                    }
                }
            }
            return total;
        }
    }
}
