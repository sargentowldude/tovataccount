using System;
using System.Windows.Forms;
using TovarAccounting.Data;
using TovarAccounting.Models;

namespace TovarAccounting
{
    public partial class ProductForm : Form
    {
        private DatabaseHelper _db;
        private Product _product;

        public ProductForm(DatabaseHelper db, Product product)
        {
            InitializeComponent();
            _db = db;
            _product = product;

            if (product != null)
            {
                Text = "Редактирование товара";
            }
            else
            {
                Text = "Добавление товара";
            }

            LoadCategories();
            LoadBrands(null); // Загружаем все бренды

            // Подписываемся на изменение категории
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;

            if (product != null)
            {
                int catIdx = cmbCategory.Items.IndexOf(product.Category);
                if (catIdx >= 0)
                    cmbCategory.SelectedIndex = catIdx;
                else
                    cmbCategory.Text = product.Category;

                // После выбора категории загружаем нужные бренды
                LoadBrands(catIdx >= 0 ? ((Category)cmbCategory.Items[catIdx]).Id : null);

                int brandIdx = cmbBrand.Items.IndexOf(product.Brand);
                if (brandIdx >= 0)
                    cmbBrand.SelectedIndex = brandIdx;
                else
                    cmbBrand.Text = product.Brand;

                txtFlavor.Text = product.Flavor;
                numQuantity.Value = product.Quantity;
                numPurchasePrice.Value = product.PurchasePrice;
            }
        }

        private void CmbCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int? catId = null;
            if (cmbCategory.SelectedIndex >= 0 && cmbCategory.SelectedItem is Category cat)
            {
                catId = cat.Id;
            }
            LoadBrands(catId);
        }

        private void LoadCategories()
        {
            var categories = _db.GetCategoriesWithDetails();
            cmbCategory.Items.Clear();
            foreach (var (id, name, color) in categories)
            {
                cmbCategory.Items.Add(new Category { Id = id, Name = name, Color = color });
            }
        }

        private void LoadBrands(int? categoryId)
        {
            var brands = _db.GetBrandsWithDetails();
            cmbBrand.Items.Clear();

            // Фильтруем: если категория выбрана — показываем бренды этой категории + непривязанные
            List<(int Id, string Name, int? CategoryId, string Color)> filteredBrands;
            if (categoryId.HasValue)
            {
                filteredBrands = brands.FindAll(b => b.CategoryId == categoryId.Value || b.CategoryId == null);
            }
            else
            {
                filteredBrands = brands;
            }

            foreach (var (id, name, catId, color) in filteredBrands)
            {
                cmbBrand.Items.Add(new Brand { Id = id, Name = name, CategoryId = catId, Color = color });
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem == null || string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCategory.Focus();
                return;
            }

            if (cmbBrand.SelectedItem == null || string.IsNullOrWhiteSpace(cmbBrand.Text))
            {
                MessageBox.Show("Выберите бренд/линейку", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbBrand.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFlavor.Text))
            {
                MessageBox.Show("Введите вкус", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFlavor.Focus();
                return;
            }

            var category = (Category)cmbCategory.SelectedItem;
            var brand = (Brand)cmbBrand.SelectedItem;

            var product = new Product
            {
                Id = _product?.Id ?? 0,
                Category = category.Name,
                Brand = brand.Name,
                Flavor = txtFlavor.Text.Trim(),
                Quantity = (int)numQuantity.Value,
                PurchasePrice = numPurchasePrice.Value
            };

            if (_product != null)
            {
                _db.UpdateProduct(product);
            }
            else
            {
                _db.AddProduct(product);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnManageBrands_Click(object sender, EventArgs e)
        {
            using var form = new BrandsForm(_db);
            if (form.ShowDialog() == DialogResult.OK)
            {
                int? catId = null;
                if (cmbCategory.SelectedIndex >= 0 && cmbCategory.SelectedItem is Category cat)
                    catId = cat.Id;
                LoadBrands(catId);
            }
        }
    }
}
