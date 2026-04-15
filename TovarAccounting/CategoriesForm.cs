using System;
using System.Drawing;
using System.Windows.Forms;
using TovarAccounting.Data;
using TovarAccounting.Models;

namespace TovarAccounting
{
    public partial class CategoriesForm : Form
    {
        private DatabaseHelper _db;
        private bool _editMode = false;
        private int _editId = 0;

        public CategoriesForm(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;
            LoadCategories();
        }

        private void LoadCategories()
        {
            lstCategories.Items.Clear();
            var categories = _db.GetCategoriesWithDetails();
            foreach (var (id, name, color) in categories)
            {
                lstCategories.Items.Add(new Category { Id = id, Name = name, Color = color });
            }
            lstCategories.DrawMode = DrawMode.OwnerDrawFixed;
            lstCategories.ItemHeight = 30;
            lstCategories.DrawItem -= LstCategories_DrawItem;
            lstCategories.DrawItem += LstCategories_DrawItem;
        }

        private void LstCategories_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            var category = (Category)lstCategories.Items[e.Index];
            var colorBrush = new SolidBrush(ParseColor(category.Color));
            var textBrush = new SolidBrush(IsLightColor(category.Color) ? Color.Black : Color.White);

            e.DrawBackground();
            e.Graphics.FillRectangle(colorBrush, e.Bounds);

            var textRect = new Rectangle(e.Bounds.X + 5, e.Bounds.Y + 5, e.Bounds.Width - 10, e.Bounds.Height - 10);
            e.Graphics.DrawString(category.Name, lstCategories.Font, textBrush, textRect);

            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds);
            }

            colorBrush.Dispose();
            textBrush.Dispose();
        }

        private static Color ParseColor(string hex)
        {
            try { return ColorTranslator.FromHtml(hex); }
            catch { return Color.LightGray; }
        }

        private static bool IsLightColor(string hex)
        {
            var c = ParseColor(hex);
            return (c.R * 299 + c.G * 587 + c.B * 114) / 1000 > 128;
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
                var color = lblColorPreview.BackColor == Color.Empty ? "#CCCCCC" : ColorToHex(lblColorPreview.BackColor);

                if (_editMode)
                {
                    // Обновляем существующую категорию
                    _db.UpdateCategory(_editId, txtCategory.Text.Trim(), color);
                    _editMode = false;
                    _editId = 0;
                    btnAdd.Text = "Добавить";
                }
                else
                {
                    // Добавляем новую
                    _db.AddCategory(txtCategory.Text.Trim(), color);
                }

                txtCategory.Clear();
                lblColorPreview.BackColor = Color.LightGray;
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
                    var category = (Category)lstCategories.SelectedItem;
                    _db.DeleteCategory(category.Id);
                    LoadCategories();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lstCategories_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // При выборе категории — обновляем превью цвета
            if (lstCategories.SelectedItem is Category cat)
            {
                lblColorPreview.BackColor = ParseColor(cat.Color);
            }
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            using var dialog = new ColorDialog
            {
                FullOpen = true,
                AnyColor = true,
                Color = lblColorPreview.BackColor == Color.Empty ? Color.LightGray : lblColorPreview.BackColor
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                lblColorPreview.BackColor = dialog.Color;

                // Если выбрана категория — сразу применяем цвет к ней
                if (lstCategories.SelectedItem is Category cat)
                {
                    _db.SetCategoryColor(cat.Name, ColorToHex(dialog.Color));
                    LoadCategories();
                }
            }
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            if (lstCategories.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию из списка", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var category = (Category)lstCategories.SelectedItem;
            var color = ColorToHex(lblColorPreview.BackColor);
            _db.SetCategoryColor(category.Name, color);
            LoadCategories();
            MessageBox.Show($"Цвет для '{category.Name}' обновлён", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private string ColorToHex(Color c)
        {
            return $"#{c.R:X2}{c.G:X2}{c.B:X2}";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
