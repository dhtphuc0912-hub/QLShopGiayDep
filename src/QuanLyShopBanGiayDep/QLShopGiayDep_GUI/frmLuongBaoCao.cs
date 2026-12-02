using Microsoft.Reporting.WinForms;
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
    public partial class frmLuongBaoCao : Form
    {
        private NhanVienBUS bus = new NhanVienBUS();
        private NhanVienDTO _nv; // ← nhận nhân viên từ frmQLSV

        // Constructor nhận nhân viên
        public frmLuongBaoCao(NhanVienDTO nv)
        {
            InitializeComponent();
            _nv = nv;
        }

        private void frmLuongBaoCao_Load(object sender, EventArgs e)
        {
            LoadBaoCao();
        }

        private void LoadBaoCao()
        {
            // Tạo DataTable chỉ chứa 1 nhân viên được chọn
            System.Data.DataTable dt = new System.Data.DataTable();
            dt.Columns.Add("MaNV");
            dt.Columns.Add("HoTen");
            dt.Columns.Add("LuongCB", typeof(decimal));
            dt.Columns.Add("TongGioLam", typeof(double));
            dt.Columns.Add("TongLuong", typeof(decimal));

            // Thêm dữ liệu của nhân viên được chọn
            decimal tongLuong = _nv.LuongCB * (decimal)_nv.TongGioLam;
            dt.Rows.Add(
                _nv.MaNV,
                _nv.HoTen,
                _nv.LuongCB,
                _nv.TongGioLam,
                tongLuong
            );

            Microsoft.Reporting.WinForms.ReportDataSource rds =
                new Microsoft.Reporting.WinForms.ReportDataSource("DataSetNhanVien", dt);

            reportViewer2.LocalReport.ReportEmbeddedResource = "QLShopGiayDep_GUI.Report1.rdlc";
            reportViewer2.LocalReport.DataSources.Clear();
            reportViewer2.LocalReport.DataSources.Add(rds);
            reportViewer2.RefreshReport();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}