using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    public class CTSanPhamBUS
    {
        CTSanPhamDAO ctDAO = new CTSanPhamDAO();

        public List<CTSanPhamDTO> LayChiTietCuaGiay(string maSP)
        {
            return ctDAO.LayChiTietCuaGiay(maSP);
        }
    }
}
