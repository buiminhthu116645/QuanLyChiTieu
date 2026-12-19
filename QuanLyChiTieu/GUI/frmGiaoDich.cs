using System;
using System.Data;
using System.Windows.Forms;
using QuanLyChiTieu.BLL;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmGiaoDich : Form
    {
        private GiaoDichBLL bll = new GiaoDichBLL();
        private DanhMucBLL dmBll = new DanhMucBLL();
        private ViBLL viBll = new ViBLL();

        private int maGDDangChon = 0;    // 0 = chưa chọn dòng nào
        private bool dangNap = false;    // true khi đang nạp dữ liệu, để bỏ qua các sự kiện thay đổi

        public frmGiaoDich()
        {
            InitializeComponent();
        }

        private void frmGiaoDich_Load(object sender, EventArgs e)
        {
            dangNap = true;
            NapComboVi();
            NapComboDanhMucNhap();
            NapComboLoc();
            dtpNgay.Value = DateTime.Today;
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            dangNap = false;

            TaiDuLieu();
        }

        // ===== NẠP COMBOBOX =====

        // Luôn gán DisplayMember và ValueMember TRƯỚC khi gán DataSource
        private void NapComboVi()
        {
            DataTable dt = viBll.LayDanhSachDonGian();   // MaVi, TenVi

            cboVi.DisplayMember = "TenVi";
            cboVi.ValueMember = "MaVi";
            cboVi.DataSource = dt;

            // Bản có thêm dòng "Tất cả" cho bộ lọc
            DataTable dtLoc = dt.Copy();
            DataRow tatCa = dtLoc.NewRow();
            tatCa["MaVi"] = 0;
            tatCa["TenVi"] = "-- Tất cả --";
            dtLoc.Rows.InsertAt(tatCa, 0);

            cboLocVi.DisplayMember = "TenVi";
            cboLocVi.ValueMember = "MaVi";
            cboLocVi.DataSource = dtLoc;
        }

        // Danh mục ở phần nhập: đổi theo radio Thu/Chi
        private void NapComboDanhMucNhap()
        {
            string loai = rdoThu.Checked ? "Thu" : "Chi";
            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";
            cboDanhMuc.DataSource = dmBll.LayTheoLoai(loai);
        }

        private void NapComboLoc()
        {
            DataTable dt = dmBll.LayTheoLoai(null).Copy();
            DataRow tatCa = dt.NewRow();
            tatCa["MaDM"] = 0;
            tatCa["TenDM"] = "-- Tất cả --";
            tatCa["Loai"] = "";
            dt.Rows.InsertAt(tatCa, 0);

            cboLocDanhMuc.DisplayMember = "TenDM";
            cboLocDanhMuc.ValueMember = "MaDM";
            cboLocDanhMuc.DataSource = dt;

            cboLocLoai.Items.Clear();
            cboLocLoai.Items.Add("-- Tất cả --");
            cboLocLoai.Items.Add("Thu");
            cboLocLoai.Items.Add("Chi");
            cboLocLoai.SelectedIndex = 0;
        }

        // ===== HÀM HỖ TRỢ =====

        // Lấy mã đang chọn của ComboBox (0 nếu chưa chọn)
        private int LayMa(ComboBox cbo)
        {
            if (cbo.SelectedValue == null) return 0;
            return Convert.ToInt32(cbo.SelectedValue);
        }

        // Lấy giá trị cho bộ lọc: 0 ("Tất cả") đổi thành null
        private int? LayMaLoc(ComboBox cbo)
        {
            int ma = LayMa(cbo);
            return ma == 0 ? (int?)null : ma;
        }

        // Đọc số tiền; cho phép nhập 1.500.000 hoặc 1500000
        private bool DocSoTien(out decimal soTien)
        {
            string s = txtSoTien.Text.Replace(".", "").Replace(",", "").Trim();
            if (!decimal.TryParse(s, out soTien))
            {
                MessageHelper.Warning("Số tiền không hợp lệ. Vui lòng nhập số.");
                txtSoTien.Focus();
                return false;
            }
            return true;
        }

        // ===== NẠP BẢNG =====

        private void TaiDuLieu()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageHelper.Warning("Ngày bắt đầu không được sau ngày kết thúc.");
                return;
            }

            string loai = cboLocLoai.SelectedIndex <= 0 ? null : cboLocLoai.SelectedItem.ToString();

            DataTable dt = bll.LayDanhSach(
                dtpTuNgay.Value, dtpDenNgay.Value,
                LayMaLoc(cboLocVi), LayMaLoc(cboLocDanhMuc), loai, txtTuKhoa.Text);

            dgvGiaoDich.DataSource = dt;
            DinhDangBang();
            TinhTong(dt);
            XoaForm();
        }

        private void DinhDangBang()
        {
            dgvGiaoDich.Columns["MaGD"].Visible = false;
            dgvGiaoDich.Columns["MaVi"].Visible = false;
            dgvGiaoDich.Columns["MaDM"].Visible = false;

            dgvGiaoDich.Columns["NgayGD"].HeaderText = "Ngày";
            dgvGiaoDich.Columns["NgayGD"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvGiaoDich.Columns["TenVi"].HeaderText = "Ví";
            dgvGiaoDich.Columns["TenDM"].HeaderText = "Danh mục";
            dgvGiaoDich.Columns["Loai"].HeaderText = "Loại";
            dgvGiaoDich.Columns["SoTien"].HeaderText = "Số tiền";
            dgvGiaoDich.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            dgvGiaoDich.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvGiaoDich.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        // Tính tổng thu, tổng chi của danh sách đang hiển thị
        private void TinhTong(DataTable dt)
        {
            decimal tongThu = 0, tongChi = 0;
            foreach (DataRow r in dt.Rows)
            {
                decimal tien = Convert.ToDecimal(r["SoTien"]);
                if (r["Loai"].ToString() == "Thu") tongThu += tien;
                else tongChi += tien;
            }
            lblTongThu.Text = "Tổng thu: " + FormatHelper.Tien(tongThu);
            lblTongChi.Text = "Tổng chi: " + FormatHelper.Tien(tongChi);
            lblChenhLech.Text = "Chênh lệch: " + FormatHelper.Tien(tongThu - tongChi);
        }

        private void XoaForm()
        {
            maGDDangChon = 0;
            txtSoTien.Clear();
            txtGhiChu.Clear();
            dtpNgay.Value = DateTime.Today;
            dgvGiaoDich.ClearSelection();
            txtSoTien.Focus();
        }

        // ===== SỰ KIỆN =====

        // Đổi radio Thu/Chi: nạp lại danh mục tương ứng
        private void rdoThu_CheckedChanged(object sender, EventArgs e)
        {
            if (dangNap) return;
            NapComboDanhMucNhap();
        }

        // Bấm vào một dòng: đưa dữ liệu lên ô nhập
        private void dgvGiaoDich_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvGiaoDich.Rows[e.RowIndex];

            maGDDangChon = Convert.ToInt32(row.Cells["MaGD"].Value);

            // THỨ TỰ QUAN TRỌNG: đổi radio và nạp danh mục TRƯỚC, rồi mới chọn danh mục
            dangNap = true;
            if (row.Cells["Loai"].Value.ToString() == "Thu") rdoThu.Checked = true;
            else rdoChi.Checked = true;
            NapComboDanhMucNhap();
            cboDanhMuc.SelectedValue = Convert.ToInt32(row.Cells["MaDM"].Value);
            cboVi.SelectedValue = Convert.ToInt32(row.Cells["MaVi"].Value);
            dangNap = false;

            txtSoTien.Text = Convert.ToDecimal(row.Cells["SoTien"].Value).ToString("0");
            dtpNgay.Value = Convert.ToDateTime(row.Cells["NgayGD"].Value);
            object ghiChu = row.Cells["GhiChu"].Value;
            txtGhiChu.Text = (ghiChu == null || ghiChu == DBNull.Value) ? "" : ghiChu.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            decimal soTien;
            if (!DocSoTien(out soTien)) return;

            string loi;
            // Lưu lại trước, vì TaiDuLieu() sẽ xóa form và đặt lại ngày về hôm nay
            int maDM = LayMa(cboDanhMuc);
            DateTime ngay = dtpNgay.Value;
            bool laKhoanChi = rdoChi.Checked;

            if (bll.Them(LayMa(cboVi), maDM, soTien, ngay, txtGhiChu.Text, out loi))
            {
                MessageHelper.Info("Thêm giao dịch thành công.");
                TaiDuLieu();

                // Cảnh báo nếu khoản chi vừa thêm làm vượt ngân sách
                string canhBao;
                if (laKhoanChi && new NganSachBLL().KiemTraVuot(maDM, ngay, out canhBao))
                    MessageHelper.Warning(canhBao);
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể thêm giao dịch.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maGDDangChon == 0)
            {
                MessageHelper.Warning("Vui lòng chọn một giao dịch trong bảng để sửa.");
                return;
            }
            decimal soTien;
            if (!DocSoTien(out soTien)) return;

            string loi;
            if (bll.Sua(maGDDangChon, LayMa(cboVi), LayMa(cboDanhMuc), soTien,
                        dtpNgay.Value, txtGhiChu.Text, out loi))
            {
                MessageHelper.Info("Cập nhật thành công.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể cập nhật giao dịch.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maGDDangChon == 0)
            {
                MessageHelper.Warning("Vui lòng chọn một giao dịch trong bảng để xóa.");
                return;
            }
            if (!MessageHelper.Confirm("Bạn có chắc muốn xóa giao dịch này?")) return;

            string loi;
            if (bll.Xoa(maGDDangChon, out loi))
            {
                MessageHelper.Info("Đã xóa giao dịch.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể xóa giao dịch.");
            }
        }

        private void btnXuatCsv_Click(object sender, EventArgs e)
        {
            ExportHelper.XuatCsv(dgvGiaoDich, "GiaoDich");
        }

        // Bảng vừa nạp xong thì chưa chọn dòng nào
        private void dgvGiaoDich_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvGiaoDich.ClearSelection();
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangNap = true;
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            cboLocVi.SelectedIndex = 0;
            cboLocDanhMuc.SelectedIndex = 0;
            cboLocLoai.SelectedIndex = 0;
            txtTuKhoa.Clear();
            NapComboVi();              // nạp lại để thấy ví/danh mục vừa thêm ở form khác
            NapComboDanhMucNhap();
            NapComboLoc();
            dangNap = false;
            TaiDuLieu();
        }
    }
}
