using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.DAL
{
    public class DanhMucDAL
    {
        // Lấy tất cả danh mục của một người dùng
        public DataTable LayDanhSach(int maND)
        {
            string sql = @"SELECT MaDM, TenDM, Loai
                           FROM DanhMuc
                           WHERE MaND = @u
                           ORDER BY Loai, TenDM";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@u", maND));
        }

        // Lấy danh mục theo loại; loai = null hoặc rỗng thì lấy tất cả
        public DataTable LayTheoLoai(int maND, string loai)
        {
            if (string.IsNullOrEmpty(loai))
            {
                return DatabaseHelper.ExecuteQuery(
                    "SELECT MaDM, TenDM, Loai FROM DanhMuc WHERE MaND = @u ORDER BY TenDM",
                    new SqlParameter("@u", maND));
            }
            return DatabaseHelper.ExecuteQuery(
                "SELECT MaDM, TenDM, Loai FROM DanhMuc WHERE MaND = @u AND Loai = @loai ORDER BY TenDM",
                new SqlParameter("@u", maND),
                new SqlParameter("@loai", loai));
        }

        // Lấy 1 danh mục theo mã (trả về null nếu không có)
        public DanhMucDTO LayTheoMa(int maND, int maDM)
        {
            string sql = "SELECT MaDM, MaND, TenDM, Loai FROM DanhMuc WHERE MaDM = @id AND MaND = @u";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@id", maDM),
                new SqlParameter("@u", maND));
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new DanhMucDTO
            {
                MaDM = Convert.ToInt32(r["MaDM"]),
                MaND = Convert.ToInt32(r["MaND"]),
                TenDM = r["TenDM"].ToString(),
                Loai = r["Loai"].ToString()
            };
        }

        public bool Them(DanhMucDTO dm)
        {
            string sql = "INSERT INTO DanhMuc(MaND, TenDM, Loai) VALUES(@u, @ten, @loai)";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@u", dm.MaND),
                new SqlParameter("@ten", dm.TenDM),
                new SqlParameter("@loai", dm.Loai)) > 0;
        }

        public bool Sua(DanhMucDTO dm)
        {
            string sql = @"UPDATE DanhMuc SET TenDM = @ten, Loai = @loai
                           WHERE MaDM = @id AND MaND = @u";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@ten", dm.TenDM),
                new SqlParameter("@loai", dm.Loai),
                new SqlParameter("@id", dm.MaDM),
                new SqlParameter("@u", dm.MaND)) > 0;
        }

        public bool Xoa(int maND, int maDM)
        {
            string sql = "DELETE FROM DanhMuc WHERE MaDM = @id AND MaND = @u";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@id", maDM),
                new SqlParameter("@u", maND)) > 0;
        }

        // Kiểm tra trùng tên (khi sửa thì bỏ qua chính nó; khi thêm truyền maDMBoQua = 0)
        public bool TonTaiTen(int maND, string ten, string loai, int maDMBoQua)
        {
            string sql = @"SELECT COUNT(*) FROM DanhMuc
                           WHERE MaND = @u AND TenDM = @ten AND Loai = @loai AND MaDM <> @id";
            object kq = DatabaseHelper.ExecuteScalar(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@ten", ten),
                new SqlParameter("@loai", loai),
                new SqlParameter("@id", maDMBoQua));
            return Convert.ToInt32(kq) > 0;
        }

        // Đếm số giao dịch đang dùng danh mục này
        public int DemGiaoDich(int maND, int maDM)
        {
            string sql = "SELECT COUNT(*) FROM GiaoDich WHERE MaND = @u AND MaDM = @id";
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@id", maDM)));
        }

        // Đếm số ngân sách đang dùng danh mục này
        public int DemNganSach(int maND, int maDM)
        {
            string sql = "SELECT COUNT(*) FROM NganSach WHERE MaND = @u AND MaDM = @id";
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@id", maDM)));
        }

        // Tạo danh mục mặc định cho người dùng mới (TV2 gọi khi đăng ký)
        public void TaoMacDinh(int maND)
        {
            string[] chi = { "Ăn uống", "Đi lại", "Mua sắm", "Giải trí", "Hóa đơn" };
            string[] thu = { "Lương", "Thưởng" };

            foreach (string ten in chi)
                Them(new DanhMucDTO { MaND = maND, TenDM = ten, Loai = "Chi" });
            foreach (string ten in thu)
                Them(new DanhMucDTO { MaND = maND, TenDM = ten, Loai = "Thu" });
        }
    }
}
