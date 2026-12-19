using System;
using System.Data;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DAL;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.BLL
{
    public class GiaoDichBLL
    {
        private GiaoDichDAL dal = new GiaoDichDAL();

        public DataTable LayDanhSach(DateTime tuNgay, DateTime denNgay,
                                     int? maVi, int? maDM, string loai, string tuKhoa)
        {
            return dal.LayDanhSach(Session.MaND, tuNgay, denNgay, maVi, maDM, loai, tuKhoa);
        }

        // Trả về null nếu hợp lệ, ngược lại trả về câu báo lỗi
        private string KiemTra(int maVi, int maDM, decimal soTien, string ghiChu)
        {
            if (maVi <= 0) return "Vui lòng chọn ví.";
            if (maDM <= 0) return "Vui lòng chọn danh mục.";
            if (soTien <= 0) return "Số tiền phải lớn hơn 0.";
            if (soTien > 9999999999999m) return "Số tiền quá lớn.";
            if (!string.IsNullOrEmpty(ghiChu) && ghiChu.Length > 200)
                return "Ghi chú tối đa 200 ký tự.";
            if (!dal.ViThuocNguoiDung(Session.MaND, maVi)) return "Ví không hợp lệ.";
            if (!dal.DanhMucThuocNguoiDung(Session.MaND, maDM)) return "Danh mục không hợp lệ.";
            return null;
        }

        public bool Them(int maVi, int maDM, decimal soTien, DateTime ngay, string ghiChu, out string loi)
        {
            loi = KiemTra(maVi, maDM, soTien, ghiChu);
            if (loi != null) return false;

            var g = new GiaoDichDTO
            {
                MaND = Session.MaND, MaVi = maVi, MaDM = maDM,
                SoTien = soTien, NgayGD = ngay,
                GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()
            };
            return dal.Them(g);
        }

        public bool Sua(int maGD, int maVi, int maDM, decimal soTien, DateTime ngay, string ghiChu, out string loi)
        {
            loi = KiemTra(maVi, maDM, soTien, ghiChu);
            if (loi != null) return false;

            var g = new GiaoDichDTO
            {
                MaGD = maGD, MaND = Session.MaND, MaVi = maVi, MaDM = maDM,
                SoTien = soTien, NgayGD = ngay,
                GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()
            };
            return dal.Sua(g);
        }

        public bool Xoa(int maGD, out string loi)
        {
            loi = null;
            return dal.Xoa(Session.MaND, maGD);
        }
    }
}
