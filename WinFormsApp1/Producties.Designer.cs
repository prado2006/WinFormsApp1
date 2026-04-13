namespace WinFormsApp1
{
    partial class Producties
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            lblProvider = new Label();
            lblUnit = new Label();
            lblDiscount = new Label();
            lblProducer = new Label();
            lblStock = new Label();
            lblOldPrice = new Label();
            lblPrice = new Label();
            lblDesc = new Label();
            lblTitle = new Label();
            pbPhoto = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbPhoto).BeginInit();
            SuspendLayout();
            // 
            // lblProvider
            // 
            lblProvider.Font = new Font("Segoe UI", 10F);
            lblProvider.ForeColor = SystemColors.GrayText;
            lblProvider.Location = new Point(390, 132);
            lblProvider.Name = "lblProvider";
            lblProvider.Size = new Size(293, 23);
            lblProvider.TabIndex = 19;
            lblProvider.Text = "Поставщик";
            // 
            // lblUnit
            // 
            lblUnit.Font = new Font("Segoe UI", 10F);
            lblUnit.ForeColor = SystemColors.GrayText;
            lblUnit.ImageAlign = ContentAlignment.TopCenter;
            lblUnit.Location = new Point(390, 155);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(240, 23);
            lblUnit.TabIndex = 18;
            lblUnit.Text = "Ед. измерения";
            // 
            // lblDiscount
            // 
            lblDiscount.Font = new Font("Segoe UI", 10F);
            lblDiscount.ForeColor = Color.Gray;
            lblDiscount.Location = new Point(179, 52);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(73, 23);
            lblDiscount.TabIndex = 17;
            lblDiscount.Text = "скидка";
            // 
            // lblProducer
            // 
            lblProducer.Font = new Font("Segoe UI", 10F);
            lblProducer.ForeColor = SystemColors.GrayText;
            lblProducer.Location = new Point(390, 109);
            lblProducer.Name = "lblProducer";
            lblProducer.Size = new Size(302, 23);
            lblProducer.TabIndex = 16;
            lblProducer.Text = "Производитель";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 204);
            lblStock.ForeColor = Color.DimGray;
            lblStock.Location = new Point(91, 90);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(102, 15);
            lblStock.TabIndex = 15;
            lblStock.Text = "Статус наличия";
            // 
            // lblOldPrice
            // 
            lblOldPrice.AutoSize = true;
            lblOldPrice.Font = new Font("Segoe UI", 9.75F, FontStyle.Strikeout, GraphicsUnit.Point, 204);
            lblOldPrice.ForeColor = Color.DarkGray;
            lblOldPrice.Location = new Point(91, 52);
            lblOldPrice.Name = "lblOldPrice";
            lblOldPrice.Size = new Size(82, 17);
            lblOldPrice.TabIndex = 14;
            lblOldPrice.Text = "Старая цена";
            lblOldPrice.Click += lblOldPrice_Click;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPrice.ForeColor = Color.IndianRed;
            lblPrice.Location = new Point(91, 106);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(142, 32);
            lblPrice.TabIndex = 13;
            lblPrice.Text = "Блок цены";
            // 
            // lblDesc
            // 
            lblDesc.Font = new Font("Segoe UI", 10F);
            lblDesc.ForeColor = SystemColors.GrayText;
            lblDesc.Location = new Point(390, 85);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(293, 23);
            lblDesc.TabIndex = 12;
            lblDesc.Text = "Характеристики";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.DarkRed;
            lblTitle.Location = new Point(249, 52);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(101, 25);
            lblTitle.TabIndex = 11;
            lblTitle.Text = "Название";
            // 
            // pbPhoto
            // 
            pbPhoto.BorderStyle = BorderStyle.FixedSingle;
            pbPhoto.Location = new Point(722, 53);
            pbPhoto.Name = "pbPhoto";
            pbPhoto.Size = new Size(140, 140);
            pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbPhoto.TabIndex = 10;
            pbPhoto.TabStop = false;
            // 
            // Producties
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblProvider);
            Controls.Add(lblUnit);
            Controls.Add(lblDiscount);
            Controls.Add(lblProducer);
            Controls.Add(lblStock);
            Controls.Add(lblOldPrice);
            Controls.Add(lblPrice);
            Controls.Add(lblDesc);
            Controls.Add(lblTitle);
            Controls.Add(pbPhoto);
            Name = "Producties";
            Size = new Size(953, 245);
            ((System.ComponentModel.ISupportInitialize)pbPhoto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProvider;
        private Label lblUnit;
        private Label lblDiscount;
        private Label lblProducer;
        private Label lblStock;
        private Label lblOldPrice;
        private Label lblPrice;
        private Label lblDesc;
        private Label lblTitle;
        private PictureBox pbPhoto;
    }
}
