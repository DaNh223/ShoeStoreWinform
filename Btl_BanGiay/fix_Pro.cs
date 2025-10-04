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
    public partial class fix_Pro : Form
    {
        private ConnectDB connection = new ConnectDB();

        private Product_form product_Form;

        public fix_Pro(string maGiay, Product_form productForm_Ref)
        {
            InitializeComponent();
            LoadData(maGiay);
            product_Form = productForm_Ref;

        }

        private void LoadData(string maGiay) {
            SqlConnection conn = connection.connectDB();

            try
            {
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

            try
            {
                conn.Open();

                string sql = $"SELECT MaGiay, TenGiay, LoaiGiay.MaLoai as LoaiGiay, ThuongHieu.MaTH as ThuongHieu, Gia, SoLuong " +
                    $"FROM Giay inner join LoaiGiay on Giay.LoaiGiay = LoaiGiay.MaLoai " +
                    $"inner join ThuongHieu on Giay.ThuongHieu = ThuongHieu.MaTH " +
                    $"WHERE Giay.MaGiay LIKE N'{maGiay}'";
                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows) { 
                    reader.Read();
                    string tenGiay = reader.GetString(1);
                    int loaiGiay = reader.GetInt32(2);
                    int thuongHieu = reader.GetInt32(3);
                    int gia = reader.GetInt32(4);
                    int soLuong = reader.GetInt32(5);

                    txtMaGiay.Text = maGiay;
                    txtTenGiay.Text = tenGiay;
                    cbLoaiGiay.SelectedValue = loaiGiay;
                    cbThuongHieu.SelectedValue = thuongHieu;
                    txtGia.Value = gia;
                    txtSoLuong.Value = soLuong;
                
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

        private void btnSua_Click(object sender, EventArgs e)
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
                SqlConnection conn = connection.connectDB();

                string sql = $"UPDATE Giay SET TenGiay = N'{txtTenGiay.Text.Trim()}', LoaiGiay = N'{cbLoaiGiay.SelectedValue}', " +
                    $"ThuongHieu = N'{cbThuongHieu.SelectedValue}', Gia = N'{txtGia.Value}', SoLuong = N'{txtSoLuong.Value}' " +
                    $"WHERE MaGiay = N'{txtMaGiay.Text}'";
                SqlCommand cmd = new SqlCommand(sql, conn);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    product_Form.LoadData();
                    LoadData(txtMaGiay.Text);

                    MessageBox.Show("Đã sửa thông tin");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
                finally { 
                    conn.Close();
                    conn.Dispose();
                }

            }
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

        private void fix_Pro_Load(object sender, EventArgs e)
        {

        }
    }
}
