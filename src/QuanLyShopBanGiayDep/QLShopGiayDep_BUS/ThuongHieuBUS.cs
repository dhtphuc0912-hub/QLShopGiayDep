using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    public class ThuongHieuBUS
    {
        public List<ThuongHieuDTO> LayDSThuongHieu()
        {
            ThuongHieuDAO thuongHieuDAO = new ThuongHieuDAO();
            List<ThuongHieuDTO> ls = thuongHieuDAO.LayDSThuongHieu(); // Lấy dữ liệu thật từ DAO

            // Tạo dòng "Tất cả"
            ThuongHieuDTO tatCa = new ThuongHieuDTO();
            tatCa.MaTH = "0";
            tatCa.TenTH = "--- Tất cả ---";

            // Chèn vào vị trí đầu tiên
            ls.Insert(0, tatCa);
            return ls;
        }
    }
}
