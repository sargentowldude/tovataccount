using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TovarAccounting.Data;
using TovarAccounting.Models;

namespace TovarAccounting
{
    public partial class SaleForm : Form
    {
        public Sale Sale { get; private set; }
        public int Quantity { get; private set; }

        private DatabaseHelper _db;
        private Product _product;
        private List<(int Id, string Label, decimal Price)> _priceList;

        public SaleForm(DatabaseHelper db, Product product)
        {
            InitializeComponent();
            _db = db;
            _product = product;

            lblProductInfo.Text = $"{product.Brand} - {product.Flavor}";
            lblPurchasePrice.Text = $"Закупочная цена: {product.PurchasePrice:F2} ₽/шт";
            lblAvailable.Text = $"В наличии: {product.Quantity} шт";
            numQuantity.Maximum = product.Quantity;
            numQuantity.Value = 1;

            // Загружаем глобальный прайс-лист
            _priceList = _db.GetPriceList();
            cmbPriceVariant.Items.Clear();
            cmbPriceVariant.Items.Add("Ввести вручную");
            foreach (var (id, label, price) in _priceList)
            {
                cmbPriceVariant.Items.Add($"{label} — {price:F2} ₽");
            }
            cmbPriceVariant.SelectedIndex = 0;

            // Цена за 1 штуку по умолчанию = закупочная цена
            numPricePerUnit.Value = product.PurchasePrice;
            numPricePerUnit.Minimum = 0;
            numPricePerUnit.Maximum = 1000000;

            UpdateTotalPrice();

            Sale = new Sale
            {
                ProductId = product.Id,
                ProductName = $"{product.Brand} - {product.Flavor}",
                SaleDate = DateTime.Now
            };
        }

        private void cmbPriceVariant_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPriceVariant.SelectedIndex > 0 && cmbPriceVariant.SelectedIndex - 1 < _priceList.Count)
            {
                var selectedPrice = _priceList[cmbPriceVariant.SelectedIndex - 1].Price;
                numPricePerUnit.Value = selectedPrice;
                numPricePerUnit.ReadOnly = true;
            }
            else
            {
                numPricePerUnit.ReadOnly = false;
            }
            UpdateTotalPrice();
        }

        private void numQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }

        private void numPricePerUnit_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            var quantity = (int)numQuantity.Value;
            var pricePerUnit = numPricePerUnit.Value;
            var totalPrice = quantity * pricePerUnit;
            lblTotalPrice.Text = $"Итого: {totalPrice:F2} ₽";

            var purchasePrice = _product.PurchasePrice;
            var profit = (pricePerUnit - purchasePrice) * quantity;
            lblProfit.Text = profit >= 0
                ? $"Прибыль: +{profit:F2} ₽"
                : $"Прибыль: {profit:F2} ₽";
            lblProfit.ForeColor = profit >= 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            if (numQuantity.Value <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var quantity = (int)numQuantity.Value;
            var pricePerUnit = numPricePerUnit.Value;
            var totalPrice = quantity * pricePerUnit;

            Sale.SalePrice = totalPrice;
            Quantity = quantity;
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
