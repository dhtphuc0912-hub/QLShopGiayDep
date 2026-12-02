using DoAnPOS;
using QLShopGiayDep_BUS;
using QLShopGiayDep_BUS.QLShopGiayDep_BUS;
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
    public partial class frmPOS : Form
    {
        // ================== 1. FIELD / BIẾN TOÀN CỤC ==================
        private bool isLoggingOut = false;
        SanPhamBUS spBUS = new SanPhamBUS();
        private string placeholderGiay = "Nhập mã giày, tên giày để tìm kiếm...";
        private string placeholderKhach = "Nhập SĐT tìm khách...";

        // ================== 2. CONSTRUCTOR ==================
        public frmPOS()
        {
    
            InitializeComponent();
        }

        // ================== 3. FORM EVENTS ==================
        private void frmPOS_Load_1(object sender, EventArgs e)
        {
            string currentUser = frmDangNhap.TenDangNhapHienTai;
            TaiKhoanBUS tkBUS = new TaiKhoanBUS();
            string tenHienThi = tkBUS.LayTenNhanVien(currentUser);
            lblThuNgan.Text = "👤 Thu Ngân:"+ tenHienThi.Trim();
            LoadDanhSachGiay("");
        }

        // ================== 4. BUTTON EVENTS ==================
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult tb = MessageBox.Show("Bạn có chắc chắn muốn chốt ca và đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (tb == DialogResult.Yes)
            {
                isLoggingOut = true;
                XuLyChotCa();
                this.Close();
            }
        }

        private void btnVoucher_Click(object sender, EventArgs e)
        {
            decimal tongTienHienTai = 0;
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (!row.IsNewRow && row.Cells["colThanhTien"].Value != null)
                {
                    tongTienHienTai += Convert.ToDecimal(row.Cells["colThanhTien"].Value);
                }
            }

            if (tongTienHienTai == 0)
            {
                MessageBox.Show("Giỏ hàng trống, không thể áp dụng Voucher!", "Thông báo");
                return;
            }

            frmChonVoucher frm = new frmChonVoucher(tongTienHienTai);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Nhận lấy mã giảm giá
                voucherDaChon = frm.VoucherDuocChon;

                // Kích hoạt lại hàm tính tiền để nó cắn % giảm giá
                TinhTongTien();

                MessageBox.Show($"Đã áp dụng thành công mã: {voucherDaChon.TenKM}", "Thông báo");
            }
        }

        private string maKhachHangChon = null;
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.Rows.Count == 0 || (dgvGioHang.Rows.Count == 1 && dgvGioHang.Rows[0].IsNewRow))
            {
                MessageBox.Show("Giỏ hàng đang trống! Vui lòng chọn sản phẩm trước khi thanh toán.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTimKhach.Text) || txtTimKhach.Text == placeholderKhach)
            {
                MessageBox.Show("Vui lòng nhập Số điện thoại khách hàng để tích điểm và bảo hành!",
                                "Nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTimKhach.Focus();
                return;
            }

            if (cboPhuongThucTT.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboPhuongThucTT.Text))
            {
                MessageBox.Show("Vui lòng chọn Phương thức thanh toán (Tiền mặt / Chuyển khoản)!",
                                "Nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboPhuongThucTT.Focus();
                return;
            }

            decimal canTra = Convert.ToDecimal(lblThanhTien.Text.Replace(" đ", "").Replace(",", ""));
            if (canTra < 0)
            {
                MessageBox.Show("Lỗi tính toán: Số tiền cần trả không hợp lệ (Bị âm). Vui lòng kiểm tra lại Voucher!",
                                "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Xác nhận thanh toán hóa đơn này?", "Chốt đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            HoaDonDTO hd = new HoaDonDTO();
            hd.MaHD = "HD" + DateTime.Now.ToString("yyMMddHHmmss");
            hd.NgayBan = DateTime.Now;
            hd.MaNV = frmDangNhap.MaNhanVienHienTai;
            hd.MaKH = maKhachHangChon;
            hd.MaKM = (voucherDaChon != null) ? voucherDaChon.MaKM : null;
            hd.TienGiam = decimal.Parse(lblTienGiam.Text.Replace(" đ", "").Replace(".", "").Replace(",", ""));
            hd.ThanhTien = decimal.Parse(lblThanhTien.Text.Replace(" đ", "").Replace(".", "").Replace(",", ""));
            hd.HinhThucThanhToan = cboPhuongThucTT.SelectedItem != null ? cboPhuongThucTT.SelectedItem.ToString() : "Tiền mặt";

            List<CTHoaDonDTO> dsCTHD = new List<CTHoaDonDTO>();
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (row.IsNewRow) continue; // Bỏ qua dòng trống

                CTHoaDonDTO ct = new CTHoaDonDTO();
                ct.MaHD = hd.MaHD;
                // Đảm bảo cột "colMaCTSP" có tồn tại trên Grid (dù bị ẩn) nhé
                ct.MaCTSP = Convert.ToInt16(row.Cells["colMaCTSP"].Value);
                ct.SoLuong = Convert.ToInt32(row.Cells["colSL"].Value);
                ct.DonGia = Convert.ToDecimal(row.Cells["colDonGia"].Value);
                ct.TongTien = Convert.ToDecimal(row.Cells["colThanhTien"].Value);

                dsCTHD.Add(ct);
            }
            // ---- KẾT THÚC VÒNG LẶP Ở ĐÂY ----

            // ---- ĐEM PHẦN LƯU DATABASE RA NGOÀI VÒNG LẶP ----
            HoaDonBUS hdBUS = new HoaDonBUS();
            bool ketQua = hdBUS.ThanhToanHoaDon(hd, dsCTHD);

            if (ketQua)
            {
                DialogResult rs = MessageBox.Show($"Thanh toán thành công!\nMã hóa đơn: {hd.MaHD}\n\nBạn có muốn in hóa đơn cho khách không?",
                                          "Chốt đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (rs == DialogResult.Yes)
                {
                    // Mở form in và truyền cái Mã HD vừa tạo sang đó
                    frmInHoaDon frmIn = new frmInHoaDon(hd.MaHD);
                    frmIn.ShowDialog();
                }
                dgvGioHang.Rows.Clear();
                voucherDaChon = null;
                TinhTongTien();
                txtTimKhach.Text = placeholderKhach;
                txtTimKhach.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình lưu hóa đơn. Vui lòng thử lại!",
                                "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemKhach_Click(object sender, EventArgs e)
        {
            string sdtHienTai = txtTimKhach.Text.Trim();
            if (sdtHienTai == placeholderKhach) sdtHienTai = "";

            frmThemKhachNhanh frm = new frmThemKhachNhanh(sdtHienTai);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                khachHangHienTai = frm.KhachHangMoi;

                txtTimKhach.Text = khachHangHienTai.SDT;
                lblTenKhach.Text = "Khách hàng: " + khachHangHienTai.HoTen;
                lblTenKhach.ForeColor = System.Drawing.Color.LimeGreen;

                MessageBox.Show("Đã tự động chọn khách hàng mới vừa thêm!", "Thành công");
            }
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            frmBaoCao fbc = new frmBaoCao();
            fbc.Show();
        }

        // ================== 5. CONTROL EVENTS ==================
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (tuKhoa == placeholderGiay)
            {
                LoadDanhSachGiay(""); // Load lại toàn bộ giày
                return;
            }
            LoadDanhSachGiay(tuKhoa);
        }

        private void UC_TheGiay_CardClicked(object sender, EventArgs e)
        {
            UC_ProductCard card = sender as UC_ProductCard;
            if (card == null) return;
            // 1. Mở Form chọn Size/Màu và truyền thông tin sang
            frmSelectAttribute frm = new frmSelectAttribute(card.MaSP, card.TenSP);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Nhận dữ liệu từ Form con
                var ct = frm.ChiTietDuocChon;
                int slMua = frm.SoLuongMua;

                // 2. Kiểm tra xem mặt hàng này (cùng MaCTSP) đã có trong lưới chưa?
                bool daTonTai = false;
                foreach (DataGridViewRow row in dgvGioHang.Rows)
                {
                    // BẢO VỆ 1: Bỏ qua dòng trống mặc định ở cuối DataGridView
                    if (row.IsNewRow) continue;

                    // BẢO VỆ 2: Kiểm tra ô có dữ liệu không trước khi ép kiểu
                    if (row.Cells["colMaCTSP"].Value != null &&
                        row.Cells["colMaCTSP"].Value.ToString() == ct.MaCTSP.ToString())
                    {
                        // Nếu đã có, cộng dồn số lượng và tính lại thành tiền
                        int slCu = int.Parse(row.Cells["colSL"].Value.ToString());
                        int slMoi = slCu + slMua;

                        row.Cells["colSL"].Value = slMoi;
                        row.Cells["colThanhTien"].Value = slMoi * ct.GiaBan;

                        daTonTai = true;
                        break;
                    }
                }

                // 3. Nếu chưa có thì thêm dòng mới vào DataGridView
                if (!daTonTai)
                {
                    dgvGioHang.Rows.Add(
                        ct.MaCTSP,
                        card.TenSP,
                        ct.MaSize,
                        slMua,
                        ct.GiaBan,
                        slMua * ct.GiaBan
                    );
                }
                TinhTongTien();
            }
        }

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == placeholderGiay)
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.White; // Chữ khi gõ sẽ có màu trắng
            }
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                txtTimKiem.Text = placeholderGiay;
                txtTimKiem.ForeColor = Color.Gray; // Chữ mờ mặc định màu xám
            }
        }

        private void txtTimKhach_Enter(object sender, EventArgs e)
        {
            if (txtTimKhach.Text == placeholderKhach)
            {
                txtTimKhach.Text = "";
                txtTimKhach.ForeColor = Color.White;
            }
        }

        private void txtTimKhach_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTimKhach.Text))
            {
                txtTimKhach.Text = placeholderKhach;
                txtTimKhach.ForeColor = Color.Gray;
            }
        }

        private KhachHangDTO khachHangHienTai = null;
        private void txtTimKhach_TextChanged(object sender, EventArgs e)
        {
            string sdt = txtTimKhach.Text.Trim();

            // 1. Bỏ qua nếu ô đang trống hoặc đang hiện chữ mờ (Placeholder)
            if (string.IsNullOrWhiteSpace(sdt) || sdt == placeholderKhach)
            {
                khachHangHienTai = null;
                lblTenKhach.Text = "Khách hàng: Khách vãng lai";
                lblTenKhach.ForeColor = System.Drawing.Color.White; // Hoặc màu xám tùy bạn
                return;
            }

            // 2. Gọi BUS để tìm khách hàng (Hàm DAO đang dùng là tìm khớp chính xác SĐT)
            KhachHangBUS khBUS = new KhachHangBUS();
            KhachHangDTO kh = khBUS.TimKhachHangTheoSDT(sdt);

            if (kh != null)
            {
                // KHI GÕ ĐÚNG VÀ ĐỦ SĐT CỦA KHÁCH QUEN
                khachHangHienTai = kh;

                // Hiện tên khách lên và đổi màu xanh lá cho nổi bật
                lblTenKhach.Text = "Khách hàng: " + kh.HoTen;
                lblTenKhach.ForeColor = System.Drawing.Color.LimeGreen;
            }
            else
            {
                // KHI ĐANG GÕ DỞ HOẶC KHÁCH MỚI TINH
                khachHangHienTai = null;
                lblTenKhach.Text = "Khách hàng: Khách vãng lai";
                lblTenKhach.ForeColor = System.Drawing.Color.White;
            }
        }

        private void dgvGioHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvGioHang.Rows.Count) return;
            if (dgvGioHang.Rows[e.RowIndex].IsNewRow) return;
            if (dgvGioHang.Columns[e.ColumnIndex].Name == "colXoa")
            {
                string tenSP = dgvGioHang.Rows[e.RowIndex].Cells["colTenGiay"].Value.ToString();
                DialogResult dialogResult = MessageBox.Show($"Bạn có chắc chắn muốn xóa [{tenSP}] khỏi giỏ hàng không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {
                    dgvGioHang.Rows.RemoveAt(e.RowIndex);
                    TinhTongTien();
                }
            }
        }

        // ================== 6. BUSINESS LOGIC (XỬ LÝ NGHIỆP VỤ) ==================
        private void XuLyChotCa()
        {
            try
            {
                string currentUser = frmDangNhap.TenDangNhapHienTai;
                TaiKhoanBUS tkBUS = new TaiKhoanBUS();
                tkBUS.DangXuat(currentUser);
                MessageBox.Show("Đã chốt ca và cộng dồn giờ làm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private KhuyenMaiDTO voucherDaChon = null;
        private void TinhTongTien()
        {
            decimal tongTien = 0;
            foreach (DataGridViewRow row in dgvGioHang.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["colThanhTien"].Value != null)
                {
                    tongTien += Convert.ToDecimal(row.Cells["colThanhTien"].Value);
                }
            }

            decimal tienGiam = 0;
            if (voucherDaChon != null)
            {
                if (tongTien >= voucherDaChon.DonHangToiThieu)
                {
                    tienGiam = tongTien * (decimal)(voucherDaChon.PhanTramGiam / 100.0);
                }
                else
                {
                    voucherDaChon = null;
                    MessageBox.Show("Tổng tiền không còn đủ điều kiện áp dụng mã này!", "Hủy Voucher");
                }
            }

            decimal canTra = tongTien - tienGiam;
            if (canTra < 0) canTra = 0;

            lblTongTien.Text = string.Format("{0:N0} đ", tongTien);
            lblTienGiam.Text = string.Format("{0:N0} đ", tienGiam);
            lblThanhTien.Text = string.Format("{0:N0} đ", canTra);
        }

        // ================== 7. DATA LOADING ==================
        private void LoadDanhSachGiay(string tuKhoa = "")
        {
            flpSanPham.Controls.Clear();
            List<SanPhamDTO> dsGiay = spBUS.LayDanhSachGiay(tuKhoa);

            foreach (SanPhamDTO sp in dsGiay)
            {
                UC_ProductCard theGiay = new UC_ProductCard();

                theGiay.MaSP = sp.MaSP;
                theGiay.TenSP = sp.TenSP;
                theGiay.ThuongHieu = $"{sp.MaTH} • {sp.MaLoai}";
                theGiay.GiaBan = string.Format("{0:N0} đ", sp.GiaBanHienThi);

                // --- XỬ LÝ LOAD HÌNH ẢNH THỰC TẾ ---
                try
                {
                    string duongDanAnh = System.IO.Path.Combine(Application.StartupPath, "DuLieu", sp.HinhAnh);
                    if (System.IO.File.Exists(duongDanAnh))
                    {
                        theGiay.HinhAnh = Image.FromFile(duongDanAnh);
                    }
                    else
                    {
                        theGiay.HinhAnh = null;
                    }
                }
                catch (Exception ex)
                {
                    theGiay.HinhAnh = null;
                    // Bật thông báo này lên để xem lỗi thật sự là gì
                    MessageBox.Show($"Lỗi load ảnh giày {sp.TenSP}:\n{ex.Message}", "Bắt bệnh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                theGiay.CardClicked += UC_TheGiay_CardClicked;
                flpSanPham.Controls.Add(theGiay);
            }
        }

        
    }
}
