using System;
using System.Data;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DAL;

namespace QuanLyChiTieu.BLL
{
    public class BaoCaoBLL
    {
        private BaoCaoDAL dal = new BaoCaoDAL();

        private bool ThangHopLe(int thang)
        {
            return thang >= 0 && thang <= 12;    // 0 = cả năm
        }

        public void TongThuChi(int thang, int nam, out decimal tongThu, out decimal tongChi)
        {
            tongThu = 0;
            tongChi = 0;
            if (!ThangHopLe(thang)) return;
            dal.TongThuChi(Session.MaND, thang, nam, out tongThu, out tongChi);
        }

        // Cột: TenDM, Tong
        public DataTable ChiTheoDanhMuc(int thang, int nam)
        {
            if (!ThangHopLe(thang)) return new DataTable();
            return dal.ChiTheoDanhMuc(Session.MaND, thang, nam);
        }

        // Luôn trả đủ 12 dòng: Thang, TongThu, TongChi
        public DataTable ThuChiTheoThang(int nam)
        {
            DataTable duLieu = dal.ThuChiTheoThang(Session.MaND, nam);

            var kq = new DataTable();
            kq.Columns.Add("Thang", typeof(int));
            kq.Columns.Add("TongThu", typeof(decimal));
            kq.Columns.Add("TongChi", typeof(decimal));

            for (int t = 1; t <= 12; t++)
            {
                decimal thu = 0, chi = 0;
                foreach (DataRow r in duLieu.Rows)
                {
                    if (Convert.ToInt32(r["Thang"]) == t)
                    {
                        thu = Convert.ToDecimal(r["TongThu"]);
                        chi = Convert.ToDecimal(r["TongChi"]);
                    }
                }
                kq.Rows.Add(t, thu, chi);
            }
            return kq;
        }

        // Cột: TenDM, Tong, PhanTram
        public DataTable ChiTietTheoDanhMuc(int thang, int nam, string loai)
        {
            var kq = new DataTable();
            kq.Columns.Add("TenDM", typeof(string));
            kq.Columns.Add("Tong", typeof(decimal));
            kq.Columns.Add("PhanTram", typeof(decimal));
            if (!ThangHopLe(thang)) return kq;

            DataTable duLieu = dal.TongTheoDanhMuc(Session.MaND, thang, nam, loai);

            decimal tongCong = 0;
            foreach (DataRow r in duLieu.Rows) tongCong += Convert.ToDecimal(r["Tong"]);

            foreach (DataRow r in duLieu.Rows)
            {
                decimal tong = Convert.ToDecimal(r["Tong"]);
                decimal phanTram = tongCong == 0 ? 0 : Math.Round(tong / tongCong * 100, 1);
                kq.Rows.Add(r["TenDM"].ToString(), tong, phanTram);
            }
            return kq;
        }
    }
}
