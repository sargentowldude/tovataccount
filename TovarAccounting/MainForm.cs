using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using TovarAccounting.Data;
using TovarAccounting.Models;
using TovarAccounting.Services;

namespace TovarAccounting
{
    public partial class MainForm : Form
    {
        private DatabaseHelper _db;
        private List<Product> _products;
        private List<Sale> _sales;
        private string _dbPath;
        private string _currentCategoryFilter = "";
        private string _currentSearchTerm = "";

        public MainForm()
        {
            InitializeComponent();
            InitializeDatabase();
            AutoBackup();
            LoadProducts();
            LoadCategories();
            LoadSales();
        }

        private void InitializeDatabase()
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tovar.db");
            _db = new DatabaseHelper(_dbPath);
        }

        private void LoadProducts()
        {
            if (!string.IsNullOrEmpty(_currentSearchTerm))
            {
                _products = _db.SearchProducts(_currentSearchTerm);
            }
            else if (!string.IsNullOrEmpty(_currentCategoryFilter))
            {
                _products = _db.GetProductsByCategory(_currentCategoryFilter);
            }
            else
            {
                _products = _db.GetProducts();
            }

            dgvProducts.Rows.Clear();

            foreach (var product in _products)
            {
                dgvProducts.Rows.Add(
                    product.Id,
                    product.Category,
                    product.Brand,
                    product.Flavor,
                    product.Quantity,
                    product.PurchasePrice.ToString("F2")
                );
            }

            lblTotalValue.Text = $"Общая стоимость товара: {_products.Sum(p => p.Quantity * p.PurchasePrice):F2} ₽";
        }

        private void LoadCategories()
        {
            var categories = _db.GetCategories();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Все");
            cmbCategory.Items.AddRange(categories.ToArray());
            cmbCategory.SelectedIndex = 0;
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem != null)
            {
                var selected = cmbCategory.SelectedItem.ToString();
                _currentCategoryFilter = (selected == "Все") ? "" : selected;
                _currentSearchTerm = "";
                txtSearch.Clear();
                LoadProducts();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _currentSearchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(_currentSearchTerm))
            {
                _currentCategoryFilter = "";
                cmbCategory.SelectedIndex = 0;
            }
            LoadProducts();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using var form = new ProductForm(_db, null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
                LoadCategories();
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["colId"].Value);
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                using var form = new ProductForm(_db, product);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    LoadCategories();
                }
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить выбранный товар?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["colId"].Value);
                _db.DeleteProduct(id);
                LoadProducts();
            }
        }

        private void btnSellProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для продажи", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = Convert.ToInt32(dgvProducts.SelectedRows[0].Cells["colId"].Value);
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product != null)
            {
                if (product.Quantity <= 0)
                {
                    MessageBox.Show("Товара нет в наличии", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using var form = new SaleForm(_db, product);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var quantity = form.Quantity;
                    var totalPrice = form.Sale.SalePrice;

                    var pricePerUnit = totalPrice / quantity;
                    var profitPerUnit = pricePerUnit - product.PurchasePrice;
                    var totalProfit = profitPerUnit * quantity;

                    var sale = new Sale
                    {
                        ProductId = product.Id,
                        ProductName = $"{product.Brand} - {product.Flavor} (x{quantity})",
                        SaleDate = DateTime.Now,
                        SalePrice = totalPrice,
                        Profit = totalProfit
                    };
                    _db.AddSale(sale);

                    _db.UpdateProductQuantity(product.Id, product.Quantity - quantity);
                    LoadProducts();
                    LoadSales();

                    MessageBox.Show(
                        $"Продано {quantity} шт.\n" +
                        $"Сумма продажи: {totalPrice:F2} ₽\n" +
                        $"Прибыль: {totalProfit:F2} ₽",
                        "Продажа",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void btnManageCategories_Click(object sender, EventArgs e)
        {
            using var form = new CategoriesForm(_db);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCategories();
            }
        }

        private void btnManageBrands_Click(object sender, EventArgs e)
        {
            using var form = new BrandsForm(_db);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
        }

        private void btnPriceList_Click(object sender, EventArgs e)
        {
            using var form = new PriceListForm(_db);
            form.ShowDialog();
        }

        private void btnLoadSales_Click(object sender, EventArgs e)
        {
            LoadSales();
        }

        private void LoadSales()
        {
            _sales = _db.GetSales(dtpStartDate.Value, dtpEndDate.Value);
            dgvSales.Rows.Clear();

            foreach (var sale in _sales)
            {
                dgvSales.Rows.Add(
                    sale.Id,
                    sale.ProductName,
                    sale.SaleDate.ToString("dd.MM.yyyy HH:mm"),
                    sale.SalePrice.ToString("F2"),
                    sale.Profit.ToString("F2")
                );
            }

            var totalSoldQty = _db.GetTotalSoldQuantity(dtpStartDate.Value, dtpEndDate.Value);
            lblTotalSales.Text = $"Всего продаж: {_sales.Sum(s => s.SalePrice):F2} ₽";
            lblTotalProfit.Text = $"Общая прибыль: {_sales.Sum(s => s.Profit):F2} ₽";
            lblTotalSoldQty.Text = $"Продано штук: {totalSoldQty}";
        }

        private void btnClearSales_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Удалить ВСЕ записи о продажах?\nЭто действие необратимо.",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _db.ClearAllSales();
                LoadSales();
                MessageBox.Show("Список продаж очищен", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("explorer.exe", AppDomain.CurrentDomain.BaseDirectory);
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            using var saveDialog = new SaveFileDialog
            {
                Filter = "PDF Files|*.pdf",
                Title = "Сохранить отчёт в PDF",
                FileName = $"Otchet_{DateTime.Now:yyyy-MM-dd_HH-mm}.pdf"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var pdfService = new PdfExportService();
                    pdfService.ExportToPdf(saveDialog.FileName, _products, _sales, DateTime.Now);

                    MessageBox.Show(
                        $"Отчёт успешно экспортирован!\n\n{saveDialog.FileName}",
                        "Успех",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{saveDialog.FileName}\"");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Ошибка при экспорте в PDF:\n{ex.Message}",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnExportPriceList_Click(object sender, EventArgs e)
        {
            using var saveDialog = new SaveFileDialog
            {
                Filter = "PDF Files|*.pdf",
                Title = "Сохранить прайс-лист",
                FileName = $"PriceList_{DateTime.Now:yyyy-MM-dd}.pdf"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var allProducts = _db.GetProducts();
                    var pdfService = new PdfExportService();
                    pdfService.ExportPriceListToPdf(saveDialog.FileName, allProducts);

                    MessageBox.Show(
                        $"Прайс-лист успешно экспортирован!\n\n{saveDialog.FileName}",
                        "Успех",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{saveDialog.FileName}\"");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Ошибка при экспорте прайс-листа:\n{ex.Message}",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            CreateBackup();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            RestoreBackup();
        }

        private void CreateBackup()
        {
            try
            {
                var backupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                Directory.CreateDirectory(backupFolder);

                var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                var backupFile = Path.Combine(backupFolder, $"tovar_backup_{timestamp}.db");

                File.Copy(_dbPath, backupFile, true);

                MessageBox.Show(
                    $"Резервная копия успешно создана!\n\n{backupFile}",
                    "Бэкап",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при создании бэкапа:\n{ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RestoreBackup()
        {
            var backupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");

            if (!Directory.Exists(backupFolder))
            {
                MessageBox.Show("Папка с бэкапами не найдена.\nСначала создайте резервную копию.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var backupFiles = Directory.GetFiles(backupFolder, "tovar_backup_*.db");

            if (backupFiles.Length == 0)
            {
                MessageBox.Show("Бэкапы не найдены в папке Backups",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Filter = "Backup Files|tovar_backup_*.db",
                Title = "Выберите файл для восстановления",
                InitialDirectory = backupFolder
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var result = MessageBox.Show(
                    "ВНИМАНИЕ!\n\nТекущая база данных будет заменена на выбранную.\nВсе изменения с момента бэкапа будут потеряны.\n\nПродолжить?",
                    "Подтверждение восстановления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        File.Copy(dialog.FileName, _dbPath, true);
                        MessageBox.Show(
                            "База данных успешно восстановлена!\n\nПрограмма будет перезапущена.",
                            "Восстановление",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        Application.Restart();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Ошибка при восстановлении:\n{ex.Message}",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void AutoBackup()
        {
            try
            {
                var backupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
                Directory.CreateDirectory(backupFolder);

                var today = DateTime.Now.ToString("yyyy-MM-dd");
                var todayBackup = Path.Combine(backupFolder, $"tovar_backup_{today}.db");

                // Если сегодня уже был бэкап — не делаем повторно
                if (File.Exists(todayBackup))
                    return;

                File.Copy(_dbPath, todayBackup, true);
            }
            catch
            {
                // Тихо игнорируем ошибки автобэкапа, чтобы не мешать запуску
            }
        }
    }
}
