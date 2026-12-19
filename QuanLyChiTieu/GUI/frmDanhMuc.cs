using System;
using System.Windows.Forms;
using QuanLyChiTieu.BLL;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmDanhMuc : Form
    {
        private DanhMucBLL bll = new DanhMucBLL();
        private int maDMDangChon = 0;   // 0 = chưa chọn dòng nào

        public frmDanhMuc()
        {
            InitializeComponent();
        }

        private void frmDanhMuc_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            dgvDanhMuc.DataSource = bll.LayDanhSach();

            dgvDanhMuc.Columns["MaDM"].Visible = false;   // ẩn mã, vẫn lấy được giá trị
            dgvDanhMuc.Columns["TenDM"].HeaderText = "Tên danh mục";
            dgvDanhMuc.Columns["Loai"].HeaderText = "Loại";

            XoaForm();
        }

        private void XoaForm()
        {
            maDMDangChon = 0;
            txtTen.Clear();
            rdoChi.Checked = true;
            dgvDanhMuc.ClearSelection();
            txtTen.Focus();
        }

        private string LayLoai()
        {
            return rdoThu.Checked ? "Thu" : "Chi";
        }

        // Bấm vào một dòng: đưa dữ liệu lên ô nhập để sửa
        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào tiêu đề cột thì bỏ qua

            DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex];
            maDMDangChon = Convert.ToInt32(row.Cells["MaDM"].Value);
            txtTen.Text = row.Cells["TenDM"].Value.ToString();

            if (row.Cells["Loai"].Value.ToString() == "Thu")
                rdoThu.Checked = true;
            else
                rdoChi.Checked = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string loi;
            if (bll.Them(txtTen.Text, LayLoai(), out loi))
            {
                MessageHelper.Info("Thêm danh mục thành công.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể thêm danh mục.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maDMDangChon == 0)
            {
                MessageHelper.Warning("Vui lòng chọn một danh mục trong bảng để sửa.");
                return;
            }

            string loi;
            if (bll.Sua(maDMDangChon, txtTen.Text, LayLoai(), out loi))
            {
                MessageHelper.Info("Cập nhật thành công.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể cập nhật danh mục.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maDMDangChon == 0)
            {
                MessageHelper.Warning("Vui lòng chọn một danh mục trong bảng để xóa.");
                return;
            }

            if (!MessageHelper.Confirm("Bạn có chắc muốn xóa danh mục này?")) return;

            string loi;
            if (bll.Xoa(maDMDangChon, out loi))
            {
                MessageHelper.Info("Đã xóa danh mục.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể xóa danh mục.");
            }
        }

        private void dgvDanhMuc_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvDanhMuc.ClearSelection();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }
    }
}
