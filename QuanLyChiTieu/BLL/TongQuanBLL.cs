using System;
using System.Data;
using QuanLyChiTieu.Common;
using QuanLyChiTieu.DAL;

namespace QuanLyChiTieu.BLL
{
    public class TongQuanBLL
    {
        private TongQuanDAL dal = new TongQuanDAL();

        public decimal TongSoDu()
        {
            return dal.TongSoDu(Session.MaND);
        }

        public void ThuChiThang(int thang, int nam, out decimal tongThu, out decimal tongChi)
        {
            DataTable dt = dal.ThuChiThang(Session.MaND, thang, nam);
            tongThu = Convert.ToDecimal(dt.Rows[0]["TongThu"]);
            tongChi = Convert.ToDecimal(dt.Rows[0]["TongChi"]);
        }

        public DataTable GiaoDichGanDay(int soDong)
        {
            return dal.GiaoDichGanDay(Session.MaND, soDong);
        }
    }
}
