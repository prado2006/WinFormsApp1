namespace WinFormsApp1
{
    partial class Form5
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            pictureBox1 = new PictureBox();
            dtpOrder = new DateTimePicker();
            dtpDelivery = new DateTimePicker();
            cmbStatus = new ComboBox();
            cmbPoint = new ComboBox();
            btnDelete = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(21, 347);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(106, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // dtpOrder
            // 
            dtpOrder.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpOrder.CalendarForeColor = Color.Gray;
            dtpOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpOrder.Location = new Point(385, 216);
            dtpOrder.Name = "dtpOrder";
            dtpOrder.Size = new Size(236, 23);
            dtpOrder.TabIndex = 12;
            // 
            // dtpDelivery
            // 
            dtpDelivery.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpDelivery.CalendarForeColor = Color.Gray;
            dtpDelivery.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpDelivery.Location = new Point(385, 245);
            dtpDelivery.Name = "dtpDelivery";
            dtpDelivery.Size = new Size(236, 23);
            dtpDelivery.TabIndex = 11;
            // 
            // cmbStatus
            // 
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbStatus.ForeColor = Color.DimGray;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(385, 177);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(375, 23);
            cmbStatus.TabIndex = 10;
            // 
            // cmbPoint
            // 
            cmbPoint.Cursor = Cursors.Hand;
            cmbPoint.FlatStyle = FlatStyle.Flat;
            cmbPoint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbPoint.ForeColor = Color.DimGray;
            cmbPoint.FormattingEnabled = true;
            cmbPoint.Location = new Point(385, 150);
            cmbPoint.Name = "cmbPoint";
            cmbPoint.Size = new Size(375, 23);
            cmbPoint.TabIndex = 9;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Aqua;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(21, 178);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(154, 22);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "УДАЛИТЬ ЗАКАЗ";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Aqua;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(21, 150);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(154, 22);
            btnSave.TabIndex = 7;
            btnSave.Text = "СОХРАНИТЬ";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(dtpOrder);
            Controls.Add(dtpDelivery);
            Controls.Add(cmbStatus);
            Controls.Add(cmbPoint);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Name = "Form5";
            Text = "Form5";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private DateTimePicker dtpOrder;
        private DateTimePicker dtpDelivery;
        private ComboBox cmbStatus;
        private ComboBox cmbPoint;
        private Button btnDelete;
        private Button btnSave;
    }
}