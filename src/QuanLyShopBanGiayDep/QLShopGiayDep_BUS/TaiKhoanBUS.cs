using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    public class TaiKhoanBUS
    {
        TaiKhoanDAO tkDAO = new TaiKhoanDAO();
        public TaiKhoanDTO DangNhap(string tk , string mk)
        {
            return tkDAO.DangNhap(tk , mk);
        }
        public bool DangXuat(string username)
        {
            return tkDAO.DangXuat(username);
        }

        public string LayTenNhanVien(string username)
        {
            return tkDAO.LayTenNhanVien(username);
        }
    }


}
