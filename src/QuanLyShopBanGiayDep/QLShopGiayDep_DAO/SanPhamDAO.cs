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
    public class SanPhamDAO
    {
        public List<SanPhamDTO> LayDanhSachGiay(string tuKhoa = "")
        {
            List<SanPhamDTO> lsResult = new List<SanPhamDTO>();
            try
            {
                SqlConnection conn = DataProvider.TaoKetNoi();
              

                // Lấy sản phẩm kèm theo Giá bán nhỏ nhất từ bảng ChiTietSanPham
                string query = @"
                    SELECT sp.*, 
                           ISNULL((SELECT TOP 1 GiaBan FROM CTSanPham ct WHERE ct.MaSP = sp.MaSP ORDER BY GiaBan ASC), 0) AS GiaBanHienThi
                    FROM SanPham sp 
                    WHERE sp.TrangThai = 1 AND (SELECT ISNULL(SUM(SoLuong), 0) FROM CTSanPham WHERE MaSP = sp.MaSP) > 0";


                SqlParameter[] pars = null;

                // Nếu có tìm kiếm thì thêm điều kiện
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    query += " AND (sp.TenSP LIKE @tuKhoa OR sp.MaSP LIKE @tuKhoa)";
                    pars = new SqlParameter[1];
                    pars[0] = new SqlParameter("@tuKhoa", "%" + tuKhoa + "%");
                }

                SqlDataReader sdr;
                if (pars != null)
                {
                    sdr = DataProvider.TruyVan(query, pars, conn);
                }
                else
                {
                    sdr = DataProvider.TruyVan(query, conn);
                }

                // Đổ dữ liệu vào List
                while (sdr.Read())
                {
                    SanPhamDTO s = new SanPhamDTO();
                    s.MaSP = sdr["MaSP"].ToString();
                    s.TenSP = sdr["TenSP"].ToString();

                    // Check DBNull phòng hờ các cột bị bỏ trống trong CSDL
                    s.MoTa = sdr["MoTa"] != DBNull.Value ? sdr["MoTa"].ToString() : "";
                    s.HinhAnh = sdr["HinhAnh"] != DBNull.Value ? sdr["HinhAnh"].ToString() : "";
                    s.MaTH = sdr["MaTH"] != DBNull.Value ? sdr["MaTH"].ToString() : "";
                    s.MaLoai = sdr["MaLoai"] != DBNull.Value ? sdr["MaLoai"].ToString() : "";
                    s.TrangThai = int.Parse(sdr["TrangThai"].ToString());

                    // Lấy giá bán hiển thị từ subquery
                    s.GiaBanHienThi = decimal.Parse(sdr["GiaBanHienThi"].ToString());

                    lsResult.Add(s);
                }

                sdr.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi load sản phẩm: " + ex.Message);
            }
            return lsResult;
        }
        public List<SanPhamDTO> LayDSSanPham()
        {
            List<SanPhamDTO> lsSanPham = new List<SanPhamDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();

            // Dùng JOIN để lấy Tên Màu, Tên Size và Giá từ các bảng liên quan
            string strTV = @"SELECT sp.MaSP, sp.TenSP, sp.HinhAnh, sp.MoTa, sp.MaLoai, sp.MaTH, 
                            l.TenLoai, th.TenTH, m.TenMau, kt.TenSize, ct.GiaBan, ct.MaMau, ct.MaSize
                     FROM SanPham sp
                     INNER JOIN CTSanPham ct ON sp.MaSP = ct.MaSP
                     INNER JOIN Mau m ON ct.MaMau = m.MaMau
                     INNER JOIN KichThuoc kt ON ct.MaSize = kt.MaSize
                     INNER JOIN Loai l ON sp.MaLoai = l.MaLoai
                     INNER JOIN ThuongHieu th ON sp.MaTH = th.MaTH
                     WHERE sp.TrangThai = 1";

            SqlDataReader sdr = DataProvider.TruyVan(strTV, conn);
            while (sdr.Read())
            {
                SanPhamDTO sp = new SanPhamDTO();
                sp.MaSP = sdr["MaSP"].ToString();
                sp.TenSP = sdr["TenSP"].ToString();
                sp.MoTa = sdr["MoTa"].ToString();
                sp.HinhAnh = sdr["HinhAnh"].ToString();
                sp.MaLoai = sdr["MaLoai"].ToString();
                sp.TenLoai = sdr["TenLoai"].ToString();
                sp.MaTH = sdr["MaTH"].ToString();
                sp.TenTH = sdr["TenTH"].ToString();
                sp.TenMau = sdr["TenMau"].ToString();
                sp.TenSize = sdr["TenSize"].ToString();
                sp.MaMau = sdr["MaMau"].ToString();
                sp.MaSize = sdr["MaSize"].ToString();
                sp.GiaBan = decimal.Parse(sdr["GiaBan"].ToString());

                lsSanPham.Add(sp);
            }
            sdr.Close();
            conn.Close();
            return lsSanPham;
        }
        public List<SanPhamDTO> TimKiemSanPham(string ten, string maLoai, string maTH, string maSize, string maMau)
        {
            List<SanPhamDTO> lsSanPham = new List<SanPhamDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();

            string strTv = @"SELECT sp.MaSP, sp.TenSP, sp.HinhAnh, sp.MoTa, sp.MaTH, sp.MaLoai,
                            l.TenLoai, m.TenMau, kt.TenSize, th.TenTH, ct.GiaBan, ct.MaMau, ct.MaSize
                           FROM SanPham sp
                           INNER JOIN CTSanPham ct ON sp.MaSP = ct.MaSP
                           INNER JOIN Mau m ON ct.MaMau = m.MaMau
                           INNER JOIN KichThuoc kt ON ct.MaSize = kt.MaSize
                           INNER JOIN Loai l ON sp.MaLoai = l.MaLoai
                           INNER JOIN ThuongHieu th ON sp.MaTH = th.MaTH
                           WHERE (@Ten = '' OR sp.TenSP LIKE '%' + @Ten + '%')
                             AND (@MaLoai = '0' OR sp.MaLoai = @MaLoai)
                             AND (@MaTH = '0' OR sp.MaTH = @MaTH)
                             AND (@MaMau = '0' OR ct.MaMau = @MaMau)
                             AND (@MaSize = '0' OR ct.MaSize = @MaSize)
                             AND sp.TrangThai = 1";

            SqlParameter[] pars = {
                new SqlParameter("@Ten", ten ?? ""),
                new SqlParameter("@MaLoai", maLoai ?? "0"),
                new SqlParameter("@MaTH", maTH ?? "0"),
                new SqlParameter("@MaSize", maSize ?? "0"),
                new SqlParameter("@MaMau", maMau ?? "0")
            };

            SqlDataReader sdr = DataProvider.TruyVan(strTv, pars, conn);
            while (sdr.Read())
            {
                SanPhamDTO sp = new SanPhamDTO();
                sp.MaSP = sdr["MaSP"].ToString();
                sp.TenSP = sdr["TenSP"].ToString();
                sp.HinhAnh = sdr["HinhAnh"].ToString();
                sp.MoTa = sdr["MoTa"].ToString();
                sp.TenLoai = sdr["TenLoai"].ToString();
                sp.TenMau = sdr["TenMau"].ToString();
                sp.TenSize = sdr["TenSize"].ToString();
                sp.MaMau = sdr["MaMau"].ToString();
                sp.MaSize = sdr["MaSize"].ToString();
                sp.TenTH = sdr["TenTH"].ToString();
                sp.GiaBan = decimal.Parse(sdr["GiaBan"].ToString());
                sp.MaTH = sdr["MaTH"].ToString();
                sp.MaLoai = sdr["MaLoai"].ToString();
                lsSanPham.Add(sp);
            }
            sdr.Close();
            conn.Close();
            return lsSanPham;
        }

        public bool ThemSanPham(SanPhamDTO sp)
        {
            try
            {
                SqlConnection conn = DataProvider.TaoKetNoi();
                string strInsert1 = @"INSERT INTO SanPham (MaSP, TenSP, MoTa, HinhAnh, MaTH, MaLoai, TrangThai)
                                 VALUES (@MaSP, @TenSP, @MoTa, @HinhAnh, @MaTH, @MaLoai, 1)";
                string strInsert2 = @"INSERT INTO CTSanPham (MaSP, MaMau, MaSize, GiaBan)
                                 VALUES (@MaSP, @MaMau, @MaSize, @GiaBan)";
                SqlParameter[] pars1 = new SqlParameter[]
                {
                    new SqlParameter("@MaSP",    sp.MaSP),
                    new SqlParameter("@TenSP",   sp.TenSP),
                    new SqlParameter("@MaLoai",  sp.MaLoai),
                    new SqlParameter("@MaTH",    sp.MaTH),
                    new SqlParameter("@HinhAnh", sp.HinhAnh),
                    new SqlParameter("@MoTa",    sp.MoTa),
                };
                SqlParameter[] pars2 = new SqlParameter[]
                {
                    new SqlParameter("@MaSP",   sp.MaSP),
                    new SqlParameter("@MaMau",  sp.MaMau),
                    new SqlParameter("@MaSize", sp.MaSize),
                    new SqlParameter("@GiaBan", sp.GiaBan),
                };
                bool kq1 = DataProvider.ThucThi(strInsert1, pars1, conn);
                bool kq2 = DataProvider.ThucThi(strInsert2, pars2, conn);
                conn.Close();
                return kq1 && kq2;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi DAL: " + ex.Message);
                return false;
            }
        }

        public bool CapNhatSanPham(SanPhamDTO sp)
        {
            try
            {
                SqlConnection conn = DataProvider.TaoKetNoi();

                string strUpdate1 = @"UPDATE SanPham 
                              SET TenSP = @TenSP, MoTa = @MoTa, HinhAnh = @HinhAnh, 
                                  MaTH = @MaTH, MaLoai = @MaLoai
                              WHERE MaSP = @MaSP";

                string strUpdate2 = @"UPDATE CTSanPham 
                              SET MaMau = @MaMau, MaSize = @MaSize, GiaBan = @GiaBan
                              WHERE MaSP = @MaSP";

                SqlParameter[] pars1 = new SqlParameter[]
                {
                    new SqlParameter("@MaSP",    sp.MaSP),
                    new SqlParameter("@TenSP",   sp.TenSP),
                    new SqlParameter("@MaLoai",  sp.MaLoai),
                    new SqlParameter("@MaTH",    sp.MaTH),
                    new SqlParameter("@HinhAnh", sp.HinhAnh),
                    new SqlParameter("@MoTa",    sp.MoTa),
                };

                SqlParameter[] pars2 = new SqlParameter[]
                {
                    new SqlParameter("@MaSP",   sp.MaSP),
                    new SqlParameter("@MaMau",  sp.MaMau),
                    new SqlParameter("@MaSize", sp.MaSize),
                    new SqlParameter("@GiaBan", sp.GiaBan),
                };

                bool kq1 = DataProvider.ThucThi(strUpdate1, pars1, conn);
                bool kq2 = DataProvider.ThucThi(strUpdate2, pars2, conn);
                conn.Close();
                return kq1 && kq2;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi CapNhat: " + ex.Message);
                return false;
            }
        }

        public bool XoaSanPham(string maSP)
        {
            try
            {
                SqlConnection conn = DataProvider.TaoKetNoi();
                string strUpdate = "UPDATE SanPham SET TrangThai = 0 WHERE MaSP = @MaSP";
                SqlParameter[] pars = new SqlParameter[]
                {
            new SqlParameter("@MaSP", maSP)
                };
                bool kq = DataProvider.ThucThi(strUpdate, pars, conn);
                conn.Close();
                return kq;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi Xoa: " + ex.Message);
                return false;
            }
        }
        public string MaSanPhamLonNhat()
        {
            SqlConnection conn = DataProvider.TaoKetNoi();
            string max = null;
            SqlCommand com = new SqlCommand("Select MAX(MaSP) From SanPham", conn);
            max = (string)com.ExecuteScalar();
            conn.Close();
            return max;
        }
    }
}