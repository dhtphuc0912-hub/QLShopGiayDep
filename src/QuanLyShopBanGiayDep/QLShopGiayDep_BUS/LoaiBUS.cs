using QLShopGiayDep_DAO.QLShopGiayDep_DAO;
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
        public class LoaiBUS
        {
            public List<LoaiDTO> LayDSLoai()
            {
                LoaiDAO loaiDAO = new LoaiDAO();
                List<LoaiDTO> ls = loaiDAO.LayDSLoai(); // Lấy dữ liệu thật từ DAO

                // Tạo dòng "Tất cả"
                LoaiDTO tatCa = new LoaiDTO();
                tatCa.MaLoai = "0";
                tatCa.TenLoai = "--- Tất cả ---";

                // Chèn vào vị trí đầu tiên
                ls.Insert(0, tatCa);
                return ls;
            }
            public bool ThemLoai(LoaiDTO loai)
            {
                LoaiDAO loaiDAO = new LoaiDAO();
                return loaiDAO.ThemLoai(loai);
            }
            public bool XoaLoai(LoaiDTO loai)
            {
                LoaiDAO loaiDAO = new LoaiDAO();
                return loaiDAO.XoaLoai(loai);
            }
            public bool CapNhatLoai(LoaiDTO loai)
            {
                LoaiDAO loaiDAO = new LoaiDAO();
                return loaiDAO.CapNhatLoai(loai);
            }
        }
    }

}
