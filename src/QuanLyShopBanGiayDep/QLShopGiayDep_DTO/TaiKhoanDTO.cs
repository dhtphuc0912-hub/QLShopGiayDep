using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DTO
{
    public class TaiKhoanDTO
    {
        public string MaNV { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string Quyen { get; set; }
        public DateTime? GioVaoLam { get; set; }
        public DateTime? GioKetThuc { get; set; }
        public bool TrangThai { get; set; }
    }
}
