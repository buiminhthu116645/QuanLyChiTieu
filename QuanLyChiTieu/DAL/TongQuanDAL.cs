using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.DAL
{
    public class TongQuanDAL
    {
        // Tổng số dư ban đầu các ví + tổng thu - tổng chi
        public decimal TongSoDu(int maND)
        {
            string sql = @"
                SELECT ISNULL((SELECT SUM(SoDuBanDau) FROM Vi WHERE MaND = @u), 0)
                     + ISNULL((SELECT SUM(CASE WHEN d.Loai = N'Thu' THEN g.SoTien ELSE -g.SoTien END)
                               FROM GiaoDich g JOIN DanhMuc d ON d.MaDM = g.MaDM
                               WHERE g.MaND = @u), 0)";
            return Convert.ToDecimal(DatabaseHelper.ExecuteScalar(sql, new SqlParameter("@u", maND)));
        }

        public DataTable ThuChiThang(int maND, int thang, int nam)
        {
            string sql = @"
                SELECT ISNULL(SUM(CASE WHEN d.Loai = N'Thu' THEN g.SoTien END), 0) AS TongThu,
                       ISNULL(SUM(CASE WHEN d.Loai = N'Chi' THEN g.SoTien END), 0) AS TongChi
                FROM GiaoDich g JOIN DanhMuc d ON d.MaDM = g.MaDM
                WHERE g.MaND = @u AND MONTH(g.NgayGD) = @thang AND YEAR(g.NgayGD) = @nam";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@thang", thang),
                new SqlParameter("@nam", nam));
        }

        public DataTable GiaoDichGanDay(int maND, int soDong)
        {
            string sql = @"
                SELECT TOP (@n) g.NgayGD, d.TenDM, v.TenVi, d.Loai, g.SoTien
                FROM GiaoDich g
                JOIN DanhMuc d ON d.MaDM = g.MaDM
                JOIN Vi v ON v.MaVi = g.MaVi
                WHERE g.MaND = @u
                ORDER BY g.NgayGD DESC, g.MaGD DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@n", soDong),
                new SqlParameter("@u", maND));
        }
    }
}
