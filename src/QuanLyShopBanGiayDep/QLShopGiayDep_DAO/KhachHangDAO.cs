using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DAO
{
    using QLShopGiayDep_DTO;
    using System;
    using System.Data;
    using System.Data.SqlClient;

    namespace QLShopGiayDep_DAO
    {
        public class KhachHangDAO
        {
            // 1. Hàm tìm khách hàng dựa vào Số điện thoại
            public KhachHangDTO TimKhachHangTheoSDT(string sdt)
            {
                KhachHangDTO kh = null;
                using (SqlConnection conn = DataProvider.TaoKetNoi())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = "SELECT * FROM KhachHang WHERE SDT = @SDT";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SDT", sdt);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                kh = new KhachHangDTO();
                                kh.MaKH = reader["MaKH"].ToString();
                                kh.HoTen = reader["HoTen"].ToString();
                                kh.SDT = reader["SDT"].ToString();
                            }
                        }
                    }
                }
                return kh;
            }

            // 2. Hàm thêm nhanh Khách hàng mới (Dùng cho nút [+] trên Form POS)
            public bool ThemKhachHang(KhachHangDTO kh)
            {
                bool ketQua = false;
                using (SqlConnection conn = DataProvider.TaoKetNoi())
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = "INSERT INTO KhachHang (MaKH, HoTen, SDT) VALUES (@MaKH, @TenKH, @SDT)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
                        cmd.Parameters.AddWithValue("@TenKH", kh.HoTen);
                        cmd.Parameters.AddWithValue("@SDT", kh.SDT);

                        if (cmd.ExecuteNonQuery() > 0)
                            ketQua = true;
                    }
                }
                return ketQua;
            }
        }
    }
}
