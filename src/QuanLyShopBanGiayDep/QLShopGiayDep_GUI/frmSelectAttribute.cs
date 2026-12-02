using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QLShopGiayDep_BUS; // Nhớ sửa theo namespace
using QLShopGiayDep_DTO;

namespace DoAnPOS
{
    public partial class frmSelectAttribute : Form
    {
        // Hai biến public để trả dữ liệu ngược về cho form POS
        public CTSanPhamDTO ChiTietDuocChon { get; private set; }
        public int SoLuongMua { get; private set; }

        private List<CTSanPhamDTO> dsChiTiet = new List<CTSanPhamDTO>();

        // Hàm tạo (Constructor) yêu cầu truyền MaSP và TenSP
        public frmSelectAttribute(string maSP, string tenSP)
        {
            InitializeComponent();
            lblTenGiay.Text = "Đang chọn: " + tenSP;

            // Load danh sách size từ DB (Dùng BUS của ChiTietSanPham)
            CTSanPhamBUS ctBUS = new CTSanPhamBUS();
            dsChiTiet = ctBUS.LayChiTietCuaGiay(maSP);

            // Đổ vào DataGridView
            foreach (var ct in dsChiTiet)
            {
                dgvChiTiet.Rows.Add(ct.MaCTSP, ct.MaSize, ct.MaMau, string.Format("{0:N0} đ", ct.GiaBan), ct.SoLuong);
            }
        }

        private void btnThemVaoGio_Click_1(object sender, EventArgs e)
        {
            if (dgvChiTiet.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 Size/Màu trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy dòng đang được chọn
            int index = dgvChiTiet.SelectedRows[0].Index;
            CTSanPhamDTO ct = dsChiTiet[index]; // Lấy đối tượng tương ứng

            int slMua = (int)nudSoLuong.Value;

            // Lớp bảo vệ số 2: Kiểm tra số lượng mua có vượt tồn kho không?
            if (slMua > ct.SoLuong)
            {
                MessageBox.Show($"Chỉ còn {ct.SoLuong} đôi trong kho. Không đủ để bán!", "Lỗi kho", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Gán dữ liệu vào biến và đóng form với trạng thái OK
            ChiTietDuocChon = ct;
            SoLuongMua = slMua;
            this.DialogResult = DialogResult.OK; // Báo cho form POS biết là chọn thành công
            this.Close();
        }
    }
}