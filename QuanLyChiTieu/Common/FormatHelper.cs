using System;
using System.Globalization;

namespace QuanLyChiTieu.Common
{
    public static class FormatHelper
    {
        // 1500000 -> "1.500.000 đ"
        public static string Tien(decimal soTien)
        {
            return soTien.ToString("N0", new CultureInfo("vi-VN")) + " đ";
        }

        // -> "08/12/2026"
        public static string Ngay(DateTime d)
        {
            return d.ToString("dd/MM/yyyy");
        }
    }
}
