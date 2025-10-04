using ComponentFactory.Krypton.Toolkit;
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
using Microsoft.VisualBasic;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;

namespace Btl_BanGiay
{
    public partial class Sell_form : Form
    {
        public Sell_form()
        {
            InitializeComponent();
        }

        private ConnectDB connection = new ConnectDB();


        private void LoadData()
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
                tableHangHoa.DataSource = dt;


                sql = $"SELECT MaGiay, TenGiay, SoLuong, Gia, ThanhTien FROM GioHang";
                adap = new SqlDataAdapter(sql, conn);
                dt = new DataTable();
                adap.Fill(dt);
                tableGioHang.DataSource = dt;

                sql = $"SELECT COALESCE(SUM(ThanhTien), 0) AS TongTien FROM GioHang";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                reader.Read();
                string tongTien = reader["TongTien"].ToString();

                lbTongTien.Text = $"Tổng tiền: {tongTien}";
                conn.Close();
                conn.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private static (string, DialogResult) ShowDialog(string text, string caption)
        {

            Form prompt = new Form()
            {
                Width = 250,  // Đặt kích thước chiều rộng là 250
                Height = 200, // Đặt kích thước chiều cao là 200
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen,
                Font = new System.Drawing.Font("Arial", 11)
            };

            Label textLabel = new Label()
            {
                Left = 10,
                Top = 20,
                AutoSize = true,
                Text = text,
                Font = new System.Drawing.Font("Arial", 11)

            };

            TextBox textBox = new TextBox()
            {
                Left = 10,
                Top = 50,
                Width = 220, // Đặt chiều rộng của textbox
                Font = new System.Drawing.Font("Arial", 11)

            };

            Button confirmation = new Button()
            {
                Text = "Thêm",
                Width = 80, // Đặt chiều rộng của nút thêm
                Height = 30, // Đặt chiều cao của nút thêm
                Top = 100, // Đặt vị trí top của nút thêm
                DialogResult = DialogResult.OK,
                Font = new System.Drawing.Font("Arial", 11)

            };

            Button cancellation = new Button()
            {
                Text = "Thoát",
                Width = 80,
                Height = 30,
                Top = 100,
                Left = 90 + confirmation.Width, // Đặt vị trí left của nút Cancel
                DialogResult = DialogResult.Cancel,
                Font = new System.Drawing.Font("Arial", 11)


            };


            //confirmation.Left = (prompt.Width - confirmation.Width); // Đặt vị trí left của nút thêm giữa form

            confirmation.Left = (prompt.Width - (confirmation.Width + cancellation.Width + 10)) / 2;
            cancellation.Left = confirmation.Left + confirmation.Width + 10;


            confirmation.Click += (sender, e) => { prompt.Close(); };
            cancellation.Click += (sender, e) => { prompt.Close(); };


            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancellation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            DialogResult result = prompt.ShowDialog();
            return (textBox.Text, result);
        }

        static bool IsNum(string input)
        {
            // Thử chuyển đổi chuỗi thành số nguyên
            if (int.TryParse(input, out _))
            {
                return true;
            }
            else if (double.TryParse(input, out _))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        private void Sell_form_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void timkiem_muahang_txt_TextChanged(object sender, EventArgs e)
        {
            SqlConnection conn = connection.connectDB();
            string sql = $"SELECT MaGiay, TenGiay, LoaiGiay.TenLoai as LoaiGiay, ThuongHieu.TenTH as ThuongHieu, Gia, SoLuong "+
                $"FROM Giay Inner join LoaiGiay on Giay.LoaiGiay = LoaiGiay.MaLoai " +
                $"inner join ThuongHieu on Giay.ThuongHieu = ThuongHieu.MaTH " +
                $"WHERE MaGiay LIKE N'%{timkiem_muahang_txt.Text}%'" +
                $" OR TenGiay LIKE N'%{timkiem_muahang_txt.Text}%'" +
                $" OR LoaiGiay.TenLoai LIKE N'%{timkiem_muahang_txt.Text}%'" +
                $" OR ThuongHieu.TenTH LIKE N'%{timkiem_muahang_txt.Text}%'" +
                $" OR Gia LIKE N'%{timkiem_muahang_txt.Text}%'"+
                $" OR SoLuong LIKE N'%{timkiem_muahang_txt.Text}%'";

            SqlDataAdapter adap = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            adap.Fill(dt);
            tableHangHoa.DataSource = dt;
        }

        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (tableHangHoa.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = tableHangHoa.SelectedRows[0];
                (string inputSoLuong, DialogResult rs) = ShowDialog("Nhập số lượng", "Thông báo");

                if (rs == DialogResult.OK)
                {

                    if (IsNum(inputSoLuong.Trim()))
                    {
                        if ((int.Parse(inputSoLuong.Trim()) <= int.Parse(selectedRow.Cells[5].Value.ToString())) && int.Parse(inputSoLuong.Trim()) > 0)
                        {
                            int soluong = int.Parse(inputSoLuong);


                            string maGiay = selectedRow.Cells[0].Value.ToString();
                            string tenGiay = selectedRow.Cells[1].Value.ToString();
                            int gia = int.Parse(selectedRow.Cells[4].Value.ToString());
                            //int thanhTien = soluong * gia;


                            SqlConnection conn = connection.connectDB();
                            string sql = $"SELECT * FROM GioHang WHERE MaGiay LIKE N'{maGiay}'";
                            SqlCommand cmd = new SqlCommand(sql, conn);

                            try
                            {
                                conn.Open();

                                var result = cmd.ExecuteScalar();
                                if (result != null)
                                {
                                    sql = $"UPDATE GioHang SET SoLuong = SoLuong + {soluong} WHERE MaGiay LIKE N'{maGiay}'";
                                    cmd = new SqlCommand(sql, conn);

                                    try
                                    {
                                        cmd.ExecuteNonQuery();
                                        LoadData();
                                        MessageBox.Show("Đã thêm vào giỏ hàng");


                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show("Lỗi: " + ex.Message);
                                    }

                                }
                                else
                                {

                                    sql = $"INSERT INTO GioHang(MaGiay, TenGiay, SoLuong, Gia) VALUES (N'{maGiay}', N'{tenGiay}', N'{soluong}', N'{gia}')";
                                    cmd = new SqlCommand(sql, conn);

                                    try
                                    {
                                        cmd.ExecuteNonQuery();
                                        LoadData();
                                        MessageBox.Show("Đã thêm vào giỏ hàng");


                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show("Lỗi: " + ex.Message);
                                    }

                                }

                                sql = $"UPDATE Giay SET SoLuong = SoLuong - {soluong} WHERE MaGiay = N'{maGiay}'";
                                cmd = new SqlCommand(sql, conn);

                                try
                                {
                                    cmd.ExecuteNonQuery();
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
                            catch (Exception ex)
                            {
                                MessageBox.Show("Lỗi: " + ex.Message);
                            }
                            finally
                            {
                                conn.Dispose();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Số lượng không đúng");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Số lượng không đúng");
                    }


                }
                
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hàng hóa");
            }
        }


        private void tableHangHoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int n = e.RowIndex;
            if (n >= 0)
            {
                tableHangHoa.Rows[n].Selected = true;
            }
        }


        private void tableGioHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int n = e.RowIndex;
            if (n >= 0)
            {
                DataGridViewRow selectedRow = tableGioHang.Rows[n];
                tableGioHang.Rows[n].Selected = true;

                txtSL_GioHang.Value = int.Parse(selectedRow.Cells[2].Value.ToString());

            }
        }

        private void btnXoaHang_Click(object sender, EventArgs e)
        {

            if (tableGioHang.SelectedRows.Count > 0)
            {
                DialogResult rs = MessageBox.Show("Bạn muốn xóa hàng hóa khỏi giỏ hàng?", "Thông báo", MessageBoxButtons.OKCancel);
                if (rs == DialogResult.OK) {

                    DataGridViewRow selectedRow = tableGioHang.SelectedRows[0];
                    string maGiay = selectedRow.Cells[0].Value.ToString();
                    int soLuong = int.Parse(selectedRow.Cells[2].Value.ToString());
                    SqlConnection conn = connection.connectDB();

                    string sql = $"DELETE FROM GioHang WHERE MaGiay LIKE N'{maGiay}'";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }

                    sql = $"UPDATE Giay SET SoLuong = SoLuong + {soLuong} WHERE MaGiay LIKE N'{maGiay}'";
                    cmd = new SqlCommand(sql, conn);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        LoadData();
                        MessageBox.Show("Đã xóa hàng");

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
            else {
                MessageBox.Show("Vui lòng chọn hàng hóa");
            }
        }

        private void btnSuaSL_Click(object sender, EventArgs e)
        {
            if (tableGioHang.SelectedRows.Count > 0)
            {
                DialogResult rs = MessageBox.Show("Sửa số lượng?", "Thông báo", MessageBoxButtons.OKCancel);
                if (rs == DialogResult.OK) {

                    DataGridViewRow selectedRow = tableGioHang.SelectedRows[0];
                    string maGiay = selectedRow.Cells[0].Value.ToString();
                    int slGioHang = int.Parse(selectedRow.Cells[2].Value.ToString());
                    int slChange = int.Parse(txtSL_GioHang.Value.ToString());
                    if (slChange > 0)
                    {
                        SqlConnection conn = connection.connectDB();
                        string sql = $"SELECT SoLuong FROM Giay WHERE MaGiay LIKE N'{maGiay}'";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        
                        try
                        {
                            conn.Open();
                            int slGiay = int.Parse(cmd.ExecuteScalar().ToString());

                            if (slChange <= (slGiay + slGioHang))
                            {
                                if (slChange > slGioHang)
                                {
                                    int amount = slChange - slGioHang;

                                    sql = $"UPDATE GioHang SET SoLuong = SoLuong + {amount} WHERE MaGiay LIKE N'{maGiay}'";
                                    cmd = new SqlCommand(sql, conn);
                                    cmd.ExecuteNonQuery();

                                    sql = $"UPDATE Giay SET SoLuong = SoLuong - {amount} WHERE MaGiay LIKE N'{maGiay}'";
                                    cmd = new SqlCommand(sql, conn);
                                    cmd.ExecuteNonQuery();

                                    LoadData();
                                    MessageBox.Show("Đã chỉnh sửa số lượng hàng hóa");
                                }
                                else if (slChange < slGioHang)
                                {

                                    int amount = slGioHang - slChange;

                                    sql = $"UPDATE GioHang SET SoLuong = SoLuong - {amount} WHERE MaGiay LIKE N'{maGiay}'";
                                    cmd = new SqlCommand(sql, conn);
                                    cmd.ExecuteNonQuery();

                                    sql = $"UPDATE Giay SET SoLuong = SoLuong + {amount} WHERE MaGiay LIKE N'{maGiay}'";
                                    cmd = new SqlCommand(sql, conn);
                                    cmd.ExecuteNonQuery();

                                    LoadData();
                                    MessageBox.Show("Đã chỉnh sửa số lượng hàng hóa");
                                }
                                else
                                {
                                    MessageBox.Show("Số lượng không thay đổi");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Số lượng nhập quá lớn");
                                txtSL_GioHang.Focus();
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
                    else
                    {
                        MessageBox.Show("Số lượng phải lớn hơn 0");
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn hàng hóa");
            }


        }

        private void txtSL_GioHang_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (tableGioHang.Rows.Count > 0)
            {
                DialogResult rs = MessageBox.Show("Thanh toán?", "Thông báo", MessageBoxButtons.OKCancel);
                if (rs == DialogResult.OK)
                {
                    DateTime curDateTime = DateTime.Now;
                    string maHD = curDateTime.ToString("dd_MM_yyyy_HH_mm_ss");
                    //MessageBox.Show(maHD);
                    int tongTien = 0;
                    foreach (DataGridViewRow row in tableGioHang.Rows)
                    {
                        int tien = int.Parse(row.Cells[4].Value.ToString());
                        tongTien += tien;
                    }

                    XuatPDF(maHD, tongTien);


                    SqlConnection conn = connection.connectDB();
                    string sql = $"INSERT INTO HoaDon(MaHD, NgayLap) VALUES(N'{maHD}', GETDATE())";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();

                        foreach (DataGridViewRow row in tableGioHang.Rows)
                        {
                            string maGiay = row.Cells[0].Value.ToString();
                            int soLuong = int.Parse(row.Cells[2].Value.ToString());
                            sql = $"INSERT INTO CT_HoaDon(MaHD, MaGiay, SoLuong) VALUES(N'{maHD}', N'{maGiay}', N'{soLuong}')";
                            cmd = new SqlCommand(sql, conn);

                            try
                            {
                                cmd.ExecuteNonQuery();

                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Lỗi: " + ex.Message);
                            }

                        }

                        sql = $"DELETE FROM GioHang";
                        cmd = new SqlCommand(sql, conn);

                        try
                        {
                            cmd.ExecuteNonQuery();
                            LoadData();

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi: " + ex.Message);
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
        }
        else
        {
            MessageBox.Show("Không có gì trong giỏ hàng để xuất");
        }

    }

        private void XuatPDF(string maHD, int tien) {
                string tongTien = tien.ToString();
                DateTime curDateTime = DateTime.Now;
                string ngayLap = curDateTime.ToString("dd/MM/yyyy");

                string fileName = $"{maHD}.pdf";
                string absoluteFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
                string filePath = absoluteFilePath.Replace(@"\bin\Debug\", @"\HoaDon\");

                //MessageBox.Show(filePath);
                bool fileError = false;

                if (!fileError)
                {
                    try
                    {
                        BaseFont bf = BaseFont.CreateFont(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf"), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bf, 16, iTextSharp.text.Font.BOLD);
                        iTextSharp.text.Font tableheaderFont = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);
                        iTextSharp.text.Font idFont = new iTextSharp.text.Font(bf, 11, iTextSharp.text.Font.ITALIC);
                        iTextSharp.text.Font baseFont = new iTextSharp.text.Font(bf, 12);

                        Paragraph header = new Paragraph($"HÓA ĐƠN", headerFont);
                        header.Alignment = Element.ALIGN_CENTER;

                        Paragraph date = new Paragraph($"Ngày lập: {ngayLap}", baseFont);
                        date.Alignment = Element.ALIGN_CENTER;

                        Paragraph id = new Paragraph($"Mã: {maHD}", idFont);
                        id.Alignment = Element.ALIGN_LEFT;

                        Paragraph total = new Paragraph($"Tổng tiền: {tongTien}", baseFont);
                        total.Alignment = Element.ALIGN_RIGHT;

                        PdfPTable pdfTable = new PdfPTable(tableGioHang.Columns.Count);
                        pdfTable.SpacingBefore = 10f;
                        pdfTable.SpacingAfter = 10f;
                        pdfTable.DefaultCell.Padding = 3;
                        pdfTable.WidthPercentage = 100;
                        pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                        foreach (DataGridViewColumn column in tableGioHang.Columns)
                        {
                            PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, tableheaderFont));
                            pdfTable.AddCell(cell);
                        }


                        foreach (DataGridViewRow row in tableGioHang.Rows)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                pdfTable.AddCell(new Phrase(cell.Value.ToString(), baseFont));
                            }
                        }

                        using (FileStream stream = File.Create(filePath))
                        {
                            Document pdfDoc = new Document(PageSize.A5, 10f, 20f, 20f, 10f);
                            PdfWriter.GetInstance(pdfDoc, stream);
                            pdfDoc.Open();
                            pdfDoc.Add(header);
                            pdfDoc.Add(date);
                            pdfDoc.Add(Chunk.NEWLINE);
                            pdfDoc.Add(id);
                            pdfDoc.Add(pdfTable);
                            pdfDoc.Add(total);
                            pdfDoc.Close();
                            stream.Close();
                        }

                        MessageBox.Show("Đã xuất hóa đơn!!!", "Thông báo");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Mô tả lỗi :" + ex.Message);
                    }
                }
            
        }

       
    }
}
