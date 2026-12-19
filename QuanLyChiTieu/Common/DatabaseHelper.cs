using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyChiTieu.Common
{
    public static class DatabaseHelper
    {
        private static readonly string connStr =
            ConfigurationManager.ConnectionStrings["QLCT"].ConnectionString;

        // SELECT nhiều dòng: trả về một bảng dữ liệu
        public static DataTable ExecuteQuery(string sql, params SqlParameter[] ps)
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        // INSERT / UPDATE / DELETE: trả về số dòng bị ảnh hưởng
        public static int ExecuteNonQuery(string sql, params SqlParameter[] ps)
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Chỉ cần 1 giá trị: COUNT, SUM, hoặc mã vừa thêm
        public static object ExecuteScalar(string sql, params SqlParameter[] ps)
        {
            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
