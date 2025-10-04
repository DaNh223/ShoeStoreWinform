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
using System.Windows.Forms.DataVisualization.Charting;

namespace Btl_BanGiay
{
    public partial class dashboard_form : Form
    {
        public dashboard_form()
        {
            InitializeComponent();
            
        }

        private ConnectDB connection = new ConnectDB();


        private void LoadData() {
            
            SqlConnection conn = connection.connectDB();

            try {
                conn.Open();

                string sql = @"select sum(CT_HoaDon.SoLuong * Giay.Gia) as DoanhThu
                                from Giay inner join CT_HoaDon 
                                on Giay.MaGiay = CT_HoaDon.MaGiay";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int doanhThu = int.Parse(reader["DoanhThu"].ToString());
                    lbDoanhThu.Text = doanhThu.ToString();
                }
                else
                {
                    lbDoanhThu.Text = "No data";
                }
                reader.Close();

                sql = @"select sum(CT_HoaDon.SoLuong) as SoLuong
                        from Giay inner join CT_HoaDon 
                        on Giay.MaGiay = CT_HoaDon.MaGiay";
                cmd = new SqlCommand(sql, conn);
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int soLuong = Convert.ToInt32(reader["SoLuong"]);
                    lbSoLuong.Text = soLuong.ToString();
                }
                else { 
                    lbSoLuong.Text = "No data";
                }
                reader.Close();

                sql = @"select count(*) as SoLuongHD
                        from HoaDon";
                cmd = new SqlCommand(sql, conn);
                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int soLuongHD = Convert.ToInt32(reader["SoLuongHD"]);
                    lbHoaDon.Text = soLuongHD.ToString();
                }
                else {
                    lbHoaDon.Text = "No data";
                }
                reader.Close();

                sql = @"select sum(soluong) as SoLuongTK
                    from Giay ";
                cmd = new SqlCommand(sql, conn);
                reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int soLuongTK = Convert.ToInt32(reader["SoLuongTK"]);
                    lbTonKho.Text = soLuongTK.ToString();
                }
                else
                {
                    lbTonKho.Text = "No data";
                }
                reader.Close();

                DateTime curDate = DateTime.Now;
                int day = curDate.Day;
                int month = curDate.Month;
                int year = curDate.Year;
                string dayOfWeek = curDate.DayOfWeek.ToString();

                lbDate.Text = $"{dayOfWeek} ,{day}/{month}/{year}";



            }
            catch (Exception e) {
                MessageBox.Show(e.ToString());
            }
            finally {
                conn.Close();
                conn.Dispose();
            }

        }

        private void AddDoanhThu()
        {

            Series doanhThuSeries = new Series("Dòng tiền (VNĐ)");
            doanhThuSeries.ChartType = SeriesChartType.Line;

            double[] totalSalesByMonth = new double[12];
            string sql = @"SELECT MONTH(HoaDon.NgayLap) AS Thang, SUM(Giay.Gia * CT_HoaDon.SoLuong) AS TongTien 
                     FROM HoaDon INNER JOIN CT_HoaDon ON HoaDon.MaHD = CT_HoaDon.MaHD 
                     INNER JOIN Giay ON CT_HoaDon.MaGiay = Giay.MaGiay 
                     GROUP BY MONTH(HoaDon.NgayLap);";

            SqlConnection conn = connection.connectDB();

            SqlCommand command = new SqlCommand(sql, conn);

            conn.Open();

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    int month = Convert.ToInt32(reader["Thang"]);
                    double totalSales = Convert.ToDouble(reader["TongTien"]);

                    totalSalesByMonth[month - 1] = totalSales;
                }
            }

            for (int i = 1; i < totalSalesByMonth.Length - 1 ; i++)
            {
                doanhThuSeries.Points.AddXY(i+1, totalSalesByMonth[i]);
            }

            Doanhthu_chart.Series.Add(doanhThuSeries);
        }

        private void AddSlSpBanDuoc()
        {

            Series loaiSPSeries = new Series("LoaiSPSeries");
            loaiSPSeries.ChartType = SeriesChartType.Pie;
            loaiSPSeries["PieLabelStyle"] = "Disabled";

            string sql = @"SELECT Giay.TenGiay as TenGiay, sum(CT_HoaDon.SoLuong) as SoLuong 
                            FROM Giay inner join CT_HoaDon on Giay.MaGiay = CT_HoaDon.MaGiay
                            GROUP BY Giay.TenGiay";

            SqlConnection conn = connection.connectDB();

            SqlCommand command = new SqlCommand(sql, conn);

            conn.Open();

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string tenGiay = reader["TenGiay"].ToString();
                    int soLuong = Convert.ToInt32(reader["SoLuong"]);

                    loaiSPSeries.Points.AddXY(tenGiay, soLuong);
                }
            }

            loaisp_chart.Series.Clear();
            loaisp_chart.Series.Add(loaiSPSeries);
            
        }

        private void dashboard_form_Load(object sender, EventArgs e)
        {
            AddDoanhThu();
            AddSlSpBanDuoc();
            LoadData();
        }
    }
}
