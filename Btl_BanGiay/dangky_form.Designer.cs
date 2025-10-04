namespace Btl_BanGiay
{
    partial class dangky_form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(dangky_form));
            this.kryptonPanel1 = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.txt_DK_confirm = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.msg_DK = new System.Windows.Forms.Label();
            this.msg_DK_password = new System.Windows.Forms.Label();
            this.msg_DK_username = new System.Windows.Forms.Label();
            this.btnReturn = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btnDK = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_DK_password = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_DK_username = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.txt_DK_confirm);
            this.kryptonPanel1.Controls.Add(this.msg_DK);
            this.kryptonPanel1.Controls.Add(this.msg_DK_password);
            this.kryptonPanel1.Controls.Add(this.msg_DK_username);
            this.kryptonPanel1.Controls.Add(this.btnReturn);
            this.kryptonPanel1.Controls.Add(this.btnDK);
            this.kryptonPanel1.Controls.Add(this.label4);
            this.kryptonPanel1.Controls.Add(this.label3);
            this.kryptonPanel1.Controls.Add(this.txt_DK_password);
            this.kryptonPanel1.Controls.Add(this.label2);
            this.kryptonPanel1.Controls.Add(this.txt_DK_username);
            this.kryptonPanel1.Controls.Add(this.label1);
            this.kryptonPanel1.Controls.Add(this.pictureBox1);
            this.kryptonPanel1.Location = new System.Drawing.Point(-4, 0);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.Size = new System.Drawing.Size(314, 644);
            this.kryptonPanel1.StateNormal.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(83)))), ((int)(((byte)(166)))));
            this.kryptonPanel1.TabIndex = 0;
            // 
            // txt_DK_confirm
            // 
            this.txt_DK_confirm.Location = new System.Drawing.Point(43, 495);
            this.txt_DK_confirm.Margin = new System.Windows.Forms.Padding(2);
            this.txt_DK_confirm.MaxLength = 8;
            this.txt_DK_confirm.Name = "txt_DK_confirm";
            this.txt_DK_confirm.PaletteMode = ComponentFactory.Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            this.txt_DK_confirm.PasswordChar = '●';
            this.txt_DK_confirm.Size = new System.Drawing.Size(239, 39);
            this.txt_DK_confirm.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txt_DK_confirm.StateCommon.Border.Rounding = 20;
            this.txt_DK_confirm.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_DK_confirm.StateCommon.Content.Padding = new System.Windows.Forms.Padding(5);
            this.txt_DK_confirm.TabIndex = 28;
            this.txt_DK_confirm.UseSystemPasswordChar = true;
            this.txt_DK_confirm.WordWrap = false;
            this.txt_DK_confirm.TextChanged += new System.EventHandler(this.txt_DK_confirm_TextChanged);
            // 
            // msg_DK
            // 
            this.msg_DK.AutoSize = true;
            this.msg_DK.BackColor = System.Drawing.Color.White;
            this.msg_DK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.msg_DK.ForeColor = System.Drawing.Color.Red;
            this.msg_DK.Location = new System.Drawing.Point(44, 544);
            this.msg_DK.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.msg_DK.Name = "msg_DK";
            this.msg_DK.Size = new System.Drawing.Size(151, 18);
            this.msg_DK.TabIndex = 27;
            this.msg_DK.Text = "Mật khẩu không khớp";
            this.msg_DK.Visible = false;
            // 
            // msg_DK_password
            // 
            this.msg_DK_password.AutoSize = true;
            this.msg_DK_password.BackColor = System.Drawing.Color.White;
            this.msg_DK_password.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.msg_DK_password.ForeColor = System.Drawing.Color.Red;
            this.msg_DK_password.Location = new System.Drawing.Point(118, 371);
            this.msg_DK_password.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.msg_DK_password.Name = "msg_DK_password";
            this.msg_DK_password.Size = new System.Drawing.Size(161, 18);
            this.msg_DK_password.TabIndex = 26;
            this.msg_DK_password.Text = "Vui lòng nhập mật khẩu";
            this.msg_DK_password.Visible = false;
            // 
            // msg_DK_username
            // 
            this.msg_DK_username.AutoSize = true;
            this.msg_DK_username.BackColor = System.Drawing.Color.White;
            this.msg_DK_username.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.msg_DK_username.ForeColor = System.Drawing.Color.Red;
            this.msg_DK_username.Location = new System.Drawing.Point(152, 280);
            this.msg_DK_username.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.msg_DK_username.Name = "msg_DK_username";
            this.msg_DK_username.Size = new System.Drawing.Size(120, 18);
            this.msg_DK_username.TabIndex = 25;
            this.msg_DK_username.Text = "Vui lòng nhập tên";
            this.msg_DK_username.Visible = false;
            // 
            // btnReturn
            // 
            this.btnReturn.Location = new System.Drawing.Point(166, 575);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(39)))), ((int)(((byte)(121)))));
            this.btnReturn.OverrideDefault.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(39)))), ((int)(((byte)(121)))));
            this.btnReturn.OverrideDefault.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnReturn.PaletteMode = ComponentFactory.Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            this.btnReturn.Size = new System.Drawing.Size(119, 57);
            this.btnReturn.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(39)))), ((int)(((byte)(121)))));
            this.btnReturn.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(39)))), ((int)(((byte)(121)))));
            this.btnReturn.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(170)))), ((int)(((byte)(208)))));
            this.btnReturn.StateCommon.Border.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(170)))), ((int)(((byte)(208)))));
            this.btnReturn.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnReturn.StateCommon.Border.Rounding = 10;
            this.btnReturn.StateCommon.Border.Width = 1;
            this.btnReturn.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnReturn.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnReturn.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnReturn.StatePressed.Border.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnReturn.StatePressed.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnReturn.TabIndex = 24;
            this.btnReturn.Values.Text = "Trờ về";
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnDK
            // 
            this.btnDK.Location = new System.Drawing.Point(43, 575);
            this.btnDK.Name = "btnDK";
            this.btnDK.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(170)))), ((int)(((byte)(208)))));
            this.btnDK.OverrideDefault.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(170)))), ((int)(((byte)(208)))));
            this.btnDK.OverrideDefault.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(39)))), ((int)(((byte)(121)))));
            this.btnDK.PaletteMode = ComponentFactory.Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            this.btnDK.Size = new System.Drawing.Size(118, 57);
            this.btnDK.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(170)))), ((int)(((byte)(208)))));
            this.btnDK.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(170)))), ((int)(((byte)(208)))));
            this.btnDK.StateCommon.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(39)))), ((int)(((byte)(121)))));
            this.btnDK.StateCommon.Border.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(39)))), ((int)(((byte)(121)))));
            this.btnDK.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnDK.StateCommon.Border.Rounding = 10;
            this.btnDK.StateCommon.Border.Width = 1;
            this.btnDK.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(39)))), ((int)(((byte)(121)))));
            this.btnDK.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDK.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnDK.StatePressed.Border.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnDK.StatePressed.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnDK.TabIndex = 23;
            this.btnDK.Values.Text = "Đăng ký";
            this.btnDK.Click += new System.EventHandler(this.btnDK_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(83)))), ((int)(((byte)(166)))));
            this.label4.Font = new System.Drawing.Font("Roboto", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(93, 207);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(146, 42);
            this.label4.TabIndex = 22;
            this.label4.Text = "Đăng ký";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(83)))), ((int)(((byte)(166)))));
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(44, 464);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 20);
            this.label3.TabIndex = 18;
            this.label3.Text = "Nhập lại mật khẩu:";
            // 
            // txt_DK_password
            // 
            this.txt_DK_password.Location = new System.Drawing.Point(46, 399);
            this.txt_DK_password.Margin = new System.Windows.Forms.Padding(2);
            this.txt_DK_password.MaxLength = 8;
            this.txt_DK_password.Name = "txt_DK_password";
            this.txt_DK_password.PaletteMode = ComponentFactory.Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            this.txt_DK_password.PasswordChar = '●';
            this.txt_DK_password.Size = new System.Drawing.Size(239, 39);
            this.txt_DK_password.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txt_DK_password.StateCommon.Border.Rounding = 20;
            this.txt_DK_password.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_DK_password.StateCommon.Content.Padding = new System.Windows.Forms.Padding(5);
            this.txt_DK_password.TabIndex = 16;
            this.txt_DK_password.UseSystemPasswordChar = true;
            this.txt_DK_password.WordWrap = false;
            this.txt_DK_password.TextChanged += new System.EventHandler(this.txt_DK_password_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(83)))), ((int)(((byte)(166)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(47, 370);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 20);
            this.label2.TabIndex = 15;
            this.label2.Text = "Mật khẩu:";
            // 
            // txt_DK_username
            // 
            this.txt_DK_username.Location = new System.Drawing.Point(46, 306);
            this.txt_DK_username.Margin = new System.Windows.Forms.Padding(2);
            this.txt_DK_username.MaxLength = 30;
            this.txt_DK_username.Name = "txt_DK_username";
            this.txt_DK_username.PaletteMode = ComponentFactory.Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            this.txt_DK_username.Size = new System.Drawing.Size(239, 39);
            this.txt_DK_username.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txt_DK_username.StateCommon.Border.Rounding = 20;
            this.txt_DK_username.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txt_DK_username.StateCommon.Content.Padding = new System.Windows.Forms.Padding(5);
            this.txt_DK_username.TabIndex = 13;
            this.txt_DK_username.TextChanged += new System.EventHandler(this.txt_DK_username_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(83)))), ((int)(((byte)(166)))));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(47, 278);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 20);
            this.label1.TabIndex = 12;
            this.label1.Text = "Tên đăng nhập:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(46, 2);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(224, 217);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(307, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(683, 644);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // dangky_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(988, 643);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.kryptonPanel1);
            this.Name = "dangky_form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "dangky_form";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.dangky_form_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            this.kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ComponentFactory.Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private System.Windows.Forms.Label label3;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_DK_password;
        private System.Windows.Forms.Label label2;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_DK_username;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btnReturn;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btnDK;
        private System.Windows.Forms.Label msg_DK;
        private System.Windows.Forms.Label msg_DK_password;
        private System.Windows.Forms.Label msg_DK_username;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_DK_confirm;
    }
}