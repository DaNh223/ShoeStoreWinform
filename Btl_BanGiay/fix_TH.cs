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
    public partial class fix_TH : Form
    {
        private ConnectDB connection = new ConnectDB();

        private Category_form category_Form;
        public fix_TH(string maTH, Category_form categoryForm_Ref)
        {
            InitializeComponent();
            LoadData(maTH);
            category_Form = categoryForm_Ref;
        }


        private void LoadData(string maTH)
        {
            SqlConnection conn = connection.connectDB();

            try
            {
                conn.Open();

                string sql = $"SELECT * FROM ThuongHieu WHERE MaTH LIKE N'{maTH}'";
                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    string tenTH = reader.GetString(1);


                    txtMaTH.Text = maTH;
                    txtTenTH.Text = tenTH;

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


        private void btnSuaTH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenTH.Text.Trim()))
            {
                txtTenTH.Focus();
                MessageBox.Show("Không được bỏ trống", "Thông báo");
            }
            else
            {
                SqlConnection conn = connection.connectDB();

                string sql = $"UPDATE ThuongHieu SET TenTH = N'{txtTenTH.Text.Trim()}' WHERE MaTH = N'{txtMaTH.Text}'";
                SqlCommand cmd = new SqlCommand(sql, conn);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    category_Form.LoadData();
                    LoadData(txtMaTH.Text);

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
