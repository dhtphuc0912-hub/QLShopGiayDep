using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DAO
{
    public static class DataProvider
    {
        static string strChuoiKetNoi = ConfigurationManager.ConnectionStrings["QuanLyShopGiay"].ConnectionString;

        public static SqlConnection TaoKetNoi()
        {
            SqlConnection conn = new SqlConnection(strChuoiKetNoi);
            conn.Open();
            return conn;
        }

        public static SqlDataReader TruyVan(string strTruyVan, SqlConnection conn)
        {
            try
            {
                SqlCommand com = new SqlCommand(strTruyVan, conn);
                SqlDataReader sdr = com.ExecuteReader();
                return sdr;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi Truy Vấn: " + ex.Message);
            }
        }

        public static SqlDataReader TruyVan(string strTruyVan, SqlParameter[] pars, SqlConnection conn)
        {
            try
            {
                SqlCommand com = new SqlCommand(strTruyVan, conn);
                com.Parameters.AddRange(pars);
                SqlDataReader sdr = com.ExecuteReader();
                return sdr;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi Truy Vấn: " + ex.Message);
            }
        }

        public static bool ThucThi(string strLenh, SqlConnection conn)
        {
            try
            {
                SqlCommand com = new SqlCommand(strLenh, conn);
                int kq = com.ExecuteNonQuery();
                return kq > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi Thực Thi: " + ex.Message);
            }
        }

        public static bool ThucThi(string strLenh, SqlParameter[] pars, SqlConnection conn)
        {
            try
            {
                SqlCommand com = new SqlCommand(strLenh, conn);
                com.Parameters.AddRange(pars);
                int kq = com.ExecuteNonQuery();
                return kq > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi Thực Thi: " + ex.Message); // Đổi chỗ này
            }
        }
    }
}