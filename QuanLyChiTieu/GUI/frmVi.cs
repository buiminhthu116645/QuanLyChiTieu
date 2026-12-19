using System;
using System.Windows.Forms;
using QuanLyChiTieu.BLL;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmVi : Form
    {
        private ViBLL bll = new ViBLL();
        private int maViDangChon = 0;   // 0 = chưa chọn dòng nào

        public frmVi()
        {
            InitializeComponent();
        }

        private void frmVi_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            dgvVi.DataSource = bll.LayDanhSach();

            dgvVi.Columns["MaVi"].Visible = false;
            dgvVi.Columns["TenVi"].HeaderText = "Tên ví";
            dgvVi.Columns["SoDuBanDau"].HeaderText = "Số dư ban đầu";
            dgvVi.Columns["SoDuHienTai"].HeaderText = "Số dư hiện tại";
            foreach (string tenCot in new[] { "SoDuBanDau", "SoDuHienTai" })
            {
                dgvVi.Columns[tenCot].DefaultCellStyle.Format = "N0";
                dgvVi.Columns[tenCot].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            XoaForm();
        }

        private void XoaForm()
        {
            maViDangChon = 0;
            txtTen.Clear();
            txtSoDu.Clear();
            dgvVi.ClearSelection();
            txtTen.Focus();
        }

        // Đọc số dư ban đầu; để trống = 0; chấp nhận dạng 1.500.000
        private bool DocSoDu(out decimal soDu)
        {
            string s = txtSoDu.Text.Replace(".", "").Replace(",", "").Trim();
            if (s.Length == 0) { soDu = 0; return true; }
            if (!decimal.TryParse(s, out soDu))
            {
                MessageHelper.Warning("Số dư không hợp lệ. Vui lòng nhập số.");
                txtSoDu.Focus();
                return false;
            }
            return true;
        }

        private void dgvVi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvVi.Rows[e.RowIndex];
            maViDangChon = Convert.ToInt32(row.Cells["MaVi"].Value);
            txtTen.Text = row.Cells["TenVi"].Value.ToString();
            // Đưa lên số dư BAN ĐẦU, không phải số dư hiện tại
            txtSoDu.Text = Convert.ToDecimal(row.Cells["SoDuBanDau"].Value).ToString("0");
        }

        private void dgvVi_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvVi.ClearSelection();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            decimal soDu;
            if (!DocSoDu(out soDu)) return;

            string loi;
            if (bll.Them(txtTen.Text, soDu, out loi))
            {
                MessageHelper.Info("Thêm ví thành công.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể thêm ví.");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maViDangChon == 0)
            {
                MessageHelper.Warning("Vui lòng chọn một ví trong bảng để sửa.");
                return;
            }
            decimal soDu;
            if (!DocSoDu(out soDu)) return;

            string loi;
            if (bll.Sua(maViDangChon, txtTen.Text, soDu, out loi))
            {
                MessageHelper.Info("Cập nhật thành công.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể cập nhật ví.");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maViDangChon == 0)
            {
                MessageHelper.Warning("Vui lòng chọn một ví trong bảng để xóa.");
                return;
            }
            if (!MessageHelper.Confirm("Bạn có chắc muốn xóa ví này?")) return;

            string loi;
            if (bll.Xoa(maViDangChon, out loi))
            {
                MessageHelper.Info("Đã xóa ví.");
                TaiDuLieu();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể xóa ví.");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }
    }
}
