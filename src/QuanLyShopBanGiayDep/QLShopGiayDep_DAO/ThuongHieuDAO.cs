using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DAO
{
    public class ThuongHieuDAO
    {
        public List<ThuongHieuDTO> LayDSThuongHieu()
        {
            List<ThuongHieuDTO> lsThuongHieu = new List<ThuongHieuDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            string strTV = "Select * from ThuongHieu";
            SqlDataReader sdr = DataProvider.TruyVan(strTV, conn);
            while (sdr.Read())
            {
                ThuongHieuDTO thuongHieu = new ThuongHieuDTO();
                thuongHieu.MaTH = sdr["MaTH"].ToString();
                thuongHieu.TenTH = sdr["TenTH"].ToString();
                lsThuongHieu.Add(thuongHieu);
            }
            sdr.Close();
            conn.Close();
            return lsThuongHieu;
        }
    }
}
