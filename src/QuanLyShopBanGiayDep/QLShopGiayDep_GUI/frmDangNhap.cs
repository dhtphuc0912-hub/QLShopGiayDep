using QLShopGiayDep_BUS;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLShopGiayDep_GUI
{
    public partial class frmDangNhap : Form
    {
        
        public frmDangNhap()
        {
            InitializeComponent();
        }

        public static string TenDangNhapHienTai = "";
        public static string TenNhanVien = "";
        public static string MaNhanVienHienTai = "";
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) || string.IsNullOrEmpty(txtTenDangNhap.Text))
            {
                return;
            }
            TaiKhoanBUS tkBUS = new TaiKhoanBUS();
            TaiKhoanDTO tk = tkBUS.DangNhap(user, pass);
            if (tk != null)
            {
                TenDangNhapHienTai = tk.TenDangNhap;
                MaNhanVienHienTai = tk.MaNV;

                MessageBox.Show("Đăng nhập thành công! Chào " + tk.Quyen + ".");

                if (tk.Quyen == "Nhân viên")
                {
                    this.Hide();
                    frmPOS fPOS = new frmPOS();
                    fPOS.ShowDialog();
                    txtTenDangNhap.Clear();
                    txtMatKhau.Clear();
                    this.Show();
                }
                else if (tk.Quyen == "Quản lý")
                {
                    this.Hide();
                    frmAdmin admin = new frmAdmin();
                    admin.ShowDialog();
                    txtTenDangNhap.Clear();
                    txtMatKhau.Clear();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Quyền tài khoản không hợp lệ!");
                }
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
            }
        }
       
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
