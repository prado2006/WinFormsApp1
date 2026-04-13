namespace WinFormsApp1
{
    partial class UserControl1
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
            lblDelivery = new Label();
            lblDate = new Label();
            lblAdress = new Label();
            lblStatus = new Label();
            lblID = new Label();
            SuspendLayout();
            // 
            // lblDelivery
            // 
            lblDelivery.AutoSize = true;
            lblDelivery.FlatStyle = FlatStyle.Flat;
            lblDelivery.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDelivery.ForeColor = Color.DimGray;
            lblDelivery.Location = new Point(65, 106);
            lblDelivery.Name = "lblDelivery";
            lblDelivery.Size = new Size(100, 17);
            lblDelivery.TabIndex = 9;
            lblDelivery.Text = "Дата доставки";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.FlatStyle = FlatStyle.Flat;
            lblDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDate.ForeColor = Color.DimGray;
            lblDate.Location = new Point(224, 106);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(82, 17);
            lblDate.TabIndex = 8;
            lblDate.Text = "Дата заказа";
            // 
            // lblAdress
            // 
            lblAdress.AutoSize = true;
            lblAdress.FlatStyle = FlatStyle.Flat;
            lblAdress.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblAdress.ForeColor = Color.DimGray;
            lblAdress.Location = new Point(65, 77);
            lblAdress.Name = "lblAdress";
            lblAdress.Size = new Size(147, 17);
            lblAdress.TabIndex = 7;
            lblAdress.Text = "Адрес пункта выдачи";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.FlatStyle = FlatStyle.Flat;
            lblStatus.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(224, 41);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(92, 17);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Статус заказа";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.FlatStyle = FlatStyle.Flat;
            lblID.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblID.ForeColor = Color.Black;
            lblID.Location = new Point(61, 41);
            lblID.Name = "lblID";
            lblID.Size = new Size(104, 17);
            lblID.TabIndex = 5;
            lblID.Text = "Артикул заказа";
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblDelivery);
            Controls.Add(lblDate);
            Controls.Add(lblAdress);
            Controls.Add(lblStatus);
            Controls.Add(lblID);
            Name = "UserControl1";
            Size = new Size(400, 184);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDelivery;
        private Label lblDate;
        private Label lblAdress;
        private Label lblStatus;
        private Label lblID;
    }
}
