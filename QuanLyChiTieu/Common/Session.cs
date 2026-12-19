namespace QuanLyChiTieu.Common
{
    public static class Session
    {
        public static int MaND { get; set; }
        public static string TenDangNhap { get; set; }
        public static string HoTen { get; set; }

        public static bool DaDangNhap
        {
            get { return MaND > 0; }
        }

        public static void Clear()
        {
            MaND = 0;
            TenDangNhap = null;
            HoTen = null;
        }
    }
}
