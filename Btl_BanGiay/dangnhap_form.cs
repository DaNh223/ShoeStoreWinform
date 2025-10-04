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
    public partial class dangnhap_form : Form
    {
        public dangnhap_form()
        {
            InitializeComponent();
        }

        private ConnectDB connection = new ConnectDB();

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text.Trim()))
            {
                msgUsername.Visible = true;
                txtUsername.Focus();
            }
            else if (string.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                msgPassword.Visible = true;
                txtPassword.Focus();
            }
            else {

                SqlConnection conn = connection.connectDB();
                string sql = $"SELECT * FROM Account WHERE username = '{txtUsername.Text}' COLLATE SQL_Latin1_General_CP1_CS_AS AND password = '{txtPassword.Text}' COLLATE SQL_Latin1_General_CP1_CS_AS";
                SqlCommand cmd = new SqlCommand(sql, conn);

                try
                {
                    conn.Open();

                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        Main_form mainForm = new Main_form();
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        msgLogin.Visible = true;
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

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            dangky_form dangkyForm = new dangky_form();
            dangkyForm.Show();
            this.Hide();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            msgUsername.Visible = false;
            msgLogin.Visible = false;

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            msgPassword.Visible = false;
            msgLogin.Visible = false;

        }

        private void dangnhap_form_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
