using System;
using System.Windows.Forms;
using QuanLyChiTieu.BLL;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmRegister : Form
    {
        private NguoiDungBLL bll = new NguoiDungBLL();

        public frmRegister()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string loi;
            if (bll.DangKy(txtTenDangNhap.Text, txtMatKhau.Text, txtNhapLai.Text,
                           txtHoTen.Text, txtEmail.Text, out loi))
            {
                MessageHelper.Info("Đăng ký thành công. Hãy đăng nhập.");
                this.Close();
            }
            else
            {
                MessageHelper.Warning(loi ?? "Không thể đăng ký.");
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
