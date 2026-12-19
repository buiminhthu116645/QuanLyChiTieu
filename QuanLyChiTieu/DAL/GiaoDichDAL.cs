using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.DAL
{
    public class GiaoDichDAL
    {
        // maVi, maDM: null = tất cả. loai: null hoặc rỗng = tất cả, hoặc "Thu"/"Chi".
        // tuKhoa: null hoặc rỗng = không tìm theo ghi chú.
        public DataTable LayDanhSach(int maND, DateTime tuNgay, DateTime denNgay,
                                     int? maVi, int? maDM, string loai, string tuKhoa)
        {
            var sql = new StringBuilder(@"
                SELECT g.MaGD, g.NgayGD, v.TenVi, d.TenDM, d.Loai, g.SoTien, g.GhiChu,
                       g.MaVi, g.MaDM
                FROM GiaoDich g
                JOIN Vi v      ON v.MaVi = g.MaVi
                JOIN DanhMuc d ON d.MaDM = g.MaDM
                WHERE g.MaND = @u AND g.NgayGD >= @tu AND g.NgayGD <= @den");

            var ps = new List<SqlParameter>
            {
                new SqlParameter("@u", maND),
                new SqlParameter("@tu", tuNgay.Date),
                new SqlParameter("@den", denNgay.Date)
            };

            if (maVi.HasValue)
            {
                sql.Append(" AND g.MaVi = @vi");
                ps.Add(new SqlParameter("@vi", maVi.Value));
            }
            if (maDM.HasValue)
            {
                sql.Append(" AND g.MaDM = @dm");
                ps.Add(new SqlParameter("@dm", maDM.Value));
            }
            if (!string.IsNullOrEmpty(loai))
            {
                sql.Append(" AND d.Loai = @loai");
                ps.Add(new SqlParameter("@loai", loai));
            }
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                sql.Append(" AND g.GhiChu LIKE @kw");
                ps.Add(new SqlParameter("@kw", "%" + tuKhoa.Trim() + "%"));
            }

            sql.Append(" ORDER BY g.NgayGD DESC, g.MaGD DESC");
            return DatabaseHelper.ExecuteQuery(sql.ToString(), ps.ToArray());
        }

        public bool Them(GiaoDichDTO g)
        {
            string sql = @"INSERT INTO GiaoDich(MaND, MaVi, MaDM, SoTien, NgayGD, GhiChu)
                           VALUES(@u, @vi, @dm, @tien, @ngay, @ghichu)";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@u", g.MaND),
                new SqlParameter("@vi", g.MaVi),
                new SqlParameter("@dm", g.MaDM),
                new SqlParameter("@tien", g.SoTien),
                new SqlParameter("@ngay", g.NgayGD.Date),
                new SqlParameter("@ghichu", (object)g.GhiChu ?? DBNull.Value)) > 0;
        }

        public bool Sua(GiaoDichDTO g)
        {
            string sql = @"UPDATE GiaoDich
                           SET MaVi = @vi, MaDM = @dm, SoTien = @tien, NgayGD = @ngay, GhiChu = @ghichu
                           WHERE MaGD = @id AND MaND = @u";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@vi", g.MaVi),
                new SqlParameter("@dm", g.MaDM),
                new SqlParameter("@tien", g.SoTien),
                new SqlParameter("@ngay", g.NgayGD.Date),
                new SqlParameter("@ghichu", (object)g.GhiChu ?? DBNull.Value),
                new SqlParameter("@id", g.MaGD),
                new SqlParameter("@u", g.MaND)) > 0;
        }

        public bool Xoa(int maND, int maGD)
        {
            string sql = "DELETE FROM GiaoDich WHERE MaGD = @id AND MaND = @u";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@id", maGD),
                new SqlParameter("@u", maND)) > 0;
        }

        // BLL dùng để kiểm tra ví/danh mục có thuộc về người dùng hay không
        public bool ViThuocNguoiDung(int maND, int maVi)
        {
            object kq = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Vi WHERE MaVi = @id AND MaND = @u",
                new SqlParameter("@id", maVi), new SqlParameter("@u", maND));
            return Convert.ToInt32(kq) > 0;
        }

        public bool DanhMucThuocNguoiDung(int maND, int maDM)
        {
            object kq = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM DanhMuc WHERE MaDM = @id AND MaND = @u",
                new SqlParameter("@id", maDM), new SqlParameter("@u", maND));
            return Convert.ToInt32(kq) > 0;
        }
    }
}
