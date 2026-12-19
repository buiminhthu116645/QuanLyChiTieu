using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QuanLyChiTieu.Common
{
    public static class ExportHelper
    {
        public static bool XuatCsv(DataGridView dgv, string tenFileGoiY)
        {
            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageHelper.Warning("Không có dữ liệu để xuất.");
                return false;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "File CSV (*.csv)|*.csv";
                dlg.FileName = tenFileGoiY + "_" + DateTime.Now.ToString("yyyyMMdd");
                if (dlg.ShowDialog() != DialogResult.OK) return false;

                try
                {
                    var sb = new StringBuilder();

                    // Dùng dấu phân cách của Windows (máy vùng Việt Nam là ';') để Excel tự tách cột
                    string phanCach = CultureInfo.CurrentCulture.TextInfo.ListSeparator;

                    // Tiêu đề: chỉ cột đang hiển thị
                    var cot = new System.Collections.Generic.List<DataGridViewColumn>();
                    foreach (DataGridViewColumn c in dgv.Columns)
                        if (c.Visible) cot.Add(c);

                    var tieuDe = new System.Collections.Generic.List<string>();
                    foreach (var c in cot) tieuDe.Add(Escape(c.HeaderText));
                    sb.AppendLine(string.Join(phanCach, tieuDe));

                    // Dữ liệu
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;
                        var o = new System.Collections.Generic.List<string>();
                        foreach (var c in cot)
                        {
                            object v = row.Cells[c.Index].Value;
                            string chu = v == null || v == DBNull.Value ? "" : v.ToString();
                            if (v is DateTime) chu = FormatHelper.Ngay((DateTime)v);
                            o.Add(Escape(chu));
                        }
                        sb.AppendLine(string.Join(phanCach, o));
                    }

                    File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageHelper.Info("Đã xuất file:\n" + dlg.FileName);
                    return true;
                }
                catch (IOException)
                {
                    MessageHelper.Error("Không ghi được file. Hãy đóng file nếu đang mở rồi thử lại.");
                    return false;
                }
                catch (UnauthorizedAccessException)
                {
                    MessageHelper.Error("Không có quyền ghi vào thư mục này. Hãy chọn thư mục khác.");
                    return false;
                }
            }
        }

        // Bao giá trị trong "..." nếu có dấu phẩy, dấu ngoặc kép hoặc xuống dòng
        private static string Escape(string s)
        {
            if (s.IndexOfAny(new[] { ',', ';', '"', '\n', '\r' }) >= 0)
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}
