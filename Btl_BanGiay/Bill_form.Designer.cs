namespace Btl_BanGiay
{
    partial class Bill_form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Bill_form));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.btnXemCT = new System.Windows.Forms.Button();
            this.tableHoaDon = new System.Windows.Forms.DataGridView();
            this.MaHD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgayLap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TongTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtTimKiemHD = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.tableHoaDon)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Roboto", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(515, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(619, 48);
            this.label1.TabIndex = 3;
            this.label1.Text = "THỐNG KÊ THÔNG TIN HÓA ĐƠN";
            // 
            // btnXemCT
            // 
            this.btnXemCT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnXemCT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemCT.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemCT.ForeColor = System.Drawing.Color.White;
            this.btnXemCT.Image = ((System.Drawing.Image)(resources.GetObject("btnXemCT.Image")));
            this.btnXemCT.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnXemCT.Location = new System.Drawing.Point(629, 682);
            this.btnXemCT.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnXemCT.Name = "btnXemCT";
            this.btnXemCT.Padding = new System.Windows.Forms.Padding(11, 0, 0, 0);
            this.btnXemCT.Size = new System.Drawing.Size(363, 70);
            this.btnXemCT.TabIndex = 19;
            this.btnXemCT.Text = "  Xem chi tiết hóa đơn";
            this.btnXemCT.UseVisualStyleBackColor = false;
            this.btnXemCT.Click += new System.EventHandler(this.btnXemCT_Click);
            // 
            // tableHoaDon
            // 
            this.tableHoaDon.AllowUserToAddRows = false;
            this.tableHoaDon.AllowUserToDeleteRows = false;
            this.tableHoaDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tableHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.tableHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableHoaDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaHD,
            this.NgayLap,
            this.TongTien});
            this.tableHoaDon.Location = new System.Drawing.Point(57, 153);
            this.tableHoaDon.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableHoaDon.MultiSelect = false;
            this.tableHoaDon.Name = "tableHoaDon";
            this.tableHoaDon.ReadOnly = true;
            this.tableHoaDon.RowHeadersWidth = 51;
            this.tableHoaDon.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableHoaDon.RowTemplate.Height = 24;
            this.tableHoaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tableHoaDon.Size = new System.Drawing.Size(1495, 479);
            this.tableHoaDon.TabIndex = 23;
            // 
            // MaHD
            // 
            this.MaHD.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.MaHD.DataPropertyName = "MaHD";
            this.MaHD.HeaderText = "Mã hóa đơn";
            this.MaHD.MinimumWidth = 6;
            this.MaHD.Name = "MaHD";
            this.MaHD.ReadOnly = true;
            // 
            // NgayLap
            // 
            this.NgayLap.DataPropertyName = "NgayLap";
            this.NgayLap.HeaderText = "Ngày lập";
            this.NgayLap.MinimumWidth = 6;
            this.NgayLap.Name = "NgayLap";
            this.NgayLap.ReadOnly = true;
            // 
            // TongTien
            // 
            this.TongTien.DataPropertyName = "TongTien";
            this.TongTien.HeaderText = "Tổng giá trị hóa đơn";
            this.TongTien.MinimumWidth = 6;
            this.TongTien.Name = "TongTien";
            this.TongTien.ReadOnly = true;
            // 
            // txtTimKiemHD
            // 
            this.txtTimKiemHD.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiemHD.Location = new System.Drawing.Point(57, 110);
            this.txtTimKiemHD.Name = "txtTimKiemHD";
            this.txtTimKiemHD.Size = new System.Drawing.Size(265, 34);
            this.txtTimKiemHD.TabIndex = 24;
            this.txtTimKiemHD.TextChanged += new System.EventHandler(this.txtTimKiemHD_TextChanged);
            // 
            // Bill_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1596, 764);
            this.Controls.Add(this.txtTimKiemHD);
            this.Controls.Add(this.tableHoaDon);
            this.Controls.Add(this.btnXemCT);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Bill_form";
            this.Text = "Bill_form";
            this.Load += new System.EventHandler(this.Bill_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableHoaDon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnXemCT;
        private System.Windows.Forms.DataGridView tableHoaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaHD;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgayLap;
        private System.Windows.Forms.DataGridViewTextBoxColumn TongTien;
        private System.Windows.Forms.TextBox txtTimKiemHD;
    }
}