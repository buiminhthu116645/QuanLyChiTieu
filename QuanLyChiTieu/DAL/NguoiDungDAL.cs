using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DTO;

namespace QuanLyChiTieu.DAL
{
    public class NguoiDungDAL
    {
        public NguoiDungDTO LayTheoTenDangNhap(string tenDN)
        {
            string sql = @"SELECT MaND, TenDangNhap, MatKhauHash, HoTen, Email
                           FROM NguoiDung WHERE TenDangNhap = @ten";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@ten", tenDN));
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new NguoiDungDTO
            {
                MaND = Convert.ToInt32(r["MaND"]),
                TenDangNhap = r["TenDangNhap"].ToString(),
                MatKhauHash = r["MatKhauHash"].ToString(),
                HoTen = r["HoTen"].ToString(),
                Email = r["Email"] == DBNull.Value ? null : r["Email"].ToString()
            };
        }

        public bool TonTaiTenDangNhap(string tenDN)
        {
            object kq = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM NguoiDung WHERE TenDangNhap = @ten",
                new SqlParameter("@ten", tenDN));
            return Convert.ToInt32(kq) > 0;
        }

        // Trả về MaND vừa thêm
        public int Them(NguoiDungDTO nd)
        {
            string sql = @"INSERT INTO NguoiDung(TenDangNhap, MatKhauHash, HoTen, Email)
                           VALUES(@ten, @hash, @hoten, @email);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";
            object kq = DatabaseHelper.ExecuteScalar(sql,
                new SqlParameter("@ten", nd.TenDangNhap),
                new SqlParameter("@hash", nd.MatKhauHash),
                new SqlParameter("@hoten", nd.HoTen),
                new SqlParameter("@email", (object)nd.Email ?? DBNull.Value));
            return Convert.ToInt32(kq);
        }

        public bool CapNhatMatKhau(int maND, string hashMoi)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE NguoiDung SET MatKhauHash = @hash WHERE MaND = @id",
                new SqlParameter("@hash", hashMoi),
                new SqlParameter("@id", maND)) > 0;
        }
    }
}
