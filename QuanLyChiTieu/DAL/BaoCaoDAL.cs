using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu.DAL
{
    // Chỉ đọc dữ liệu. thang = 0 nghĩa là cả năm.
    public class BaoCaoDAL
    {
        public void TongThuChi(int maND, int thang, int nam, out decimal tongThu, out decimal tongChi)
        {
            string sql = @"
                SELECT ISNULL(SUM(CASE WHEN d.Loai = N'Thu' THEN g.SoTien END), 0) AS TongThu,
                       ISNULL(SUM(CASE WHEN d.Loai = N'Chi' THEN g.SoTien END), 0) AS TongChi
                FROM GiaoDich g JOIN DanhMuc d ON d.MaDM = g.MaDM
                WHERE g.MaND = @u AND YEAR(g.NgayGD) = @nam
                  AND (@thang = 0 OR MONTH(g.NgayGD) = @thang)";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@thang", thang),
                new SqlParameter("@nam", nam));

            tongThu = Convert.ToDecimal(dt.Rows[0]["TongThu"]);
            tongChi = Convert.ToDecimal(dt.Rows[0]["TongChi"]);
        }

        // Cột: TenDM, Tong
        public DataTable TongTheoDanhMuc(int maND, int thang, int nam, string loai)
        {
            string sql = @"
                SELECT d.TenDM, SUM(g.SoTien) AS Tong
                FROM GiaoDich g JOIN DanhMuc d ON d.MaDM = g.MaDM
                WHERE g.MaND = @u AND d.Loai = @loai AND YEAR(g.NgayGD) = @nam
                  AND (@thang = 0 OR MONTH(g.NgayGD) = @thang)
                GROUP BY d.TenDM
                ORDER BY Tong DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@loai", loai),
                new SqlParameter("@thang", thang),
                new SqlParameter("@nam", nam));
        }

        public DataTable ChiTheoDanhMuc(int maND, int thang, int nam)
        {
            return TongTheoDanhMuc(maND, thang, nam, "Chi");
        }

        // Cột: Thang, TongThu, TongChi (chỉ các tháng có dữ liệu)
        public DataTable ThuChiTheoThang(int maND, int nam)
        {
            string sql = @"
                SELECT MONTH(g.NgayGD) AS Thang,
                       SUM(CASE WHEN d.Loai = N'Thu' THEN g.SoTien ELSE 0 END) AS TongThu,
                       SUM(CASE WHEN d.Loai = N'Chi' THEN g.SoTien ELSE 0 END) AS TongChi
                FROM GiaoDich g JOIN DanhMuc d ON d.MaDM = g.MaDM
                WHERE g.MaND = @u AND YEAR(g.NgayGD) = @nam
                GROUP BY MONTH(g.NgayGD)";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@u", maND),
                new SqlParameter("@nam", nam));
        }
    }
}
