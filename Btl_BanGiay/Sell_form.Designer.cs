namespace Btl_BanGiay
{
    partial class Sell_form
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sell_form));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.timkiem_muahang_txt = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.kryptonGroup1 = new ComponentFactory.Krypton.Toolkit.KryptonGroup();
            this.btnSuaSL = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.txtSL_GioHang = new System.Windows.Forms.NumericUpDown();
            this.btnThanhToan = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.tableGioHang = new System.Windows.Forms.DataGridView();
            this.Ma = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenSP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnXoaHang = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.tableHangHoa = new System.Windows.Forms.DataGridView();
            this.MaGiay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenGiay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LoaiGiay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThuongHieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Gia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnThemVaoGio = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.label3 = new System.Windows.Forms.Label();
            this.lbTongTien = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroup1.Panel)).BeginInit();
            this.kryptonGroup1.Panel.SuspendLayout();
            this.kryptonGroup1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSL_GioHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableGioHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableHangHoa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Roboto", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(255, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 39);
            this.label1.TabIndex = 1;
            this.label1.Text = "BÁN HÀNG";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // timkiem_muahang_txt
            // 
            this.timkiem_muahang_txt.Location = new System.Drawing.Point(149, 98);
            this.timkiem_muahang_txt.Margin = new System.Windows.Forms.Padding(2);
            this.timkiem_muahang_txt.Name = "timkiem_muahang_txt";
            this.timkiem_muahang_txt.Size = new System.Drawing.Size(279, 37);
            this.timkiem_muahang_txt.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.timkiem_muahang_txt.StateCommon.Border.Rounding = 15;
            this.timkiem_muahang_txt.StateCommon.Content.Color1 = System.Drawing.Color.Black;
            this.timkiem_muahang_txt.StateCommon.Content.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.timkiem_muahang_txt.StateCommon.Content.Padding = new System.Windows.Forms.Padding(5);
            this.timkiem_muahang_txt.TabIndex = 3;
            this.timkiem_muahang_txt.TextChanged += new System.EventHandler(this.timkiem_muahang_txt_TextChanged);
            // 
            // kryptonGroup1
            // 
            this.kryptonGroup1.Location = new System.Drawing.Point(737, 8);
            this.kryptonGroup1.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonGroup1.Name = "kryptonGroup1";
            // 
            // kryptonGroup1.Panel
            // 
            this.kryptonGroup1.Panel.Controls.Add(this.lbTongTien);
            this.kryptonGroup1.Panel.Controls.Add(this.btnSuaSL);
            this.kryptonGroup1.Panel.Controls.Add(this.txtSL_GioHang);
            this.kryptonGroup1.Panel.Controls.Add(this.btnThanhToan);
            this.kryptonGroup1.Panel.Controls.Add(this.tableGioHang);
            this.kryptonGroup1.Panel.Controls.Add(this.btnXoaHang);
            this.kryptonGroup1.Panel.Controls.Add(this.label2);
            this.kryptonGroup1.Size = new System.Drawing.Size(470, 592);
            this.kryptonGroup1.StateCommon.Border.Color1 = System.Drawing.Color.Gray;
            this.kryptonGroup1.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.kryptonGroup1.StateCommon.Border.Rounding = 10;
            this.kryptonGroup1.TabIndex = 5;
            // 
            // btnSuaSL
            // 
            this.btnSuaSL.Location = new System.Drawing.Point(102, 518);
            this.btnSuaSL.Margin = new System.Windows.Forms.Padding(2);
            this.btnSuaSL.Name = "btnSuaSL";
            this.btnSuaSL.OverrideDefault.Back.Color1 = System.Drawing.Color.Yellow;
            this.btnSuaSL.OverrideDefault.Back.Color2 = System.Drawing.Color.Yellow;
            this.btnSuaSL.OverrideFocus.Back.Color1 = System.Drawing.Color.Yellow;
            this.btnSuaSL.Size = new System.Drawing.Size(122, 57);
            this.btnSuaSL.StateCommon.Back.Color1 = System.Drawing.Color.Yellow;
            this.btnSuaSL.StateCommon.Back.Color2 = System.Drawing.Color.Yellow;
            this.btnSuaSL.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnSuaSL.StateCommon.Border.Rounding = 10;
            this.btnSuaSL.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.Black;
            this.btnSuaSL.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSuaSL.TabIndex = 11;
            this.btnSuaSL.Values.Text = "Sửa số lượng";
            this.btnSuaSL.Click += new System.EventHandler(this.btnSuaSL_Click);
            // 
            // txtSL_GioHang
            // 
            this.txtSL_GioHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtSL_GioHang.Location = new System.Drawing.Point(10, 531);
            this.txtSL_GioHang.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.txtSL_GioHang.Name = "txtSL_GioHang";
            this.txtSL_GioHang.Size = new System.Drawing.Size(75, 35);
            this.txtSL_GioHang.TabIndex = 10;
            this.txtSL_GioHang.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSL_GioHang_KeyPress);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Location = new System.Drawing.Point(245, 518);
            this.btnThanhToan.Margin = new System.Windows.Forms.Padding(2);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.btnThanhToan.OverrideDefault.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.btnThanhToan.OverrideFocus.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.btnThanhToan.OverrideFocus.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.btnThanhToan.Size = new System.Drawing.Size(201, 57);
            this.btnThanhToan.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.btnThanhToan.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.btnThanhToan.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnThanhToan.StateCommon.Border.Rounding = 10;
            this.btnThanhToan.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnThanhToan.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThanhToan.StatePressed.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnThanhToan.StatePressed.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnThanhToan.TabIndex = 9;
            this.btnThanhToan.Values.Text = "Thanh toán";
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // tableGioHang
            // 
            this.tableGioHang.AllowUserToAddRows = false;
            this.tableGioHang.AllowUserToDeleteRows = false;
            this.tableGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tableGioHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.tableGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableGioHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Ma,
            this.TenSP,
            this.SoLuong,
            this.DonGia,
            this.ThanhTien});
            this.tableGioHang.Location = new System.Drawing.Point(10, 79);
            this.tableGioHang.Margin = new System.Windows.Forms.Padding(2);
            this.tableGioHang.MultiSelect = false;
            this.tableGioHang.Name = "tableGioHang";
            this.tableGioHang.ReadOnly = true;
            this.tableGioHang.RowHeadersWidth = 51;
            this.tableGioHang.RowTemplate.Height = 24;
            this.tableGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableGioHang.Size = new System.Drawing.Size(436, 389);
            this.tableGioHang.TabIndex = 8;
            this.tableGioHang.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableGioHang_CellClick);
            // 
            // Ma
            // 
            this.Ma.DataPropertyName = "MaGiay";
            this.Ma.HeaderText = "Mã Giày";
            this.Ma.MinimumWidth = 6;
            this.Ma.Name = "Ma";
            this.Ma.ReadOnly = true;
            this.Ma.Visible = false;
            // 
            // TenSP
            // 
            this.TenSP.DataPropertyName = "TenGiay";
            this.TenSP.HeaderText = "Tên Giày";
            this.TenSP.MinimumWidth = 6;
            this.TenSP.Name = "TenSP";
            this.TenSP.ReadOnly = true;
            // 
            // SoLuong
            // 
            this.SoLuong.DataPropertyName = "SoLuong";
            this.SoLuong.HeaderText = "Số Lượng";
            this.SoLuong.MinimumWidth = 6;
            this.SoLuong.Name = "SoLuong";
            this.SoLuong.ReadOnly = true;
            // 
            // DonGia
            // 
            this.DonGia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.DonGia.DataPropertyName = "Gia";
            this.DonGia.HeaderText = "Đơn giá";
            this.DonGia.MinimumWidth = 6;
            this.DonGia.Name = "DonGia";
            this.DonGia.ReadOnly = true;
            // 
            // ThanhTien
            // 
            this.ThanhTien.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ThanhTien.DataPropertyName = "ThanhTien";
            this.ThanhTien.HeaderText = "Thành tiền";
            this.ThanhTien.MinimumWidth = 6;
            this.ThanhTien.Name = "ThanhTien";
            this.ThanhTien.ReadOnly = true;
            // 
            // btnXoaHang
            // 
            this.btnXoaHang.BackColor = System.Drawing.Color.Red;
            this.btnXoaHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnXoaHang.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnXoaHang.Image = ((System.Drawing.Image)(resources.GetObject("btnXoaHang.Image")));
            this.btnXoaHang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXoaHang.Location = new System.Drawing.Point(305, 22);
            this.btnXoaHang.Margin = new System.Windows.Forms.Padding(2);
            this.btnXoaHang.Name = "btnXoaHang";
            this.btnXoaHang.Padding = new System.Windows.Forms.Padding(8);
            this.btnXoaHang.Size = new System.Drawing.Size(141, 45);
            this.btnXoaHang.TabIndex = 6;
            this.btnXoaHang.Text = "      Xóa hàng";
            this.btnXoaHang.UseVisualStyleBackColor = false;
            this.btnXoaHang.Click += new System.EventHandler(this.btnXoaHang_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Roboto", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label2.Location = new System.Drawing.Point(11, 22);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 37);
            this.label2.TabIndex = 5;
            this.label2.Text = "Giỏ hàng";
            // 
            // tableHangHoa
            // 
            this.tableHangHoa.AllowUserToAddRows = false;
            this.tableHangHoa.AllowUserToDeleteRows = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tableHangHoa.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.tableHangHoa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableHangHoa.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaGiay,
            this.TenGiay,
            this.LoaiGiay,
            this.ThuongHieu,
            this.Gia,
            this.SL});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.tableHangHoa.DefaultCellStyle = dataGridViewCellStyle3;
            this.tableHangHoa.Location = new System.Drawing.Point(9, 151);
            this.tableHangHoa.Margin = new System.Windows.Forms.Padding(2);
            this.tableHangHoa.MultiSelect = false;
            this.tableHangHoa.Name = "tableHangHoa";
            this.tableHangHoa.ReadOnly = true;
            this.tableHangHoa.RowHeadersWidth = 51;
            this.tableHangHoa.RowTemplate.Height = 24;
            this.tableHangHoa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableHangHoa.Size = new System.Drawing.Size(709, 449);
            this.tableHangHoa.TabIndex = 6;
            this.tableHangHoa.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableHangHoa_CellClick);
            // 
            // MaGiay
            // 
            this.MaGiay.DataPropertyName = "MaGiay";
            this.MaGiay.FillWeight = 152.2843F;
            this.MaGiay.HeaderText = "Mã";
            this.MaGiay.MinimumWidth = 6;
            this.MaGiay.Name = "MaGiay";
            this.MaGiay.ReadOnly = true;
            this.MaGiay.Width = 50;
            // 
            // TenGiay
            // 
            this.TenGiay.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.TenGiay.DataPropertyName = "TenGiay";
            this.TenGiay.FillWeight = 89.54315F;
            this.TenGiay.HeaderText = "Tên Giày";
            this.TenGiay.MinimumWidth = 6;
            this.TenGiay.Name = "TenGiay";
            this.TenGiay.ReadOnly = true;
            // 
            // LoaiGiay
            // 
            this.LoaiGiay.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.LoaiGiay.DataPropertyName = "LoaiGiay";
            this.LoaiGiay.FillWeight = 89.54315F;
            this.LoaiGiay.HeaderText = "Loại Giày";
            this.LoaiGiay.MinimumWidth = 6;
            this.LoaiGiay.Name = "LoaiGiay";
            this.LoaiGiay.ReadOnly = true;
            // 
            // ThuongHieu
            // 
            this.ThuongHieu.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ThuongHieu.DataPropertyName = "ThuongHieu";
            this.ThuongHieu.FillWeight = 89.54315F;
            this.ThuongHieu.HeaderText = "Thương Hiệu";
            this.ThuongHieu.MinimumWidth = 6;
            this.ThuongHieu.Name = "ThuongHieu";
            this.ThuongHieu.ReadOnly = true;
            // 
            // Gia
            // 
            this.Gia.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Gia.DataPropertyName = "Gia";
            this.Gia.FillWeight = 89.54315F;
            this.Gia.HeaderText = "Giá";
            this.Gia.MinimumWidth = 6;
            this.Gia.Name = "Gia";
            this.Gia.ReadOnly = true;
            // 
            // SL
            // 
            this.SL.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.SL.DataPropertyName = "SoLuong";
            this.SL.FillWeight = 89.54315F;
            this.SL.HeaderText = "Số Lượng";
            this.SL.MinimumWidth = 6;
            this.SL.Name = "SL";
            this.SL.ReadOnly = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(9, 98);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(33, 33);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // btnThemVaoGio
            // 
            this.btnThemVaoGio.Location = new System.Drawing.Point(447, 98);
            this.btnThemVaoGio.Margin = new System.Windows.Forms.Padding(2);
            this.btnThemVaoGio.Name = "btnThemVaoGio";
            this.btnThemVaoGio.OverrideDefault.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnThemVaoGio.OverrideDefault.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnThemVaoGio.OverrideFocus.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnThemVaoGio.OverrideFocus.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnThemVaoGio.Size = new System.Drawing.Size(156, 39);
            this.btnThemVaoGio.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnThemVaoGio.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnThemVaoGio.StateCommon.Border.DrawBorders = ((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders)((((ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Top | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Left) 
            | ComponentFactory.Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnThemVaoGio.StateCommon.Border.Rounding = 10;
            this.btnThemVaoGio.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnThemVaoGio.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThemVaoGio.TabIndex = 10;
            this.btnThemVaoGio.Values.Text = "Thêm hàng vào giỏ";
            this.btnThemVaoGio.Click += new System.EventHandler(this.btnThemVaoGio_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(48, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(121, 29);
            this.label3.TabIndex = 11;
            this.label3.Text = "Tìm kiếm";
            // 
            // lbTongTien
            // 
            this.lbTongTien.AutoSize = true;
            this.lbTongTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTongTien.Location = new System.Drawing.Point(5, 470);
            this.lbTongTien.Name = "lbTongTien";
            this.lbTongTien.Size = new System.Drawing.Size(125, 25);
            this.lbTongTien.TabIndex = 12;
            this.lbTongTien.Text = "Tổng tiền: ";
            // 
            // Sell_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1230, 649);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnThemVaoGio);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.tableHangHoa);
            this.Controls.Add(this.timkiem_muahang_txt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.kryptonGroup1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Sell_form";
            this.Text = "Sell_form";
            this.Load += new System.EventHandler(this.Sell_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroup1.Panel)).EndInit();
            this.kryptonGroup1.Panel.ResumeLayout(false);
            this.kryptonGroup1.Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonGroup1)).EndInit();
            this.kryptonGroup1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtSL_GioHang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableGioHang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableHangHoa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox timkiem_muahang_txt;
        private ComponentFactory.Krypton.Toolkit.KryptonGroup kryptonGroup1;
        private System.Windows.Forms.Button btnXoaHang;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView tableGioHang;
        private System.Windows.Forms.DataGridView tableHangHoa;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btnThanhToan;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btnThemVaoGio;
        private System.Windows.Forms.Label label3;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btnSuaSL;
        private System.Windows.Forms.NumericUpDown txtSL_GioHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaGiay;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenGiay;
        private System.Windows.Forms.DataGridViewTextBoxColumn LoaiGiay;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThuongHieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn Gia;
        private System.Windows.Forms.DataGridViewTextBoxColumn SL;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ma;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThanhTien;
        private System.Windows.Forms.Label lbTongTien;
    }
}