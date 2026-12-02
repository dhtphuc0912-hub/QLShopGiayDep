using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    public class HoaDonBUS
    {
        private HoaDonDAO hdDAO = new HoaDonDAO();
        public bool ThanhToanHoaDon(HoaDonDTO hd, List<CTHoaDonDTO> dsCTHD)
        {
            try
            {
                if (dsCTHD == null || dsCTHD.Count == 0)
                {
                    throw new Exception("Không có sản phẩm nào để thanh toán!");
                }
                return hdDAO.ThanhToanHoaDon(hd, dsCTHD);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<HoaDonDTO> LayDanhSachHoaDonBaoCao(string maNV)
        {
            try
            {
                if (string.IsNullOrEmpty(maNV))
                {
                    return new List<HoaDonDTO>();
                }
                return hdDAO.LayDanhSachHoaDonBaoCao(maNV);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private HoaDonDAO dao = new HoaDonDAO();

        public List<HoaDonDTO> LayDSHoaDon() => dao.LayDSHoaDon();

        public List<HoaDonDTO> TimKiem(DateTime ngay, string tenKH, string maHD)
            => dao.TimKiem(ngay, tenKH, maHD);

        public decimal TinhTongThanhTien(List<HoaDonDTO> list)
            => list.Sum(hd => hd.ThanhTien);
        public HoaDonDTO LayThongTinMotHoaDon(string maHD)
        {
            // hdDAO là biến khai báo ở đầu class HoaDonBUS của Huy
            return hdDAO.LayThongTinMotHoaDon(maHD);
        }
    }

}
