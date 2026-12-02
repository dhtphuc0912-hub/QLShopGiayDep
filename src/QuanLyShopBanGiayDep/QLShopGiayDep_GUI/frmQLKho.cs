using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLShopGiayDep_BUS;
using QLShopGiayDep_BUS.QLShopGiayDep_BUS;
using QLShopGiayDep_DTO;

namespace QLShopGiayDep_GUI
{
    public partial class frmQLKho : Form
    {
        KhoBUS khoBUS = new KhoBUS();
        KhoDTO spChon = null;
        public frmQLKho()
        {
            InitializeComponent();
        }

        private void frmQLKho_Load(object sender, EventArgs e)
        {
            LoadCboHangGiay();
            LoadCboLoaiGiay();
            LoadCboMauGiay();
            LoadCboSizeGiay();
            dgvDSSanPham.AutoGenerateColumns = false;
            LoadDSKho();
        }
        private void LoadCboHangGiay()
        {
            ThuongHieuBUS thBUS = new ThuongHieuBUS();
            cboHangGiay.DataSource = thBUS.LayDSThuongHieu();
            cboHangGiay.DisplayMember = "TenTH";
            cboHangGiay.ValueMember = "MaTH";
        }
        private void LoadCboLoaiGiay()
        {
            LoaiBUS loaiBUS = new LoaiBUS();
            cboLoaiGiay.DataSource = loaiBUS.LayDSLoai();
            cboLoaiGiay.DisplayMember = "TenLoai";
            cboLoaiGiay.ValueMember = "MaLoai";
        }
        private void LoadCboMauGiay()
        {
            MauBUS mauBUS = new MauBUS();
            cboMauGiay.DataSource = mauBUS.LayDSMau();
            cboMauGiay.DisplayMember = "TenMau";
            cboMauGiay.ValueMember = "MaMau";
        }
        private void LoadCboSizeGiay()
        {
            KichThuocBUS ktBUS = new KichThuocBUS();
            cboSizeGiay.DataSource = ktBUS.LayDSSize();
            cboSizeGiay.DisplayMember = "TenSize";
            cboSizeGiay.ValueMember = "MaSize";
        }

        private void LoadDSKho()
        {
            List<KhoDTO> lsKho = khoBUS.LayDSKho();
            dgvDSSanPham.DataSource = null;
            dgvDSSanPham.DataSource = lsKho;
            ToMauTheoMuc();
        }

        private void ToMauTheoMuc()
        {
            foreach (DataGridViewRow row in dgvDSSanPham.Rows)
            {
                KhoDTO k = row.DataBoundItem as KhoDTO;
                if (k == null) continue;

                if (k.SoLuong == 0)
                    row.DefaultCellStyle.BackColor = Color.Red;         // Hết hàng
                else if (k.SoLuong <= 5)
                    row.DefaultCellStyle.BackColor = Color.Orange;      // Sắp hết
                else if (k.SoLuong <= 20)
                    row.DefaultCellStyle.BackColor = Color.Yellow;      // Còn ít
                else
                    row.DefaultCellStyle.BackColor = Color.LightGreen;  // Còn nhiều
            }
        }

        private void dgvDSSanPham_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDSSanPham.SelectedRows.Count > 0)
            {
                spChon = dgvDSSanPham.SelectedRows[0].DataBoundItem as KhoDTO;
                if (spChon != null)
                {
                    txtMaSP.Text = spChon.MaSP;
                    txtTenSP.Text = spChon.TenSP;
                    cboHangGiay.SelectedValue = spChon.MaTH;
                    cboLoaiGiay.SelectedValue = spChon.MaLoai;
                    cboMauGiay.SelectedValue = spChon.MaMau;
                    cboSizeGiay.SelectedValue = spChon.MaSize;
                    nudSLNhap.Value = 0;
                }
            }
            else
            {
                spChon = null;
                txtMaSP.Text = "";
                txtTenSP.Text = "";
                cboHangGiay.SelectedIndex = -1;
                cboLoaiGiay.SelectedIndex = -1;
                cboMauGiay.SelectedIndex = -1;
                cboSizeGiay.SelectedIndex = -1;
                nudSLNhap.Value = 0;
            }
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            if (spChon == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần nhập hàng!");
                return;
            }

            int soLuongNhap = (int)nudSLNhap.Value;

            DialogResult dr = MessageBox.Show(
                $"Xác nhận nhập {soLuongNhap} sản phẩm:\n{spChon.TenSP} - {spChon.TenMau} - Size {spChon.TenSize}?",
                "Xác nhận nhập hàng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                if (khoBUS.NhapHang(spChon.MaCTSP, soLuongNhap))
                {
                    MessageBox.Show("Nhập hàng thành công!");
                    spChon = null;
                    txtMaSP.Text = "";
                    txtTenSP.Text = "";
                    nudSLNhap.Value = 0;
                    LoadDSKho();
                }
                else
                {
                    MessageBox.Show("Nhập hàng không thành công!");
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            spChon = null;
            txtMaSP.Text = "";
            txtTenSP.Text = "";
            nudSLNhap.Value = 0;
            dgvDSSanPham.ClearSelection();
        }
    }
}
