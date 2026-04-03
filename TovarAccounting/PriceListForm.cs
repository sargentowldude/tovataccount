using System;
using System.Windows.Forms;
using TovarAccounting.Data;

namespace TovarAccounting
{
    public partial class PriceListForm : Form
    {
        private DatabaseHelper _db;

        public PriceListForm(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;
            LoadPriceList();
        }

        private void LoadPriceList()
        {
            lstPriceList.Items.Clear();
            var items = _db.GetPriceList();
            foreach (var (id, label, price) in items)
            {
                lstPriceList.Items.Add($"{label} — {price:F2} ₽");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLabel.Text))
            {
                MessageBox.Show("Введите название (например: Розница, Опт, Друг)",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLabel.Focus();
                return;
            }

            if (numPrice.Value <= 0)
            {
                MessageBox.Show("Цена должна быть больше 0", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                numPrice.Focus();
                return;
            }

            _db.AddPriceListItem(txtLabel.Text.Trim(), numPrice.Value);
            txtLabel.Clear();
            numPrice.Value = 0;
            LoadPriceList();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (lstPriceList.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var items = _db.GetPriceList();
            var item = items[lstPriceList.SelectedIndex];

            txtLabel.Text = item.Label;
            numPrice.Value = item.Price;

            // Удаляем старую запись — при сохранении добавится новая
            _db.DeletePriceListItem(item.Id);
            LoadPriceList();
            txtLabel.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstPriceList.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить выбранную запись из прайс-листа?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var items = _db.GetPriceList();
                var item = items[lstPriceList.SelectedIndex];
                _db.DeletePriceListItem(item.Id);
                LoadPriceList();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
