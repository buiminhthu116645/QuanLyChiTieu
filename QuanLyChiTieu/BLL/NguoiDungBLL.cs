using System;
using System.Text.RegularExpressions;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DAL;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.BLL
{
    public class NguoiDungBLL
    {
        private NguoiDungDAL dal = new NguoiDungDAL();

        public bool DangNhap(string tenDN, string matKhau, out string loi)
        {
            loi = null;
            if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                loi = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return false;
            }

            NguoiDungDTO nd = dal.LayTheoTenDangNhap(tenDN.Trim());
            string hash = SecurityHelper.HashPassword(matKhau);

            if (nd == null || !string.Equals(nd.MatKhauHash, hash, StringComparison.OrdinalIgnoreCase))
            {
                loi = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return false;
            }

            Session.MaND = nd.MaND;
            Session.TenDangNhap = nd.TenDangNhap;
            Session.HoTen = nd.HoTen;
            return true;
        }

        public bool DangKy(string tenDN, string matKhau, string nhapLai,
                           string hoTen, string email, out string loi)
        {
            loi = null;
            tenDN = (tenDN ?? "").Trim();
            hoTen = (hoTen ?? "").Trim();
            email = (email ?? "").Trim();

            if (!Regex.IsMatch(tenDN, "^[A-Za-z0-9_]{4,30}$"))
            {
                loi = "Tên đăng nhập gồm 4-30 ký tự: chữ không dấu, số hoặc dấu gạch dưới.";
                return false;
            }
            if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6)
            {
                loi = "Mật khẩu phải có ít nhất 6 ký tự.";
                return false;
            }
            if (matKhau != nhapLai)
            {
                loi = "Mật khẩu nhập lại không khớp.";
                return false;
            }
            if (hoTen.Length == 0 || hoTen.Length > 100)
            {
                loi = "Họ tên không được để trống và tối đa 100 ký tự.";
                return false;
            }
            if (email.Length > 0 && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                loi = "Email không đúng định dạng.";
                return false;
            }
            if (dal.TonTaiTenDangNhap(tenDN))
            {
                loi = "Tên đăng nhập đã tồn tại.";
                return false;
            }

            var nd = new NguoiDungDTO
            {
                TenDangNhap = tenDN,
                MatKhauHash = SecurityHelper.HashPassword(matKhau),
                HoTen = hoTen,
                Email = email.Length == 0 ? null : email
            };
            int maND = dal.Them(nd);

            // Tạo dữ liệu mặc định cho người dùng mới
            new DanhMucDAL().TaoMacDinh(maND);
            new ViDAL().TaoMacDinh(maND);      // ví mặc định "Tiền mặt"
            return true;
        }

        public bool DoiMatKhau(string matKhauCu, string matKhauMoi, string nhapLai, out string loi)
        {
            loi = null;
            if (string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi))
            {
                loi = "Vui lòng nhập đầy đủ thông tin.";
                return false;
            }
            if (matKhauMoi.Length < 6) { loi = "Mật khẩu mới phải có ít nhất 6 ký tự."; return false; }
            if (matKhauMoi != nhapLai) { loi = "Mật khẩu nhập lại không khớp."; return false; }
            if (matKhauMoi == matKhauCu) { loi = "Mật khẩu mới phải khác mật khẩu cũ."; return false; }

            NguoiDungDTO nd = dal.LayTheoTenDangNhap(Session.TenDangNhap);
            if (nd == null ||
                !string.Equals(nd.MatKhauHash, SecurityHelper.HashPassword(matKhauCu), StringComparison.OrdinalIgnoreCase))
            {
                loi = "Mật khẩu cũ không đúng.";
                return false;
            }

            return dal.CapNhatMatKhau(Session.MaND, SecurityHelper.HashPassword(matKhauMoi));
        }
    }
}
