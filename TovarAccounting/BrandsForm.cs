using System;
using System.Drawing;
using System.Windows.Forms;
using TovarAccounting.Data;
using TovarAccounting.Models;

namespace TovarAccounting
{
    public partial class BrandsForm : Form
    {
        private DatabaseHelper _db;
        private bool _editMode = false;
        private int _editId = 0;

        public BrandsForm(DatabaseHelper db)
        {
            InitializeComponent();
            _db = db;
            LoadBrands();
            LoadCategories();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            this.BackColor = Color.White;
            
            // Настройка полей ввода
            txtBrand.Font = new Font("Segoe UI", 10f);
            txtBrand.BorderStyle = BorderStyle.FixedSingle;
            cmbCategory.Font = new Font("Segoe UI", 10f);
            cmbCategory.FlatStyle = FlatStyle.Flat;

            // Настройка кнопок
            Button[] flatButtons = { btnAdd, btnEdit, btnDelete, btnChangeColor, btnClose, btnPickColor };
            foreach (var btn in flatButtons)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font = new Font("Segoe UI", 9f);
                btn.Cursor = Cursors.Hand;
                btn.BackColor = Color.FromArgb(240, 245, 250);
            }

            // Специфичные цвета кнопок
            btnAdd.BackColor = Color.FromArgb(0, 120, 215);
            btnAdd.ForeColor = Color.White;
            
            btnEdit.BackColor = Color.FromArgb(245, 245, 245);
            btnEdit.Text = "✖ Сбросить";

            btnDelete.BackColor = Color.FromArgb(255, 235, 235);
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 215, 215);

            // Позиционирование элементов, чтобы не было наложения
            lblBrand.Location = new Point(20, 15);
            txtBrand.Location = new Point(20, 35);
            txtBrand.Size = new Size(180, 25);

            lblCategory.Location = new Point(210, 15);
            cmbCategory.Location = new Point(210, 35);
            cmbCategory.Size = new Size(150, 25);

            lblColorPreview.Location = new Point(370, 35);
            lblColorPreview.Size = new Size(30, 25);
            btnPickColor.Location = new Point(405, 35);
            btnPickColor.Size = new Size(30, 25);
            btnPickColor.Text = "🎨";

            btnAdd.Location = new Point(445, 20);
            btnAdd.Size = new Size(95, 40);

            // Кнопка сброса (бывшая Edit)
            btnEdit.Location = new Point(445, 65);
            btnEdit.Size = new Size(95, 25);

            lstBrands.Location = new Point(20, 100);
            lstBrands.Size = new Size(520, 170);
            lstBrands.BorderStyle = BorderStyle.FixedSingle;

            btnDelete.Location = new Point(20, 280);
            btnChangeColor.Location = new Point(130, 280);
            btnChangeColor.Visible = false; // Убираем, так как цвет можно менять при редактировании
            btnClose.Location = new Point(440, 280);

            this.Size = new Size(570, 360);
        }

        private void LoadBrands()
        {
            lstBrands.Items.Clear();
            var brands = _db.GetBrandsWithDetails();
            foreach (var (id, name, categoryId, color) in brands)
            {
                lstBrands.Items.Add(new Brand { Id = id, Name = name, CategoryId = categoryId, Color = color });
            }
            lstBrands.DrawMode = DrawMode.OwnerDrawFixed;
            lstBrands.ItemHeight = 30;
            lstBrands.DrawItem -= LstBrands_DrawItem;
            lstBrands.DrawItem += LstBrands_DrawItem;
        }

        private void LstBrands_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            var brand = (Brand)lstBrands.Items[e.Index];
            var colorBrush = new SolidBrush(ParseColor(brand.Color));
            var textBrush = new SolidBrush(IsLightColor(brand.Color) ? Color.Black : Color.White);

            e.DrawBackground();
            e.Graphics.FillRectangle(colorBrush, e.Bounds);

            // Показываем привязку к категории
            var catName = "";
            if (brand.CategoryId.HasValue)
            {
                var cats = _db.GetCategoriesWithDetails();
                var cat = cats.Find(c => c.Id == brand.CategoryId);
                catName = $" ({cat.Name})";
            }

            var textRect = new Rectangle(e.Bounds.X + 5, e.Bounds.Y + 2, e.Bounds.Width - 10, e.Bounds.Height - 4);
            e.Graphics.DrawString(brand.Name + catName, lstBrands.Font, textBrush, textRect);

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

        private void LoadCategories()
        {
            var categories = _db.GetCategoriesWithDetails();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Без категории");
            foreach (var (id, name, color) in categories)
            {
                cmbCategory.Items.Add(new Category { Id = id, Name = name, Color = color });
            }
            cmbCategory.SelectedIndex = 0;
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
                int? catId = null;
                if (cmbCategory.SelectedIndex > 0 && cmbCategory.SelectedItem is Category cat)
                {
                    catId = cat.Id;
                }

                var color = lblColorPreview.BackColor == Color.Empty ? "#CCCCCC" : ColorToHex(lblColorPreview.BackColor);

                if (_editMode)
                {
                    _db.UpdateBrand(_editId, txtBrand.Text.Trim(), catId, color);
                    _editMode = false;
                    _editId = 0;
                    btnAdd.Text = "Добавить";
                    lstBrands.ClearSelected();
                    MessageBox.Show("Бренд обновлен, связанные товары также были обновлены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _db.AddBrand(txtBrand.Text.Trim(), catId, color);
                }

                txtBrand.Clear();
                lblColorPreview.BackColor = Color.LightGray;
                cmbCategory.SelectedIndex = 0;
                _editMode = false;
                _editId = 0;
                btnAdd.Text = "Добавить";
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
                    var brand = (Brand)lstBrands.SelectedItem;
                    _db.DeleteBrand(brand.Id);
                    LoadBrands();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lstBrands_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstBrands.SelectedItem is Brand brand)
            {
                EnterEditMode(brand);
            }
        }

        private void lstBrands_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            // Теперь двойной клик не обязателен, так как одинарный сразу переводит в режим редактирования
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Теперь эта кнопка работает как "Сброс / Отмена"
            _editMode = false;
            _editId = 0;
            txtBrand.Clear();
            lblColorPreview.BackColor = Color.LightGray;
            cmbCategory.SelectedIndex = 0;
            btnAdd.Text = "Добавить";
            lstBrands.ClearSelected();
            txtBrand.Focus();
        }

        private void EnterEditMode(Brand brand)
        {
            _editMode = true;
            _editId = brand.Id;
            txtBrand.Text = brand.Name;
            lblColorPreview.BackColor = ParseColor(brand.Color);
            btnAdd.Text = "💾 Сохранить";

            // Выбрать категорию
            if (brand.CategoryId.HasValue)
            {
                for (int i = 0; i < cmbCategory.Items.Count; i++)
                {
                    if (cmbCategory.Items[i] is Category cat && cat.Id == brand.CategoryId.Value)
                    {
                        cmbCategory.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                cmbCategory.SelectedIndex = 0;
            }

            txtBrand.Focus();
            txtBrand.SelectAll();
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

                // Если выбран бренд — сразу применяем цвет
                if (lstBrands.SelectedItem is Brand brand)
                {
                    int? catId = brand.CategoryId;
                    if (cmbCategory.SelectedIndex > 0 && cmbCategory.SelectedItem is Category cat)
                        catId = cat.Id;

                    _db.UpdateBrand(brand.Id, brand.Name, catId, ColorToHex(dialog.Color));
                    LoadBrands();
                }
            }
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            if (lstBrands.SelectedItem == null)
            {
                MessageBox.Show("Выберите бренд из списка", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var brand = (Brand)lstBrands.SelectedItem;
            int? catId = brand.CategoryId;
            if (cmbCategory.SelectedIndex > 0 && cmbCategory.SelectedItem is Category cat)
                catId = cat.Id;

            var color = ColorToHex(lblColorPreview.BackColor);
            _db.UpdateBrand(brand.Id, brand.Name, catId, color);
            LoadBrands();
            MessageBox.Show($"Цвет для '{brand.Name}' обновлён", "Готово",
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
