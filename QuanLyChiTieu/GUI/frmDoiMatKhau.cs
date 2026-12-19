using System;
using System.Windows.Forms;
using QuanLyChiTieu.BLL;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmDoiMatKhau : Form
    {
        private NguoiDungBLL bll = new NguoiDungBLL();

        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnDoi_Click(object sender, EventArgs e)
        {
            string loi;
            if (bll.DoiMatKhau(txtMatKhauCu.Text, txtMatKhauMoi.Text, txtNhapLai.Text, out loi))
            {
                MessageHelper.Info("Đổi mật khẩu thành công.");
                this.Close();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể đổi mật khẩu.");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
