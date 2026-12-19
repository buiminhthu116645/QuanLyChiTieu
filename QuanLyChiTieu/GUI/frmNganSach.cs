using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyChiTieu.BLL;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmNganSach : Form
    {
        private NganSachBLL bll = new NganSachBLL();
        private DanhMucBLL dmBll = new DanhMucBLL();
        private int maNSDangChon = 0;

        public frmNganSach()
        {
            InitializeComponent();
        }

        private void frmNganSach_Load(object sender, EventArgs e)
        {
            for (int t = 1; t <= 12; t++) cboThang.Items.Add("Tháng " + t);
            cboThang.SelectedIndex = DateTime.Today.Month - 1;
            nudNam.Value = DateTime.Today.Year;

            // Gán DisplayMember, ValueMember TRƯỚC DataSource
            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";
            cboDanhMuc.DataSource = dmBll.LayTheoLoai("Chi");    // chỉ danh mục Chi

            TaiDuLieu();
        }

        private int Thang { get { return cboThang.SelectedIndex + 1; } }
        private int Nam { get { return (int)nudNam.Value; } }

        private void TaiDuLieu()
        {
            dgvNganSach.DataSource = bll.LayDanhSach(Thang, Nam);

            if (dgvNganSach.Columns.Count > 0)
            {
                dgvNganSach.Columns["MaNS"].Visible = false;
                dgvNganSach.Columns["MaDM"].Visible = false;
                dgvNganSach.Columns["TenDM"].HeaderText = "Danh mục";
                dgvNganSach.Columns["SoTienToiDa"].HeaderText = "Hạn mức";
                dgvNganSach.Columns["DaChi"].HeaderText = "Đã chi";
                dgvNganSach.Columns["ConLai"].HeaderText = "Còn lại";
                dgvNganSach.Columns["PhanTram"].HeaderText = "Đã dùng (%)";

                foreach (string c in new[] { "SoTienToiDa", "DaChi", "ConLai" })
                {
                    dgvNganSach.Columns[c].DefaultCellStyle.Format = "N0";
                    dgvNganSach.Columns[c].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                dgvNganSach.Columns["PhanTram"].DefaultCellStyle.Format = "0.0";
            }
            XoaForm();
        }

        // Tô màu từng dòng theo mức đã dùng
        private void ToMau()
        {
            foreach (DataGridViewRow row in dgvNganSach.Rows)
            {
                decimal phanTram = Convert.ToDecimal(row.Cells["PhanTram"].Value);
                decimal daChi = Convert.ToDecimal(row.Cells["DaChi"].Value);
                decimal hanMuc = Convert.ToDecimal(row.Cells["SoTienToiDa"].Value);
                if (daChi > hanMuc)
                    row.DefaultCellStyle.BackColor = Color.LightCoral;      // vượt hạn mức: đỏ
                else if (phanTram >= 80)
                    row.DefaultCellStyle.BackColor = Color.Khaki;           // từ 80% đến 100%: vàng
                else
                    row.DefaultCellStyle.BackColor = Color.Honeydew;        // dưới 80%: xanh nhạt
            }
        }

        // Chạy mỗi khi bảng nạp xong, kể cả sau khi người dùng bấm tiêu đề cột để sắp xếp
        private void dgvNganSach_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ToMau();
            dgvNganSach.ClearSelection();
        }

        private void XoaForm()
        {
            maNSDangChon = 0;
            txtHanMuc.Clear();
            dgvNganSach.ClearSelection();
        }

        private bool DocHanMuc(out decimal hanMuc)
        {
            string s = txtHanMuc.Text.Replace(".", "").Replace(",", "").Trim();
            if (!decimal.TryParse(s, out hanMuc))
            {
                MessageHelper.Warning("Hạn mức không hợp lệ. Vui lòng nhập số.");
                txtHanMuc.Focus();
                return false;
            }
            return true;
        }

        private void btnXem_Click(object sender, EventArgs e) { TaiDuLieu(); }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboDanhMuc.DataSource = dmBll.LayTheoLoai("Chi");    // thấy danh mục mới thêm
            TaiDuLieu();
        }

        private void dgvNganSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvNganSach.Rows[e.RowIndex];
            maNSDangChon = Convert.ToInt32(row.Cells["MaNS"].Value);
            cboDanhMuc.SelectedValue = Convert.ToInt32(row.Cells["MaDM"].Value);
            txtHanMuc.Text = Convert.ToDecimal(row.Cells["SoTienToiDa"].Value).ToString("0");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            decimal hanMuc;
            if (!DocHanMuc(out hanMuc)) return;
            if (cboDanhMuc.SelectedValue == null)
            {
                MessageHelper.Warning("Chưa có danh mục chi nào. Hãy tạo danh mục trước.");
                return;
            }

            string loi;
            int maDM = Convert.ToInt32(cboDanhMuc.SelectedValue);
            if (bll.Them(maDM, hanMuc, Thang, Nam, out loi))
            {
                MessageHelper.Info("Đã thêm ngân sách.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể thêm ngân sách.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maNSDangChon == 0)
            {
                MessageHelper.Warning("Vui lòng chọn một ngân sách trong bảng để sửa.");
                return;
            }
            decimal hanMuc;
            if (!DocHanMuc(out hanMuc)) return;

            string loi;
            if (bll.Sua(maNSDangChon, hanMuc, out loi))
            {
                MessageHelper.Info("Cập nhật thành công.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể cập nhật.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maNSDangChon == 0)
            {
                MessageHelper.Warning("Vui lòng chọn một ngân sách trong bảng để xóa.");
                return;
            }
            if (!MessageHelper.Confirm("Bạn có chắc muốn xóa ngân sách này?")) return;

            string loi;
            if (bll.Xoa(maNSDangChon, out loi))
            {
                MessageHelper.Info("Đã xóa ngân sách.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể xóa ngân sách.");
            }
        }
    }
}
