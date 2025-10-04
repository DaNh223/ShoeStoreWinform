using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Btl_BanGiay
{
    public partial class Product_form : Form
    {
        public Product_form()
        {
            InitializeComponent();
        }

        private ConnectDB connection = new ConnectDB();

        public void LoadData()
        {
            try
            {

                SqlConnection conn = connection.connectDB();
                //string sql = $"SELECT * FROM Giay";
                string sql = $"SELECT MaGiay, TenGiay, LoaiGiay.TenLoai as LoaiGiay, ThuongHieu.TenTH as ThuongHieu, Gia, SoLuong " +
                    $"FROM Giay inner join LoaiGiay on Giay.LoaiGiay = LoaiGiay.MaLoai " +
                    $"inner join ThuongHieu on Giay.ThuongHieu = ThuongHieu.MaTH";
                SqlDataAdapter adap = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adap.Fill(dt);
                tableSanPham.DataSource = dt;
                checkGioHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }


        private void checkGioHang() {
            SqlConnection conn = connection.connectDB();
            string sql = $"SELECT * FROM GioHang";
            SqlCommand cmd = new SqlCommand(sql, conn);

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    btnSuaHang.Enabled = false;
                    btnSuaHang.BackColor = Color.Gray;

                    btnXoaHang.Enabled = false;
                    btnXoaHang.BackColor = Color.Gray;
                    btnXuatExcel.Enabled = false;
                    btnXuatExcel.BackColor = Color.Gray;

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

        private bool IsFormOpen(Type formType) //Hàm kiểm tra coi form có đang bật hay không (chỉ được mớ 1 form)
        {
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm.GetType() == formType)
                    return true;
            }
            return false;
        }

        private void Product_form_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void tableSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int n = e.RowIndex;
            if (n >= 0)
            {
                tableSanPham.Rows[n].Selected = true;
            }
        }

        private void btnThemHang_Click(object sender, EventArgs e)
        {
            if (IsFormOpen(typeof(Add_pro)) == false)
            {
                Add_pro add_Pro = new Add_pro(this);
                add_Pro.ShowDialog();
            }
        }

        private void btnSuaHang_Click(object sender, EventArgs e)
        {
            if (tableSanPham.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = tableSanPham.SelectedRows[0];
                string maGiay = selectedRow.Cells[0].Value.ToString();

                if (IsFormOpen(typeof(fix_Pro)) == false)
                {
                    // Nếu không, tạo mới một instance của form fix_pro và hiển thị nó
                    fix_Pro fix_Pro = new fix_Pro(maGiay,this);
                    fix_Pro.ShowDialog();
                }
            }
            else {
                MessageBox.Show("Vui lòng chọn hàng hóa");
            }
            
        }

        private void btnXoaHang_Click(object sender, EventArgs e)
        {
            if (tableSanPham.SelectedRows.Count > 0)
            {
                DialogResult rs = MessageBox.Show("Xóa hàng?", "Thông báo", MessageBoxButtons.OKCancel);
                if (rs == DialogResult.OK)
                {
                    DataGridViewRow selectedRow = tableSanPham.SelectedRows[0];
                    string maGiay = selectedRow.Cells[0].Value.ToString();

                    SqlConnection conn = connection.connectDB();

                    try
                    {
                        conn.Open();

                        string sql = $"DELETE FROM Giay WHERE MaGiay LIKE N'{maGiay}'";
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


        private void timkiem_muahang_txt_TextChanged(object sender, EventArgs e)
        {
            SqlConnection conn = connection.connectDB();
            string sql = $"SELECT MaGiay, TenGiay, LoaiGiay.TenLoai as LoaiGiay, ThuongHieu.TenTH as ThuongHieu, Gia, SoLuong " +
                $"FROM Giay Inner join LoaiGiay on Giay.LoaiGiay = LoaiGiay.MaLoai " +
                $"inner join ThuongHieu on Giay.ThuongHieu = ThuongHieu.MaTH " +
                $"WHERE MaGiay LIKE N'%{timkiem_muahang_txt.Text}%'" +
                $" OR TenGiay LIKE N'%{timkiem_muahang_txt.Text}%'" +
                $" OR LoaiGiay.TenLoai LIKE N'%{timkiem_muahang_txt.Text}%'" +
                $" OR ThuongHieu.TenTH LIKE N'%{timkiem_muahang_txt.Text}%'" +
                $" OR Gia LIKE N'%{timkiem_muahang_txt.Text}%'" +
                $" OR SoLuong LIKE N'%{timkiem_muahang_txt.Text}%'";

            SqlDataAdapter adap = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            adap.Fill(dt);
            tableSanPham.DataSource = dt;
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Xuất thông tin?", "Thông báo", MessageBoxButtons.OKCancel);
            if (result == DialogResult.OK)
            {
                XuatExcel(tableSanPham);
            }
        }


        private void XuatExcel(DataGridView table) {
            
            Microsoft.Office.Interop.Excel.Application excel;
            Microsoft.Office.Interop.Excel.Workbook workbook;
            Microsoft.Office.Interop.Excel.Worksheet worksheet;


            DateTime curDateTime = DateTime.Now;
            string dateFile = curDateTime.ToString("dd_MM_yyyy_HH_mm_ss");
            string ngayXuat = curDateTime.ToString("dd/MM/yyyy");

            string fileName = $"Ton_Kho_{dateFile}";
            string absoluteFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            string filePath = absoluteFilePath.Replace(@"\bin\Debug\", @"\TonKho\");


            try
            {
                excel = new Microsoft.Office.Interop.Excel.Application();
                excel.Visible = false;
                excel.DisplayAlerts = false;

                workbook = excel.Workbooks.Add(Type.Missing);
                worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets["Sheet1"];
              
                worksheet.Name = "HangHoa";

                worksheet.Cells[1, 1] = $"Hàng tồn kho ngày {ngayXuat}";
                Microsoft.Office.Interop.Excel.Range headerRange = worksheet.Range["A1", "F1"];
                headerRange.Merge();

                headerRange.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                headerRange.Font.Bold = true;

                for (int i = 0; i < table.ColumnCount; i++)
                {
                    worksheet.Cells[2, i + 1] = table.Columns[i].HeaderText;

                    Microsoft.Office.Interop.Excel.Range headerCell = (Microsoft.Office.Interop.Excel.Range)worksheet.Cells[2, i + 1];
                    headerCell.Font.Bold = true;
                    headerCell.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    headerCell.EntireColumn.AutoFit();
                }

                for (int i = 0; i < table.RowCount; i++)
                {
                    for (int j = 0; j < table.ColumnCount; j++)
                    {
                        worksheet.Cells[i + 3, j + 1] = table.Rows[i].Cells[j].Value.ToString();

                        Microsoft.Office.Interop.Excel.Range contentCell = (Microsoft.Office.Interop.Excel.Range)worksheet.Cells[i+3, j + 1];
                        contentCell.EntireColumn.AutoFit();
                    }
                }

                workbook.SaveAs(filePath);
                workbook.Close();
                excel.Quit();
                MessageBox.Show("Xuất dữ liệu ra Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                workbook = null;
                worksheet = null;
            }



        }
    }
}
