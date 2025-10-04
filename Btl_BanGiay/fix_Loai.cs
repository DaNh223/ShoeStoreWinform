using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Btl_BanGiay
{
    public partial class fix_Loai : Form
    {
        private ConnectDB connection = new ConnectDB();

        private Category_form category_Form;
        public fix_Loai(string maLoai, Category_form categoryForm_Ref)
        {
            InitializeComponent();
            LoadData(maLoai);
            category_Form = categoryForm_Ref;
        }

        private void LoadData(string maLoai)
        {
            SqlConnection conn = connection.connectDB();

            try
            {
                conn.Open();

                string sql = $"SELECT * FROM LoaiGiay WHERE MaLoai LIKE N'{maLoai}'";
                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    string tenLoai = reader.GetString(1);
                   

                    txtMaLoai.Text = maLoai;
                    txtTenLoai.Text = tenLoai;
                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

        }



        private void btnSuaLoai_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenLoai.Text.Trim()))
            {
                txtTenLoai.Focus();
                MessageBox.Show("Không được bỏ trống", "Thông báo");
            }
            else {
                SqlConnection conn = connection.connectDB();

                string sql = $"UPDATE LoaiGiay SET TenLoai = N'{txtTenLoai.Text.Trim()}' WHERE MaLoai = N'{txtMaLoai.Text}'";
                SqlCommand cmd = new SqlCommand(sql, conn);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    category_Form.LoadData();
                    LoadData(txtMaLoai.Text);

                    MessageBox.Show("Đã sửa thông tin");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                    conn.Dispose();
                }

            }
        }



    }
}
