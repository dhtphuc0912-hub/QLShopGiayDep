using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace QLShopGiayDep_DAO
{
    public class TaiKhoanDAO
    {
        public TaiKhoanDTO DangNhap(string username, string password)
        {
            try
            {
                TaiKhoanDTO tk = null;
                SqlConnection conn = DataProvider.TaoKetNoi();
                string query = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @user AND MatKhau = @pass AND TrangThai = 1";

                SqlParameter[] pars = new SqlParameter[2];
                pars[0] = new SqlParameter("@user", username);
                pars[1] = new SqlParameter("@pass", password);

                SqlDataReader sdr = DataProvider.TruyVan(query, pars, conn);

                if (sdr.Read())
                {
                    tk = new TaiKhoanDTO();
                    tk.MaNV = sdr["MaNV"].ToString();
                    tk.TenDangNhap = sdr["TenDangNhap"].ToString();
                    tk.MatKhau = sdr["MatKhau"].ToString();
                    tk.Quyen = sdr["Quyen"].ToString();
                    tk.TrangThai = Convert.ToBoolean(sdr["TrangThai"]);
                }
                sdr.Close();

                if (tk != null)
                {
                    string updateQuery = "UPDATE TaiKhoan SET GioVaoLam = GETDATE(), GioKetThuc = NULL WHERE TenDangNhap = @userUpdate";
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@userUpdate", tk.TenDangNhap);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
                return tk;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi đăng nhập: " + ex.Message);
            }
        }

        public bool DangXuat(string username)
        {
            using (SqlConnection conn = DataProvider.TaoKetNoi())
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string query = @"
        -- B1: Cập nhật giờ kết thúc bằng thời gian thực tế của hệ thống
        UPDATE TaiKhoan
        SET GioKetThuc = GETDATE()
        WHERE TenDangNhap = @user AND GioVaoLam IS NOT NULL;

        -- B2: Cộng dồn giờ làm (Dùng chính GioKetThuc vừa chốt ở B1 để tính toán cho chuẩn xác)
        UPDATE nv
        SET TongGioLam = ISNULL(TongGioLam, 0) + 
            (DATEDIFF(MINUTE, tk.GioVaoLam, tk.GioKetThuc) / 60.0)
        FROM NhanVien nv
        INNER JOIN TaiKhoan tk ON nv.MaNV = tk.MaNV
        WHERE tk.TenDangNhap = @user AND tk.GioVaoLam IS NOT NULL;

        -- B3: Reset lại giờ vào và giờ ra để sẵn sàng cho ca làm việc tiếp theo
        UPDATE TaiKhoan
        SET GioVaoLam = NULL, GioKetThuc = NULL
        WHERE TenDangNhap = @user AND GioVaoLam IS NOT NULL;
        ";

                        using (SqlCommand cmd = new SqlCommand(query, conn, tran))
                        {
                            cmd.Parameters.Add("@user", SqlDbType.VarChar).Value = username;

                            int soDong = cmd.ExecuteNonQuery();

                            // Nếu không có dòng nào được cập nhật (có thể do user không tồn tại hoặc chưa login)
                            if (soDong == 0)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        // Nếu mọi thứ trơn tru thì xác nhận lưu toàn bộ thay đổi
                        tran.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        // Nếu có bất kỳ lỗi gì xảy ra (đứt mạng, lỗi SQL...), hoàn tác toàn bộ để bảo toàn dữ liệu
                        tran.Rollback();
                        throw new Exception("Lỗi chốt ca đăng xuất: " + ex.Message);
                    }
                }
            }
        }

        public string LayTenNhanVien(string username)
        {
            string tenNV = "Nhân viên vô danh";

            using (SqlConnection conn = DataProvider.TaoKetNoi())
            {
                try
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    string query = @"
                SELECT nv.HoTen 
                FROM NhanVien nv 
                INNER JOIN TaiKhoan tk ON nv.MaNV = tk.MaNV 
                WHERE tk.TenDangNhap = @user";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            tenNV = result.ToString();
                        }
                    }
                }
                catch (Exception)
                {
                }
            }
            return tenNV;
        }
    }
}
