using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DAO
{
    public class KhuyenMaiDAO
    {
        public List<KhuyenMaiDTO> LayDanhSachKhuyenMaiHopLe()
        {
            List<KhuyenMaiDTO> list = new List<KhuyenMaiDTO>();
            using (SqlConnection conn = DataProvider.TaoKetNoi())
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                // GETDATE() dùng để kiểm tra ngày hiện tại có nằm trong khoảng hiệu lực không
                string query = "SELECT * FROM KhuyenMai WHERE NgayBatDau <= GETDATE() AND NgayKetThuc >= GETDATE()";

                using (SqlDataReader sdr = DataProvider.TruyVan(query, conn))
                {
                    while (sdr.Read())
                    {
                        KhuyenMaiDTO km = new KhuyenMaiDTO();
                        km.MaKM = sdr["MaKM"].ToString();
                        km.TenKM = sdr["TenKM"].ToString();
                        km.PhanTramGiam = Convert.ToDouble(sdr["PhanTramGiam"]);
                        km.NgayBatDau = Convert.ToDateTime(sdr["NgayBatDau"]);
                        km.NgayKetThuc = Convert.ToDateTime(sdr["NgayKetThuc"]);
                        km.DonHangToiThieu = Convert.ToDecimal(sdr["DonHangToiThieu"]);
                        list.Add(km);
                    }
                }
            }
            return list;
        }
        public List<KhuyenMaiDTO> LayDSKhuyenMai()
        {
            var list = new List<KhuyenMaiDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            string sql = "SELECT MaKM, TenKM, PhanTramGiam, NgayBatDau, NgayKetThuc, DonHangToiThieu FROM KhuyenMai";
            SqlDataReader dr = DataProvider.TruyVan(sql, conn);
            while (dr.Read())
            {
                KhuyenMaiDTO a = new KhuyenMaiDTO();
                a.MaKM = dr["MaKM"].ToString();
                a.TenKM = dr["TenKM"].ToString();
                a.PhanTramGiam = Convert.ToDouble(dr["PhanTramGiam"]);
                a.NgayBatDau = Convert.ToDateTime(dr["NgayBatDau"]);
                a.NgayKetThuc = Convert.ToDateTime(dr["NgayKetThuc"]);
                a.DonHangToiThieu = Convert.ToDecimal(dr["DonHangToiThieu"]);
                list.Add(a);
            }
            conn.Close();
            return list;
        }

        public List<KhuyenMaiDTO> TimKiem(string tenKM)
        {
            var list = new List<KhuyenMaiDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            string sql = "SELECT * FROM KhuyenMai WHERE TenKM LIKE @TenKM";
            SqlParameter[] pars = { new SqlParameter("@TenKM", "%" + tenKM + "%") };
            SqlDataReader dr = DataProvider.TruyVan(sql, pars, conn);
            while (dr.Read())
            {
                KhuyenMaiDTO a = new KhuyenMaiDTO();
                a.MaKM = dr["MaKM"].ToString();
                a.TenKM = dr["TenKM"].ToString();
                a.PhanTramGiam = Convert.ToDouble(dr["PhanTramGiam"]);
                a.NgayBatDau = Convert.ToDateTime(dr["NgayBatDau"]);
                a.NgayKetThuc = Convert.ToDateTime(dr["NgayKetThuc"]);
                a.DonHangToiThieu = Convert.ToDecimal(dr["DonHangToiThieu"]);
                list.Add(a);
            }
            conn.Close();
            return list;
        }

        public bool Them(KhuyenMaiDTO km)
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            string sql = @"INSERT INTO KhuyenMai(MaKM, TenKM, PhanTramGiam, NgayBatDau, NgayKetThuc, DonHangToiThieu)
                           VALUES(@MaKM, @TenKM, @PhanTramGiam, @NgayBatDau, @NgayKetThuc, @DonHangToiThieu)";
            SqlParameter[] pars = BuildParams(km);
            bool result = DataProvider.ThucThi(sql, pars, conn);
            conn.Close();
            return result;
        }

        public bool Sua(KhuyenMaiDTO km)
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            string sql = @"UPDATE KhuyenMai SET TenKM=@TenKM, PhanTramGiam=@PhanTramGiam,
                           NgayBatDau=@NgayBatDau, NgayKetThuc=@NgayKetThuc,
                           DonHangToiThieu=@DonHangToiThieu WHERE MaKM=@MaKM";
            SqlParameter[] pars = BuildParams(km);
            bool result = DataProvider.ThucThi(sql, pars, conn);
            conn.Close();
            return result;
        }

        public bool Xoa(string maKM)
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            string sql = "DELETE FROM KhuyenMai WHERE MaKM = @MaKM";
            SqlParameter[] pars = { new SqlParameter("@MaKM", maKM) };
            bool result = DataProvider.ThucThi(sql, pars, conn);
            conn.Close();
            return result;
        }

        private SqlParameter[] BuildParams(KhuyenMaiDTO km)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@MaKM",            km.MaKM),
                new SqlParameter("@TenKM",           km.TenKM),
                new SqlParameter("@PhanTramGiam",    km.PhanTramGiam),
                new SqlParameter("@NgayBatDau",      km.NgayBatDau),
                new SqlParameter("@NgayKetThuc",     km.NgayKetThuc),
                new SqlParameter("@DonHangToiThieu", km.DonHangToiThieu)
            };
        }
        public bool KiemTraMaTonTai(string maKM)
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            string sql = "SELECT COUNT(*) FROM KhuyenMai WHERE MaKM = @MaKM";
            SqlParameter[] pars = { new SqlParameter("@MaKM", maKM) };
            SqlDataReader dr = DataProvider.TruyVan(sql, pars, conn);
            bool tonTai = false;
            if (dr.Read())
                tonTai = Convert.ToInt32(dr[0]) > 0;
            conn.Close();
            return tonTai;
        }
    }
}
