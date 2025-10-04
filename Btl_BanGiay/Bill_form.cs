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
    public partial class Bill_form : Form
    {
        public Bill_form()
        {
            InitializeComponent();
        }

        private ConnectDB connection = new ConnectDB();

        private void Bill_form_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {

            try
            {
                SqlConnection conn = connection.connectDB();
                //string sql = $"SELECT * FROM Giay";
                string sql = $"SELECT HoaDon.MaHD, HoaDon.NgayLap, SUM(Giay.Gia * CT_HoaDon.SoLuong) AS TongTien " +
                    $"FROM HoaDon INNER JOIN CT_HoaDon ON HoaDon.MaHD = CT_HoaDon.MaHD " +
                    $"INNER JOIN Giay ON CT_HoaDon.MaGiay = Giay.MaGiay " +
                    $"GROUP BY HoaDon.MaHD, HoaDon.NgayLap;";
                SqlDataAdapter adap = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adap.Fill(dt);
                tableHoaDon.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private void btnXemCT_Click(object sender, EventArgs e)
        {
            if (tableHoaDon.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = tableHoaDon.SelectedRows[0];
                string absoluteFileName = selectedRow.Cells[0].Value.ToString();
                string fileName = absoluteFileName.Trim() + ".pdf";
                string absoluteFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
                string filePath = absoluteFilePath.Replace(@"\bin\Debug\", @"\HoaDon\");
                
                if (System.IO.File.Exists(filePath))
                {
                    System.Diagnostics.Process.Start(filePath);
                }
                else
                {
                    MessageBox.Show("File PDF không tồn tại.");
                }

            }
            else
            {
                MessageBox.Show("Vui lòng chọn hóa đơn");
            }
        }

        private void txtTimKiemHD_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = connection.connectDB();
                string sql = $"SELECT HoaDon.MaHD, HoaDon.NgayLap, SUM(Giay.Gia * CT_HoaDon.SoLuong) AS TongTien " +
                     $"FROM HoaDon INNER JOIN CT_HoaDon ON HoaDon.MaHD = CT_HoaDon.MaHD " +
                     $"INNER JOIN Giay ON CT_HoaDon.MaGiay = Giay.MaGiay " +
                     $"GROUP BY HoaDon.MaHD, HoaDon.NgayLap " +
                     $"HAVING HoaDon.MaHD LIKE N'%{txtTimKiemHD.Text}%' " +
                     $"OR HoaDon.NgayLap LIKE N'%{txtTimKiemHD.Text}%' " +
                     $"OR SUM(Giay.Gia * CT_HoaDon.SoLuong) LIKE N'%{txtTimKiemHD.Text}%' ";
                SqlDataAdapter adap = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adap.Fill(dt);
                tableHoaDon.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}
