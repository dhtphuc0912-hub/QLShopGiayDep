using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLShopGiayDep_DTO;

namespace QLShopGiayDep_DAO
{
    public class KichThuocDAO
    {
        public List<KichThuocDTO> LayDSSize()
        {
            List<KichThuocDTO> lsSize = new List<KichThuocDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            string strTV = "Select * from KichThuoc";
            SqlDataReader sdr = DataProvider.TruyVan(strTV, conn);
            while (sdr.Read())
            {
                KichThuocDTO size = new KichThuocDTO();
                size.MaSize = sdr["MaSize"].ToString();
                size.TenSize = sdr["TenSize"].ToString();
                lsSize.Add(size);
            }
            sdr.Close();
            conn.Close();
            return lsSize;
        }

    }
}
