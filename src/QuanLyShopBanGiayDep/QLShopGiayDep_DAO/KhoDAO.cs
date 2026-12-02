using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DAO
{
    public class KhoDAO
    {
        public List<KhoDTO> LayDSKho()
        {
            List<KhoDTO> ls = new List<KhoDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            string strTV = @"SELECT ct.MaCTSP, ct.MaSP, sp.TenSP, sp.MaTH, sp.MaLoai, ct.MaMau, ct.MaSize, 
                                    m.TenMau, kt.TenSize, th.TenTH, l.TenLoai, ct.SoLuong, ct.GiaBan 
                             FROM CTSanPham ct
                             INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
                             INNER JOIN Mau m ON ct.MaMau = m.MaMau
                             INNER JOIN KichThuoc kt ON ct.MaSize = kt.MaSize
                             INNER JOIN ThuongHieu th ON sp.MaTH = th.MaTH
                             INNER JOIN Loai l ON sp.MaLoai = l.MaLoai
                             WHERE sp.TrangThai = 1
                             ORDER BY ct.SoLuong ASC";
            SqlDataReader sdr = DataProvider.TruyVan(strTV, conn);
            while (sdr.Read())
            {
                KhoDTO k = new KhoDTO();
                k.MaCTSP = sdr["MaCTSP"].ToString();
                k.MaSP = sdr["MaSP"].ToString();
                k.TenSP = sdr["TenSP"].ToString();
                k.TenMau = sdr["TenMau"].ToString();
                k.TenSize = sdr["TenSize"].ToString();
                k.TenTH = sdr["TenTH"].ToString();
                k.TenLoai = sdr["TenLoai"].ToString();
                k.SoLuong = int.Parse(sdr["SoLuong"].ToString());
                k.GiaBan = decimal.Parse(sdr["GiaBan"].ToString());
                k.MaTH = sdr["MaTH"].ToString();
                k.MaLoai = sdr["MaLoai"].ToString();
                k.MaMau = sdr["MaMau"].ToString();
                k.MaSize = sdr["MaSize"].ToString();
                ls.Add(k);
            }
            sdr.Close();
            conn.Close();
            return ls;
        }

        public bool NhapHang(string maCTSP, int soLuongNhap)
        {
            try
            {
                SqlConnection conn = DataProvider.TaoKetNoi();
                string strUpdate = @"UPDATE CTSanPham 
                                 SET SoLuong = SoLuong + @SoLuongNhap 
                                 WHERE MaCTSP = @MaCTSP";
                SqlParameter[] pars = new SqlParameter[]
                {
                new SqlParameter("@MaCTSP",      maCTSP),
                new SqlParameter("@SoLuongNhap", soLuongNhap)
                };
                bool kq = DataProvider.ThucThi(strUpdate, pars, conn);
                conn.Close();
                return kq;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi NhapHang: " + ex.Message);
                return false;
            }
        }
    }
}
