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
    public class CTSanPhamDAO
    {
        public List<CTSanPhamDTO> LayChiTietCuaGiay(string maSP)
        {
            List<CTSanPhamDTO> lsResult = new List<CTSanPhamDTO>();
            using (SqlConnection conn = DataProvider.TaoKetNoi())
            {
                try
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = "SELECT * FROM CTSanPham WHERE MaSP = @maSP AND SoLuong > 0";
                    SqlParameter[] pars = new SqlParameter[] {
                new SqlParameter("@maSP", maSP)
            };

                    using (SqlDataReader sdr = DataProvider.TruyVan(query, pars, conn))
                    {
                        while (sdr.Read())
                        {
                            CTSanPhamDTO ct = new CTSanPhamDTO();
                            ct.MaCTSP = Convert.ToInt32(sdr["MaCTSP"]);
                            ct.MaSP = sdr["MaSP"].ToString();
                            ct.MaSize = sdr["MaSize"].ToString();
                            ct.MaMau = sdr["MaMau"].ToString();
                            ct.SoLuong = Convert.ToInt32(sdr["SoLuong"]);
                            ct.GiaBan = Convert.ToDecimal(sdr["GiaBan"]);

                            lsResult.Add(ct);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi khi lấy chi tiết sản phẩm: " + ex.Message);
                }
            }

            return lsResult;
        }
    }
}
