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
    public partial class frmQLSV : Form
    {
        private NhanVienBUS bus = new NhanVienBUS();
        private NhanVienDTO nvChon = null;

        public frmQLSV()
        {
            InitializeComponent();
        }

        private void frmQLSV_Load(object sender, EventArgs e)
        {
            if (this.MdiParent != null)
            {
                this.Dock = DockStyle.Fill;
            }
            dgvNhanVien.AutoGenerateColumns = false;
            LoadDanhSach();
        }
        private void LoadDanhSach()
        {
            List<NhanVienDTO> list = bus.LoadDanhSach();
            dgvNhanVien.DataSource = list; 
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count > 0)
                nvChon = dgvNhanVien.SelectedRows[0].DataBoundItem as NhanVienDTO;
            else
                nvChon = null;
        }
        // Tìm kiếm
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            List<NhanVienDTO> list = string.IsNullOrWhiteSpace(keyword)? bus.LoadDanhSach(): bus.TimKiem(keyword);
            dgvNhanVien.DataSource = list;
        }

        // Thêm mới
        private void MoFormCentered(Form frm)
        {
            // Tính vị trí giữa của frmQLSV
            int x = this.Location.X + (this.Width - frm.Width)/2+400 ;
            int y = this.Location.Y + (this.Height - frm.Height)/2+40;
            frm.StartPosition = FormStartPosition.Manual;
            frm.Location = new Point(x, y);
            frm.ShowDialog();
        }

        // Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            frmDetailNV frm = new frmDetailNV();
            MoFormCentered(frm);
            LoadDanhSach();
        }

        // Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (nvChon == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmDetailNV frm = new frmDetailNV(nvChon);
            MoFormCentered(frm);
            LoadDanhSach();
        }

        // Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (nvChon == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult dr = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhân viên [{nvChon.HoTen}]?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                if (bus.XoaNhanVien(nvChon.MaNV))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo");
                    LoadDanhSach();
                    nvChon = null;
                }
                else
                    MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Báo cáo lương
        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            if (nvChon == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Truyền đúng nvChon vào báo cáo
            frmLuongBaoCao frm = new frmLuongBaoCao(nvChon);
            frm.ShowDialog();

            // Reset giờ làm sau khi xem báo cáo
            DialogResult dr = MessageBox.Show(
                $"Reset Tổng giờ làm của [{nvChon.HoTen}] về 0?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                nvChon.TongGioLam = 0;
                if (bus.SuaNhanVien(nvChon))
                {
                    MessageBox.Show("Reset thành công!", "Thông báo");
                    LoadDanhSach();
                    nvChon = null;
                }
            }
        }

        // Tính lương
        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            if (nvChon == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal luong = bus.TinhLuong(nvChon);
            MessageBox.Show(
                $"Nhân viên : {nvChon.HoTen}\n" +
                $"Lương cơ bản : {nvChon.LuongCB:N0} VNĐ\n" +
                $"Tổng giờ làm : {nvChon.TongGioLam} giờ\n" +
                $"────────────────────\n" +
                $"TỔNG LƯƠNG : {luong:N0} VNĐ",
                "Kết quả tính lương",
                MessageBoxButtons.OK);
        }
    }
}