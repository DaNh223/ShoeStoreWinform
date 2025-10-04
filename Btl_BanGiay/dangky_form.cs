using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Btl_BanGiay
{
    public partial class dangky_form : Form
    {

        public dangky_form()
        {
            InitializeComponent();
        }

        private ConnectDB connection = new ConnectDB();

        private void btnDK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_DK_username.Text.Trim()))
            {
                txt_DK_username.Focus();
                msg_DK_username.Visible = true;
            }
            else if (string.IsNullOrEmpty(txt_DK_password.Text.Trim()))
            {
                txt_DK_password.Focus();
                msg_DK_password.Visible = true;
            }
            else if (string.IsNullOrEmpty(txt_DK_confirm.Text.Trim()))
            {
                txt_DK_confirm.Focus();
                msg_DK.Visible = true;
            }

            else if (CheckStr(txt_DK_username.Text.Trim()))
            {
                txt_DK_username.Focus();
                MessageBox.Show("Không được chứa ký tự đặc biệt");
            }
            else if (CheckStr(txt_DK_password.Text.Trim()))
            {
                txt_DK_password.Focus();
                MessageBox.Show("Không được chứa ký tự đặc biệt");
            }
            else if (txt_DK_password.Text.Trim() != txt_DK_confirm.Text.Trim()) {
                msg_DK.Visible = true;
            }

            else
            {
                SqlConnection conn = connection.connectDB();
                string sql = $"INSERT INTO Account(username, password) VALUES (N'{txt_DK_username.Text.Trim()}', N'{txt_DK_password.Text.Trim()}')";
                SqlCommand cmd = new SqlCommand(sql, conn);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đăng ký thành công");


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

        private void btnReturn_Click(object sender, EventArgs e)
        {
            dangnhap_form dangnhap_Form = new dangnhap_form();
            dangnhap_Form.Show();
            this.Hide();
        }



        static bool CheckStr(string input)
        {
            if (Regex.IsMatch(input, @"[!@#$%^&*()_+{}\[\]:;<>,.?\/\\~`|""'\-=\s]"))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void dangky_form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void txt_DK_username_TextChanged(object sender, EventArgs e)
        {
            msg_DK_username.Visible = false;
            msg_DK.Visible = false;

        }

        private void txt_DK_password_TextChanged(object sender, EventArgs e)
        {
            msg_DK_password.Visible = false;
            msg_DK.Visible = false;
        }

        private void txt_DK_confirm_TextChanged(object sender, EventArgs e)
        {
            msg_DK.Visible = false;
        }
    }
}
