using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    public class KhuyenMaiBUS
    {
        KhuyenMaiDAO kmDAO = new KhuyenMaiDAO();
        public List<KhuyenMaiDTO> LayDanhSachKhuyenMaiHopLe()
        {
            return kmDAO.LayDanhSachKhuyenMaiHopLe();
        }
        private KhuyenMaiDAO dao = new KhuyenMaiDAO();

        public List<KhuyenMaiDTO> LayDSKhuyenMai() => dao.LayDSKhuyenMai();

        public List<KhuyenMaiDTO> TimKiem(string tenKM) => dao.TimKiem(tenKM);

        public bool Them(KhuyenMaiDTO km)
        {
            if (string.IsNullOrWhiteSpace(km.MaKM) || string.IsNullOrWhiteSpace(km.TenKM))
                return false;
            if (km.NgayKetThuc < km.NgayBatDau)
                return false;
            return dao.Them(km);
        }

        public bool Sua(KhuyenMaiDTO km)
        {
            if (string.IsNullOrWhiteSpace(km.MaKM))
                return false;
            if (km.NgayKetThuc < km.NgayBatDau)
                return false;
            return dao.Sua(km);
        }

        public bool Xoa(string maKM) => dao.Xoa(maKM);
        public bool KiemTraMaTonTai(string maKM) => dao.KiemTraMaTonTai(maKM);
    }
}
