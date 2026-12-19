using System;
using System.Windows.Forms;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblXinChao.Text = "Xin chào, " + Session.HoTen;
        }

        // Mở một form con. Nếu đã mở rồi thì đưa lên phía trước, không mở thêm bản nữa.
        private void MoForm(Type loaiForm)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == loaiForm)
                {
                    f.Activate();
                    return;
                }
            }
            Form moi = (Form)Activator.CreateInstance(loaiForm);
            moi.MdiParent = this;
            moi.Show();
        }

        private void mnuDanhMuc_Click(object sender, EventArgs e)  { MoForm(typeof(frmDanhMuc)); }
        private void mnuVi_Click(object sender, EventArgs e)       { MoForm(typeof(frmVi)); }
        private void mnuGiaoDich_Click(object sender, EventArgs e) { MoForm(typeof(frmGiaoDich)); }
        private void mnuNganSach_Click(object sender, EventArgs e) { MoForm(typeof(frmNganSach)); }
        private void mnuBaoCao_Click(object sender, EventArgs e)   { MoForm(typeof(frmBaoCao)); }
        private void mnuTongQuan_Click(object sender, EventArgs e) { MoForm(typeof(frmTongQuan)); }
        private void mnuDoiMatKhau_Click(object sender, EventArgs e) { MoForm(typeof(frmDoiMatKhau)); }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (!MessageHelper.Confirm("Bạn có chắc muốn đăng xuất?")) return;
            Session.Clear();     // xóa thông tin đăng nhập
            this.Close();        // Program.cs sẽ thấy đã đăng xuất và hiện lại form đăng nhập
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            this.Close();        // vẫn còn Session nên Program.cs sẽ thoát hẳn
        }
    }
}
