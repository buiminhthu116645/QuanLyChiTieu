using System.Data;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DAL;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.BLL
{
    public class DanhMucBLL
    {
        private DanhMucDAL dal = new DanhMucDAL();

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSach(Session.MaND);
        }

        // loai = null hoặc rỗng: lấy tất cả. Cột: MaDM, TenDM, Loai
        public DataTable LayTheoLoai(string loai)
        {
            return dal.LayTheoLoai(Session.MaND, loai);
        }

        // Trả về null nếu hợp lệ, ngược lại trả về câu báo lỗi
        private string KiemTra(string ten, string loai)
        {
            if (string.IsNullOrWhiteSpace(ten))
                return "Tên danh mục không được để trống.";
            if (ten.Trim().Length > 50)
                return "Tên danh mục tối đa 50 ký tự.";
            if (loai != "Thu" && loai != "Chi")
                return "Vui lòng chọn loại Thu hoặc Chi.";
            return null;
        }

        public bool Them(string ten, string loai, out string loi)
        {
            loi = KiemTra(ten, loai);
            if (loi != null) return false;

            ten = ten.Trim();
            if (dal.TonTaiTen(Session.MaND, ten, loai, 0))
            {
                loi = "Danh mục này đã tồn tại.";
                return false;
            }

            var dm = new DanhMucDTO { MaND = Session.MaND, TenDM = ten, Loai = loai };
            return dal.Them(dm);
        }

        public bool Sua(int maDM, string ten, string loai, out string loi)
        {
            loi = KiemTra(ten, loai);
            if (loi != null) return false;

            ten = ten.Trim();
            DanhMucDTO cu = dal.LayTheoMa(Session.MaND, maDM);
            if (cu == null)
            {
                loi = "Không tìm thấy danh mục.";
                return false;
            }

            // Đã có giao dịch thì không cho đổi Thu <-> Chi (sẽ làm sai số dư)
            if (cu.Loai != loai && dal.DemGiaoDich(Session.MaND, maDM) > 0)
            {
                loi = "Danh mục đã có giao dịch, không thể đổi loại Thu/Chi.";
                return false;
            }

            // Đang đặt ngân sách thì cũng không cho đổi loại (ngân sách chỉ dành cho khoản Chi)
            if (cu.Loai != loai && dal.DemNganSach(Session.MaND, maDM) > 0)
            {
                loi = "Danh mục đang được đặt ngân sách, không thể đổi loại Thu/Chi.";
                return false;
            }

            if (dal.TonTaiTen(Session.MaND, ten, loai, maDM))
            {
                loi = "Danh mục này đã tồn tại.";
                return false;
            }

            var dm = new DanhMucDTO { MaDM = maDM, MaND = Session.MaND, TenDM = ten, Loai = loai };
            return dal.Sua(dm);
        }

        public bool Xoa(int maDM, out string loi)
        {
            loi = null;
            if (dal.DemGiaoDich(Session.MaND, maDM) > 0)
            {
                loi = "Danh mục đang có giao dịch, không thể xóa.";
                return false;
            }
            if (dal.DemNganSach(Session.MaND, maDM) > 0)
            {
                loi = "Danh mục đang được đặt ngân sách, hãy xóa ngân sách trước.";
                return false;
            }
            return dal.Xoa(Session.MaND, maDM);
        }
    }
}
