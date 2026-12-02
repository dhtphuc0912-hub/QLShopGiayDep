using QLShopGiayDep_BUS;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QLShopGiayDep_GUI
{
    public partial class frmBaoCao : Form
    {
        // Khởi tạo đối tượng BUS để tương tác với Database
        private HoaDonBUS hdBUS = new HoaDonBUS();

        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            // Lấy tên nhân viên để hiển thị lên Label (Dùng TenDangNhapHienTai hoặc TenNhanVien)
            string tenNV = !string.IsNullOrEmpty(frmDangNhap.TenDangNhapHienTai)
                           ? frmDangNhap.TenDangNhapHienTai
                           : "Tên Test";

            lblNhanVien.Text = "Nhân viên: " + tenNV;

            // Load dữ liệu lên report ngay khi vừa mở Form
            HienThiBaoCao();
        }

        /// <summary>
        /// Hàm xử lý chính: Lấy List dữ liệu và đẩy vào RDLC
        /// </summary>
        private void HienThiBaoCao()
        {
            try
            {
                string maNV = !string.IsNullOrEmpty(frmDangNhap.MaNhanVienHienTai)
                              ? frmDangNhap.MaNhanVienHienTai
                              : "NV01";
                string tenNV = !string.IsNullOrEmpty(frmDangNhap.TenDangNhapHienTai)
                              ? frmDangNhap.TenDangNhapHienTai
                              : "Nhân viên Test";
                List<HoaDonDTO> dsBaoCao = hdBUS.LayDanhSachHoaDonBaoCao(maNV);
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportEmbeddedResource = "QLShopGiayDep_GUI.rptKetCa.rdlc";
                reportViewer1.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("dsBaoCao", dsBaoCao));
                reportViewer1.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("paNhanVien", tenNV));
                reportViewer1.LocalReport.SetParameters(new Microsoft.Reporting.WinForms.ReportParameter("paNgayIn", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                string loiChiTiet = ex.Message;
                // Bắt lỗi sâu bên trong của RDLC
                if (ex.InnerException != null)
                {
                    loiChiTiet += "\nChi tiết: " + ex.InnerException.Message;
                }

                MessageBox.Show("Lỗi hiển thị báo cáo:\n" + loiChiTiet,
                                "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // --- Các sự kiện Nút bấm ---

        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            // Nút "Xem Báo Cáo" dùng để làm mới lại dữ liệu
            HienThiBaoCao();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            // Tắt Form
            this.Close();
        }
    }
}