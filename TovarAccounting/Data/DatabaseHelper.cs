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
                    Name TEXT UNIQUE NOT NULL
                )";

            var createBrands = @"
                CREATE TABLE IF NOT EXISTS Brands (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT UNIQUE NOT NULL
                )";

            var createProducts = @"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Category TEXT NOT NULL,
                    Brand TEXT NOT NULL,
                    Flavor TEXT NOT NULL,
                    Quantity INTEGER NOT NULL,
                    PurchasePrice REAL NOT NULL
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
        }

        // Categories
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

        public void AddCategory(string name)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("INSERT INTO Categories (Name) VALUES (@name)", connection);
            cmd.Parameters.AddWithValue("@name", name);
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
                    PurchasePrice = (decimal)reader.GetDouble(5)
                });
            }
            return products;
        }

        public void AddProduct(Product product)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand(@"
                INSERT INTO Products (Category, Brand, Flavor, Quantity, PurchasePrice) 
                VALUES (@category, @brand, @flavor, @quantity, @purchasePrice)", connection);
            cmd.Parameters.AddWithValue("@category", product.Category);
            cmd.Parameters.AddWithValue("@brand", product.Brand);
            cmd.Parameters.AddWithValue("@flavor", product.Flavor);
            cmd.Parameters.AddWithValue("@quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@purchasePrice", product.PurchasePrice);
            cmd.ExecuteNonQuery();
        }

        public void UpdateProduct(Product product)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand(@"
                UPDATE Products 
                SET Category = @category, Brand = @brand, Flavor = @flavor, 
                    Quantity = @quantity, PurchasePrice = @purchasePrice 
                WHERE Id = @id", connection);
            cmd.Parameters.AddWithValue("@category", product.Category);
            cmd.Parameters.AddWithValue("@brand", product.Brand);
            cmd.Parameters.AddWithValue("@flavor", product.Flavor);
            cmd.Parameters.AddWithValue("@quantity", product.Quantity);
            cmd.Parameters.AddWithValue("@purchasePrice", product.PurchasePrice);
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

        public void AddBrand(string name)
        {
            using var connection = GetConnection();
            connection.Open();
            var cmd = new SQLiteCommand("INSERT INTO Brands (Name) VALUES (@name)", connection);
            cmd.Parameters.AddWithValue("@name", name);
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
                    PurchasePrice = (decimal)reader.GetDouble(5)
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
                "SELECT * FROM Products WHERE Category LIKE @term OR Brand LIKE @term OR Flavor LIKE @term ORDER BY Category, Brand, Flavor", connection);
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
                    PurchasePrice = (decimal)reader.GetDouble(5)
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
