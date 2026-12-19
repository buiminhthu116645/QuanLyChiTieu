using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.DAL
{
    public class NganSachDAL
    {
        // Cột: MaNS, MaDM, TenDM, SoTienToiDa, DaChi, ConLai, PhanTram
        public DataTable LayDanhSach(int maND, int thang, int nam)
        {
            string sql = @"
                SELECT n.MaNS, n.MaDM, d.TenDM, n.SoTienToiDa,
                       ISNULL(SUM(g.SoTien), 0) AS DaChi,
                       n.SoTienToiDa - ISNULL(SUM(g.SoTien), 0) AS ConLai,
                       CAST(ISNULL(SUM(g.SoTien), 0) * 100.0 / n.SoTienToiDa AS DECIMAL(20,1)) AS PhanTram
                FROM NganSach n
                JOIN DanhMuc d ON d.MaDM = n.MaDM
                LEFT JOIN GiaoDich g ON g.MaDM = n.MaDM AND g.MaND = n.MaND
                                    AND MONTH(g.NgayGD) = n.Thang AND YEAR(g.NgayGD) = n.Nam
                WHERE n.MaND = @u AND n.Thang = @thang AND n.Nam = @nam
                GROUP BY n.MaNS, n.MaDM, d.TenDM, n.SoTienToiDa
                ORDER BY d.TenDM";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@thang", thang),
                new SqlParameter("@nam", nam));
        }

        public NganSachDTO LayTheoMa(int maND, int maNS)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(
                @"SELECT MaNS, MaND, MaDM, SoTienToiDa, Thang, Nam
                  FROM NganSach WHERE MaNS = @id AND MaND = @u",
                new SqlParameter("@id", maNS),
                new SqlParameter("@u", maND));
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new NganSachDTO
            {
                MaNS = Convert.ToInt32(r["MaNS"]),
                MaND = Convert.ToInt32(r["MaND"]),
                MaDM = Convert.ToInt32(r["MaDM"]),
                SoTienToiDa = Convert.ToDecimal(r["SoTienToiDa"]),
                Thang = Convert.ToInt32(r["Thang"]),
                Nam = Convert.ToInt32(r["Nam"])
            };
        }

        public bool Them(NganSachDTO ns)
        {
            string sql = @"INSERT INTO NganSach(MaND, MaDM, SoTienToiDa, Thang, Nam)
                           VALUES(@u, @dm, @tien, @thang, @nam)";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@u", ns.MaND),
                new SqlParameter("@dm", ns.MaDM),
                new SqlParameter("@tien", ns.SoTienToiDa),
                new SqlParameter("@thang", ns.Thang),
                new SqlParameter("@nam", ns.Nam)) > 0;
        }

        // Chỉ sửa hạn mức
        public bool Sua(NganSachDTO ns)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE NganSach SET SoTienToiDa = @tien WHERE MaNS = @id AND MaND = @u",
                new SqlParameter("@tien", ns.SoTienToiDa),
                new SqlParameter("@id", ns.MaNS),
                new SqlParameter("@u", ns.MaND)) > 0;
        }

        public bool Xoa(int maND, int maNS)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM NganSach WHERE MaNS = @id AND MaND = @u",
                new SqlParameter("@id", maNS),
                new SqlParameter("@u", maND)) > 0;
        }

        public bool TonTai(int maND, int maDM, int thang, int nam, int maNSBoQua)
        {
            object kq = DatabaseHelper.ExecuteScalar(
                @"SELECT COUNT(*) FROM NganSach
                  WHERE MaND = @u AND MaDM = @dm AND Thang = @thang AND Nam = @nam AND MaNS <> @id",
                new SqlParameter("@u", maND),
                new SqlParameter("@dm", maDM),
                new SqlParameter("@thang", thang),
                new SqlParameter("@nam", nam),
                new SqlParameter("@id", maNSBoQua));
            return Convert.ToInt32(kq) > 0;
        }

        public decimal TinhDaChi(int maND, int maDM, int thang, int nam)
        {
            string sql = @"SELECT ISNULL(SUM(SoTien), 0) FROM GiaoDich
                           WHERE MaND = @u AND MaDM = @dm
                             AND MONTH(NgayGD) = @thang AND YEAR(NgayGD) = @nam";
            return Convert.ToDecimal(DatabaseHelper.ExecuteScalar(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@dm", maDM),
                new SqlParameter("@thang", thang),
                new SqlParameter("@nam", nam)));
        }

        // 0 nếu không có ngân sách
        public decimal LayHanMuc(int maND, int maDM, int thang, int nam)
        {
            string sql = @"SELECT ISNULL(SUM(SoTienToiDa), 0) FROM NganSach
                           WHERE MaND = @u AND MaDM = @dm AND Thang = @thang AND Nam = @nam";
            return Convert.ToDecimal(DatabaseHelper.ExecuteScalar(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@dm", maDM),
                new SqlParameter("@thang", thang),
                new SqlParameter("@nam", nam)));
        }
    }
}
