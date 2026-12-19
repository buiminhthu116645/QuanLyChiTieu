using System;
using System.Data.SqlClient;
using System.Threading;
using System.Windows.Forms;
using QuanLyChiTieu.Common;

namespace QuanLyChiTieu
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Bắt lỗi chưa xử lý: hiện câu báo dễ hiểu thay vì bảng lỗi kỹ thuật
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += XuLyLoi;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                // Hiện form đăng nhập; đóng/hủy thì thoát chương trình
                using (var login = new GUI.frmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                // Chạy form chính cho đến khi nó đóng
                Application.Run(new GUI.frmMain());

                // Còn đăng nhập (đóng bằng nút X hoặc Thoát): thoát hẳn.
                // Đã đăng xuất (Session bị xóa): quay lại form đăng nhập.
                if (Session.DaDangNhap) return;
            }
        }

        private static void XuLyLoi(object sender, ThreadExceptionEventArgs e)
        {
            if (e.Exception is SqlException)
                MessageHelper.Error("Không làm việc được với cơ sở dữ liệu.\n" +
                    "Hãy kiểm tra SQL Server đang chạy, đã chạy script 01_TaoCSDL.sql " +
                    "và chuỗi kết nối trong App.config.\n\nChi tiết: " + e.Exception.Message);
            else
                MessageHelper.Error("Đã xảy ra lỗi: " + e.Exception.Message);
        }
    }
}
