using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using QLShopGiayDep_BUS;
using QLShopGiayDep_DTO;

namespace QLShopGiayDep_GUI
{
    public partial class frmInHoaDon : Form
    {
        private string maHDCantIn = ""; // Biến lưu mã hóa đơn được truyền sang

        // Sửa hàm khởi tạo mặc định để nhận tham số maHD
        public frmInHoaDon(string maHD)
        {
            InitializeComponent();
            maHDCantIn = maHD; // Nhận mã HD từ Form POS
        }

        private void frmInHoaDon_Load(object sender, EventArgs e)
        {
            try
            {
                HoaDonDTO hd = new HoaDonBUS().LayThongTinMotHoaDon(maHDCantIn);
                List<CTHoaDonDTO> dsChiTiet = new CTHoaDonBUS().LayChiTietCuaHoaDon(maHDCantIn);

                // 3. Đổ dữ liệu vào RDLC bằng LocalReport
                reportViewer1.LocalReport.ReportEmbeddedResource = "QLShopGiayDep_GUI.rptInHoaDon.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("dsChiTiet", dsChiTiet));

                ReportParameter[] p = new ReportParameter[4];
                p[0] = new ReportParameter("paMaHD", hd.MaHD);
                p[1] = new ReportParameter("paNgayLap", hd.NgayBan.ToString("dd/MM/yyyy HH:mm"));
                p[2] = new ReportParameter("paNhanVien", hd.MaNV);
                p[3] = new ReportParameter("paTongTien", hd.ThanhTien.ToString("#,##0 đ"));
                reportViewer1.LocalReport.SetParameters(p);

                // 5. Render biểu mẫu
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load hóa đơn: " + ex.Message);
            }
        }
    }
}