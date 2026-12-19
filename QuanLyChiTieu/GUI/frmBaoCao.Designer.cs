namespace QuanLyChiTieu.GUI
{
    partial class frmBaoCao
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.lblThang = new System.Windows.Forms.Label();
            this.cboThang = new System.Windows.Forms.ComboBox();
            this.lblNam = new System.Windows.Forms.Label();
            this.nudNam = new System.Windows.Forms.NumericUpDown();
            this.btnXem = new System.Windows.Forms.Button();
            this.btnXuatCsv = new System.Windows.Forms.Button();
            this.lblTongThu = new System.Windows.Forms.Label();
            this.lblTongChi = new System.Windows.Forms.Label();
            this.lblSoDu = new System.Windows.Forms.Label();
            this.lblKhongCoDuLieu = new System.Windows.Forms.Label();
            this.chartChi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.rdoChi = new System.Windows.Forms.RadioButton();
            this.rdoThu = new System.Windows.Forms.RadioButton();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.chartThang = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartChi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartThang)).BeginInit();
            this.SuspendLayout();
            // 
            // lblThang
            // 
            this.lblThang.AutoSize = true;
            this.lblThang.Location = new System.Drawing.Point(20, 19);
            this.lblThang.Name = "lblThang";
            this.lblThang.Size = new System.Drawing.Size(120, 15);
            this.lblThang.TabIndex = 0;
            this.lblThang.Text = "Tháng:";
            // 
            // cboThang
            // 
            this.cboThang.Location = new System.Drawing.Point(75, 16);
            this.cboThang.Name = "cboThang";
            this.cboThang.Size = new System.Drawing.Size(110, 23);
            this.cboThang.TabIndex = 1;
            this.cboThang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThang.FormattingEnabled = true;
            // 
            // lblNam
            // 
            this.lblNam.AutoSize = true;
            this.lblNam.Location = new System.Drawing.Point(205, 19);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(120, 15);
            this.lblNam.TabIndex = 2;
            this.lblNam.Text = "Năm:";
            // 
            // nudNam
            // 
            this.nudNam.Location = new System.Drawing.Point(250, 16);
            this.nudNam.Name = "nudNam";
            this.nudNam.Size = new System.Drawing.Size(80, 23);
            this.nudNam.TabIndex = 3;
            this.nudNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            this.nudNam.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.nudNam.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(350, 12);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(110, 30);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem báo cáo";
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // btnXuatCsv
            // 
            this.btnXuatCsv.Location = new System.Drawing.Point(470, 12);
            this.btnXuatCsv.Name = "btnXuatCsv";
            this.btnXuatCsv.Size = new System.Drawing.Size(90, 30);
            this.btnXuatCsv.TabIndex = 5;
            this.btnXuatCsv.Text = "Xuất CSV";
            this.btnXuatCsv.Click += new System.EventHandler(this.btnXuatCsv_Click);
            // 
            // lblTongThu
            // 
            this.lblTongThu.AutoSize = true;
            this.lblTongThu.Location = new System.Drawing.Point(20, 58);
            this.lblTongThu.Name = "lblTongThu";
            this.lblTongThu.Size = new System.Drawing.Size(80, 15);
            this.lblTongThu.TabIndex = 6;
            this.lblTongThu.Text = "Tổng thu:";
            this.lblTongThu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTongThu.ForeColor = System.Drawing.Color.Green;
            // 
            // lblTongChi
            // 
            this.lblTongChi.AutoSize = true;
            this.lblTongChi.Location = new System.Drawing.Point(360, 58);
            this.lblTongChi.Name = "lblTongChi";
            this.lblTongChi.Size = new System.Drawing.Size(80, 15);
            this.lblTongChi.TabIndex = 7;
            this.lblTongChi.Text = "Tổng chi:";
            this.lblTongChi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTongChi.ForeColor = System.Drawing.Color.Firebrick;
            // 
            // lblSoDu
            // 
            this.lblSoDu.AutoSize = true;
            this.lblSoDu.Location = new System.Drawing.Point(700, 58);
            this.lblSoDu.Name = "lblSoDu";
            this.lblSoDu.Size = new System.Drawing.Size(80, 15);
            this.lblSoDu.TabIndex = 8;
            this.lblSoDu.Text = "Số dư:";
            this.lblSoDu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            // 
            // lblKhongCoDuLieu
            // 
            this.lblKhongCoDuLieu.AutoSize = true;
            this.lblKhongCoDuLieu.Location = new System.Drawing.Point(110, 200);
            this.lblKhongCoDuLieu.Name = "lblKhongCoDuLieu";
            this.lblKhongCoDuLieu.Size = new System.Drawing.Size(250, 20);
            this.lblKhongCoDuLieu.TabIndex = 9;
            this.lblKhongCoDuLieu.Text = "Chưa có dữ liệu trong kỳ này";
            this.lblKhongCoDuLieu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblKhongCoDuLieu.ForeColor = System.Drawing.Color.Gray;
            this.lblKhongCoDuLieu.Visible = false;
            // 
            // chartChi
            // 
            chartArea1.Name = "ChartArea1";
            this.chartChi.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartChi.Legends.Add(legend1);
            this.chartChi.Location = new System.Drawing.Point(20, 88);
            this.chartChi.Name = "chartChi";
            this.chartChi.Size = new System.Drawing.Size(490, 290);
            this.chartChi.TabIndex = 10;
            this.chartChi.Text = "chartChi";
            // 
            // rdoChi
            // 
            this.rdoChi.Location = new System.Drawing.Point(530, 90);
            this.rdoChi.Name = "rdoChi";
            this.rdoChi.Size = new System.Drawing.Size(100, 19);
            this.rdoChi.TabIndex = 11;
            this.rdoChi.Text = "Chi tiết Chi";
            this.rdoChi.UseVisualStyleBackColor = true;
            this.rdoChi.Checked = true;
            this.rdoChi.TabStop = true;
            this.rdoChi.CheckedChanged += new System.EventHandler(this.rdoChi_CheckedChanged);
            // 
            // rdoThu
            // 
            this.rdoThu.Location = new System.Drawing.Point(650, 90);
            this.rdoThu.Name = "rdoThu";
            this.rdoThu.Size = new System.Drawing.Size(100, 19);
            this.rdoThu.TabIndex = 12;
            this.rdoThu.Text = "Chi tiết Thu";
            this.rdoThu.UseVisualStyleBackColor = true;
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvChiTiet.Location = new System.Drawing.Point(530, 118);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.Size = new System.Drawing.Size(450, 260);
            this.dgvChiTiet.TabIndex = 13;
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // chartThang
            // 
            this.chartThang.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            chartArea2.Name = "ChartArea1";
            this.chartThang.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartThang.Legends.Add(legend2);
            this.chartThang.Location = new System.Drawing.Point(20, 388);
            this.chartThang.Name = "chartThang";
            this.chartThang.Size = new System.Drawing.Size(960, 240);
            this.chartThang.TabIndex = 14;
            this.chartThang.Text = "chartThang";
            // 
            // frmBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.lblThang);
            this.Controls.Add(this.cboThang);
            this.Controls.Add(this.lblNam);
            this.Controls.Add(this.nudNam);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.btnXuatCsv);
            this.Controls.Add(this.lblTongThu);
            this.Controls.Add(this.lblTongChi);
            this.Controls.Add(this.lblSoDu);
            this.Controls.Add(this.lblKhongCoDuLieu);
            this.Controls.Add(this.chartChi);
            this.Controls.Add(this.rdoChi);
            this.Controls.Add(this.rdoThu);
            this.Controls.Add(this.dgvChiTiet);
            this.Controls.Add(this.chartThang);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmBaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo thống kê";
            this.Load += new System.EventHandler(this.frmBaoCao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartChi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartThang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblThang;
        private System.Windows.Forms.ComboBox cboThang;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.NumericUpDown nudNam;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnXuatCsv;
        private System.Windows.Forms.Label lblTongThu;
        private System.Windows.Forms.Label lblTongChi;
        private System.Windows.Forms.Label lblSoDu;
        private System.Windows.Forms.Label lblKhongCoDuLieu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartChi;
        private System.Windows.Forms.RadioButton rdoChi;
        private System.Windows.Forms.RadioButton rdoThu;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartThang;
    }
}
