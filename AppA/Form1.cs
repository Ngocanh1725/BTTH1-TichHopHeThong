using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace AppA
{
    public partial class Form1 : Form
    {
        // THAY ĐỔI TÊN SERVER CHO PHÙ HỢP VỚI MÁY CỦA BẠN
        string connA = @"Server=ADMIN-PC;Database=AppA_DB;Integrated Security=True;";
        string connB = @"Server=ADMIN-PC;Database=AppB_DB;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();
        }

        // Thêm dữ liệu vào CSDL AppA
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(connA))
                {
                    conn.Open();
                    string query = "INSERT INTO ProductsA (Name, Price) VALUES (@name, @price)";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text);
                        cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm vào AppA thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Clear();
                txtPrice.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đồng bộ dữ liệu từ AppA sang AppB (Đã tối ưu chống trùng lặp)
        private void btnSyncToB_Click(object sender, EventArgs e)
        {
            try
            {
                using (var sqlConnA = new SqlConnection(this.connA))
                using (var sqlConnB = new SqlConnection(this.connB))
                {
                    sqlConnA.Open();
                    sqlConnB.Open();

                    // Lấy toàn bộ dữ liệu từ AppA
                    string querySelect = "SELECT Name, Price FROM ProductsA";
                    using (var cmdA = new SqlCommand(querySelect, sqlConnA))
                    using (var reader = cmdA.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // TỐI ƯU: Sử dụng IF NOT EXISTS để kiểm tra xem sản phẩm đã tồn tại bên AppB chưa (dựa theo Tên)
                            // Tránh việc bấm đồng bộ nhiều lần bị nhân đôi dữ liệu.
                            string queryInsert = @"
                                IF NOT EXISTS (SELECT 1 FROM ProductsB WHERE Name = @name)
                                BEGIN
                                    INSERT INTO ProductsB (Name, Price) VALUES (@name, @price)
                                END";

                            using (var cmdB = new SqlCommand(queryInsert, sqlConnB))
                            {
                                cmdB.Parameters.AddWithValue("@name", reader["Name"]);
                                cmdB.Parameters.AddWithValue("@price", reader["Price"]);
                                cmdB.ExecuteNonQuery();
                            }
                        }
                    }
                }
                MessageBox.Show("Đồng bộ sang AppB thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đồng bộ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
