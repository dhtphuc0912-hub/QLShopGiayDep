using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    namespace QLShopGiayDep_BUS
    {
        public class KhoBUS
        {
            KhoDAO khoDAO = new KhoDAO();

            public List<KhoDTO> LayDSKho()
            {
                return khoDAO.LayDSKho();
            }

            public bool NhapHang(string maCTSP, int soLuongNhap)
            {
                if (soLuongNhap <= 0)
                {
                    return false;
                }
                return khoDAO.NhapHang(maCTSP, soLuongNhap);
            }
        }
    }
}
