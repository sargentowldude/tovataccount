using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TovarAccounting.Data;
using TovarAccounting.Models;

namespace TovarAccounting
{
    public class SaleData
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public partial class MultiSaleForm : Form
    {
        public List<SaleData> SaleDataList { get; private set; } = new();

        private DatabaseHelper _db;
        private List<Product> _products;
        private List<(int Id, string Label, decimal Price)> _priceList;

        public MultiSaleForm(DatabaseHelper db, List<Product> products)
        {
            InitializeComponent();
            _db = db;
            _products = products;

            _priceList = _db.GetPriceList();
            cmbPriceVariant.Items.Add("Ввести вручную");
            foreach (var (id, label, price) in _priceList)
            {
                cmbPriceVariant.Items.Add($"{label} — {price:F2} ₽");
            }
            cmbPriceVariant.SelectedIndex = 0;

            // Заполняем таблицу
            dgvProducts.Rows.Clear();
            foreach (var product in _products)
            {
                var rowIdx = dgvProducts.Rows.Add();
                var row = dgvProducts.Rows[rowIdx];
                row.Cells["colMultiProduct"].Value = $"{product.Brand} - {product.Flavor}";
                row.Cells["colMultiAvailable"].Value = product.Quantity;
                row.Cells["colMultiQuantity"].Value = 1;
                row.Cells["colMultiPurchasePrice"].Value = product.PurchasePrice.ToString("F2");
            }

            UpdateTotal();
        }

        private void cmbPriceVariant_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbPriceVariant.SelectedIndex > 0 && cmbPriceVariant.SelectedIndex - 1 < _priceList.Count)
            {
                var selectedPrice = _priceList[cmbPriceVariant.SelectedIndex - 1].Price;
                // Устанавливаем цену для всех товаров
                foreach (DataGridViewRow row in dgvProducts.Rows)
                {
                    row.Cells["colMultiPrice"].Value = selectedPrice;
                }
            }
            UpdateTotal();
        }

        private void dgvProducts_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            int totalQty = 0;

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["colMultiQuantity"].Value is int qty &&
                    row.Cells["colMultiPrice"].Value is decimal price)
                {
                    total += qty * price;
                    totalQty += qty;
                }
            }

            lblTotalPrice.Text = $"Итого: {total:F2} ₽";
            lblTotalQty.Text = $"Всего: {totalQty} шт.";
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            SaleDataList.Clear();

            for (int i = 0; i < _products.Count; i++)
            {
                if (i >= dgvProducts.Rows.Count) break;

                var row = dgvProducts.Rows[i];
                var qty = row.Cells["colMultiQuantity"].Value as int? ?? 0;
                var price = row.Cells["colMultiPrice"].Value as decimal? ?? 0;

                if (qty <= 0) continue;

                var product = _products[i];
                if (qty > product.Quantity)
                {
                    MessageBox.Show($"Недостаточно товара: {product.Brand} - {product.Flavor}\n" +
                        $"В наличии: {product.Quantity}, запрошено: {qty}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SaleDataList.Add(new SaleData
                {
                    Product = product,
                    Quantity = qty,
                    TotalPrice = qty * price
                });
            }

            if (SaleDataList.Count == 0)
            {
                MessageBox.Show("Не выбрано ни одного товара для продажи", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
