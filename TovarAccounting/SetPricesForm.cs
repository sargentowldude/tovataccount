using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TovarAccounting.Data;
using TovarAccounting.Models;

namespace TovarAccounting
{
    public partial class SetPricesForm : Form
    {
        private DatabaseHelper _db;
        private List<Product> _products;

        public SetPricesForm(DatabaseHelper db, List<Product> products)
        {
            InitializeComponent();
            _db = db;
            _products = products;

            lblInfo.Text = $"Выбрано товаров: {products.Count}";

            foreach (var product in _products)
            {
                lstProducts.Items.Add($"{product.Category} | {product.Brand} - {product.Flavor} (розн: {product.RetailPrice:F2}, опт: {product.WholesalePrice:F2})");
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            int updated = 0;

            foreach (var product in _products)
            {
                if (rbtnRetail.Checked)
                {
                    product.RetailPrice = numPrice.Value;
                }
                else if (rbtnWholesale.Checked)
                {
                    product.WholesalePrice = numPrice.Value;
                }
                else if (rbtnBoth.Checked)
                {
                    product.RetailPrice = numPrice.Value;
                    product.WholesalePrice = numPrice.Value * 0.9m;
                }

                _db.UpdateProduct(product);
                updated++;
            }

            MessageBox.Show(
                $"Цены установлены для {updated} товаров.",
                "Готово",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
