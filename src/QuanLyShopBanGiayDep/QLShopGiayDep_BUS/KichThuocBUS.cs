using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;

namespace QLShopGiayDep_BUS
{
    public class KichThuocBUS
    {
        public List<KichThuocDTO> LayDSSize()
        {
            KichThuocDAO kichThuocDAO = new KichThuocDAO();
            List<KichThuocDTO> ls = kichThuocDAO.LayDSSize(); // Lấy dữ liệu thật từ DAO

            // Tạo dòng "Tất cả"
            KichThuocDTO tatCa = new KichThuocDTO();
            tatCa.MaSize = "0";
            tatCa.TenSize = "--- Tất cả ---";

            // Chèn vào vị trí đầu tiên
            ls.Insert(0, tatCa);
            return ls;
        }
    }
}
