using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
        string cn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=anton;Integrated Security=True;TrustServerCertificate=True";

        int? _id;
        string _img = "";

        public Form3(int? id)
        {
            InitializeComponent();
            _id = id;
            LoadComboBoxes();
            if (_id != null) LoadProductData();
            this.Text = _id == null ? "Добавление" : "Редактирование";
        }

        private void LoadComboBoxes()
        {
            using (SqlConnection c = new SqlConnection(cn))
            {
                c.Open();

                var dt1 = new System.Data.DataTable();
                new SqlDataAdapter("SELECT id,name FROM Producer", c).Fill(dt1);
                cmbProducer.DataSource = dt1;
                cmbProducer.DisplayMember = "name";
                cmbProducer.ValueMember = "id";

                var dt2 = new System.Data.DataTable();
                new SqlDataAdapter("SELECT id,name FROM Provider", c).Fill(dt2);
                cmbProvider.DataSource = dt2;
                cmbProvider.DisplayMember = "name";
                cmbProvider.ValueMember = "id";
            }
        }

        private void LoadProductData()
        {
            using (SqlConnection c = new SqlConnection(cn))
            {
                c.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Product WHERE id=@id", c);
                cmd.Parameters.AddWithValue("@id", _id);

                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    txtTitle.Text = r["name"].ToString();
                    txtPrice.Text = r["price"].ToString();
                    txtStock.Text = r["amountidstock"].ToString();
                    txtDescription.Text = r["description"].ToString();

                    _img = r["photo"]?.ToString();
                    TryLoadImage(_img);

                    cmbProducer.SelectedValue = r["producerid"];
                    cmbProvider.SelectedValue = r["providerid"];
                }
            }
        }

        private void TryLoadImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;

            if (File.Exists(path))
            { SetImage(path); return; }

            string relative = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
            if (File.Exists(relative))
            { SetImage(relative); return; }

            string resPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Res",
                                           Path.GetFileName(path));
            if (File.Exists(resPath))
                SetImage(resPath);
        }

        private void SetImage(string fullPath)
        {
            pbPhoto.Image?.Dispose();
            pbPhoto.Image = null;

            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                pbPhoto.Image = Image.FromStream(fs);

            pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Выберите фото товара";
                ofd.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.webp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string resDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Res");
                    Directory.CreateDirectory(resDir);

                    string destFile = Path.Combine(resDir, Path.GetFileName(ofd.FileName));

                    if (File.Exists(destFile))
                        destFile = Path.Combine(resDir,
                            Path.GetFileNameWithoutExtension(ofd.FileName)
                            + "_" + DateTime.Now.Ticks
                            + Path.GetExtension(ofd.FileName));

                    File.Copy(ofd.FileName, destFile);

                    _img = "Res\\" + Path.GetFileName(destFile);
                    TryLoadImage(_img);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            { MessageBox.Show("Введите название товара"); return; }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            { MessageBox.Show("Неверный формат цены"); return; }

            if (!int.TryParse(txtStock.Text, out int stock))
            { MessageBox.Show("Неверный формат остатка"); return; }

            try
            {
                using (SqlConnection c = new SqlConnection(cn))
                {
                    c.Open();

                    string sql = _id == null
    ? @"INSERT INTO Product
        (Article, Name, UnitId, Price, ProviderId, ProducerId, CategoryId,
         AmountIdStock, Description, Photo)
        VALUES
        (@article, @name, 1, @price, @provider, @producer, 1,
         @stock, @description, @photo)"
    : @"UPDATE Product SET
        Article=@article, Name=@name, UnitId=1,
        Price=@price, ProviderId=@provider, ProducerId=@producer,
        CategoryId=1, AmountIdStock=@stock,
        Description=@description, Photo=@photo
        WHERE id=@id";

                    SqlCommand cmd = new SqlCommand(sql, c);
                    cmd.Parameters.AddWithValue("@article", Guid.NewGuid().ToString().Substring(0, 6).ToUpper());
                    cmd.Parameters.AddWithValue("@name", txtTitle.Text);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@description", txtDescription.Text);
                    cmd.Parameters.AddWithValue("@photo", _img ?? "");
                    cmd.Parameters.AddWithValue("@provider", cmbProvider.SelectedValue ?? 1);
                    cmd.Parameters.AddWithValue("@producer", cmbProducer.SelectedValue ?? 1);

                    if (_id != null)
                        cmd.Parameters.AddWithValue("@id", _id);

                    cmd.ExecuteNonQuery();
                    DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();

        private void label1_Click_1(object sender, EventArgs e) { }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}