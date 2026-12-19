namespace QuanLyChiTieu.GUI
{
    partial class frmNganSach
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblThang = new System.Windows.Forms.Label();
            this.cboThang = new System.Windows.Forms.ComboBox();
            this.lblNam = new System.Windows.Forms.Label();
            this.nudNam = new System.Windows.Forms.NumericUpDown();
            this.btnXem = new System.Windows.Forms.Button();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblHanMuc = new System.Windows.Forms.Label();
            this.txtHanMuc = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvNganSach = new System.Windows.Forms.DataGridView();
            this.lblChuThich = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNganSach)).BeginInit();
            this.SuspendLayout();
            // 
            // lblThang
            // 
            this.lblThang.AutoSize = true;
            this.lblThang.Location = new System.Drawing.Point(20, 23);
            this.lblThang.Name = "lblThang";
            this.lblThang.Size = new System.Drawing.Size(120, 15);
            this.lblThang.TabIndex = 0;
            this.lblThang.Text = "Tháng:";
            // 
            // cboThang
            // 
            this.cboThang.Location = new System.Drawing.Point(100, 20);
            this.cboThang.Name = "cboThang";
            this.cboThang.Size = new System.Drawing.Size(110, 23);
            this.cboThang.TabIndex = 1;
            this.cboThang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThang.FormattingEnabled = true;
            // 
            // lblNam
            // 
            this.lblNam.AutoSize = true;
            this.lblNam.Location = new System.Drawing.Point(235, 23);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(120, 15);
            this.lblNam.TabIndex = 2;
            this.lblNam.Text = "Năm:";
            // 
            // nudNam
            // 
            this.nudNam.Location = new System.Drawing.Point(285, 20);
            this.nudNam.Name = "nudNam";
            this.nudNam.Size = new System.Drawing.Size(80, 23);
            this.nudNam.TabIndex = 3;
            this.nudNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.nudNam.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.nudNam.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(385, 16);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(90, 30);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem";
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // lblDanhMuc
            // 
            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.Location = new System.Drawing.Point(20, 63);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Size = new System.Drawing.Size(120, 15);
            this.lblDanhMuc.TabIndex = 5;
            this.lblDanhMuc.Text = "Danh mục:";
            // 
            // cboDanhMuc
            // 
            this.cboDanhMuc.Location = new System.Drawing.Point(100, 60);
            this.cboDanhMuc.Name = "cboDanhMuc";
            this.cboDanhMuc.Size = new System.Drawing.Size(220, 23);
            this.cboDanhMuc.TabIndex = 6;
            this.cboDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDanhMuc.FormattingEnabled = true;
            // 
            // lblHanMuc
            // 
            this.lblHanMuc.AutoSize = true;
            this.lblHanMuc.Location = new System.Drawing.Point(340, 63);
            this.lblHanMuc.Name = "lblHanMuc";
            this.lblHanMuc.Size = new System.Drawing.Size(120, 15);
            this.lblHanMuc.TabIndex = 7;
            this.lblHanMuc.Text = "Hạn mức:";
            // 
            // txtHanMuc
            // 
            this.txtHanMuc.Location = new System.Drawing.Point(410, 60);
            this.txtHanMuc.Name = "txtHanMuc";
            this.txtHanMuc.Size = new System.Drawing.Size(180, 23);
            this.txtHanMuc.TabIndex = 8;
            this.txtHanMuc.MaxLength = 17;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(100, 98);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(90, 30);
            this.btnThem.TabIndex = 9;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(200, 98);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(90, 30);
            this.btnSua.TabIndex = 10;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(300, 98);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(90, 30);
            this.btnXoa.TabIndex = 11;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(400, 98);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(90, 30);
            this.btnLamMoi.TabIndex = 12;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // dgvNganSach
            // 
            this.dgvNganSach.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvNganSach.Location = new System.Drawing.Point(20, 142);
            this.dgvNganSach.Name = "dgvNganSach";
            this.dgvNganSach.Size = new System.Drawing.Size(720, 295);
            this.dgvNganSach.TabIndex = 13;
            this.dgvNganSach.AllowUserToAddRows = false;
            this.dgvNganSach.AllowUserToDeleteRows = false;
            this.dgvNganSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNganSach.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvNganSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNganSach.MultiSelect = false;
            this.dgvNganSach.ReadOnly = true;
            this.dgvNganSach.RowHeadersVisible = false;
            this.dgvNganSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNganSach.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNganSach_CellClick);
            this.dgvNganSach.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvNganSach_DataBindingComplete);
            // 
            // lblChuThich
            // 
            this.lblChuThich.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblChuThich.AutoSize = true;
            this.lblChuThich.Location = new System.Drawing.Point(20, 450);
            this.lblChuThich.Name = "lblChuThich";
            this.lblChuThich.Size = new System.Drawing.Size(500, 15);
            this.lblChuThich.TabIndex = 14;
            this.lblChuThich.Text = "Đỏ: vượt hạn mức   |   Vàng: đã dùng từ 80%   |   Xanh: dưới 80%";
            this.lblChuThich.ForeColor = System.Drawing.Color.DimGray;
            // 
            // frmNganSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 480);
            this.Controls.Add(this.lblThang);
            this.Controls.Add(this.cboThang);
            this.Controls.Add(this.lblNam);
            this.Controls.Add(this.nudNam);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.lblDanhMuc);
            this.Controls.Add(this.cboDanhMuc);
            this.Controls.Add(this.lblHanMuc);
            this.Controls.Add(this.txtHanMuc);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.dgvNganSach);
            this.Controls.Add(this.lblChuThich);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmNganSach";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý ngân sách";
            this.Load += new System.EventHandler(this.frmNganSach_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNganSach)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblThang;
        private System.Windows.Forms.ComboBox cboThang;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.NumericUpDown nudNam;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.ComboBox cboDanhMuc;
        private System.Windows.Forms.Label lblHanMuc;
        private System.Windows.Forms.TextBox txtHanMuc;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridView dgvNganSach;
        private System.Windows.Forms.Label lblChuThich;
    }
}
