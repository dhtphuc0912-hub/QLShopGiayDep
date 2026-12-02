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
    public partial class frmVoucher : Form
    {
        private KhuyenMaiBUS bus = new KhuyenMaiBUS();
        private KhuyenMaiDTO kmChon = null;

        public frmVoucher()
        {
            InitializeComponent();
        }

        private void frmQLKhuyenMai_Load(object sender, EventArgs e)
        {
            dgvKhuyenMai.AutoGenerateColumns = false;
            LoadDanhSach();
            LamMoi();
        }

        private void LoadDanhSach()
        {
            List<KhuyenMaiDTO> list = bus.LayDSKhuyenMai();
            dgvKhuyenMai.DataSource = null;
            dgvKhuyenMai.DataSource = list;
        }

        private void LamMoi()
        {
            txtMaKM.Enabled = true;
            txtMaKM.Clear();
            txtTenKM.Clear();
            txtPhanTram.Clear();
            dtpBatDau.Value = DateTime.Today;
            dtpKetThuc.Value = DateTime.Today;
            nudDonHang.Value = 100000;
            kmChon = null;
            dgvKhuyenMai.ClearSelection();
        }


        private void HienThiThongTin()
        {
            if (kmChon == null) return;
            txtMaKM.Text = kmChon.MaKM;
            txtTenKM.Text = kmChon.TenKM;
            txtPhanTram.Text = kmChon.PhanTramGiam.ToString();
            dtpBatDau.Value = kmChon.NgayBatDau;
            dtpKetThuc.Value = kmChon.NgayKetThuc;
            nudDonHang.Value = kmChon.DonHangToiThieu;
        }

        private KhuyenMaiDTO LayThongTin()
        {
            return new KhuyenMaiDTO
            {
                MaKM = txtMaKM.Text.Trim(),
                TenKM = txtTenKM.Text.Trim(),
                PhanTramGiam = double.TryParse(txtPhanTram.Text, out double pt) ? pt : 0,
                NgayBatDau = dtpBatDau.Value,
                NgayKetThuc = dtpKetThuc.Value,
                DonHangToiThieu = nudDonHang.Value
            };
        }

        // Chọn dòng
        private void dgvKhuyenMai_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKhuyenMai.SelectedRows.Count > 0)
            {
                kmChon = dgvKhuyenMai.SelectedRows[0].DataBoundItem as KhuyenMaiDTO;
                txtMaKM.Enabled = false;
            }
            else
                kmChon = null;
            HienThiThongTin();
        }

        // Tìm kiếm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string ten = txtTimKiem.Text.Trim();
            List<KhuyenMaiDTO> list = string.IsNullOrWhiteSpace(ten)
                ? bus.LayDSKhuyenMai()
                : bus.TimKiem(ten);
            dgvKhuyenMai.DataSource = null;
            dgvKhuyenMai.DataSource = list;

        }

        // Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Validate rỗng
            if (string.IsNullOrWhiteSpace(txtMaKM.Text) ||
                string.IsNullOrWhiteSpace(txtTenKM.Text) ||
                string.IsNullOrWhiteSpace(txtPhanTram.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate ngày
            if (dtpKetThuc.Value.Date < dtpBatDau.Value.Date)
            {
                MessageBox.Show("Ngày kết thúc phải sau ngày bắt đầu!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra mã đã tồn tại chưa
            if (bus.KiemTraMaTonTai(txtMaKM.Text.Trim()))
            {
                MessageBox.Show($"Mã khuyến mãi [{txtMaKM.Text.Trim()}] đã tồn tại!", "Trùng mã",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKM.Focus();
                txtMaKM.SelectAll();
                return;
            }

            KhuyenMaiDTO km = LayThongTin();
            if (bus.Them(km))
            {
                MessageBox.Show("Thêm khuyến mãi thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                LamMoi();
            }
            else
                MessageBox.Show("Thêm thất bại!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (kmChon == null)
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            KhuyenMaiDTO km = LayThongTin();
            if (bus.Sua(km))
            {
                MessageBox.Show("Sửa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSach();
                LamMoi();
            }
            else
                MessageBox.Show("Sửa thất bại! Ngày kết thúc phải sau ngày bắt đầu.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (kmChon == null)
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult dr = MessageBox.Show(
                $"Xóa khuyến mãi [{kmChon.TenKM}]?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                if (bus.Xoa(kmChon.MaKM))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo");
                    LoadDanhSach();
                    LamMoi();
                }
                else
                    MessageBox.Show("Xóa thất bại!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            
            LamMoi();
        }

        private void txtPhanTram_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)&&(!char.IsControl(e.KeyChar)))
            {
                e.Handled = true;
            }
        }
    }
}