using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLShopGiayDep_BUS;
using QLShopGiayDep_BUS.QLShopGiayDep_BUS;
using QLShopGiayDep_DTO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace QLShopGiayDep_GUI
{
    public partial class frmQLSanPham : Form
    {
        SanPhamBUS spBUS = new SanPhamBUS();
        List<SanPhamDTO> lsSanPham = new List<SanPhamDTO>();
        SanPhamDTO spchon;
        public frmQLSanPham()
        {
            InitializeComponent();
        }

        private void FrmQLSanPham_Load(object sender, EventArgs e)
        {
            LoadDSThuongHieu();
            LoadDSLoai();
            LoadDSKichThuoc();
            LoadDSMauSac();
            LoadCboHangGiay();
            LoadCboLoaiGiay();
            LoadCboMauGiay();
            LoadCboSizeGiay();
            dgvSanPhan.AutoGenerateColumns = false;
            dgvSanPhan.RowTemplate.Height = 80;
            LoadDSSanPham();
        }

        private void LoadCboSizeGiay()
        {
            KichThuocBUS ktBUS = new KichThuocBUS();
            cboSizeGiay.DataSource = ktBUS.LayDSSize();
            cboSizeGiay.DisplayMember = "TenSize";
            cboSizeGiay.ValueMember = "MaSize";
        }

        private void LoadCboMauGiay()
        {
            MauBUS mauBUS = new MauBUS();
            cboMauGiay.DataSource = mauBUS.LayDSMau();
            cboMauGiay.DisplayMember = "TenMau";
            cboMauGiay.ValueMember = "MaMau";
        }

        private void LoadCboLoaiGiay()
        {
            LoaiBUS loaiBUS = new LoaiBUS();
            cboLoaiGiay.DataSource = loaiBUS.LayDSLoai();
            cboLoaiGiay.DisplayMember = "TenLoai";
            cboLoaiGiay.ValueMember = "MaLoai";
        }

        private void LoadCboHangGiay()
        {
            ThuongHieuBUS thuongHieuBUS = new ThuongHieuBUS();
            cboHangGiay.DataSource = thuongHieuBUS.LayDSThuongHieu();
            cboHangGiay.DisplayMember = "TenTH";
            cboHangGiay.ValueMember = "MaTH";
        }

        private void LoadDSThuongHieu()
        {
            ThuongHieuBUS thuongHieuBUS = new ThuongHieuBUS();
            List<ThuongHieuDTO> lsThuongHieu = thuongHieuBUS.LayDSThuongHieu();

            cboHang.DataSource = lsThuongHieu;
            cboHang.DisplayMember = "TenTH";
            cboHang.ValueMember = "MaTH";
        }

        private void LoadDSLoai()
        {
            LoaiBUS loaiBUS = new LoaiBUS();
            List<LoaiDTO> lsLoai = loaiBUS.LayDSLoai();

            cboLoai.DataSource = lsLoai;
            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "MaLoai";
        }

        private void LoadDSMauSac()
        {
            MauBUS mauBUS = new MauBUS();
            List<MauDTO> lsMau = mauBUS.LayDSMau();

            cboMauSac.DataSource = lsMau;
            cboMauSac.DisplayMember = "TenMau";
            cboMauSac.ValueMember = "MaMau";
        }

        private void LoadDSKichThuoc()
        {
            KichThuocBUS ktBUS = new KichThuocBUS();
            List<KichThuocDTO> lsKichThuoc = ktBUS.LayDSSize();

            cboSize.DataSource = lsKichThuoc;
            cboSize.DisplayMember = "TenSize";
            cboSize.ValueMember = "MaSize";
        }

        private void LoadDSSanPham()
        {
            lsSanPham = spBUS.LayDSSanPham();
            dgvSanPhan.DataSource = null;
            dgvSanPhan.DataSource = lsSanPham;
            dgvSanPhan.ClearSelection();
            spchon = null;
            HienThiThongTin();
        }

        private void txtTimSP_Enter(object sender, EventArgs e)
        {
            if (txtTimSP.Text == "Nhập tên sản phẩm cần tìm")
            {
                txtTimSP.Text = "";
                txtTimSP.ForeColor = Color.Black;
            }
        }

        private void txtTimSP_Leave(object sender, EventArgs e)
        {
            if (txtTimSP.Text == "")
            {
                txtTimSP.Text = "Nhập tên sản phẩm cần tìm";
                txtTimSP.ForeColor = Color.Gray;
            }
        }

        private void dgvSanPhan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSanPhan.Columns[e.ColumnIndex].Name == "colHinhAnh")
            {
                var sp = dgvSanPhan.Rows[e.RowIndex].DataBoundItem as SanPhamDTO;
                if (sp != null && !string.IsNullOrEmpty(sp.HinhAnh))
                {
                    try
                    {
                        // Đồng nhất đường dẫn DuLieu
                        string fullPath = Path.Combine(Application.StartupPath, "DuLieu", sp.HinhAnh.Trim());

                        if (File.Exists(fullPath))
                        {
                            byte[] bytes = File.ReadAllBytes(fullPath);
                            using (MemoryStream ms = new MemoryStream(bytes))
                            {
                                e.Value = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            e.Value = null;
                        }
                    }
                    catch
                    {
                        e.Value = null;
                    }
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string ten = (txtTimSP.Text == "Nhập tên sản phẩm cần tìm") ? "" : txtTimSP.Text.Trim();
            string loai = cboLoai.SelectedValue.ToString();
            string hang = cboHang.SelectedValue.ToString();
            string mau = cboMauSac.SelectedValue.ToString();
            string size = cboSize.SelectedValue.ToString();

            dgvSanPhan.DataSource = null;
            dgvSanPhan.DataSource = spBUS.TimKiemSanPham(ten, loai, hang, size, mau);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            cboHang.SelectedIndex = 0;
            cboLoai.SelectedIndex = 0;
            cboMauSac.SelectedIndex = 0;
            cboSize.SelectedIndex = 0;
            txtTimSP.Text = "Nhập tên sản phẩm cần tìm";
            txtTimSP.ForeColor = Color.Gray;
            dgvSanPhan.DataSource = spBUS.LayDSSanPham();
            dgvSanPhan.ClearSelection();
            spchon = null;
            HienThiThongTin();
            txtMaGiay.Text = spBUS.LayMaSanPhamTiepTheo();
        }

        private void dgvSanPhan_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSanPhan.SelectedRows.Count > 0)
            {
                spchon = dgvSanPhan.SelectedRows[0].DataBoundItem as SanPhamDTO;
            }
            else
            {
                spchon = null;
            }
            HienThiThongTin();
        }

        private void HienThiThongTin()
        {
            if (spchon != null)
            {
                txtMaGiay.Text = spchon.MaSP;
                txtTenGiay.Text = spchon.TenSP;
                nudGiaBan.Value = (decimal)spchon.GiaBan;
                rtbMoTa.Text = spchon.MoTa;
                HienThiHinhAnh(spchon.HinhAnh);
                cboHangGiay.SelectedValue = spchon.MaTH;
                cboLoaiGiay.SelectedValue = spchon.MaLoai;
                cboMauGiay.SelectedValue = spchon.MaMau;
                cboSizeGiay.SelectedValue = spchon.MaSize;
            }
            else
            {
                txtMaGiay.Text = spBUS.LayMaSanPhamTiepTheo();
                txtTenGiay.Text = "";
                nudGiaBan.Value = 0;
                rtbMoTa.Text = "";
                picAnhSP.Image = null;
                cboHangGiay.SelectedIndex = 0;
                cboLoaiGiay.SelectedIndex = 0;
                cboMauGiay.SelectedIndex = 0;
                cboSizeGiay.SelectedIndex = 0;
            }
        }

        private void HienThiHinhAnh(string tenFile)
        {
            try
            {
                if (string.IsNullOrEmpty(tenFile))
                {
                    picAnhSP.Image = null;
                    return;
                }

                // Đường dẫn: QLShopGiayDep_GUI\bin\Debug\DuLieu\filename
                string folderPath = Path.Combine(Application.StartupPath, "DuLieu");
                string fullPath = Path.Combine(folderPath, tenFile.Trim());

                if (File.Exists(fullPath))
                {
                    byte[] byteHA = File.ReadAllBytes(fullPath);
                    using (MemoryStream ms = new MemoryStream(byteHA))
                    {
                        picAnhSP.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    picAnhSP.Image = null;
                }
            }
            catch
            {
                picAnhSP.Image = null;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (KiemTraHopLe())
                {
                    //kiem tra ma sua ton tai
                    SanPhamDTO tim = lsSanPham.Find(o => o.MaSP == txtMaGiay.Text);
                    if (tim != null)
                    {
                        MessageBox.Show("Mã sản phẩm này đã tồn tại!");
                        return;
                    }
                    LayThongTin();
                    if (spBUS.ThemSanPham(spchon))
                    {
                        if (picAnhSP.Image != null)
                        {
                            string folderPath = Path.Combine(Application.StartupPath, "DuLieu");
                            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
                            string fullPath = Path.Combine(folderPath, spchon.HinhAnh);
                            picAnhSP.Image.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                        }
                        MessageBox.Show($"Thêm mới sản phẩm {spchon.TenSP}, có mã {spchon.MaSP} thành công");
                        LoadDSSanPham();
                    }
                    else
                    {
                        MessageBox.Show("Thêm mới không thành công");
                        spchon = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi DAL: " + ex.Message);

            }
        }

        private void LayThongTin()
        {
            if (spchon == null)
            {
                spchon = new SanPhamDTO();
                spchon.MaSP = txtMaGiay.Text;
            }
            spchon.TenSP = txtTenGiay.Text;
            spchon.MaTH = cboHangGiay.SelectedValue.ToString();
            spchon.MaLoai = cboLoaiGiay.SelectedValue.ToString();
            spchon.MaMau = cboMauGiay.SelectedValue.ToString();
            spchon.MaSize = cboSizeGiay.SelectedValue.ToString();
            spchon.GiaBan = nudGiaBan.Value;
            spchon.MoTa = rtbMoTa.Text;
            spchon.HinhAnh = $"{spchon.MaSP.Trim()}.jpg";
        }

        private bool KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(txtMaGiay.Text) || string.IsNullOrWhiteSpace(txtTenGiay.Text) ||
               cboLoaiGiay.SelectedIndex == -1 || cboHangGiay.SelectedIndex == -1 ||
               cboMauGiay.SelectedIndex == -1 || cboSizeGiay.SelectedIndex == -1 || nudGiaBan.Value <= 0)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin sản phẩm!");
                return false;
            }
            return true;
        }

        private void picAnhSP_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn ảnh sản phẩm";
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var img = Image.FromFile(ofd.FileName))
                    {
                        picAnhSP.Image = new Bitmap(img);
                    }
                    picAnhSP.Tag = ofd.FileName; // Lưu đường dẫn tạm thời để sau này lưu vào thư mục Images
                }
                catch
                {
                    MessageBox.Show("Không thể mở file ảnh. Vui lòng chọn file hợp lệ.");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (spchon != null)
            {
                try
                {
                    if (KiemTraHopLe())
                    {
                        LayThongTin();
                        if (spBUS.CapNhatSanPham(spchon))
                        {
                            if (picAnhSP.Image != null && picAnhSP.Tag != null)
                            {
                                string folderPath = Path.Combine(Application.StartupPath, "DuLieu");
                                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
                                string fullPath = Path.Combine(folderPath, spchon.HinhAnh);
                                picAnhSP.Image.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                            }
                            MessageBox.Show($"Sửa sản phẩm {spchon.TenSP}, có mã {spchon.MaSP} thành công");
                            LoadDSSanPham();
                        }
                        else
                        {
                            MessageBox.Show("Sửa không thành công");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi DAL: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (spchon == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            // Xác nhận trước khi xóa
            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm {spchon.TenSP} ({spchon.MaSP})?","Xác nhận xóa",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                if (spBUS.XoaSanPham(spchon.MaSP))
                {
                    MessageBox.Show($"Xóa sản phẩm {spchon.TenSP} thành công!");
                    spchon = null;
                    LoadDSSanPham();
                    HienThiThongTin();
                }
                else
                {
                    MessageBox.Show("Xóa không thành công!");
                }
            }
        }
    }
}
