using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLShopGiayDep_DAO
{
    public class HoaDonDAO
    {
        public bool ThanhToanHoaDon(HoaDonDTO hd, List<CTHoaDonDTO> dsCTHD)
        {
            bool ketQua = false;

            using (SqlConnection conn = DataProvider.TaoKetNoi())
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. LƯU BẢNG HOADON (Cập nhật đúng các thuộc tính của HoaDonDTO)
                        string sqlHD = @"INSERT INTO HoaDon(MaHD, NgayBan, MaNV, MaKH, MaKM, ThanhTien, TienGiam, HinhThucThanhToan) 
                                         VALUES (@MaHD, @NgayBan, @MaNV, @MaKH, @MaKM, @ThanhTien, @TienGiam, @HinhThucThanhToan)";
                        using (SqlCommand cmdHD = new SqlCommand(sqlHD, conn, trans))
                        {
                            cmdHD.Parameters.AddWithValue("@MaHD", hd.MaHD);
                            cmdHD.Parameters.AddWithValue("@NgayBan", hd.NgayBan);
                            cmdHD.Parameters.AddWithValue("@MaNV", hd.MaNV);

                            // Bắt buộc phải xử lý DBNull.Value nếu truyền null vào SQL
                            if (string.IsNullOrEmpty(hd.MaKH))
                                cmdHD.Parameters.AddWithValue("@MaKH", DBNull.Value);
                            else
                                cmdHD.Parameters.AddWithValue("@MaKH", hd.MaKH);

                            if (string.IsNullOrEmpty(hd.MaKM))
                                cmdHD.Parameters.AddWithValue("@MaKM", DBNull.Value);
                            else
                                cmdHD.Parameters.AddWithValue("@MaKM", hd.MaKM);

                            cmdHD.Parameters.AddWithValue("@ThanhTien", hd.ThanhTien);
                            cmdHD.Parameters.AddWithValue("@TienGiam", hd.TienGiam);
                            cmdHD.Parameters.AddWithValue("@HinhThucThanhToan", hd.HinhThucThanhToan);

                            cmdHD.ExecuteNonQuery();
                        }

                        // 2. LẶP ĐỂ LƯU CHI TIẾT HÓA ĐƠN & TRỪ KHO
                        foreach (var ct in dsCTHD)
                        {
                            // 2.1 Lưu bảng ChiTietHoaDon
                            string sqlCT = "INSERT INTO CTHoaDon(MaHD, MaCTSP, SoLuong, DonGia, TongTien) VALUES (@MaHD, @MaCTSP, @SoLuong, @DonGia, @ThanhTien)";
                            using (SqlCommand cmdCT = new SqlCommand(sqlCT, conn, trans))
                            {
                                cmdCT.Parameters.AddWithValue("@MaHD", ct.MaHD);
                                cmdCT.Parameters.AddWithValue("@MaCTSP", ct.MaCTSP);
                                cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                cmdCT.Parameters.AddWithValue("@DonGia", ct.DonGia);
                                cmdCT.Parameters.AddWithValue("@ThanhTien", ct.TongTien);
                                cmdCT.ExecuteNonQuery();
                            }

                            // 2.2 Trừ số lượng tồn trong bảng CTSanPham
                            string sqlKho = "UPDATE CTSanPham SET SoLuong = SoLuong - @SLMua WHERE MaCTSP = @MaCTSP";
                            using (SqlCommand cmdKho = new SqlCommand(sqlKho, conn, trans))
                            {
                                cmdKho.Parameters.AddWithValue("@SLMua", ct.SoLuong);
                                cmdKho.Parameters.AddWithValue("@MaCTSP", ct.MaCTSP);
                                cmdKho.ExecuteNonQuery();
                            }
                        }

                        // 3. Nếu mọi thứ thành công không phát sinh lỗi -> Xác nhận giao dịch
                        trans.Commit();
                        ketQua = true;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw new Exception("Lỗi chi tiết từ SQL: " + ex.Message);
                    }
                }
            }
            return ketQua;
        }

        public List<HoaDonDTO> LayDanhSachHoaDonBaoCao(string maNV)
        {
            List<HoaDonDTO> ds = new List<HoaDonDTO>();
            using (SqlConnection conn = DataProvider.TaoKetNoi())
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                // Câu truy vấn lấy dữ liệu cần thiết
                string query = @"SELECT hd.MaHD, hd.NgayBan, hd.ThanhTien, hd.HinhThucThanhToan, kh.HoTen
                         FROM HoaDon hd 
                         LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                         WHERE CAST(hd.NgayBan AS DATE) = CAST(GETDATE() AS DATE) 
                         AND hd.MaNV = @MaNV";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    HoaDonDTO hd = new HoaDonDTO();
                    hd.MaHD = dr["MaHD"].ToString();
                    hd.NgayBan = Convert.ToDateTime(dr["NgayBan"]);
                    hd.ThanhTien = Convert.ToDecimal(dr["ThanhTien"]);
                    hd.HinhThucThanhToan = dr["HinhThucThanhToan"].ToString();
                    hd.MaKH = dr["HoTen"].ToString();

                    ds.Add(hd);
                }
            }
            return ds;
        }
        public List<HoaDonDTO> LayDSHoaDon()
        {
            var list = new List<HoaDonDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            string sql = @"SELECT 
                            hd.MaHD,
                            hd.NgayBan,
                            ISNULL(nv.HoTen, hd.MaNV)          AS TenNhanVien,
                            ISNULL(kh.HoTen, N'Khách vãng lai') AS TenKhachHang,
                            hd.ThanhTien,
                            hd.TienGiam,
                            hd.HinhThucThanhToan
                          FROM HoaDon hd
                          LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                          LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                          ORDER BY hd.NgayBan DESC";

            SqlDataReader dr = DataProvider.TruyVan(sql, conn);
            while (dr.Read())
            {
                HoaDonDTO a = new HoaDonDTO();
                a.MaHD = dr["MaHD"].ToString();
                a.NgayBan = Convert.ToDateTime(dr["NgayBan"]);
                a.MaNV = dr["TenNhanVien"].ToString();
                a.MaKH = dr["TenKhachHang"].ToString();
                a.ThanhTien = Convert.ToDecimal(dr["ThanhTien"]);
                a.TienGiam = Convert.ToDecimal(dr["TienGiam"]);
                a.HinhThucThanhToan = dr["HinhThucThanhToan"].ToString();
                list.Add(a);
            }
            conn.Close();
            return list;
        }

        public List<HoaDonDTO> TimKiem(DateTime ngay, string tenKH, string maHD)
        {
            var list = new List<HoaDonDTO>();
            SqlConnection conn = DataProvider.TaoKetNoi();
            string sql = @"SELECT 
                            hd.MaHD,
                            hd.NgayBan,
                            ISNULL(nv.HoTen, hd.MaNV)           AS TenNhanVien,
                            ISNULL(kh.HoTen, N'Khách vãng lai') AS TenKhachHang,
                            hd.ThanhTien,
                            hd.TienGiam,
                            hd.HinhThucThanhToan
                          FROM HoaDon hd
                          LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                          LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                          WHERE CAST(hd.NgayBan AS DATE) = @NgayBan
                            AND ISNULL(kh.HoTen, N'Khách vãng lai') LIKE @TenKH
                            AND hd.MaHD LIKE @MaHD
                          ORDER BY hd.NgayBan DESC";

            SqlParameter[] pars = {
                new SqlParameter("@NgayBan", ngay.Date),
                new SqlParameter("@TenKH",   "%" + tenKH + "%"),
                new SqlParameter("@MaHD",    "%" + maHD + "%")
            };

            SqlDataReader dr = DataProvider.TruyVan(sql, pars, conn);
            while (dr.Read())
            {
                HoaDonDTO a = new HoaDonDTO();
                a.MaHD = dr["MaHD"].ToString();
                a.NgayBan = Convert.ToDateTime(dr["NgayBan"]);
                a.MaNV = dr["TenNhanVien"].ToString();
                a.MaKH = dr["TenKhachHang"].ToString();
                a.ThanhTien = Convert.ToDecimal(dr["ThanhTien"]);
                a.TienGiam = Convert.ToDecimal(dr["TienGiam"]);
                a.HinhThucThanhToan = dr["HinhThucThanhToan"].ToString();
                list.Add(a);
            }
            conn.Close();
            return list;
        }

        public HoaDonDTO LayThongTinMotHoaDon(string maHD)
        {
            HoaDonDTO hd = null; // Mặc định là null, nếu tìm thấy mới tạo mới

            // Câu SQL lấy 1 hóa đơn dựa vào Mã HD
            string query = "SELECT * FROM HoaDon WHERE MaHD = @MaHD";

            using (SqlConnection conn = DataProvider.TaoKetNoi())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read()) // Dùng if thay vì while vì chỉ lấy đúng 1 dòng
                {
                    hd = new HoaDonDTO();
                    // LƯU Ý: Chỉnh tên cột trong ngoặc vuông [] cho khớp với CSDL SQL của nhóm nhé
                    hd.MaHD = dr["MaHD"].ToString();
                    hd.NgayBan = Convert.ToDateTime(dr["NgayBan"]);
                    hd.MaNV = dr["MaNV"].ToString();
                    hd.ThanhTien = Convert.ToDecimal(dr["ThanhTien"]);
                }
            }
            return hd;
        }
    }
}
    