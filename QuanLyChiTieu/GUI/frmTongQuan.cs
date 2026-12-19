using System;
using System.Windows.Forms;
using QuanLyChiTieu.BLL;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmTongQuan : Form
    {
        private TongQuanBLL bll = new TongQuanBLL();

        public frmTongQuan()
        {
            InitializeComponent();
        }

        private void frmTongQuan_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            lblTongSoDu.Text = "Tổng số dư: " + FormatHelper.Tien(bll.TongSoDu());

            decimal tongThu, tongChi;
            bll.ThuChiThang(DateTime.Today.Month, DateTime.Today.Year, out tongThu, out tongChi);
            lblTongThu.Text = "Thu tháng này: " + FormatHelper.Tien(tongThu);
            lblTongChi.Text = "Chi tháng này: " + FormatHelper.Tien(tongChi);
            lblChenhLech.Text = "Chênh lệch: " + FormatHelper.Tien(tongThu - tongChi);

            dgvGanDay.DataSource = bll.GiaoDichGanDay(5);
            dgvGanDay.Columns["NgayGD"].HeaderText = "Ngày";
            dgvGanDay.Columns["NgayGD"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvGanDay.Columns["TenDM"].HeaderText = "Danh mục";
            dgvGanDay.Columns["TenVi"].HeaderText = "Ví";
            dgvGanDay.Columns["Loai"].HeaderText = "Loại";
            dgvGanDay.Columns["SoTien"].HeaderText = "Số tiền";
            dgvGanDay.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgvGanDay.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }
}
