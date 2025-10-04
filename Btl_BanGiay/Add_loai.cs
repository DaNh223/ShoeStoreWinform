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
    public partial class Add_loai : Form
    {

        private Category_form category_Form;
        private ConnectDB connection = new ConnectDB();

        public Add_loai(Category_form categoryForm_Ref)
        {
            InitializeComponent();
            category_Form = categoryForm_Ref;
        }

        private void Add_loai_Load(object sender, EventArgs e)
        {

        }

        private void ClearData() { 
            txtTenLoai.Text = string.Empty;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenLoai.Text.Trim()))
            {
                txtTenLoai.Focus();
                MessageBox.Show("Không được bỏ trống", "Thông báo");
            }
            else {
                DialogResult rs = MessageBox.Show("Thêm loại hàng?", "Thông báo", MessageBoxButtons.OKCancel);
                if (rs == DialogResult.OK)
                {
                    SqlConnection conn = connection.connectDB();
                    string sql = $"INSERT INTO LoaiGiay(TenLoai) VALUES(N'{txtTenLoai.Text.Trim()}')";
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
