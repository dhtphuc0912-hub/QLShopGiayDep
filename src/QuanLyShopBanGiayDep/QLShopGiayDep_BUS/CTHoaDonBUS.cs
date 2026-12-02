using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    public class CTHoaDonBUS
    {
            private CTHoaDonDAO ctDAO = new CTHoaDonDAO();
            public List<CTHoaDonDTO> LayChiTietCuaHoaDon(string maHD)
            {
               
                if (string.IsNullOrEmpty(maHD))
                {
                    return new List<CTHoaDonDTO>();
                }

                return ctDAO.LayChiTietCuaHoaDon(maHD);
            }
    }
}
