using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    using QLShopGiayDep_DAO;
    using QLShopGiayDep_DAO.QLShopGiayDep_DAO;
    using QLShopGiayDep_DTO;
    using System;

    namespace QLShopGiayDep_BUS
    {
        public class KhachHangBUS
        {
            KhachHangDAO khDAO = new KhachHangDAO();

            public KhachHangDTO TimKhachHangTheoSDT(string sdt)
            {
                
                if (string.IsNullOrWhiteSpace(sdt)) return null;
                return khDAO.TimKhachHangTheoSDT(sdt);
            }

            public bool ThemKhachHang(KhachHangDTO kh)
            {
                if (string.IsNullOrWhiteSpace(kh.MaKH) || string.IsNullOrWhiteSpace(kh.HoTen))
                    throw new Exception("Vui lòng nhập đầy đủ Mã và Tên khách hàng!");

                return khDAO.ThemKhachHang(kh);
            }
        }
    }
}
