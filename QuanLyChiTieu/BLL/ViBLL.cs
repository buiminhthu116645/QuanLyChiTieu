using System.Data;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DAL;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.BLL
{
    public class ViBLL
    {
        private ViDAL dal = new ViDAL();

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSach(Session.MaND);
        }

        public DataTable LayDanhSachDonGian()
        {
            return dal.LayDanhSachDonGian(Session.MaND);
        }

        // Trả về null nếu hợp lệ, ngược lại trả về câu báo lỗi
        private string KiemTra(string ten, decimal soDuBanDau)
        {
            if (string.IsNullOrWhiteSpace(ten)) return "Tên ví không được để trống.";
            if (ten.Trim().Length > 50) return "Tên ví tối đa 50 ký tự.";
            if (soDuBanDau < 0) return "Số dư ban đầu không âm.";
            if (soDuBanDau > 9999999999999m) return "Số dư quá lớn.";
            return null;
        }

        public bool Them(string ten, decimal soDuBanDau, out string loi)
        {
            loi = KiemTra(ten, soDuBanDau);
            if (loi != null) return false;

            ten = ten.Trim();
            if (dal.TonTaiTen(Session.MaND, ten, 0))
            {
                loi = "Tên ví này đã tồn tại.";
                return false;
            }
            return dal.Them(new ViDTO { MaND = Session.MaND, TenVi = ten, SoDuBanDau = soDuBanDau });
        }

        public bool Sua(int maVi, string ten, decimal soDuBanDau, out string loi)
        {
            loi = KiemTra(ten, soDuBanDau);
            if (loi != null) return false;

            ten = ten.Trim();
            if (dal.LayTheoMa(Session.MaND, maVi) == null)
            {
                loi = "Không tìm thấy ví.";
                return false;
            }
            if (dal.TonTaiTen(Session.MaND, ten, maVi))
            {
                loi = "Tên ví này đã tồn tại.";
                return false;
            }
            return dal.Sua(new ViDTO
            {
                MaVi = maVi, MaND = Session.MaND, TenVi = ten, SoDuBanDau = soDuBanDau
            });
        }

        public bool Xoa(int maVi, out string loi)
        {
            loi = null;
            if (dal.DemGiaoDich(Session.MaND, maVi) > 0)
            {
                loi = "Ví đã có giao dịch, không thể xóa.";
                return false;
            }
            if (dal.DemVi(Session.MaND) <= 1)
            {
                loi = "Không thể xóa ví cuối cùng.";
                return false;
            }
            return dal.Xoa(Session.MaND, maVi);
        }
    }
}
