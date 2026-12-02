using QLShopGiayDep_BUS;
using QLShopGiayDep_BUS.QLShopGiayDep_BUS;
using QLShopGiayDep_DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLShopGiayDep_GUI
{
    public partial class frmQLDoanhMuc : Form
    {
        public frmQLDoanhMuc()
        {
            InitializeComponent();
        }

        private void frmQLDoanhMuc_Load(object sender, EventArgs e)
        {
            loadDoanhMuc();
        }
        void loadDoanhMuc()
        {
            LoaiBUS loaiBUS = new LoaiBUS();
            dgvDanhMucChinh.DataSource = loaiBUS.LayDSLoai();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                try
                {
                    LoaiBUS loaiBUS = new LoaiBUS();
                    LoaiDTO loaiDTO = new LoaiDTO();
                    int nextID = loaiBUS.LayDSLoai().Count;
                    loaiDTO.MaLoai = (nextID < 10) ? $"L0{nextID}" : $"L{nextID}";
                    List<LoaiDTO> dtLoai = loaiBUS.LayDSLoai();
                    bool daTonTai = false;
                    string tenMuonThem = txtTenLoai.Text.Trim().ToLower();

                    foreach (LoaiDTO item in dtLoai)
                    {
                        string tenTrongCSDL = item.TenLoai.ToString().Trim().ToLower();

                        if (tenTrongCSDL == tenMuonThem)
                        {
                            daTonTai = true;
                            break; // Tìm thấy rồi thì thoát vòng lặp luôn cho nhẹ máy
                        }
                    }
                    if (daTonTai)
                    {
                        MessageBox.Show("Tên loại này đã tồn tại! Vui lòng nhập tên khác.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTenLoai.Focus(); // Nháy nháy con trỏ chuột ở ô nhập liệu
                        return; // Dừng hàm lại ngay lập tức, KHÔNG chạy xuống đoạn code thêm ở dưới nữa!
                    }
                    else
                    {
                        loaiDTO.TenLoai = txtTenLoai.Text;
                        bool kq = loaiBUS.ThemLoai(loaiDTO);
                        if (kq)
                        {
                            MessageBox.Show("Thêm loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            loadDoanhMuc();
                        }
                        else
                        {
                            MessageBox.Show("Thêm loại thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoai.Text))
            {
                MessageBox.Show("Vui lòng chọn loại cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show("Bạn có muốn xóa loại này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    try
                    {
                        LoaiBUS loaiBUS = new LoaiBUS();
                        LoaiDTO loaiDTO = new LoaiDTO();
                        loaiDTO.MaLoai = txtMaLoai.Text;
                        bool kq = loaiBUS.XoaLoai(loaiDTO);
                        if (kq)
                        {
                            MessageBox.Show("Xóa loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            loadDoanhMuc();
                        }
                        else
                        {
                            MessageBox.Show("Xóa loại thất bại! Có thể do loại này đang được sử dụng trong sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void dgvDanhMucChinh_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDanhMucChinh.SelectedRows.Count > 0)
            {
                LoaiDTO loai = dgvDanhMucChinh.SelectedRows[0].DataBoundItem as LoaiDTO;
                txtMaLoai.Text = loai.MaLoai;
                txtTenLoai.Text = loai.TenLoai;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoai.Text))
            {
                MessageBox.Show("Vui lòng chọn loại cần sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại mới!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                try
                {
                    LoaiBUS loaiBUS = new LoaiBUS();
                    LoaiDTO loaiDTO = new LoaiDTO();
                    loaiDTO.MaLoai = txtMaLoai.Text;
                    loaiDTO.TenLoai = txtTenLoai.Text;
                    bool kq = loaiBUS.CapNhatLoai(loaiDTO);
                    if (kq)
                    {
                        MessageBox.Show("Sửa loại thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadDoanhMuc();
                    }
                    else
                    {
                        MessageBox.Show("Sửa loại thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
