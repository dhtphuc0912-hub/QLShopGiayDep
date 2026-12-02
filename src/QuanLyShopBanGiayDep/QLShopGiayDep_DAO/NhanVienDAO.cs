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
    public class NhanVienDAO
    {
        // ========== LOAD DANH SÁCH ==========
        public List<NhanVienDTO> LoadDanhSach()
        {
            var list = new List<NhanVienDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            
            string sql = "SELECT nhanvien.MaNV, HoTen, DiaChi, SDT, LuongCB, TongGioLam FROM NhanVien,taikhoan where nhanvien.MaNV=taikhoan.MaNV and trangthai=1";
            SqlDataReader dr = DataProvider.TruyVan(sql, conn);
            while (dr.Read())
            {
                NhanVienDTO a = new NhanVienDTO();
                a.MaNV = dr["MaNV"].ToString();
                a.HoTen = dr["HoTen"].ToString();
                a.DiaChi = dr["DiaChi"].ToString();
                a.SDT = dr["SDT"].ToString();
                a.LuongCB = Convert.ToDecimal(dr["LuongCB"]);
                a.TongGioLam = Convert.ToDouble(dr["TongGioLam"]); 
                list.Add(a);
            }
            conn.Close();
            return list;
        }

        // ========== TÌM KIẾM THEO TÊN ==========
        public List<NhanVienDTO> TimKiem(string hoTen)
        {
            var list = new List<NhanVienDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            
            string sql = "SELECT MaNV, HoTen, DiaChi, SDT, LuongCB, TongGioLam FROM NhanVien WHERE HoTen LIKE @HoTen";
            SqlParameter[] pars = { new SqlParameter("@HoTen", "%" + hoTen + "%") };
            SqlDataReader dr = DataProvider.TruyVan(sql, pars, conn);
            while (dr.Read())
            {
                NhanVienDTO a = new NhanVienDTO();
                a.MaNV = dr["MaNV"].ToString();
                a.HoTen = dr["HoTen"].ToString();
                a.DiaChi = dr["DiaChi"].ToString();
                a.SDT = dr["SDT"].ToString();
                a.LuongCB = Convert.ToDecimal(dr["LuongCB"]);
                a.TongGioLam = Convert.ToDouble(dr["TongGioLam"]);
                list.Add(a);
            }
            conn.Close();
            return list;
        }

        // ========== LẤY THEO MÃ NV ==========
        public NhanVienDTO GetByMa(string maNV)
        {
            NhanVienDTO a = null;
            SqlConnection conn = DataProvider.TaoKetNoi();
            
            string sql = "SELECT MaNV, HoTen, DiaChi, SDT, LuongCB, TongGioLam FROM NhanVien WHERE MaNV = @MaNV";
            SqlParameter[] pars = { new SqlParameter("@MaNV", maNV) };
            SqlDataReader dr = DataProvider.TruyVan(sql, pars, conn);
            if (dr.Read())
            {
                a = new NhanVienDTO();
                a.MaNV = dr["MaNV"].ToString();
                a.HoTen = dr["HoTen"].ToString();
                a.DiaChi = dr["DiaChi"].ToString();
                a.SDT = dr["SDT"].ToString();
                a.LuongCB = Convert.ToDecimal(dr["LuongCB"]);
                a.TongGioLam = Convert.ToDouble(dr["TongGioLam"]);
            }
            conn.Close();
            return a;
        }

        // ========== THÊM ==========
        public bool ThemNhanVien(NhanVienDTO nv)
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            
            string sql = "INSERT INTO NhanVien(MaNV, HoTen, DiaChi, SDT, LuongCB, TongGioLam) VALUES(@MaNV, @HoTen, @DiaChi, @SDT, @LuongCB, @TongGioLam)";
            SqlParameter[] pars = {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@DiaChi", nv.DiaChi),
                new SqlParameter("@SDT", nv.SDT),
                new SqlParameter("@LuongCB", nv.LuongCB),
                new SqlParameter("@TongGioLam", nv.TongGioLam)
            };
            bool result = DataProvider.ThucThi(sql, pars, conn);
            conn.Close();
            return result;
        }

        // ========== SỬA ==========
        public bool SuaNhanVien(NhanVienDTO nv)
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            
            string sql = "UPDATE NhanVien SET HoTen=@HoTen, DiaChi=@DiaChi, SDT=@SDT, LuongCB=@LuongCB, TongGioLam=@TongGioLam WHERE MaNV=@MaNV";
            SqlParameter[] pars = {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@DiaChi", nv.DiaChi),
                new SqlParameter("@SDT", nv.SDT),
                new SqlParameter("@LuongCB", nv.LuongCB),
                new SqlParameter("@TongGioLam", nv.TongGioLam)
            };
            bool result = DataProvider.ThucThi(sql, pars, conn);
            conn.Close();
            return result;
        }

        // ========== XÓA ==========
        public bool XoaNhanVien(string maNV)
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            
            string sql = "update taikhoan set trangthai=0 WHERE MaNV = @MaNV";
            SqlParameter[] pars = { new SqlParameter("@MaNV", maNV) };
            bool result = DataProvider.ThucThi(sql, pars, conn);
            conn.Close();
            return result;
        }

        // ========== DATATABLE CHO BÁO CÁO ==========
        public DataTable GetDataTable()
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            
            string sql = "SELECT MaNV, HoTen, LuongCB, TongGioLam, (LuongCB * TongGioLam) AS TongLuong FROM NhanVien";
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            da.Fill(dt);
            conn.Close();
            return dt;
        }
        public bool ResetTongGioLam()
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            string sql = "UPDATE NhanVien SET TongGioLam = 0";
            bool result = DataProvider.ThucThi(sql, conn);
            conn.Close();
            return result;
        }
    }
}