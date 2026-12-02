using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;

namespace QLShopGiayDep_BUS
{
    public class MauBUS
    {
        MauDAO mauDAO = new MauDAO();
        public List<MauDTO> LayDSMau()
        {
            List<MauDTO> ls = mauDAO.LayDSMau(); // Lấy dữ liệu thật từ DAO

            // Tạo dòng "Tất cả"
            MauDTO tatCa = new MauDTO();
            tatCa.MaMau = "0";
            tatCa.TenMau = "--- Tất cả ---";

            // Chèn vào vị trí đầu tiên
            ls.Insert(0, tatCa);
            return ls;
        }
    }
}