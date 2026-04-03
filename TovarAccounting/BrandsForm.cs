using System;
using System.Windows.Forms;
using TovarAccounting.Data;

namespace TovarAccounting
{
    public partial class BrandsForm : Form
    {
        private DatabaseHelper _db;

        public BrandsForm(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;
            LoadBrands();
        }

        private void LoadBrands()
        {
            lstBrands.Items.Clear();
            var brands = _db.GetBrands();
            foreach (var brand in brands)
            {
                lstBrands.Items.Add(brand);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBrand.Text))
            {
                MessageBox.Show("Введите название бренда", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                _db.AddBrand(txtBrand.Text.Trim());
                txtBrand.Clear();
                LoadBrands();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstBrands.SelectedItem == null)
            {
                MessageBox.Show("Выберите бренд для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить выбранный бренд?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _db.DeleteBrand(lstBrands.SelectedItem.ToString());
                    LoadBrands();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
