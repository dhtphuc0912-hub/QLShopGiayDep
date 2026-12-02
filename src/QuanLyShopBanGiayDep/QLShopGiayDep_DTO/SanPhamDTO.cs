using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DTO
{
    public class SanPhamDTO
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }
        public string MaTH { get; set; }
        public string MaLoai { get; set; }
        public int TrangThai { get; set; }
        public string TenLoai { get; set; }
        public string TenTH { get; set; }
        public string TenMau { get; set; }
        public string TenSize { get; set; }
        public string MaMau { get; set; }
        public string MaSize { get; set; }
        public decimal GiaBan { get; set; }
        public decimal GiaBanHienThi { get; set; }
    }
}
