
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=anton;Integrated Security=True;TrustServerCertificate=True";

        private readonly string[] categories = {
            "Все", "Торт", "Капкейк", "Эклер", "Чизкейк",
            "Пирожное", "Тарт", "Кейк", "Мусс", "Брауни",
            "Тирамису", "Корзинка", "Профитроли"
        };

        public Form2(int role, string fio)
        {
            InitializeComponent();

            label1.Text = fio;

            btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = (role == 1);

            cmbFilter.Items.Clear();
            cmbFilter.Items.AddRange(categories);
            cmbFilter.SelectedIndex = 0;

            txtSearch.TextChanged += (s, e) => LoadProducts();
            cmbSort.SelectedIndexChanged += (s, e) => LoadProducts();
            cmbFilter.SelectedIndexChanged += (s, e) => LoadProducts();

            LoadProducts();
        }

        public void LoadProducts()
        {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Tag = null;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string categoryFilter = "";
                    if (cmbFilter.SelectedIndex > 0)
                        categoryFilter = " AND p.name LIKE @cat";

                    string sql = $@"
SELECT p.*,
       pr.name as prN,
       prov.name as pvN
FROM Product p
LEFT JOIN Producer pr ON p.producerid = pr.id
LEFT JOIN Provider prov ON p.providerid = prov.id
WHERE p.name LIKE @s
{categoryFilter}
";

                    if (cmbSort.SelectedIndex == 0) sql += " ORDER BY price ASC";
                    if (cmbSort.SelectedIndex == 1) sql += " ORDER BY price DESC";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@s", "%" + txtSearch.Text + "%");

                    if (cmbFilter.SelectedIndex > 0)
                        cmd.Parameters.AddWithValue("@cat", categories[cmbFilter.SelectedIndex] + "%");

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int id = Convert.ToInt32(r["id"]);
                            string name = r["name"]?.ToString() ?? "";
                            string desc = r["description"]?.ToString() ?? "";
                            string prod = r["prN"]?.ToString() ?? "";
                            string prov = r["pvN"]?.ToString() ?? "";
                            decimal price = r["price"] != DBNull.Value
                                            ? Convert.ToDecimal(r["price"]) : 0;
                            int stock = r["AmountIdStock"] != DBNull.Value
                                            ? Convert.ToInt32(r["AmountIdStock"]) : 0;
                            string photo = r["photo"]?.ToString() ?? "";

                            Panel card = CreateCard(id, name, desc, prod, prov, price, stock, photo);
                            flowLayoutPanel1.Controls.Add(card);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);
                }
            }
        }

        private Panel CreateCard(int id, string name, string desc,
                                 string producer, string provider,
                                 decimal price, int stock, string photo)
        {
            Panel card = new Panel
            {
                Width = 340,
                Height = 150,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(6),
                Tag = id,
                Cursor = Cursors.Hand
            };

            PictureBox pb = new PictureBox
            {
                Location = new Point(6, 6),
                Size = new Size(130, 138),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.WhiteSmoke
            };

            if (!string.IsNullOrEmpty(photo))
            {
                string imgPath = Path.Combine(Application.StartupPath, photo.Trim());

                if (File.Exists(imgPath))
                {
                    try { pb.Image = Image.FromFile(imgPath); }
                    catch { pb.Image = null; }
                }
                else
                {
                    string stub = Path.Combine(Application.StartupPath, "Res", "picture.png");
                    if (File.Exists(stub))
                    {
                        try { pb.Image = Image.FromFile(stub); }
                        catch { pb.Image = null; }
                    }
                }
            }

            Label lblName = new Label
            {
                Text = name,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                Location = new Point(144, 8),
                Size = new Size(188, 18),
                AutoEllipsis = true
            };

            Label lblDesc = new Label
            {
                Text = desc,
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.Gray,
                Location = new Point(144, 28),
                Size = new Size(188, 32),
                AutoEllipsis = true
            };

            Label lblProducer = new Label
            {
                Text = "Производитель: " + producer,
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.DimGray,
                Location = new Point(144, 64),
                Size = new Size(188, 16),
                AutoEllipsis = true
            };

            Label lblProvider = new Label
            {
                Text = "Поставщик: " + provider,
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = Color.DimGray,
                Location = new Point(144, 82),
                Size = new Size(188, 16),
                AutoEllipsis = true
            };

            Label lblPrice = new Label
            {
                Text = $"{price:F2} руб.",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 60),
                Location = new Point(144, 104),
                Size = new Size(110, 18)
            };

            Label lblStock = new Label
            {
                Text = "Остаток: " + stock,
                Font = new Font("Segoe UI", 7.5f),
                ForeColor = stock > 0 ? Color.SteelBlue : Color.Crimson,
                Location = new Point(256, 106),
                Size = new Size(76, 16),
                TextAlign = ContentAlignment.MiddleRight
            };

            card.Controls.AddRange(new Control[]
            {
                pb, lblName, lblDesc, lblProducer, lblProvider, lblPrice, lblStock
            });

            EventHandler onClick = (s, e) => Card_Click(card);
            card.Click += onClick;
            foreach (Control c in card.Controls)
                c.Click += onClick;

            return card;
        }

        private void Card_Click(Panel card)
        {
            foreach (Control ct in flowLayoutPanel1.Controls)
                ct.BackColor = Color.White;

            card.BackColor = Color.LightBlue;
            flowLayoutPanel1.Tag = card.Tag;
        }

        private void OpenEdit(int? id)
        {
            Form3 f = new Form3(id);
            if (f.ShowDialog() == DialogResult.OK)
                LoadProducts();
        }

        // НАЗАД
        private void button1_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            Close();
        }

        // ЗАКАЗЫ
        private void button2_Click(object sender, EventArgs e)
        {
            int role = 0;
            if (label1.Text.Contains("Администратор")) role = 1;
            else if (label1.Text.Contains("Менеджер")) role = 2;
            else role = 3;

            Form4 f4 = new Form4(role);
            f4.Show();
        }

        // ДОБАВИТЬ
        private void btnAdd_Click_1(object sender, EventArgs e) => OpenEdit(null);

        // РЕДАКТИРОВАТЬ
        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (flowLayoutPanel1.Tag == null) { MessageBox.Show("Выберите товар"); return; }
            OpenEdit((int)flowLayoutPanel1.Tag);
        }

        // УДАЛИТЬ
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (flowLayoutPanel1.Tag == null) { MessageBox.Show("Выберите товар"); return; }

            int id = (int)flowLayoutPanel1.Tag;

            if (MessageBox.Show("Удалить товар?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Product WHERE id=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    LoadProducts();
                }
            }
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
