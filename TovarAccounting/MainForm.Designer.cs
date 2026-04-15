namespace TovarAccounting
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabProducts = new System.Windows.Forms.TabPage();
            this.tabSales = new System.Windows.Forms.TabPage();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.dgvSales = new System.Windows.Forms.DataGridView();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnEditProduct = new System.Windows.Forms.Button();
            this.btnDeleteProduct = new System.Windows.Forms.Button();
            this.btnSellProduct = new System.Windows.Forms.Button();
            this.btnManageCategories = new System.Windows.Forms.Button();
            this.btnManageBrands = new System.Windows.Forms.Button();
            this.btnPriceList = new System.Windows.Forms.Button();
            this.btnSetPrices = new System.Windows.Forms.Button();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.cmbBrand = new System.Windows.Forms.ComboBox();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblDateRange = new System.Windows.Forms.Label();
            this.btnLoadSales = new System.Windows.Forms.Button();
            this.btnExportPdf = new System.Windows.Forms.Button();
            this.btnExportPriceList = new System.Windows.Forms.Button();
            this.btnExportSelectedPricePdf = new System.Windows.Forms.Button();
            this.btnClearSales = new System.Windows.Forms.Button();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblTotalProfit = new System.Windows.Forms.Label();
            this.lblTotalSoldQty = new System.Windows.Forms.Label();
            this.btnBackup = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBrand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFlavor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaleId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaleProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSaleDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProfit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl.SuspendLayout();
            this.tabProducts.SuspendLayout();
            this.tabSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();
            this.SuspendLayout();
            //
            // tabControl
            //
            this.tabControl.Controls.Add(this.tabProducts);
            this.tabControl.Controls.Add(this.tabSales);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1200, 700);
            this.tabControl.TabIndex = 0;
            //
            // tabProducts
            //
            this.tabProducts.Controls.Add(this.dgvProducts);
            this.tabProducts.Controls.Add(this.btnAddProduct);
            this.tabProducts.Controls.Add(this.btnEditProduct);
            this.tabProducts.Controls.Add(this.btnDeleteProduct);
            this.tabProducts.Controls.Add(this.btnSellProduct);
            this.tabProducts.Controls.Add(this.btnSetPrices);
            this.tabProducts.Controls.Add(this.btnManageCategories);
            this.tabProducts.Controls.Add(this.btnManageBrands);
            this.tabProducts.Controls.Add(this.btnPriceList);
            this.tabProducts.Controls.Add(this.btnExportSelectedPricePdf);
            this.tabProducts.Controls.Add(this.cmbBrand);
            this.tabProducts.Controls.Add(this.cmbCategory);
            this.tabProducts.Controls.Add(this.txtSearch);
            this.tabProducts.Controls.Add(this.lblTotalValue);
            this.tabProducts.Location = new System.Drawing.Point(4, 24);
            this.tabProducts.Name = "tabProducts";
            this.tabProducts.Padding = new System.Windows.Forms.Padding(10);
            this.tabProducts.Size = new System.Drawing.Size(1192, 672);
            this.tabProducts.TabIndex = 0;
            this.tabProducts.Text = "Товары";
            this.tabProducts.UseVisualStyleBackColor = true;
            //
            // tabSales
            //
            this.tabSales.Controls.Add(this.dgvSales);
            this.tabSales.Controls.Add(this.dtpStartDate);
            this.tabSales.Controls.Add(this.dtpEndDate);
            this.tabSales.Controls.Add(this.lblDateRange);
            this.tabSales.Controls.Add(this.btnLoadSales);
            this.tabSales.Controls.Add(this.btnClearSales);
            this.tabSales.Controls.Add(this.btnExportPdf);
            this.tabSales.Controls.Add(this.btnExportPriceList);
            this.tabSales.Controls.Add(this.lblTotalSales);
            this.tabSales.Controls.Add(this.lblTotalProfit);
            this.tabSales.Controls.Add(this.lblTotalSoldQty);
            this.tabSales.Controls.Add(this.btnBackup);
            this.tabSales.Controls.Add(this.btnRestore);
            this.tabSales.Controls.Add(this.btnOpenFolder);
            this.tabSales.Location = new System.Drawing.Point(4, 24);
            this.tabSales.Name = "tabSales";
            this.tabSales.Padding = new System.Windows.Forms.Padding(10);
            this.tabSales.Size = new System.Drawing.Size(1192, 672);
            this.tabSales.TabIndex = 1;
            this.tabSales.Text = "Продажи";
            this.tabSales.UseVisualStyleBackColor = true;
            //
            // dgvProducts
            //
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colCategory,
            this.colBrand,
            this.colFlavor,
            this.colQuantity,
            this.colPurchasePrice});
            this.dgvProducts.Location = new System.Drawing.Point(13, 140);
            this.dgvProducts.MultiSelect = true;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1166, 440);
            this.dgvProducts.TabIndex = 0;
            //
            // colId
            //
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Visible = false;
            //
            // colCategory
            //
            this.colCategory.HeaderText = "Категория";
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            //
            // colBrand
            //
            this.colBrand.HeaderText = "Бренд/Линейка";
            this.colBrand.Name = "colBrand";
            this.colBrand.ReadOnly = true;
            //
            // colFlavor
            //
            this.colFlavor.HeaderText = "Вкус";
            this.colFlavor.Name = "colFlavor";
            this.colFlavor.ReadOnly = true;
            //
            // colQuantity
            //
            this.colQuantity.HeaderText = "Кол-во (шт)";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.ReadOnly = true;
            //
            // colPurchasePrice
            //
            this.colPurchasePrice.HeaderText = "Закуп. цена (₽)";
            this.colPurchasePrice.Name = "colPurchasePrice";
            this.colPurchasePrice.ReadOnly = true;
            //
            // dgvSales
            //
            this.dgvSales.AllowUserToAddRows = false;
            this.dgvSales.AllowUserToDeleteRows = false;
            this.dgvSales.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSales.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSaleId,
            this.colSaleProduct,
            this.colSaleDate,
            this.colSalePrice,
            this.colProfit});
            this.dgvSales.Location = new System.Drawing.Point(13, 70);
            this.dgvSales.MultiSelect = false;
            this.dgvSales.Name = "dgvSales";
            this.dgvSales.ReadOnly = true;
            this.dgvSales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSales.Size = new System.Drawing.Size(1166, 510);
            this.dgvSales.TabIndex = 0;
            //
            // colSaleId
            //
            this.colSaleId.HeaderText = "ID";
            this.colSaleId.Name = "colSaleId";
            this.colSaleId.ReadOnly = true;
            this.colSaleId.Visible = false;
            //
            // colSaleProduct
            //
            this.colSaleProduct.HeaderText = "Товар";
            this.colSaleProduct.Name = "colSaleProduct";
            this.colSaleProduct.ReadOnly = true;
            //
            // colSaleDate
            //
            this.colSaleDate.HeaderText = "Дата продажи";
            this.colSaleDate.Name = "colSaleDate";
            this.colSaleDate.ReadOnly = true;
            //
            // colSalePrice
            //
            this.colSalePrice.HeaderText = "Цена продажи (₽)";
            this.colSalePrice.Name = "colSalePrice";
            this.colSalePrice.ReadOnly = true;
            //
            // colProfit
            //
            this.colProfit.HeaderText = "Прибыль (₽)";
            this.colProfit.Name = "colProfit";
            this.colProfit.ReadOnly = true;
            //
            // btnAddProduct
            //
            this.btnAddProduct.Location = new System.Drawing.Point(15, 42);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(120, 28);
            this.btnAddProduct.TabIndex = 1;
            this.btnAddProduct.Text = "➕ Добавить";
            this.btnAddProduct.UseVisualStyleBackColor = true;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            //
            // btnEditProduct
            //
            this.btnEditProduct.Location = new System.Drawing.Point(145, 42);
            this.btnEditProduct.Name = "btnEditProduct";
            this.btnEditProduct.Size = new System.Drawing.Size(130, 28);
            this.btnEditProduct.TabIndex = 2;
            this.btnEditProduct.Text = "✏️ Редактировать";
            this.btnEditProduct.UseVisualStyleBackColor = true;
            this.btnEditProduct.Click += new System.EventHandler(this.btnEditProduct_Click);
            //
            // btnDeleteProduct
            //
            this.btnDeleteProduct.Location = new System.Drawing.Point(285, 42);
            this.btnDeleteProduct.Name = "btnDeleteProduct";
            this.btnDeleteProduct.Size = new System.Drawing.Size(110, 28);
            this.btnDeleteProduct.TabIndex = 3;
            this.btnDeleteProduct.Text = "🗑️ Удалить";
            this.btnDeleteProduct.UseVisualStyleBackColor = true;
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click);
            //
            // btnSellProduct
            //
            this.btnSellProduct.Location = new System.Drawing.Point(405, 42);
            this.btnSellProduct.Name = "btnSellProduct";
            this.btnSellProduct.Size = new System.Drawing.Size(120, 28);
            this.btnSellProduct.TabIndex = 4;
            this.btnSellProduct.Text = "💵 Продать";
            this.btnSellProduct.UseVisualStyleBackColor = true;
            this.btnSellProduct.Click += new System.EventHandler(this.btnSellProduct_Click);
            //
            // btnSetPrices
            //
            this.btnSetPrices.Location = new System.Drawing.Point(535, 42);
            this.btnSetPrices.Name = "btnSetPrices";
            this.btnSetPrices.Size = new System.Drawing.Size(145, 28);
            this.btnSetPrices.TabIndex = 18;
            this.btnSetPrices.Text = "💲 Установить цены";
            this.btnSetPrices.UseVisualStyleBackColor = true;
            this.btnSetPrices.Click += new System.EventHandler(this.btnSetPrices_Click);
            //
            // btnManageBrands
            //
            this.btnManageBrands.Location = new System.Drawing.Point(665, 10);
            this.btnManageBrands.Name = "btnManageBrands";
            this.btnManageBrands.Size = new System.Drawing.Size(100, 25);
            this.btnManageBrands.TabIndex = 14;
            this.btnManageBrands.Text = "🏷️ Бренды";
            this.btnManageBrands.UseVisualStyleBackColor = true;
            this.btnManageBrands.Click += new System.EventHandler(this.btnManageBrands_Click);
            //
            // btnManageCategories
            //
            this.btnManageCategories.Location = new System.Drawing.Point(545, 10);
            this.btnManageCategories.Name = "btnManageCategories";
            this.btnManageCategories.Size = new System.Drawing.Size(110, 25);
            this.btnManageCategories.TabIndex = 5;
            this.btnManageCategories.Text = "📁 Категории";
            this.btnManageCategories.UseVisualStyleBackColor = true;
            this.btnManageCategories.Click += new System.EventHandler(this.btnManageCategories_Click);
            //
            // btnPriceList
            //
            this.btnPriceList.Location = new System.Drawing.Point(775, 10);
            this.btnPriceList.Name = "btnPriceList";
            this.btnPriceList.Size = new System.Drawing.Size(115, 25);
            this.btnPriceList.TabIndex = 17;
            this.btnPriceList.Text = "💰 Прайс-лист";
            this.btnPriceList.UseVisualStyleBackColor = true;
            this.btnPriceList.Click += new System.EventHandler(this.btnPriceList_Click);
            //
            // btnExportSelectedPricePdf
            //
            this.btnExportSelectedPricePdf.Location = new System.Drawing.Point(1030, 10);
            this.btnExportSelectedPricePdf.Name = "btnExportSelectedPricePdf";
            this.btnExportSelectedPricePdf.Size = new System.Drawing.Size(150, 25);
            this.btnExportSelectedPricePdf.TabIndex = 20;
            this.btnExportSelectedPricePdf.Text = "📄 Прайс выбранных";
            this.btnExportSelectedPricePdf.UseVisualStyleBackColor = true;
            this.btnExportSelectedPricePdf.Click += new System.EventHandler(this.btnExportSelectedPricePdf_Click);
            //
            // cmbBrand
            //
            this.cmbBrand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBrand.Location = new System.Drawing.Point(385, 10);
            this.cmbBrand.Name = "cmbBrand";
            this.cmbBrand.Size = new System.Drawing.Size(150, 25);
            this.cmbBrand.TabIndex = 19;
            this.cmbBrand.SelectedIndexChanged += new System.EventHandler(this.cmbBrand_SelectedIndexChanged);
            //
            // cmbCategory
            //
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(225, 10);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(150, 25);
            this.cmbCategory.TabIndex = 6;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(15, 10);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Поиск...";
            this.txtSearch.Size = new System.Drawing.Size(200, 23);
            this.txtSearch.TabIndex = 15;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            //
            // lblTotalValue
            //
            this.lblTotalValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.Location = new System.Drawing.Point(15, 595);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(200, 19);
            this.lblTotalValue.TabIndex = 8;
            this.lblTotalValue.Text = "Общая стоимость: 0.00 ₽";
            //
            // dtpStartDate
            //
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(100, 15);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(120, 23);
            this.dtpStartDate.TabIndex = 1;
            //
            // dtpEndDate
            //
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(280, 15);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(120, 23);
            this.dtpEndDate.TabIndex = 2;
            //
            // lblDateRange
            //
            this.lblDateRange.AutoSize = true;
            this.lblDateRange.Location = new System.Drawing.Point(13, 18);
            this.lblDateRange.Name = "lblDateRange";
            this.lblDateRange.Size = new System.Drawing.Size(81, 17);
            this.lblDateRange.TabIndex = 3;
            this.lblDateRange.Text = "Период (с):";
            //
            // btnLoadSales
            //
            this.btnLoadSales.Location = new System.Drawing.Point(420, 12);
            this.btnLoadSales.Name = "btnLoadSales";
            this.btnLoadSales.Size = new System.Drawing.Size(100, 28);
            this.btnLoadSales.TabIndex = 4;
            this.btnLoadSales.Text = "Показать";
            this.btnLoadSales.UseVisualStyleBackColor = true;
            this.btnLoadSales.Click += new System.EventHandler(this.btnLoadSales_Click);
            //
            // btnClearSales
            //
            this.btnClearSales.Location = new System.Drawing.Point(530, 12);
            this.btnClearSales.Name = "btnClearSales";
            this.btnClearSales.Size = new System.Drawing.Size(130, 28);
            this.btnClearSales.TabIndex = 11;
            this.btnClearSales.Text = "Очистить продажи";
            this.btnClearSales.UseVisualStyleBackColor = true;
            this.btnClearSales.Click += new System.EventHandler(this.btnClearSales_Click);
            //
            // btnExportPdf
            //
            this.btnExportPdf.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportPdf.Location = new System.Drawing.Point(870, 12);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(150, 28);
            this.btnExportPdf.TabIndex = 5;
            this.btnExportPdf.Text = "Отчёт в PDF";
            this.btnExportPdf.UseVisualStyleBackColor = true;
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            //
            // btnExportPriceList
            //
            this.btnExportPriceList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportPriceList.Location = new System.Drawing.Point(1026, 12);
            this.btnExportPriceList.Name = "btnExportPriceList";
            this.btnExportPriceList.Size = new System.Drawing.Size(153, 28);
            this.btnExportPriceList.TabIndex = 12;
            this.btnExportPriceList.Text = "Прайс-лист PDF";
            this.btnExportPriceList.UseVisualStyleBackColor = true;
            this.btnExportPriceList.Click += new System.EventHandler(this.btnExportPriceList_Click);
            //
            // lblTotalSales
            //
            this.lblTotalSales.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalSales.Location = new System.Drawing.Point(850, 580);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(150, 19);
            this.lblTotalSales.TabIndex = 6;
            this.lblTotalSales.Text = "Всего продаж: 0.00 ₽";
            //
            // lblTotalProfit
            //
            this.lblTotalProfit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalProfit.AutoSize = true;
            this.lblTotalProfit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalProfit.Location = new System.Drawing.Point(850, 610);
            this.lblTotalProfit.Name = "lblTotalProfit";
            this.lblTotalProfit.Size = new System.Drawing.Size(150, 19);
            this.lblTotalProfit.TabIndex = 7;
            this.lblTotalProfit.Text = "Общая прибыль: 0.00 ₽";
            //
            // lblTotalSoldQty
            //
            this.lblTotalSoldQty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalSoldQty.AutoSize = true;
            this.lblTotalSoldQty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalSoldQty.Location = new System.Drawing.Point(850, 640);
            this.lblTotalSoldQty.Name = "lblTotalSoldQty";
            this.lblTotalSoldQty.Size = new System.Drawing.Size(150, 19);
            this.lblTotalSoldQty.TabIndex = 13;
            this.lblTotalSoldQty.Text = "Продано штук: 0";
            //
            // btnBackup
            //
            this.btnBackup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBackup.BackColor = System.Drawing.Color.LightGreen;
            this.btnBackup.Location = new System.Drawing.Point(13, 580);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(150, 40);
            this.btnBackup.TabIndex = 8;
            this.btnBackup.Text = "📦 Создать бэкап";
            this.btnBackup.UseVisualStyleBackColor = false;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            //
            // btnRestore
            //
            this.btnRestore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRestore.BackColor = System.Drawing.Color.Orange;
            this.btnRestore.Location = new System.Drawing.Point(13, 625);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(150, 40);
            this.btnRestore.TabIndex = 9;
            this.btnRestore.Text = "🔄 Восстановить";
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            //
            // btnOpenFolder
            //
            this.btnOpenFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenFolder.Location = new System.Drawing.Point(180, 580);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(150, 85);
            this.btnOpenFolder.TabIndex = 10;
            this.btnOpenFolder.Text = "📁 Открыть папку с данными";
            this.btnOpenFolder.UseVisualStyleBackColor = false;
            this.btnOpenFolder.Click += new System.EventHandler(this.btnOpenFolder_Click);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tabControl);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Учёт товара";
            this.tabControl.ResumeLayout(false);
            this.tabProducts.ResumeLayout(false);
            this.tabProducts.PerformLayout();
            this.tabSales.ResumeLayout(false);
            this.tabSales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabProducts;
        private System.Windows.Forms.TabPage tabSales;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnEditProduct;
        private System.Windows.Forms.Button btnDeleteProduct;
        private System.Windows.Forms.Button btnSellProduct;
        private System.Windows.Forms.Button btnManageCategories;
        private System.Windows.Forms.Button btnManageBrands;
        private System.Windows.Forms.Button btnPriceList;
        private System.Windows.Forms.Button btnExportSelectedPricePdf;
        private System.Windows.Forms.Button btnSetPrices;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.ComboBox cmbBrand;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblDateRange;
        private System.Windows.Forms.Button btnLoadSales;
        private System.Windows.Forms.Button btnExportPdf;
        private System.Windows.Forms.Button btnExportPriceList;
        private System.Windows.Forms.Button btnClearSales;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblTotalProfit;
        private System.Windows.Forms.Label lblTotalSoldQty;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBrand;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlavor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchasePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaleDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProfit;
    }
}
