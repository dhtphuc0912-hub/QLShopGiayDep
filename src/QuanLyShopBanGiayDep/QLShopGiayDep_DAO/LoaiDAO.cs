using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DAO
{
    namespace QLShopGiayDep_DAO
    {
        public class LoaiDAO
        {
            public List<LoaiDTO> LayDSLoai()
            {
                List<LoaiDTO> lsLoai = new List<LoaiDTO>();
                SqlConnection conn = DataProvider.TaoKetNoi();
                string strTV = "Select * from Loai where TrangThai=1";
                SqlDataReader sdr = DataProvider.TruyVan(strTV, conn);
                while (sdr.Read())
                {
                    LoaiDTO loai = new LoaiDTO();
                    loai.MaLoai = sdr["MaLoai"].ToString();
                    loai.TenLoai = sdr["TenLoai"].ToString();
                    lsLoai.Add(loai);
                }
                sdr.Close();
                conn.Close();
                return lsLoai;
            }
            public bool ThemLoai(LoaiDTO loai)
            {
                SqlConnection conn = DataProvider.TaoKetNoi();
                string strLenh = "Insert into Loai (MaLoai, TenLoai,TrangThai) values (@MaLoai, @TenLoai,@TrangThai)";
                SqlParameter[] pars = new SqlParameter[]
                {
                new SqlParameter("@MaLoai", loai.MaLoai),
                new SqlParameter("@TenLoai", loai.TenLoai),
                new SqlParameter("@TrangThai", 1)
                };
                bool kq = DataProvider.ThucThi(strLenh, pars, conn);
                conn.Close();
                return kq;
            }
            public bool XoaLoai(LoaiDTO loai)
            {
                SqlConnection conn = DataProvider.TaoKetNoi();
                string strLenh = "Update Loai set TrangThai = 0 where MaLoai = @MaLoai";
                SqlParameter[] pars = new SqlParameter[]
                {
                new SqlParameter("@MaLoai", loai.MaLoai)
                };
                bool kq = DataProvider.ThucThi(strLenh, pars, conn);
                conn.Close();
                return kq;
            }
            public bool CapNhatLoai(LoaiDTO loai)
            {
                SqlConnection conn = DataProvider.TaoKetNoi();
                string strLenh = "Update Loai set TenLoai = @TenLoai where MaLoai = @MaLoai";
                SqlParameter[] pars = new SqlParameter[]
                {
                new SqlParameter("@MaLoai", loai.MaLoai),
                new SqlParameter("@TenLoai", loai.TenLoai)
                };
                bool kq = DataProvider.ThucThi(strLenh, pars, conn);
                conn.Close();
                return kq;
            }
        }
    }

}
