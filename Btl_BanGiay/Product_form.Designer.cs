namespace Btl_BanGiay
{
    partial class Product_form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Product_form));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timkiem_muahang_txt = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnThemHang = new System.Windows.Forms.Button();
            this.btnSuaHang = new System.Windows.Forms.Button();
            this.btnXoaHang = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.kryptonDataGridView2 = new ComponentFactory.Krypton.Toolkit.KryptonDataGridView();
            this.tableSanPham = new System.Windows.Forms.DataGridView();
            this.MaGiay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenGiay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LoaiGiay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThuongHieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Gia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonDataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSanPham)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Roboto", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(532, 36);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 38);
            this.label1.TabIndex = 2;
            this.label1.Text = "SẢN PHẨM";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(88, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 29);
            this.label3.TabIndex = 14;
            this.label3.Text = "Tìm kiếm:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(50, 102);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(33, 33);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // timkiem_muahang_txt
            // 
            this.timkiem_muahang_txt.Location = new System.Drawing.Point(204, 102);
            this.timkiem_muahang_txt.Margin = new System.Windows.Forms.Padding(2);
            this.timkiem_muahang_txt.Name = "timkiem_muahang_txt";
            this.timkiem_muahang_txt.Size = new System.Drawing.Size(290, 37);
            this.timkiem_muahang_txt.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.timkiem_muahang_txt.StateCommon.Border.Rounding = 15;
            this.timkiem_muahang_txt.StateCommon.Content.Color1 = System.Drawing.Color.Black;
            this.timkiem_muahang_txt.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.timkiem_muahang_txt.StateCommon.Content.Padding = new System.Windows.Forms.Padding(5);
            this.timkiem_muahang_txt.TabIndex = 12;
            this.timkiem_muahang_txt.TextChanged += new System.EventHandler(this.timkiem_muahang_txt_TextChanged);
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(946, 108);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(2);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(231, 30);
            this.comboBox1.TabIndex = 15;
            this.comboBox1.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(842, 107);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 29);
            this.label2.TabIndex = 16;
            this.label2.Text = "Sắp xếp:";
            this.label2.Visible = false;
            // 
            // btnThemHang
            // 
            this.btnThemHang.BackColor = System.Drawing.Color.LimeGreen;
            this.btnThemHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemHang.ForeColor = System.Drawing.Color.White;
            this.btnThemHang.Image = ((System.Drawing.Image)(resources.GetObject("btnThemHang.Image")));
            this.btnThemHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThemHang.Location = new System.Drawing.Point(49, 544);
            this.btnThemHang.Margin = new System.Windows.Forms.Padding(2);
            this.btnThemHang.Name = "btnThemHang";
            this.btnThemHang.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnThemHang.Size = new System.Drawing.Size(166, 50);
            this.btnThemHang.TabIndex = 17;
            this.btnThemHang.Text = "  Thêm hàng";
            this.btnThemHang.UseVisualStyleBackColor = false;
            this.btnThemHang.Click += new System.EventHandler(this.btnThemHang_Click);
            // 
            // btnSuaHang
            // 
            this.btnSuaHang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnSuaHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuaHang.ForeColor = System.Drawing.Color.White;
            this.btnSuaHang.Image = ((System.Drawing.Image)(resources.GetObject("btnSuaHang.Image")));
            this.btnSuaHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSuaHang.Location = new System.Drawing.Point(249, 544);
            this.btnSuaHang.Margin = new System.Windows.Forms.Padding(2);
            this.btnSuaHang.Name = "btnSuaHang";
            this.btnSuaHang.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSuaHang.Size = new System.Drawing.Size(166, 50);
            this.btnSuaHang.TabIndex = 18;
            this.btnSuaHang.Text = "  Sửa hàng";
            this.btnSuaHang.UseVisualStyleBackColor = false;
            this.btnSuaHang.Click += new System.EventHandler(this.btnSuaHang_Click);
            // 
            // btnXoaHang
            // 
            this.btnXoaHang.BackColor = System.Drawing.Color.Red;
            this.btnXoaHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaHang.ForeColor = System.Drawing.Color.White;
            this.btnXoaHang.Image = ((System.Drawing.Image)(resources.GetObject("btnXoaHang.Image")));
            this.btnXoaHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoaHang.Location = new System.Drawing.Point(446, 544);
            this.btnXoaHang.Margin = new System.Windows.Forms.Padding(2);
            this.btnXoaHang.Name = "btnXoaHang";
            this.btnXoaHang.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXoaHang.Size = new System.Drawing.Size(166, 50);
            this.btnXoaHang.TabIndex = 19;
            this.btnXoaHang.Text = "Xóa hàng";
            this.btnXoaHang.UseVisualStyleBackColor = false;
            this.btnXoaHang.Click += new System.EventHandler(this.btnXoaHang_Click);
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnXuatExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(123)))), ((int)(((byte)(65)))));
            this.btnXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuatExcel.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcel.Image = ((System.Drawing.Image)(resources.GetObject("btnXuatExcel.Image")));
            this.btnXuatExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXuatExcel.Location = new System.Drawing.Point(997, 544);
            this.btnXuatExcel.Margin = new System.Windows.Forms.Padding(2);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Padding = new System.Windows.Forms.Padding(1);
            this.btnXuatExcel.Size = new System.Drawing.Size(166, 50);
            this.btnXuatExcel.TabIndex = 20;
            this.btnXuatExcel.Text = "   Xuất Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // kryptonDataGridView2
            // 
            this.kryptonDataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.kryptonDataGridView2.Location = new System.Drawing.Point(220, 248);
            this.kryptonDataGridView2.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonDataGridView2.Name = "kryptonDataGridView2";
            this.kryptonDataGridView2.RowHeadersWidth = 51;
            this.kryptonDataGridView2.RowTemplate.Height = 24;
            this.kryptonDataGridView2.Size = new System.Drawing.Size(6, 6);
            this.kryptonDataGridView2.TabIndex = 21;
            // 
            // tableSanPham
            // 
            this.tableSanPham.AllowUserToAddRows = false;
            this.tableSanPham.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tableSanPham.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.tableSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableSanPham.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaGiay,
            this.TenGiay,
            this.LoaiGiay,
            this.ThuongHieu,
            this.Gia,
            this.SoLuong});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.tableSanPham.DefaultCellStyle = dataGridViewCellStyle2;
            this.tableSanPham.Location = new System.Drawing.Point(49, 152);
            this.tableSanPham.Margin = new System.Windows.Forms.Padding(2);
            this.tableSanPham.MultiSelect = false;
            this.tableSanPham.Name = "tableSanPham";
            this.tableSanPham.ReadOnly = true;
            this.tableSanPham.RowHeadersWidth = 51;
            this.tableSanPham.RowTemplate.Height = 24;
            this.tableSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableSanPham.Size = new System.Drawing.Size(1114, 342);
            this.tableSanPham.TabIndex = 22;
            this.tableSanPham.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableSanPham_CellClick);
            // 
            // MaGiay
            // 
            this.MaGiay.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaGiay.DataPropertyName = "MaGiay";
            this.MaGiay.HeaderText = "Mã Giày";
            this.MaGiay.MinimumWidth = 6;
            this.MaGiay.Name = "MaGiay";
            this.MaGiay.ReadOnly = true;
            // 
            // TenGiay
            // 
            this.TenGiay.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TenGiay.DataPropertyName = "TenGiay";
            this.TenGiay.HeaderText = "Tên Giày";
            this.TenGiay.MinimumWidth = 6;
            this.TenGiay.Name = "TenGiay";
            this.TenGiay.ReadOnly = true;
            // 
            // LoaiGiay
            // 
            this.LoaiGiay.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.LoaiGiay.DataPropertyName = "LoaiGiay";
            this.LoaiGiay.HeaderText = "Loại Giày";
            this.LoaiGiay.MinimumWidth = 6;
            this.LoaiGiay.Name = "LoaiGiay";
            this.LoaiGiay.ReadOnly = true;
            // 
            // ThuongHieu
            // 
            this.ThuongHieu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ThuongHieu.DataPropertyName = "ThuongHieu";
            this.ThuongHieu.HeaderText = "Thương Hiệu";
            this.ThuongHieu.MinimumWidth = 6;
            this.ThuongHieu.Name = "ThuongHieu";
            this.ThuongHieu.ReadOnly = true;
            // 
            // Gia
            // 
            this.Gia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Gia.DataPropertyName = "Gia";
            this.Gia.HeaderText = "Giá";
            this.Gia.MinimumWidth = 6;
            this.Gia.Name = "Gia";
            this.Gia.ReadOnly = true;
            // 
            // SoLuong
            // 
            this.SoLuong.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.SoLuong.DataPropertyName = "SoLuong";
            this.SoLuong.HeaderText = "Số Lượng";
            this.SoLuong.MinimumWidth = 6;
            this.SoLuong.Name = "SoLuong";
            this.SoLuong.ReadOnly = true;
            // 
            // Product_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1199, 604);
            this.Controls.Add(this.tableSanPham);
            this.Controls.Add(this.kryptonDataGridView2);
            this.Controls.Add(this.btnXuatExcel);
            this.Controls.Add(this.btnXoaHang);
            this.Controls.Add(this.btnSuaHang);
            this.Controls.Add(this.btnThemHang);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.timkiem_muahang_txt);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Product_form";
            this.Text = "Product_form";
            this.Load += new System.EventHandler(this.Product_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonDataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSanPham)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox timkiem_muahang_txt;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnThemHang;
        private System.Windows.Forms.Button btnSuaHang;
        private System.Windows.Forms.Button btnXoaHang;
        private System.Windows.Forms.Button btnXuatExcel;
        private ComponentFactory.Krypton.Toolkit.KryptonDataGridView kryptonDataGridView2;
        private System.Windows.Forms.DataGridView tableSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaGiay;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenGiay;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoaiGiay;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThuongHieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn Gia;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
    }
}