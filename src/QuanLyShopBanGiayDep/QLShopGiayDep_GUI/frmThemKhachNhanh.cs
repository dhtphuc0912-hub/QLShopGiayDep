using QLShopGiayDep_BUS;
using QLShopGiayDep_BUS.QLShopGiayDep_BUS;
using QLShopGiayDep_DTO;
using System;
using System.Windows.Forms;

namespace QLShopGiayDep_GUI
{
    public partial class frmThemKhachNhanh : Form
    {
        public KhachHangDTO KhachHangMoi { get; private set; }

        public frmThemKhachNhanh(string sdtHienTai)
        {
            InitializeComponent();
            txtSDT.Text = sdtHienTai;
            // Tự động sinh mã khách hàng dựa trên thời gian để không bị trùng
            txtMaKH.Text = "KH" + DateTime.Now.ToString("ddHHmmss");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(txtTenKH.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên và SĐT!", "Thông báo");
                return;
            }

            // Tạo DTO
            KhachHangDTO kh = new KhachHangDTO();
            kh.MaKH = txtMaKH.Text.Trim();
            kh.HoTen = txtTenKH.Text.Trim();
            kh.SDT = txtSDT.Text.Trim();

            // Gọi BUS để lưu
            KhachHangBUS khBUS = new KhachHangBUS();
            if (khBUS.ThemKhachHang(kh))
            {
                this.KhachHangMoi = kh;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Lỗi khi thêm khách hàng!");
            }
        }
    }
}