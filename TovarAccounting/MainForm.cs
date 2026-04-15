using System;
using System.Collections.Generic;
using System.Drawing;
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
        private string _currentBrandFilter = "";
        private string _currentSearchTerm = "";
        private string _currentLetterFilter = "";

        public MainForm()
        {
            InitializeComponent();
            InitializeDatabase();
            AutoBackup();
            LoadProducts();
            LoadCategories();
            LoadBrands(); // Загружаем все бренды (без фильтрации)
            LoadSales();
            SetupLetterButtons();
            SetupCellColoring();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            // 1. Поле поиска
            txtSearch.PlaceholderText = "🔍 Поиск по названию, бренду или вкусу...";
            txtSearch.Font = new Font("Segoe UI", 10f);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            // 2. Плоские кнопки верхней панели
            Button[] topButtons = { btnAddProduct, btnEditProduct, btnDeleteProduct, btnSellProduct, btnSetPrices, btnManageCategories, btnManageBrands, btnPriceList, btnExportSelectedPricePdf };
            foreach (var btn in topButtons)
            {
                if (btn == null) continue;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.FromArgb(240, 245, 250); // Светло-голубой фон
                btn.ForeColor = Color.FromArgb(30, 30, 30);
                btn.Cursor = Cursors.Hand;
                btn.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 235, 255);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 220, 245);
            }

            // Акценты для основных кнопок
            if (btnAddProduct != null) { btnAddProduct.BackColor = Color.FromArgb(225, 245, 225); btnAddProduct.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 235, 200); } // Светло-зеленый
            if (btnSellProduct != null) { btnSellProduct.BackColor = Color.FromArgb(255, 240, 225); btnSellProduct.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 225, 200); } // Светло-оранжевый
            if (btnDeleteProduct != null) { btnDeleteProduct.BackColor = Color.FromArgb(255, 235, 235); btnDeleteProduct.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 215, 215); } // Светло-красный
            if (btnExportSelectedPricePdf != null) { btnExportSelectedPricePdf.BackColor = Color.FromArgb(245, 235, 255); btnExportSelectedPricePdf.FlatAppearance.MouseOverBackColor = Color.FromArgb(235, 220, 255); } // Светло-фиолетовый

            // 3. Таблица DataGridView (Zebra, отступы, без границ)
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 245, 255);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gray;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvProducts.ColumnHeadersHeight = 40;
            dgvProducts.RowTemplate.Height = 35;
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 252, 252);
            dgvProducts.GridColor = Color.FromArgb(240, 240, 240);
        }

        private void InitializeDatabase()
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tovar.db");
            _db = new DatabaseHelper(_dbPath);
        }

        #region Letter filter buttons
        private void SetupLetterButtons()
        {
            var russianLetters = "АБВГДЕЖЗИКЛМНОПРСТУФХЦЧШЩЭЮЯ".ToCharArray();
            int startX = 15;
            int startY = 90; // Опустили чуть ниже
            int btnWidth = 30; // Чуть шире
            int btnHeight = 32; // Увеличили высоту для букв

            var btnAll = new Button
            {
                Text = "Все",
                Location = new Point(startX, startY),
                Size = new Size(btnWidth + 15, btnHeight),
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                Tag = "",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 215), // Активный цвет по умолчанию
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAll.FlatAppearance.BorderSize = 0;
            btnAll.Click += LetterButton_Click;
            tabProducts.Controls.Add(btnAll);
            btnAll.BringToFront();

            int x = startX + btnWidth + 14;
            foreach (var letter in russianLetters)
            {
                var btn = new Button
                {
                    Text = letter.ToString(),
                    Location = new Point(x, startY),
                    Size = new Size(btnWidth, btnHeight),
                    Font = new Font("Segoe UI", 7.5f),
                    Tag = letter.ToString(),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 240, 255);
                btn.Click += LetterButton_Click;
                tabProducts.Controls.Add(btn);
                btn.BringToFront();
                x += btnWidth + 1;
            }
        }

        private void LetterButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                _currentLetterFilter = btn.Tag?.ToString() ?? "";
                LoadProducts();

                // Подсветка активной кнопки
                foreach (Control c in tabProducts.Controls)
                {
                    if (c is Button b && b.Tag != null)
                    {
                        if (b.Tag.ToString() == _currentLetterFilter)
                        {
                            b.BackColor = Color.FromArgb(0, 120, 215);
                            b.ForeColor = Color.White;
                            b.Font = new Font(b.Font, FontStyle.Bold);
                        }
                        else
                        {
                            b.BackColor = Color.White;
                            b.ForeColor = Color.Black;
                            b.Font = new Font(b.Font, FontStyle.Regular);
                        }
                    }
                }
            }
        }
        #endregion

        #region Cell coloring
        private void SetupCellColoring()
        {
            dgvProducts.CellPainting -= DgvProducts_CellPainting;
            dgvProducts.CellPainting += DgvProducts_CellPainting;
        }

        private void DgvProducts_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = dgvProducts.Rows[e.RowIndex];
            if (row.DataBoundItem is not Product product) return;

            // Определяем цвет категории
            var catColor = _db.GetCategoryColor(product.Category);
            var brandColor = _db.GetBrandColor(product.Brand);

            // Подсвечиваем ячейку категории цветом категории, бренда — цветом бренда
            var colName = dgvProducts.Columns[e.ColumnIndex].Name;
            if (colName == "colCategory" && catColor != "#CCCCCC")
            {
                ApplyCellColor(e, catColor);
            }
            else if (colName == "colBrand" && brandColor != "#CCCCCC")
            {
                ApplyCellColor(e, brandColor);
            }
        }

        private void ApplyCellColor(DataGridViewCellPaintingEventArgs e, string hexColor)
        {
            try
            {
                var bgColor = ColorTranslator.FromHtml(hexColor);
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentBackground);

                using var brush = new SolidBrush(bgColor);
                e.Graphics.FillRectangle(brush, e.CellBounds);

                e.PaintContent(e.CellBounds);
                e.Handled = true;
            }
            catch { }
        }
        #endregion

        private void LoadProducts()
        {
            if (!string.IsNullOrEmpty(_currentSearchTerm))
            {
                _products = _db.SearchProducts(_currentSearchTerm);
            }
            else if (!string.IsNullOrEmpty(_currentLetterFilter))
            {
                _products = _db.GetProducts()
                    .Where(p => p.Brand.StartsWith(_currentLetterFilter, StringComparison.OrdinalIgnoreCase) ||
                                p.Flavor.StartsWith(_currentLetterFilter, StringComparison.OrdinalIgnoreCase) ||
                                p.Category.StartsWith(_currentLetterFilter, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            else
            {
                _products = _db.GetProducts();
            }

            // Применяем фильтр категории
            if (!string.IsNullOrEmpty(_currentCategoryFilter))
            {
                _products = _products.Where(p => p.Category == _currentCategoryFilter).ToList();
            }

            // Применяем фильтр бренда
            if (!string.IsNullOrEmpty(_currentBrandFilter))
            {
                _products = _products.Where(p => p.Brand == _currentBrandFilter).ToList();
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
            cmbCategory.SelectedIndexChanged -= cmbCategory_SelectedIndexChanged;
            var categories = _db.GetCategories();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Все");
            cmbCategory.Items.AddRange(categories.ToArray());
            cmbCategory.SelectedIndex = 0;
            LoadBrands(); // Загружаем все бренды при сбросе категории
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
        }

        private void LoadBrands()
        {
            LoadBrandsForCategory(null);
        }

        private void LoadBrandsForCategory(int? categoryId)
        {
            var brands = _db.GetBrandsByCategoryId(categoryId);
            cmbBrand.Items.Clear();
            cmbBrand.Items.Add("Все");
            cmbBrand.Items.AddRange(brands.ToArray());
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem != null)
            {
                var selected = cmbCategory.SelectedItem.ToString();
                _currentCategoryFilter = (selected == "Все") ? "" : selected;

                // Получаем ID выбранной категории для фильтрации брендов
                int? catId = null;
                if (_currentCategoryFilter != "")
                {
                    var categories = _db.GetCategoriesWithDetails();
                    foreach (var (id, name, color) in categories)
                    {
                        if (name == _currentCategoryFilter)
                        {
                            catId = id;
                            break;
                        }
                    }
                }

                LoadBrandsForCategory(catId);
                cmbBrand.SelectedIndex = 0;
                LoadProducts();
            }
        }

        private void cmbBrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBrand.SelectedItem != null)
            {
                var selected = cmbBrand.SelectedItem.ToString();
                _currentBrandFilter = (selected == "Все") ? "" : selected;
                LoadProducts();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _currentSearchTerm = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(_currentSearchTerm))
            {
                _currentCategoryFilter = "";
                _currentBrandFilter = "";
                _currentLetterFilter = "";
                cmbCategory.SelectedIndex = 0;
                cmbBrand.SelectedIndex = 0;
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
                // После LoadCategories бренды уже загружены с учётом выбранной категории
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
                    // LoadCategories уже вызывает LoadBrands()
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

            var result = MessageBox.Show(
                $"Удалить выбранные товары ({dgvProducts.SelectedRows.Count} шт.)?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                foreach (DataGridViewRow row in dgvProducts.SelectedRows)
                {
                    var id = Convert.ToInt32(row.Cells["colId"].Value);
                    _db.DeleteProduct(id);
                }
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

            // Если выбран один товар — обычная продажа
            if (dgvProducts.SelectedRows.Count == 1)
            {
                SellSingleProduct();
            }
            else
            {
                // Мультипродажа
                SellMultipleProducts();
            }
        }

        private void SellSingleProduct()
        {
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

        private void SellMultipleProducts()
        {
            var selectedProducts = new List<Product>();
            foreach (DataGridViewRow row in dgvProducts.SelectedRows)
            {
                var id = Convert.ToInt32(row.Cells["colId"].Value);
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product != null && product.Quantity > 0)
                {
                    selectedProducts.Add(product);
                }
            }

            if (selectedProducts.Count == 0)
            {
                MessageBox.Show("Нет товаров в наличии для продажи", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var form = new MultiSaleForm(_db, selectedProducts);
            if (form.ShowDialog() == DialogResult.OK)
            {
                int totalQty = 0;
                decimal totalSum = 0;
                decimal totalProfit = 0;

                foreach (var saleData in form.SaleDataList)
                {
                    var product = saleData.Product;
                    var quantity = saleData.Quantity;
                    var totalPrice = saleData.TotalPrice;

                    var pricePerUnit = totalPrice / quantity;
                    var profitPerUnit = pricePerUnit - product.PurchasePrice;
                    var profit = profitPerUnit * quantity;

                    var sale = new Sale
                    {
                        ProductId = product.Id,
                        ProductName = $"{product.Brand} - {product.Flavor} (x{quantity})",
                        SaleDate = DateTime.Now,
                        SalePrice = totalPrice,
                        Profit = profit
                    };
                    _db.AddSale(sale);

                    _db.UpdateProductQuantity(product.Id, product.Quantity - quantity);

                    totalQty += quantity;
                    totalSum += totalPrice;
                    totalProfit += profit;
                }

                LoadProducts();
                LoadSales();

                MessageBox.Show(
                    $"Продано {selectedProducts.Count} позиций, {totalQty} шт.\n" +
                    $"Сумма продажи: {totalSum:F2} ₽\n" +
                    $"Прибыль: {totalProfit:F2} ₽",
                    "Мультипродажа",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void btnManageCategories_Click(object sender, EventArgs e)
        {
            using var form = new CategoriesForm(_db);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCategories();
                // LoadCategories уже вызывает LoadBrands()
            }
        }

        private void btnManageBrands_Click(object sender, EventArgs e)
        {
            using var form = new BrandsForm(_db);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
                // Перезагружаем бренды с учётом текущей категории
                int? catId = GetCurrentCategoryId();
                LoadBrandsForCategory(catId);
            }
        }

        private int? GetCurrentCategoryId()
        {
            if (!string.IsNullOrEmpty(_currentCategoryFilter))
            {
                var categories = _db.GetCategoriesWithDetails();
                foreach (var (id, name, color) in categories)
                {
                    if (name == _currentCategoryFilter)
                    {
                        return id;
                    }
                }
            }
            return null;
        }

        private void btnPriceList_Click(object sender, EventArgs e)
        {
            using var form = new PriceListForm(_db);
            form.ShowDialog();
        }

        private void btnSetPrices_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товары для установки цен", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProducts = new List<Product>();
            foreach (DataGridViewRow row in dgvProducts.SelectedRows)
            {
                var id = Convert.ToInt32(row.Cells["colId"].Value);
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product != null) selectedProducts.Add(product);
            }

            using var form = new SetPricesForm(_db, selectedProducts);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
            }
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

        private void btnExportSelectedPricePdf_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товары для экспорта прайс-листа", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedProducts = new List<Product>();
            foreach (DataGridViewRow row in dgvProducts.SelectedRows)
            {
                var id = Convert.ToInt32(row.Cells["colId"].Value);
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product != null) selectedProducts.Add(product);
            }

            if (selectedProducts.Count == 0)
            {
                MessageBox.Show("Не удалось определить выбранные товары", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Filter = "PDF Files|*.pdf",
                Title = "Сохранить прайс-лист выбранных товаров",
                FileName = $"PriceList_Selected_{DateTime.Now:yyyy-MM-dd}.pdf"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var pdfService = new PdfExportService();
                    pdfService.ExportSelectedProductsPriceListToPdf(saveDialog.FileName, selectedProducts);

                    MessageBox.Show(
                        $"Прайс-лист выбранных товаров успешно экспортирован!\n\n{saveDialog.FileName}",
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

                if (File.Exists(todayBackup))
                    return;

                File.Copy(_dbPath, todayBackup, true);
            }
            catch
            {
                // Тихо игнорируем ошибки автобэкапа
            }
        }
    }
}
