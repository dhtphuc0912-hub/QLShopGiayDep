using QLShopGiayDep_DAO;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_BUS
{
    public class NhanVienBUS
    {
        private NhanVienDAO dao = new NhanVienDAO();

        public List<NhanVienDTO> LoadDanhSach() => dao.LoadDanhSach();

        public List<NhanVienDTO> TimKiem(string hoTen) => dao.TimKiem(hoTen);

        public NhanVienDTO GetByMa(string maNV) => dao.GetByMa(maNV);

        public DataTable GetDataTable() => dao.GetDataTable();

        public bool ThemNhanVien(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNV) || string.IsNullOrWhiteSpace(nv.HoTen))
                return false;
            return dao.ThemNhanVien(nv);
        }

        public bool SuaNhanVien(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNV))
                return false;
            return dao.SuaNhanVien(nv);
        }

        public bool XoaNhanVien(string maNV) => dao.XoaNhanVien(maNV);

        // Tính lương = LuongCB * TongGioLam
        public decimal TinhLuong(NhanVienDTO nv)
        {
            return nv.LuongCB * (decimal)nv.TongGioLam;
        }
        public bool ResetTongGioLam() => dao.ResetTongGioLam();
    }
}