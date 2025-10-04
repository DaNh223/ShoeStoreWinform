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
    public partial class AddTH : Form
    {
        private Category_form category_Form;
        private ConnectDB connection = new ConnectDB();

        public AddTH(Category_form categoryForm_Ref)
        {
            InitializeComponent();
            category_Form = categoryForm_Ref;
        }

        private void AddTH_Load(object sender, EventArgs e)
        {

        }

        private void ClearData()
        {
            txtTenTH.Text = string.Empty;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenTH.Text.Trim()))
            {
                txtTenTH.Focus();
                MessageBox.Show("Không được bỏ trống", "Thông báo");
            }
            else
            {
                DialogResult rs = MessageBox.Show("Thêm thương hiệu?", "Thông báo", MessageBoxButtons.OKCancel);
                if (rs == DialogResult.OK)
                {
                    SqlConnection conn = connection.connectDB();
                    string sql = $"INSERT INTO ThuongHieu(TenTH) VALUES(N'{txtTenTH.Text.Trim()}')";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã thêm");
                        category_Form.LoadData();
                        ClearData();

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
}
