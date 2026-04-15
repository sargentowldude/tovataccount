namespace TovarAccounting
{
    partial class MultiSaleForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.colMultiProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMultiAvailable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMultiQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMultiPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMultiPurchasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPriceVariant = new System.Windows.Forms.Label();
            this.cmbPriceVariant = new System.Windows.Forms.ComboBox();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblTotalQty = new System.Windows.Forms.Label();
            this.btnSell = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(160, 19);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Мультипродажа";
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
            this.colMultiProduct,
            this.colMultiAvailable,
            this.colMultiQuantity,
            this.colMultiPrice,
            this.colMultiPurchasePrice});
            this.dgvProducts.Location = new System.Drawing.Point(15, 45);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.Size = new System.Drawing.Size(670, 250);
            this.dgvProducts.TabIndex = 1;
            this.dgvProducts.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellValueChanged);
            //
            // colMultiProduct
            //
            this.colMultiProduct.HeaderText = "Товар";
            this.colMultiProduct.Name = "colMultiProduct";
            this.colMultiProduct.ReadOnly = true;
            //
            // colMultiAvailable
            //
            this.colMultiAvailable.HeaderText = "В наличии";
            this.colMultiAvailable.Name = "colMultiAvailable";
            this.colMultiAvailable.ReadOnly = true;
            //
            // colMultiQuantity
            //
            this.colMultiQuantity.HeaderText = "Кол-во";
            this.colMultiQuantity.Name = "colMultiQuantity";
            this.colMultiQuantity.ReadOnly = false;
            //
            // colMultiPrice
            //
            this.colMultiPrice.HeaderText = "Цена/шт (₽)";
            this.colMultiPrice.Name = "colMultiPrice";
            this.colMultiPrice.ReadOnly = false;
            //
            // colMultiPurchasePrice
            //
            this.colMultiPurchasePrice.HeaderText = "Закуп. цена";
            this.colMultiPurchasePrice.Name = "colMultiPurchasePrice";
            this.colMultiPurchasePrice.ReadOnly = true;
            //
            // lblPriceVariant
            //
            this.lblPriceVariant.AutoSize = true;
            this.lblPriceVariant.Location = new System.Drawing.Point(15, 310);
            this.lblPriceVariant.Name = "lblPriceVariant";
            this.lblPriceVariant.Size = new System.Drawing.Size(130, 17);
            this.lblPriceVariant.TabIndex = 2;
            this.lblPriceVariant.Text = "Цена из прайса:";
            //
            // cmbPriceVariant
            //
            this.cmbPriceVariant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriceVariant.Location = new System.Drawing.Point(150, 307);
            this.cmbPriceVariant.Name = "cmbPriceVariant";
            this.cmbPriceVariant.Size = new System.Drawing.Size(250, 25);
            this.cmbPriceVariant.TabIndex = 3;
            this.cmbPriceVariant.SelectedIndexChanged += new System.EventHandler(this.cmbPriceVariant_SelectedIndexChanged);
            //
            // lblTotalPrice
            //
            this.lblTotalPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrice.Location = new System.Drawing.Point(450, 307);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(100, 19);
            this.lblTotalPrice.TabIndex = 4;
            this.lblTotalPrice.Text = "Итого: 0.00 ₽";
            //
            // lblTotalQty
            //
            this.lblTotalQty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalQty.AutoSize = true;
            this.lblTotalQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalQty.Location = new System.Drawing.Point(450, 332);
            this.lblTotalQty.Name = "lblTotalQty";
            this.lblTotalQty.Size = new System.Drawing.Size(80, 15);
            this.lblTotalQty.TabIndex = 5;
            this.lblTotalQty.Text = "Всего: 0 шт.";
            //
            // btnSell
            //
            this.btnSell.Location = new System.Drawing.Point(450, 360);
            this.btnSell.Name = "btnSell";
            this.btnSell.Size = new System.Drawing.Size(120, 30);
            this.btnSell.TabIndex = 6;
            this.btnSell.Text = "Продать";
            this.btnSell.UseVisualStyleBackColor = true;
            this.btnSell.Click += new System.EventHandler(this.btnSell_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(580, 360);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // MultiSaleForm
            //
            this.AcceptButton = this.btnSell;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(700, 405);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.lblPriceVariant);
            this.Controls.Add(this.cmbPriceVariant);
            this.Controls.Add(this.lblTotalPrice);
            this.Controls.Add(this.lblTotalQty);
            this.Controls.Add(this.btnSell);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MultiSaleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Мультипродажа";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblPriceVariant;
        private System.Windows.Forms.ComboBox cmbPriceVariant;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label lblTotalQty;
        private System.Windows.Forms.Button btnSell;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMultiProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMultiAvailable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMultiQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMultiPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMultiPurchasePrice;
    }
}
