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
            LoadBrands();

            if (product != null)
            {
                // Выбираем категорию
                int catIdx = cmbCategory.Items.IndexOf(product.Category);
                if (catIdx >= 0)
                    cmbCategory.SelectedIndex = catIdx;
                else
                    cmbCategory.Text = product.Category;

                // Выбираем бренд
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

        private void LoadCategories()
        {
            var categories = _db.GetCategories();
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(categories.ToArray());
        }

        private void LoadBrands()
        {
            var brands = _db.GetBrands();
            cmbBrand.Items.Clear();
            cmbBrand.Items.AddRange(brands.ToArray());
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("Введите категорию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCategory.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbBrand.Text))
            {
                MessageBox.Show("Введите бренд/линейку", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbBrand.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFlavor.Text))
            {
                MessageBox.Show("Введите вкус", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFlavor.Focus();
                return;
            }

            var product = new Product
            {
                Id = _product?.Id ?? 0,
                Category = cmbCategory.Text.Trim(),
                Brand = cmbBrand.Text.Trim(),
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
                LoadBrands();
            }
        }
    }
}
