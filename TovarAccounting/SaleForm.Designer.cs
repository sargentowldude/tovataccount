namespace TovarAccounting
{
    partial class SaleForm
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
            this.lblProductInfo = new System.Windows.Forms.Label();
            this.lblPurchasePrice = new System.Windows.Forms.Label();
            this.lblAvailable = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblPricePerUnit = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblProfit = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.numPricePerUnit = new System.Windows.Forms.NumericUpDown();
            this.btnSell = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cmbPriceVariant = new System.Windows.Forms.ComboBox();
            this.lblPriceVariant = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPricePerUnit)).BeginInit();
            this.SuspendLayout();
            //
            // lblProductInfo
            //
            this.lblProductInfo.AutoSize = true;
            this.lblProductInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProductInfo.Location = new System.Drawing.Point(20, 20);
            this.lblProductInfo.Name = "lblProductInfo";
            this.lblProductInfo.Size = new System.Drawing.Size(100, 19);
            this.lblProductInfo.TabIndex = 0;
            this.lblProductInfo.Text = "Название товара";
            //
            // lblPurchasePrice
            //
            this.lblPurchasePrice.AutoSize = true;
            this.lblPurchasePrice.Location = new System.Drawing.Point(20, 55);
            this.lblPurchasePrice.Name = "lblPurchasePrice";
            this.lblPurchasePrice.Size = new System.Drawing.Size(150, 17);
            this.lblPurchasePrice.TabIndex = 1;
            this.lblPurchasePrice.Text = "Закупочная цена: 0.00 ₽/шт";
            //
            // lblAvailable
            //
            this.lblAvailable.AutoSize = true;
            this.lblAvailable.Location = new System.Drawing.Point(20, 80);
            this.lblAvailable.Name = "lblAvailable";
            this.lblAvailable.Size = new System.Drawing.Size(100, 17);
            this.lblAvailable.TabIndex = 2;
            this.lblAvailable.Text = "В наличии: 0 шт";
            //
            // lblQuantity
            //
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(20, 115);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(130, 17);
            this.lblQuantity.TabIndex = 3;
            this.lblQuantity.Text = "Количество (шт):";
            //
            // lblPriceVariant
            //
            this.lblPriceVariant.AutoSize = true;
            this.lblPriceVariant.Location = new System.Drawing.Point(20, 155);
            this.lblPriceVariant.Name = "lblPriceVariant";
            this.lblPriceVariant.Size = new System.Drawing.Size(120, 17);
            this.lblPriceVariant.TabIndex = 4;
            this.lblPriceVariant.Text = "Цена продажи:";
            //
            // lblPricePerUnit
            //
            this.lblPricePerUnit.AutoSize = true;
            this.lblPricePerUnit.Location = new System.Drawing.Point(20, 195);
            this.lblPricePerUnit.Name = "lblPricePerUnit";
            this.lblPricePerUnit.Size = new System.Drawing.Size(100, 17);
            this.lblPricePerUnit.TabIndex = 5;
            this.lblPricePerUnit.Text = "Цена (₽/шт):";
            //
            // lblTotalPrice
            //
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrice.Location = new System.Drawing.Point(20, 235);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(100, 19);
            this.lblTotalPrice.TabIndex = 6;
            this.lblTotalPrice.Text = "Итого: 0.00 ₽";
            //
            // lblProfit
            //
            this.lblProfit.AutoSize = true;
            this.lblProfit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProfit.Location = new System.Drawing.Point(20, 260);
            this.lblProfit.Name = "lblProfit";
            this.lblProfit.Size = new System.Drawing.Size(100, 15);
            this.lblProfit.TabIndex = 7;
            this.lblProfit.Text = "Прибыль: 0.00 ₽";
            //
            // numQuantity
            //
            this.numQuantity.Location = new System.Drawing.Point(180, 112);
            this.numQuantity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(120, 23);
            this.numQuantity.TabIndex = 8;
            this.numQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQuantity.ValueChanged += new System.EventHandler(this.numQuantity_ValueChanged);
            //
            // cmbPriceVariant
            //
            this.cmbPriceVariant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriceVariant.Location = new System.Drawing.Point(180, 152);
            this.cmbPriceVariant.Name = "cmbPriceVariant";
            this.cmbPriceVariant.Size = new System.Drawing.Size(200, 25);
            this.cmbPriceVariant.TabIndex = 9;
            this.cmbPriceVariant.SelectedIndexChanged += new System.EventHandler(this.cmbPriceVariant_SelectedIndexChanged);
            //
            // numPricePerUnit
            //
            this.numPricePerUnit.DecimalPlaces = 2;
            this.numPricePerUnit.Location = new System.Drawing.Point(180, 192);
            this.numPricePerUnit.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numPricePerUnit.Name = "numPricePerUnit";
            this.numPricePerUnit.Size = new System.Drawing.Size(120, 23);
            this.numPricePerUnit.TabIndex = 10;
            this.numPricePerUnit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPricePerUnit.ValueChanged += new System.EventHandler(this.numPricePerUnit_ValueChanged);
            //
            // btnSell
            //
            this.btnSell.Location = new System.Drawing.Point(180, 295);
            this.btnSell.Name = "btnSell";
            this.btnSell.Size = new System.Drawing.Size(100, 30);
            this.btnSell.TabIndex = 11;
            this.btnSell.Text = "Продать";
            this.btnSell.UseVisualStyleBackColor = true;
            this.btnSell.Click += new System.EventHandler(this.btnSell_Click);
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(290, 295);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // SaleForm
            //
            this.AcceptButton = this.btnSell;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(400, 345);
            this.Controls.Add(this.lblProductInfo);
            this.Controls.Add(this.lblPurchasePrice);
            this.Controls.Add(this.lblAvailable);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblPriceVariant);
            this.Controls.Add(this.lblPricePerUnit);
            this.Controls.Add(this.lblTotalPrice);
            this.Controls.Add(this.lblProfit);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.cmbPriceVariant);
            this.Controls.Add(this.numPricePerUnit);
            this.Controls.Add(this.btnSell);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SaleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Продажа товара";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPricePerUnit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblProductInfo;
        private System.Windows.Forms.Label lblPurchasePrice;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblPriceVariant;
        private System.Windows.Forms.Label lblPricePerUnit;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label lblProfit;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.ComboBox cmbPriceVariant;
        private System.Windows.Forms.NumericUpDown numPricePerUnit;
        private System.Windows.Forms.Button btnSell;
        private System.Windows.Forms.Button btnCancel;
    }
}
