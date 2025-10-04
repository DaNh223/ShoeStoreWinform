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
    public partial class Category_form : Form
    {
        public Category_form()
        {
            InitializeComponent();
        }
        private ConnectDB connection = new ConnectDB();


        public void LoadData() {

            SqlConnection conn = connection.connectDB();
            string sql = $"SELECT * FROM LoaiGiay";
            SqlDataAdapter adap = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            adap.Fill(dt);
            tableLoaiHang.DataSource = dt;

            sql = $"SELECT * FROM ThuongHieu";
            adap = new SqlDataAdapter(sql, conn);
            dt = new DataTable();
            adap.Fill(dt);
            tableThuongHieu.DataSource = dt;

        }
        private bool IsFormOpen(Type formType) //Hàm kiểm tra coi form có đang bật hay không (chỉ được mớ 1 form)
        {
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm.GetType() == formType)
                    return true;
            }
            return false;
        }

        private void checkGioHang()
        {
            SqlConnection conn = connection.connectDB();
            string sql = $"SELECT * FROM GioHang";
            SqlCommand cmd = new SqlCommand(sql, conn);

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    btnSuaLoai.Enabled = false;
                    btnSuaLoai.BackColor = Color.Gray;
                    btnXoaLoai.Enabled = false;
                    btnXoaLoai.BackColor = Color.Gray;

                    btnSuaTH.Enabled = false;
                    btnSuaTH.BackColor = Color.Gray;
                    btnXoaTH.Enabled = false;
                    btnXoaTH.BackColor = Color.Gray;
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


        private void Category_form_Load(object sender, EventArgs e)
        {
            LoadData();
            checkGioHang();
        }

        private void btnThemLoai_Click(object sender, EventArgs e)
        {
            if (IsFormOpen(typeof(Add_loai)) == false)
            {
                Add_loai add_Loai = new Add_loai(this);
                add_Loai.ShowDialog();
            }
        }

        private void btnThemTH_Click(object sender, EventArgs e)
        {
            if (IsFormOpen(typeof(AddTH)) == false)
            {
                AddTH add_TH = new AddTH(this);
                add_TH.ShowDialog();
            }
        }

        private void btnSuaLoai_Click(object sender, EventArgs e)
        {
            if (tableLoaiHang.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = tableLoaiHang.SelectedRows[0];
                string maLoai = selectedRow.Cells[0].Value.ToString();

                if (IsFormOpen(typeof(fix_Pro)) == false)
                {
                    fix_Loai fix_Loai = new fix_Loai(maLoai, this);
                    fix_Loai.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hàng hóa");
            }
        }

        private void btnSuaTH_Click(object sender, EventArgs e)
        {
            if (tableLoaiHang.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = tableThuongHieu.SelectedRows[0];
                string maTH = selectedRow.Cells[0].Value.ToString();

                if (IsFormOpen(typeof(fix_Pro)) == false)
                {
                    fix_TH fix_TH = new fix_TH(maTH, this);
                    fix_TH.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hàng hóa");
            }
        }

        private void btnXoaLoai_Click(object sender, EventArgs e)
        {
            if (tableLoaiHang.SelectedRows.Count > 0)
            {
                DialogResult rs = MessageBox.Show("Xóa?", "Thông báo", MessageBoxButtons.OKCancel);
                if (rs == DialogResult.OK)
                {
                    DataGridViewRow selectedRow = tableLoaiHang.SelectedRows[0];
                    string maLoai = selectedRow.Cells[0].Value.ToString();

                    SqlConnection conn = connection.connectDB();

                    try
                    {
                        conn.Open();

                        string sql = $"DELETE FROM LoaiGiay WHERE MaLoai LIKE N'{maLoai}'";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Đã xóa");
                        LoadData();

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
            else
            {
                MessageBox.Show("Vui lòng chọn hàng hóa");
            }
        }

        private void btnXoaTH_Click(object sender, EventArgs e)
        {
            if (tableThuongHieu.SelectedRows.Count > 0)
            {
                DialogResult rs = MessageBox.Show("Xóa?", "Thông báo", MessageBoxButtons.OKCancel);
                if (rs == DialogResult.OK)
                {
                    DataGridViewRow selectedRow = tableThuongHieu.SelectedRows[0];
                    string maTH = selectedRow.Cells[0].Value.ToString();

                    SqlConnection conn = connection.connectDB();

                    try
                    {
                        conn.Open();

                        string sql = $"DELETE FROM ThuongHieu WHERE MaTH LIKE N'{maTH}'";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Đã xóa");
                        LoadData();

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
            else
            {
                MessageBox.Show("Vui lòng chọn hàng hóa");
            }
        }
    }
}
