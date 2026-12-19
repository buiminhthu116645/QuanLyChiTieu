namespace QuanLyChiTieu.GUI
{
    partial class frmTongQuan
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
            this.lblTongSoDu = new System.Windows.Forms.Label();
            this.lblTongThu = new System.Windows.Forms.Label();
            this.lblTongChi = new System.Windows.Forms.Label();
            this.lblChenhLech = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblGanDay = new System.Windows.Forms.Label();
            this.dgvGanDay = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGanDay)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTongSoDu
            // 
            this.lblTongSoDu.AutoSize = true;
            this.lblTongSoDu.Location = new System.Drawing.Point(20, 18);
            this.lblTongSoDu.Name = "lblTongSoDu";
            this.lblTongSoDu.Size = new System.Drawing.Size(200, 30);
            this.lblTongSoDu.TabIndex = 0;
            this.lblTongSoDu.Text = "Tổng số dư:";
            this.lblTongSoDu.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTongSoDu.ForeColor = System.Drawing.Color.SteelBlue;
            // 
            // lblTongThu
            // 
            this.lblTongThu.AutoSize = true;
            this.lblTongThu.Location = new System.Drawing.Point(22, 70);
            this.lblTongThu.Name = "lblTongThu";
            this.lblTongThu.Size = new System.Drawing.Size(80, 15);
            this.lblTongThu.TabIndex = 1;
            this.lblTongThu.Text = "Thu tháng này:";
            this.lblTongThu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongThu.ForeColor = System.Drawing.Color.Green;
            // 
            // lblTongChi
            // 
            this.lblTongChi.AutoSize = true;
            this.lblTongChi.Location = new System.Drawing.Point(22, 97);
            this.lblTongChi.Name = "lblTongChi";
            this.lblTongChi.Size = new System.Drawing.Size(80, 15);
            this.lblTongChi.TabIndex = 2;
            this.lblTongChi.Text = "Chi tháng này:";
            this.lblTongChi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTongChi.ForeColor = System.Drawing.Color.Firebrick;
            // 
            // lblChenhLech
            // 
            this.lblChenhLech.AutoSize = true;
            this.lblChenhLech.Location = new System.Drawing.Point(22, 124);
            this.lblChenhLech.Name = "lblChenhLech";
            this.lblChenhLech.Size = new System.Drawing.Size(80, 15);
            this.lblChenhLech.TabIndex = 3;
            this.lblChenhLech.Text = "Chênh lệch:";
            this.lblChenhLech.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(530, 115);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(90, 30);
            this.btnLamMoi.TabIndex = 4;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // lblGanDay
            // 
            this.lblGanDay.AutoSize = true;
            this.lblGanDay.Location = new System.Drawing.Point(20, 160);
            this.lblGanDay.Name = "lblGanDay";
            this.lblGanDay.Size = new System.Drawing.Size(120, 15);
            this.lblGanDay.TabIndex = 5;
            this.lblGanDay.Text = "5 giao dịch gần nhất:";
            // 
            // dgvGanDay
            // 
            this.dgvGanDay.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvGanDay.Location = new System.Drawing.Point(20, 182);
            this.dgvGanDay.Name = "dgvGanDay";
            this.dgvGanDay.Size = new System.Drawing.Size(600, 228);
            this.dgvGanDay.TabIndex = 6;
            this.dgvGanDay.AllowUserToAddRows = false;
            this.dgvGanDay.AllowUserToDeleteRows = false;
            this.dgvGanDay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGanDay.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvGanDay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGanDay.MultiSelect = false;
            this.dgvGanDay.ReadOnly = true;
            this.dgvGanDay.RowHeadersVisible = false;
            this.dgvGanDay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // frmTongQuan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 430);
            this.Controls.Add(this.lblTongSoDu);
            this.Controls.Add(this.lblTongThu);
            this.Controls.Add(this.lblTongChi);
            this.Controls.Add(this.lblChenhLech);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.lblGanDay);
            this.Controls.Add(this.dgvGanDay);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmTongQuan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tổng quan";
            this.Load += new System.EventHandler(this.frmTongQuan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGanDay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTongSoDu;
        private System.Windows.Forms.Label lblTongThu;
        private System.Windows.Forms.Label lblTongChi;
        private System.Windows.Forms.Label lblChenhLech;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblGanDay;
        private System.Windows.Forms.DataGridView dgvGanDay;
    }
}
