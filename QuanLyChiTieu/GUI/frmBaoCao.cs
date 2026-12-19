using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyChiTieu.BLL;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmBaoCao : Form
    {
        private BaoCaoBLL bll = new BaoCaoBLL();

        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            // Nạp danh sách tháng: 0 = Cả năm, 1..12
            cboThang.Items.Add("Cả năm");
            for (int t = 1; t <= 12; t++) cboThang.Items.Add("Tháng " + t);
            cboThang.SelectedIndex = DateTime.Today.Month;    // chọn tháng hiện tại
            nudNam.Value = DateTime.Today.Year;

            XemBaoCao();
        }

        private void btnXuatCsv_Click(object sender, EventArgs e)
        {
            ExportHelper.XuatCsv(dgvChiTiet, "BaoCao");
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            XemBaoCao();
        }

        private void rdoChi_CheckedChanged(object sender, EventArgs e)
        {
            NapBangChiTiet();     // đổi giữa Chi và Thu
        }

        // Tháng đang chọn: 0 = cả năm
        private int Thang { get { return cboThang.SelectedIndex; } }
        private int Nam { get { return (int)nudNam.Value; } }

        private void XemBaoCao()
        {
            // 1) Tổng thu, tổng chi, số dư
            decimal tongThu, tongChi;
            bll.TongThuChi(Thang, Nam, out tongThu, out tongChi);
            lblTongThu.Text = "Tổng thu: " + FormatHelper.Tien(tongThu);
            lblTongChi.Text = "Tổng chi: " + FormatHelper.Tien(tongChi);
            decimal soDu = tongThu - tongChi;
            lblSoDu.Text = "Số dư: " + FormatHelper.Tien(soDu);
            lblSoDu.ForeColor = soDu < 0 ? System.Drawing.Color.Red : System.Drawing.Color.Green;

            // 2) Biểu đồ tròn và bảng chi tiết
            VeBieuDoTron();
            NapBangChiTiet();

            // 3) Biểu đồ cột
            VeBieuDoCot();
        }

        // ===== BIỂU ĐỒ TRÒN: chi theo danh mục =====
        private void VeBieuDoTron()
        {
            DataTable dt = bll.ChiTheoDanhMuc(Thang, Nam);

            chartChi.Series.Clear();              // xóa dữ liệu cũ (và "Series1" mặc định)
            chartChi.Titles.Clear();
            chartChi.Titles.Add(new Title("Chi tiêu theo danh mục"));

            // Không có dữ liệu thì ẩn biểu đồ, hiện thông báo
            bool coDuLieu = dt.Rows.Count > 0;
            chartChi.Visible = coDuLieu;
            lblKhongCoDuLieu.Visible = !coDuLieu;
            if (!coDuLieu) return;

            Series s = chartChi.Series.Add("Chi");
            s.ChartType = SeriesChartType.Pie;
            s.Label = "#VALX: #PERCENT{P1}";      // tên danh mục và phần trăm
            s.LegendText = "#VALX";

            foreach (DataRow r in dt.Rows)
                s.Points.AddXY(r["TenDM"].ToString(), Convert.ToDecimal(r["Tong"]));
        }

        // ===== BIỂU ĐỒ CỘT: thu/chi 12 tháng =====
        private void VeBieuDoCot()
        {
            DataTable dt = bll.ThuChiTheoThang(Nam);      // luôn đủ 12 dòng

            chartThang.Series.Clear();
            chartThang.Titles.Clear();
            chartThang.Titles.Add(new Title("Thu và chi theo tháng, năm " + Nam));

            Series sThu = chartThang.Series.Add("Thu");
            sThu.ChartType = SeriesChartType.Column;
            Series sChi = chartThang.Series.Add("Chi");
            sChi.ChartType = SeriesChartType.Column;

            foreach (DataRow r in dt.Rows)
            {
                string nhan = "T" + r["Thang"];
                sThu.Points.AddXY(nhan, Convert.ToDecimal(r["TongThu"]));
                sChi.Points.AddXY(nhan, Convert.ToDecimal(r["TongChi"]));
            }
        }

        // ===== BẢNG CHI TIẾT theo danh mục (Chi hoặc Thu) =====
        private void NapBangChiTiet()
        {
            string loai = rdoThu.Checked ? "Thu" : "Chi";
            dgvChiTiet.DataSource = bll.ChiTietTheoDanhMuc(Thang, Nam, loai);

            if (dgvChiTiet.Columns.Count == 0) return;
            dgvChiTiet.Columns["TenDM"].HeaderText = "Danh mục";
            dgvChiTiet.Columns["Tong"].HeaderText = "Tổng tiền";
            dgvChiTiet.Columns["Tong"].DefaultCellStyle.Format = "N0";
            dgvChiTiet.Columns["Tong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTiet.Columns["PhanTram"].HeaderText = "Tỷ lệ (%)";
            dgvChiTiet.Columns["PhanTram"].DefaultCellStyle.Format = "0.0";
        }
    }
}
