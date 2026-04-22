using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AppB
{
    public partial class Form1 : Form
    {
        // THAY ĐỔI TÊN SERVER CHO PHÙ HỢP VỚI MÁY CỦA BẠN
        string connB = @"Server=ADMIN-PC;Database=AppB_DB;Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();
        }

        // Load dữ liệu từ CSDL AppB
        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(connB))
                {
                    conn.Open();
                    string query = "SELECT * FROM ProductsB";
                    using (var da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
