using System;
using System.Windows.Forms;
using TovarAccounting.Data;

namespace TovarAccounting
{
    public partial class CategoriesForm : Form
    {
        private DatabaseHelper _db;

        public CategoriesForm(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;
            LoadCategories();
        }

        private void LoadCategories()
        {
            lstCategories.Items.Clear();
            var categories = _db.GetCategories();
            foreach (var category in categories)
            {
                lstCategories.Items.Add(category);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Введите название категории", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                _db.AddCategory(txtCategory.Text.Trim());
                txtCategory.Clear();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstCategories.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию для удаления", "Внимание", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить выбранную категорию?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                try
                {
                    _db.DeleteCategory(lstCategories.SelectedItem.ToString());
                    LoadCategories();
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
