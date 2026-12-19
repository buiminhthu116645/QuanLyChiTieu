using System;
using System.Windows.Forms;
using QuanLyChiTieu.BLL;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmLogin : Form
    {
        private NguoiDungBLL bll = new NguoiDungBLL();

        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string loi;
            if (bll.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text, out loi))
            {
                this.DialogResult = DialogResult.OK;   // đóng form, báo cho Program.cs biết đã đăng nhập
            }
            else
            {
                MessageHelper.Warning(loi ?? "Đăng nhập không thành công.");
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void llbDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var f = new frmRegister())
            {
                f.ShowDialog();
            }
        }
    }
}
