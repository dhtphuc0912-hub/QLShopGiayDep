using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DAO
{
    public class CTHoaDonDAO
    {
        public List<CTHoaDonDTO> LayChiTietCuaHoaDon(string maHD)
        {
            List<CTHoaDonDTO> dsChiTiet = new List<CTHoaDonDTO>();

            // Nối 3 bảng: CTHoaDon -> CTSanPham -> SanPham để lấy được TenSP
            string query = @"SELECT ct.MaCTSP, sp.TenSP, ct.SoLuong, ct.DonGia, ct.TongTien 
                     FROM CTHoaDon ct 
                     JOIN CTSanPham ctsp ON ct.MaCTSP = ctsp.MaCTSP
                     JOIN SanPham sp ON ctsp.MaSP = sp.MaSP 
                     WHERE ct.MaHD = @MaHD";

            using (SqlConnection conn = DataProvider.TaoKetNoi())
            {
                // Kiểm tra an toàn chống lỗi kẹt kết nối
                if (conn.State == System.Data.ConnectionState.Closed)
                {
                    conn.Open();
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    CTHoaDonDTO ct = new CTHoaDonDTO();
                    ct.MaHD = maHD;

                    // Gán dữ liệu đúng kiểu
                    ct.MaCTSP = Convert.ToInt32(dr["MaCTSP"]);
                    ct.TenSP = dr["TenSP"].ToString();
                    ct.SoLuong = Convert.ToInt32(dr["SoLuong"]);
                    ct.DonGia = Convert.ToDecimal(dr["DonGia"]);
                    ct.TongTien = Convert.ToDecimal(dr["TongTien"]);

                    dsChiTiet.Add(ct);
                }
            }
            return dsChiTiet;
        }
    }
}
