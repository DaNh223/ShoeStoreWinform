using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Btl_BanGiay
{
    public partial class Add_pro : Form
    {
        private ConnectDB connection = new ConnectDB();
        private Product_form product_Form;

        public Add_pro(Product_form productForm_Ref)
        {
            InitializeComponent();
            product_Form = productForm_Ref; 
        }


        private void LoadData() {

            try
            {
                SqlConnection conn = connection.connectDB();
                string sql = $"SELECT * FROM LoaiGiay";
                SqlDataAdapter adap = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adap.Fill(dt);
                cbLoaiGiay.DataSource = dt;
                cbLoaiGiay.DisplayMember = "TenLoai";
                cbLoaiGiay.ValueMember = "MaLoai";

                sql = $"SELECT * FROM ThuongHieu";
                adap = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                adap.Fill(dt);
                cbThuongHieu.DataSource = dt;
                cbThuongHieu.DisplayMember = "TenTH";
                cbThuongHieu.ValueMember = "MaTH";


            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private void ClearData() {
            txtTenGiay.Text = "";
            txtGia.Value = 0;
            txtSoLuong.Value = 0;
            cbLoaiGiay.SelectedIndex = 0;
            cbThuongHieu.SelectedIndex = 0;
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenGiay.Text.Trim()))
            {
                txtTenGiay.Focus();
                MessageBox.Show("Không được bỏ trống", "Thông báo");
            }
            else if (string.IsNullOrEmpty(txtGia.Value.ToString().Trim()))
            {
                txtGia.Focus();
                MessageBox.Show("Không được bỏ trống", "Thông báo");
            }
            else if (string.IsNullOrEmpty(txtSoLuong.Value.ToString().Trim()))
            {
                txtSoLuong.Focus();
                MessageBox.Show("Không được bỏ trống", "Thông báo");
            }
            else if (int.Parse(txtGia.Value.ToString().Trim()) <= 0)
            {
                txtGia.Focus();
                MessageBox.Show("Đơn giá phải lớn hơn 0", "Thông báo");
            }
            else if (int.Parse(txtSoLuong.Value.ToString().Trim()) <= 0)
            {
                txtSoLuong.Focus();
                MessageBox.Show("Số lượng phải lớn hơn 0", "Thông báo");
            }
            else {
                DialogResult rs = MessageBox.Show("Thêm hàng?", "Thông báo", MessageBoxButtons.OKCancel);
                if (rs == DialogResult.OK)
                {
                    SqlConnection conn = connection.connectDB();
                    string sql = $"INSERT INTO Giay(TenGiay, LoaiGiay, ThuongHieu, Gia, SoLuong)" +
                        $" VALUES(N'{txtTenGiay.Text}', N'{cbLoaiGiay.SelectedValue}', N'{cbThuongHieu.SelectedValue}', " +
                        $"N'{txtGia.Value}', N'{txtSoLuong.Value}')";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã thêm hàng hóa");
                        product_Form.LoadData();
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

        private void Add_pro_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void txtGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
