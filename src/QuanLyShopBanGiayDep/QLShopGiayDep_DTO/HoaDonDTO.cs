using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DTO
{
    public class HoaDonDTO
    {
        public string MaHD { get; set; }
        public DateTime NgayBan { get; set; }
        public string MaNV { get; set; }
        public string MaKH { get; set; }
        public string MaKM { get; set; } // Có thể Null nếu không xài mã
        public decimal ThanhTien { get; set; }
        public decimal TienGiam { get; set; }
        public string HinhThucThanhToan { get; set; }
    }
}
