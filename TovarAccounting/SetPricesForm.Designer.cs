namespace TovarAccounting
{
    partial class SetPricesForm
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.lstProducts = new System.Windows.Forms.ListBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.rbtnRetail = new System.Windows.Forms.RadioButton();
            this.rbtnWholesale = new System.Windows.Forms.RadioButton();
            this.rbtnBoth = new System.Windows.Forms.RadioButton();
            this.grpType = new System.Windows.Forms.GroupBox();
            this.grpType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.SuspendLayout();
            //
            // lblInfo
            //
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInfo.Location = new System.Drawing.Point(15, 15);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(120, 15);
            this.lblInfo.TabIndex = 0;
            this.lblInfo.Text = "Выбрано товаров: 0";
            //
            // lstProducts
            //
            this.lstProducts.FormattingEnabled = true;
            this.lstProducts.ItemHeight = 17;
            this.lstProducts.Location = new System.Drawing.Point(15, 40);
            this.lstProducts.Name = "lstProducts";
            this.lstProducts.Size = new System.Drawing.Size(370, 110);
            this.lstProducts.TabIndex = 1;
            //
            // grpType
            //
            this.grpType.Controls.Add(this.rbtnRetail);
            this.grpType.Controls.Add(this.rbtnWholesale);
            this.grpType.Controls.Add(this.rbtnBoth);
            this.grpType.Location = new System.Drawing.Point(15, 160);
            this.grpType.Name = "grpType";
            this.grpType.Size = new System.Drawing.Size(370, 70);
            this.grpType.TabIndex = 2;
            this.grpType.TabStop = false;
            this.grpType.Text = "Тип цены";
            //
            // rbtnRetail
            //
            this.rbtnRetail.AutoSize = true;
            this.rbtnRetail.Checked = true;
            this.rbtnRetail.Location = new System.Drawing.Point(15, 30);
            this.rbtnRetail.Name = "rbtnRetail";
            this.rbtnRetail.Size = new System.Drawing.Size(75, 21);
            this.rbtnRetail.TabIndex = 0;
            this.rbtnRetail.TabStop = true;
            this.rbtnRetail.Text = "Розница";
            this.rbtnRetail.UseVisualStyleBackColor = true;
            //
            // rbtnWholesale
            //
            this.rbtnWholesale.AutoSize = true;
            this.rbtnWholesale.Location = new System.Drawing.Point(110, 30);
            this.rbtnWholesale.Name = "rbtnWholesale";
            this.rbtnWholesale.Size = new System.Drawing.Size(55, 21);
            this.rbtnWholesale.TabIndex = 1;
            this.rbtnWholesale.Text = "Опт";
            this.rbtnWholesale.UseVisualStyleBackColor = true;
            //
            // rbtnBoth
            //
            this.rbtnBoth.AutoSize = true;
            this.rbtnBoth.Location = new System.Drawing.Point(185, 30);
            this.rbtnBoth.Name = "rbtnBoth";
            this.rbtnBoth.Size = new System.Drawing.Size(155, 21);
            this.rbtnBoth.TabIndex = 2;
            this.rbtnBoth.Text = "Обе (опт = розн - 10%)";
            this.rbtnBoth.UseVisualStyleBackColor = true;
            //
            // lblPrice
            //
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(15, 245);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(120, 17);
            this.lblPrice.TabIndex = 3;
            this.lblPrice.Text = "Цена (₽):";
            //
            // numPrice
            //
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Location = new System.Drawing.Point(160, 243);
            this.numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(120, 23);
            this.numPrice.TabIndex = 4;
            this.numPrice.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // btnApply
            //
            this.btnApply.Location = new System.Drawing.Point(150, 285);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(120, 30);
            this.btnApply.TabIndex = 5;
            this.btnApply.Text = "Применить";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(280, 285);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // SetPricesForm
            //
            this.AcceptButton = this.btnApply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(400, 330);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lstProducts);
            this.Controls.Add(this.grpType);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SetPricesForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Установить цены";
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.ListBox lstProducts;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.RadioButton rbtnRetail;
        private System.Windows.Forms.RadioButton rbtnWholesale;
        private System.Windows.Forms.RadioButton rbtnBoth;
        private System.Windows.Forms.GroupBox grpType;
    }
}
