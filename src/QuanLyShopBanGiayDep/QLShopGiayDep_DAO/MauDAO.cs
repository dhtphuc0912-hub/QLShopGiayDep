using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLShopGiayDep_DTO;

namespace QLShopGiayDep_DAO
{
    public class MauDAO
    {
        public List<MauDTO> LayDSMau()
        {
            List<MauDTO> lsMau = new List<MauDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            string strTV = "SELECT * FROM Mau";
            SqlDataReader sdr = DataProvider.TruyVan(strTV, conn);
            while (sdr.Read())
            {
                MauDTO mau = new MauDTO();
                mau.MaMau = sdr["MaMau"].ToString();
                mau.TenMau = sdr["TenMau"].ToString();
                lsMau.Add(mau);
            }
            sdr.Close();
            conn.Close();
            return lsMau;
        }
        
    }
}
