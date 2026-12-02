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
    public partial class frmDetailNV : Form
    {
        private NhanVienBUS bus = new NhanVienBUS();
        private NhanVienDTO _nv = null;
        private bool isEdit = false;
        public frmDetailNV()
        {
            InitializeComponent();
            isEdit = false;
        }

        // Mode sửa — nhận dữ liệu từ frmQLSV
        public frmDetailNV(NhanVienDTO nv)
        {
            InitializeComponent();
            _nv = nv;
            isEdit = true;
        }

        private void frmDetailNV_Load(object sender, EventArgs e)
        {
            if (isEdit && _nv != null)
            {
                lblTitle.Text = "Sửa Nhân Viên";
                txtMaNV.Text = _nv.MaNV;
                txtMaNV.Enabled = false; // Không cho sửa mã
                txtHoTen.Text = _nv.HoTen;
                txtDiaChi.Text = _nv.DiaChi;
                txtSDT.Text = _nv.SDT;
                numLuongCB.Value = _nv.LuongCB;
            }
            else
            {
                lblTitle.Text = "Thêm Nhân Viên";
                btnEdit.Text = "Add";
                txtMaNV.Enabled = true;
            }
        }

        // Nút Edit / Lưu
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Validate
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã NV và Họ tên!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhanVienDTO nv = new NhanVienDTO();
            nv.MaNV = txtMaNV.Text.Trim();
            nv.HoTen = txtHoTen.Text.Trim();
            nv.DiaChi = txtDiaChi.Text.Trim();
            nv.SDT = txtSDT.Text.Trim();
            nv.LuongCB = numLuongCB.Value;
            nv.TongGioLam = _nv != null ? _nv.TongGioLam : 0;

            bool result = isEdit ? bus.SuaNhanVien(nv) : bus.ThemNhanVien(nv);

            if (result)
            {
                MessageBox.Show(isEdit ? "Sửa thành công!" : "Thêm thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Thất bại! Kiểm tra lại thông tin.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Back
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}