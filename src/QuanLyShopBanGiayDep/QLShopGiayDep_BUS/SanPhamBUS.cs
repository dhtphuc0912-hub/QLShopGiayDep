using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    public class SanPhamBUS
    {
        private SanPhamDAO spDAO = new SanPhamDAO();
        public List<SanPhamDTO> LayDanhSachGiay(string tuKhoa = "")
        {
            return spDAO.LayDanhSachGiay(tuKhoa);
        }
        SanPhamDAO sanPhamDAO = new SanPhamDAO();
        public List<SanPhamDTO> LayDSSanPham()
        {
            return sanPhamDAO.LayDSSanPham();
        }
        public List<SanPhamDTO> TimKiemSanPham(string ten, string maLoai, string maTH, string maSize, string maMau)
        {
            string tenTimKiem = string.IsNullOrWhiteSpace(ten) ? "" : ten.Trim();
            maLoai = maLoai ?? "0";
            maTH = maTH ?? "0";
            maSize = maSize ?? "0";
            maMau = maMau ?? "0";

            return sanPhamDAO.TimKiemSanPham(ten, maLoai, maTH, maSize, maMau);
        }
        public bool ThemSanPham(SanPhamDTO sp)
        {
            return sanPhamDAO.ThemSanPham(sp);
        }
        public bool CapNhatSanPham(SanPhamDTO sp)
        {
            return sanPhamDAO.CapNhatSanPham(sp);
        }
        public bool XoaSanPham(string maSP)
        {
            return sanPhamDAO.XoaSanPham(maSP);
        }
        public string LayMaSanPhamTiepTheo()
        {
            string maxMSP = sanPhamDAO.MaSanPhamLonNhat();
            int iMax = string.IsNullOrWhiteSpace(maxMSP) ? 0 : int.Parse(maxMSP.Substring(2));
            return "SP" + (iMax + 1).ToString("D2");
        }
    }
}
