using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QLShopGiayDep_BUS;
using QLShopGiayDep_DTO;

namespace QLShopGiayDep_GUI
{
    public partial class frmChonVoucher : Form
    {
        public KhuyenMaiDTO VoucherDuocChon { get; private set; }
        private decimal TongTienHienTai;

        // Hàm khởi tạo
        public frmChonVoucher(decimal tongTien)
        {
            InitializeComponent();
            this.TongTienHienTai = tongTien;
            LoadVoucher();
        }

        private void LoadVoucher()
        {
            KhuyenMaiBUS kmBUS = new KhuyenMaiBUS();
            List<KhuyenMaiDTO> list = kmBUS.LayDanhSachKhuyenMaiHopLe();
            dgvVoucher.DataSource = list;

            // Đổi tên cột hiển thị
            if (dgvVoucher.Columns.Contains("MaKM")) dgvVoucher.Columns["MaKM"].HeaderText = "Mã KM";
            if (dgvVoucher.Columns.Contains("TenKM")) dgvVoucher.Columns["TenKM"].HeaderText = "Tên CTKM";
            if (dgvVoucher.Columns.Contains("PhanTramGiam")) dgvVoucher.Columns["PhanTramGiam"].HeaderText = "% Giảm";
            if (dgvVoucher.Columns.Contains("DonHangToiThieu")) dgvVoucher.Columns["DonHangToiThieu"].HeaderText = "Đơn Tối Thiểu";

            // Ẩn các cột không cần thiết
            if (dgvVoucher.Columns.Contains("NgayBatDau")) dgvVoucher.Columns["NgayBatDau"].Visible = false;
            if (dgvVoucher.Columns.Contains("NgayKetThuc")) dgvVoucher.Columns["NgayKetThuc"].Visible = false;
        }

        // HÀM CLICK NÚT ÁP DỤNG (Cái Designer đang tìm)
        private void btnApDung_Click(object sender, EventArgs e)
        {
            if (dgvVoucher.CurrentRow == null) return;

            KhuyenMaiDTO km = (KhuyenMaiDTO)dgvVoucher.CurrentRow.DataBoundItem;

            if (TongTienHienTai < km.DonHangToiThieu)
            {
                MessageBox.Show($"Đơn hàng cần tối thiểu {km.DonHangToiThieu:N0} đ để áp dụng mã này!",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            VoucherDuocChon = km;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // HÀM CLICK NÚT HỦY (Cái Designer đang tìm)
        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}