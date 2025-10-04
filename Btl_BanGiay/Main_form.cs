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
    public partial class Main_form : Form
    {
        private Button currentButton;
        private Form activeForm;

        private ConnectDB connection = new ConnectDB();

        public Main_form()
        {
            InitializeComponent();
            openChildForm(new dashboard_form(),home_btn);
        }

        private void activeButton(object btnSender)
        {
            if (btnSender != null && btnSender is Button)
            {
                Button button = (Button)btnSender;

                if (currentButton != button)
                {
                    Color color = Color.FromArgb(80, 39, 121);
                    button.BackColor = color;
                    button.ForeColor = Color.White; // Gán màu cho ForeColor là một màu tương phản

                    if (currentButton != null)
                    {
                        // Đặt màu trở lại cho nút trước đó
                        currentButton.BackColor = Color.FromArgb(173, 83, 166);
                        currentButton.ForeColor = Color.White;
                        
                    }

                    currentButton = button;
                }
            }
        }

        private void openChildForm(Form childForm, object btnSender)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            activeButton(btnSender);
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;  
            this.panel_desktop.Controls.Add(childForm);
            this.panel_desktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void home_btn_Click(object sender, EventArgs e)
        {
            openChildForm(new dashboard_form(), sender);
        }

        private void Sell_btn_Click(object sender, EventArgs e)
        {
            openChildForm(new Sell_form(), sender);
        }

        private void product_btn_Click(object sender, EventArgs e)
        {
            openChildForm(new Product_form(), sender);

        }

        private void bill_btn_Click(object sender, EventArgs e)
        {
            openChildForm(new Bill_form(), sender);
        }

        private void logout_btn_Click(object sender, EventArgs e)
        {
            dangnhap_form dangnhap_Form = new dangnhap_form();
            dangnhap_Form.Show();
            this.Hide();
            //this.Close();
        }

        

        private void Main_form_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkGioHang())
            {
                DialogResult result = MessageBox.Show("Giỏ hàng đang chứa dữ liệu, không thể thoát", "Thông báo", MessageBoxButtons.OK);
                if (result == DialogResult.OK)
                {
                    e.Cancel = true; // Hủy sự kiện đóng chương trình
                }
            }
            else
            {
                DialogResult result = MessageBox.Show("Thoát?", "Thông báo", MessageBoxButtons.OKCancel);
                if (result != DialogResult.OK)
                {
                    e.Cancel = true;
                }
            }
        }

        private bool checkGioHang() {

            SqlConnection conn = connection.connectDB();
            string sql = $"SELECT * FROM GioHang";
            SqlCommand cmd = new SqlCommand(sql, conn);

            try
            {
                conn.Open();
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    return true;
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

            return false;    
        }

        private void category_btn_Click(object sender, EventArgs e)
        {
            openChildForm(new Category_form(), sender);

        }
    }
}
