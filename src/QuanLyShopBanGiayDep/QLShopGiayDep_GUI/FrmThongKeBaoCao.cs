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
    public partial class FrmThongKeBaoCao : Form
    {
        private HoaDonBUS bus = new HoaDonBUS();

        public FrmThongKeBaoCao()
        {
            InitializeComponent();
        }

        private void FrmThongKeBaoCao_Load(object sender, EventArgs e)
        {
            dgvHoaDon.AutoGenerateColumns = false;
            dtpNgay.Value = DateTime.Today;
            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            List<HoaDonDTO> list = bus.LayDSHoaDon();
            BindData(list);
        }

        private void BindData(List<HoaDonDTO> list)
        {
            dgvHoaDon.DataSource = null;
            dgvHoaDon.DataSource = list;
            lblTongThanhTien.Text = "Tổng thành tiền: " + bus.TinhTongThanhTien(list).ToString("N0") + " VNĐ";
        }

        private void TimKiem()
        {
            string tenKH = txtTen.Text.Trim();
            string maHD = txtMaHD.Text.Trim();
            DateTime ngay = dtpNgay.Value.Date;

            List<HoaDonDTO> list = bus.TimKiem(ngay, tenKH, maHD);
            BindData(list);
        }

        private void dtpNgay_ValueChanged(object sender, EventArgs e) => TimKiem();
        private void txtTen_TextChanged(object sender, EventArgs e) => TimKiem();
        private void txtMaHD_TextChanged(object sender, EventArgs e) => TimKiem();

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtTen.Clear();
            txtMaHD.Clear();
            dtpNgay.Value = DateTime.Today;
            LoadDanhSach();
        }

        private void lblTongThanhTien_Click(object sender, EventArgs e)
        {

        }
        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Lưu file CSV";
            sfd.Filter = "CSV Files|*.csv";
            sfd.FileName = "TongKetDoanhThu_" + DateTime.Now.ToString("yyyyMMdd");

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(
                        sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // Ghi BOM để Excel đọc được tiếng Việt
                        sw.Write('\uFEFF');

                        // Ghi header
                        sw.WriteLine("Mã Hóa đơn,Ngày Bán,Nhân viên,Khách Hàng,Thành Tiền,Giảm Giá,Hình thức");

                        // Ghi từng dòng dữ liệu
                        foreach (DataGridViewRow row in dgvHoaDon.Rows)
                        {
                            string maHD = row.Cells["colMaHD"].Value?.ToString() ?? "";
                            string ngayBan = row.Cells["colNgayBan"].Value != null
                                ? Convert.ToDateTime(row.Cells["colNgayBan"].Value).ToString("dd/MM/yyyy")
                                : "";
                            string nhanVien = row.Cells["colNV"].Value?.ToString() ?? "";
                            string khachHang = row.Cells["colKhachHang"].Value?.ToString() ?? "";
                            string thanhTien = row.Cells["colThanhTien"].Value?.ToString() ?? "0";
                            string tienGiam = row.Cells["colTienGiam"].Value?.ToString() ?? "0";
                            string hinhThuc = row.Cells["colHinhThuc"].Value?.ToString() ?? "";

                            sw.WriteLine($"{maHD},{ngayBan},{nhanVien},{khachHang},{thanhTien},{tienGiam},{hinhThuc}");
                        }

                        // Ghi dòng tổng
                        sw.WriteLine();
                        sw.WriteLine($",,,,{lblTongThanhTien.Text}");
                    }

                    MessageBox.Show("Xuất file CSV thành công!\n" + sfd.FileName, "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở file sau khi xuất
                    System.Diagnostics.Process.Start(sfd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnChart_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để vẽ biểu đồ!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tạo form chứa biểu đồ
            Form frmChart = new Form();
            frmChart.Text = "Biểu đồ doanh thu";
            frmChart.Size = new System.Drawing.Size(900, 500);
            frmChart.StartPosition = FormStartPosition.CenterScreen;
            frmChart.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);

            // Tạo Chart control
            System.Windows.Forms.DataVisualization.Charting.Chart chart =
                new System.Windows.Forms.DataVisualization.Charting.Chart();
            chart.Dock = DockStyle.Fill;
            chart.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);

            // Tạo ChartArea
            var chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            chartArea.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            chartArea.AxisX.LabelStyle.ForeColor = System.Drawing.Color.Orange;
            chartArea.AxisX.LabelStyle.Angle = -45;
            chartArea.AxisY.LabelStyle.ForeColor = System.Drawing.Color.Orange;
            chartArea.AxisX.LineColor = System.Drawing.Color.Gray;
            chartArea.AxisY.LineColor = System.Drawing.Color.Gray;
            chartArea.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(50, 50, 50);
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(50, 50, 50);
            chart.ChartAreas.Add(chartArea);

            // Tạo Legend
            var legend = new System.Windows.Forms.DataVisualization.Charting.Legend();
            legend.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            legend.ForeColor = System.Drawing.Color.Orange;
            chart.Legends.Add(legend);

            // Tạo Series (cột doanh thu)
            var series = new System.Windows.Forms.DataVisualization.Charting.Series();
            series.Name = "Doanh thu";
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series.Color = System.Drawing.Color.Orange;
            series.LabelForeColor = System.Drawing.Color.White;
            series.IsValueShownAsLabel = true;

            // Lấy dữ liệu từ danh sách hiện tại
            List<HoaDonDTO> list = dgvHoaDon.DataSource as List<HoaDonDTO>;
            if (list != null)
            {
                // Nhóm doanh thu theo ngày
                var nhomTheoNgay = list
                    .GroupBy(hd => hd.NgayBan.ToString("dd/MM"))
                    .Select(g => new
                    {
                        Ngay = g.Key,
                        DoanhThu = g.Sum(hd => hd.ThanhTien)
                    })
                    .OrderBy(g => g.Ngay)
                    .ToList();

                foreach (var item in nhomTheoNgay)
                {
                    series.Points.AddXY(item.Ngay, item.DoanhThu);
                }
            }

            chart.Series.Add(series);

            // Tiêu đề biểu đồ
            var title = new System.Windows.Forms.DataVisualization.Charting.Title();
            title.Text = "Biểu đồ doanh thu";
            title.ForeColor = System.Drawing.Color.Orange;
            title.Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold);
            chart.Titles.Add(title);
            frmChart.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
            frmChart.Controls.Add(chart);
            frmChart.ShowDialog();
        }
    }
}