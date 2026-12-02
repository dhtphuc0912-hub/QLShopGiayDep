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
    public partial class frmAdmin : Form
    {   
        public frmAdmin()
        {
            InitializeComponent();
        }

        // Hàm mở form chức năng vào vùng MDI
        private void MoFormChucNang(Form f)
        {
            foreach (Form form in this.MdiChildren)
            {
                form.Close();
            }

            f.MdiParent = this;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Show();
            f.Dock = DockStyle.Fill;        
            f.WindowState = FormWindowState.Normal; 
        }

        // Quản lý Nhân viên
        private void btnQLNV_Click(object sender, EventArgs e)
        { 
            frmQLSV a = new frmQLSV();
            MoFormChucNang(a);
        }

        // Quản lý Sản phẩm
        private void btnQLSP_Click(object sender, EventArgs e)
        {
            MoFormChucNang(new frmQLSanPham());
        }

        // Quản lý Kho
        private void btnQLK_Click(object sender, EventArgs e)
        {
            MoFormChucNang(new frmQLKho());
        }

        // Thống kê Báo cáo
        private void btnTKBC_Click(object sender, EventArgs e)
        {
            MoFormChucNang(new FrmThongKeBaoCao());
        }

        // Quản lý Danh mục
        private void btnQLDM_Click(object sender, EventArgs e)
        {
            MoFormChucNang(new frmQLDoanhMuc());
        }

        // Nút Quay lại POS
        private void btnQuayLaiPOS_Click(object sender, EventArgs e)
        {

            this.Close();
            
        }

        private void frmAdmin_Load(object sender, EventArgs e)
        {
            frmQLSV a = new frmQLSV();
            MoFormChucNang(a);
        }

        private void btnvoucher_Click(object sender, EventArgs e)
        {
            MoFormChucNang(new frmVoucher());
        }


    }
}