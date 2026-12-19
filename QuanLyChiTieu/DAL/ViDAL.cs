using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.DAL
{
    public class ViDAL
    {
        // Danh sách ví kèm số dư hiện tại (tính từ giao dịch, không lưu trong CSDL)
        public DataTable LayDanhSach(int maND)
        {
            string sql = @"
                SELECT v.MaVi, v.TenVi, v.SoDuBanDau,
                       v.SoDuBanDau + ISNULL(SUM(CASE WHEN d.Loai = N'Thu' THEN g.SoTien
                                                      WHEN d.Loai = N'Chi' THEN -g.SoTien END), 0) AS SoDuHienTai
                FROM Vi v
                LEFT JOIN GiaoDich g ON g.MaVi = v.MaVi
                LEFT JOIN DanhMuc d ON d.MaDM = g.MaDM
                WHERE v.MaND = @u
                GROUP BY v.MaVi, v.TenVi, v.SoDuBanDau
                ORDER BY v.TenVi";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@u", maND));
        }

        // Danh sách đơn giản để đổ vào ComboBox
        public DataTable LayDanhSachDonGian(int maND)
        {
            return DatabaseHelper.ExecuteQuery(
                "SELECT MaVi, TenVi FROM Vi WHERE MaND = @u ORDER BY TenVi",
                new SqlParameter("@u", maND));
        }

        // Lấy 1 ví theo mã (null nếu không có)
        public ViDTO LayTheoMa(int maND, int maVi)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(
                "SELECT MaVi, MaND, TenVi, SoDuBanDau FROM Vi WHERE MaVi = @id AND MaND = @u",
                new SqlParameter("@id", maVi),
                new SqlParameter("@u", maND));
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new ViDTO
            {
                MaVi = Convert.ToInt32(r["MaVi"]),
                MaND = Convert.ToInt32(r["MaND"]),
                TenVi = r["TenVi"].ToString(),
                SoDuBanDau = Convert.ToDecimal(r["SoDuBanDau"])
            };
        }

        public bool Them(ViDTO v)
        {
            string sql = "INSERT INTO Vi(MaND, TenVi, SoDuBanDau) VALUES(@u, @ten, @sodu)";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@u", v.MaND),
                new SqlParameter("@ten", v.TenVi),
                new SqlParameter("@sodu", v.SoDuBanDau)) > 0;
        }

        public bool Sua(ViDTO v)
        {
            string sql = "UPDATE Vi SET TenVi = @ten, SoDuBanDau = @sodu WHERE MaVi = @id AND MaND = @u";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@ten", v.TenVi),
                new SqlParameter("@sodu", v.SoDuBanDau),
                new SqlParameter("@id", v.MaVi),
                new SqlParameter("@u", v.MaND)) > 0;
        }

        public bool Xoa(int maND, int maVi)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM Vi WHERE MaVi = @id AND MaND = @u",
                new SqlParameter("@id", maVi),
                new SqlParameter("@u", maND)) > 0;
        }

        // Khi thêm truyền maViBoQua = 0; khi sửa truyền mã ví đang sửa
        public bool TonTaiTen(int maND, string ten, int maViBoQua)
        {
            object kq = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Vi WHERE MaND = @u AND TenVi = @ten AND MaVi <> @id",
                new SqlParameter("@u", maND),
                new SqlParameter("@ten", ten),
                new SqlParameter("@id", maViBoQua));
            return Convert.ToInt32(kq) > 0;
        }

        public int DemGiaoDich(int maND, int maVi)
        {
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM GiaoDich WHERE MaND = @u AND MaVi = @id",
                new SqlParameter("@u", maND),
                new SqlParameter("@id", maVi)));
        }

        public int DemVi(int maND)
        {
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Vi WHERE MaND = @u",
                new SqlParameter("@u", maND)));
        }

        // Tạo ví mặc định cho người dùng mới (được gọi khi đăng ký)
        public void TaoMacDinh(int maND)
        {
            Them(new ViDTO { MaND = maND, TenVi = "Tiền mặt", SoDuBanDau = 0 });
        }
    }
}
