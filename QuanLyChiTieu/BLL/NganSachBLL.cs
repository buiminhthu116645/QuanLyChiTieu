using System;
using System.Data;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DAL;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.BLL
{
    public class NganSachBLL
    {
        private NganSachDAL dal = new NganSachDAL();

        public DataTable LayDanhSach(int thang, int nam)
        {
            return dal.LayDanhSach(Session.MaND, thang, nam);
        }

        private string KiemTraHanMuc(decimal soTienToiDa)
        {
            if (soTienToiDa <= 0) return "Hạn mức phải lớn hơn 0.";
            if (soTienToiDa > 9999999999999m) return "Hạn mức quá lớn.";
            return null;
        }

        public bool Them(int maDM, decimal soTienToiDa, int thang, int nam, out string loi)
        {
            loi = KiemTraHanMuc(soTienToiDa);
            if (loi != null) return false;

            if (thang < 1 || thang > 12 || nam < 2000 || nam > 2100)
            {
                loi = "Tháng hoặc năm không hợp lệ.";
                return false;
            }
            DanhMucDTO dm = new DanhMucDAL().LayTheoMa(Session.MaND, maDM);
            if (dm == null || dm.Loai != "Chi")
            {
                loi = "Chỉ đặt ngân sách cho danh mục loại Chi.";
                return false;
            }
            if (dal.TonTai(Session.MaND, maDM, thang, nam, 0))
            {
                loi = "Danh mục này đã có ngân sách trong tháng đó.";
                return false;
            }
            return dal.Them(new NganSachDTO
            {
                MaND = Session.MaND, MaDM = maDM, SoTienToiDa = soTienToiDa, Thang = thang, Nam = nam
            });
        }

        public bool Sua(int maNS, decimal soTienToiDa, out string loi)
        {
            loi = KiemTraHanMuc(soTienToiDa);
            if (loi != null) return false;

            NganSachDTO ns = dal.LayTheoMa(Session.MaND, maNS);
            if (ns == null)
            {
                loi = "Không tìm thấy ngân sách.";
                return false;
            }
            ns.SoTienToiDa = soTienToiDa;
            return dal.Sua(ns);
        }

        public bool Xoa(int maNS, out string loi)
        {
            loi = null;
            return dal.Xoa(Session.MaND, maNS);
        }

        // Gọi sau khi thêm một khoản chi: true nếu tháng đó đã chi vượt hạn mức
        public bool KiemTraVuot(int maDM, DateTime ngay, out string canhBao)
        {
            canhBao = null;
            int thang = ngay.Month;
            int nam = ngay.Year;

            decimal hanMuc = dal.LayHanMuc(Session.MaND, maDM, thang, nam);
            if (hanMuc <= 0) return false;            // không có ngân sách thì không cảnh báo

            decimal daChi = dal.TinhDaChi(Session.MaND, maDM, thang, nam);
            if (daChi <= hanMuc) return false;        // chưa vượt

            DanhMucDTO dm = new DanhMucDAL().LayTheoMa(Session.MaND, maDM);
            string ten = dm == null ? "này" : dm.TenDM;
            canhBao = "Danh mục " + ten + " tháng " + thang + "/" + nam + " đã chi "
                      + FormatHelper.Tien(daChi) + ", vượt hạn mức " + FormatHelper.Tien(hanMuc) + ".";
            return true;
        }
    }
}
