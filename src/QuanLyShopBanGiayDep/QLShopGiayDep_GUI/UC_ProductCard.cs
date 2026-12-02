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
    public partial class UC_ProductCard : UserControl
    {
        public string MaSP { get; set; }

        public string TenSP
        {
            get { return lblTenSP.Text; }
            set { lblTenSP.Text = value; }
        }

        public string GiaBan
        {
            get { return lblGia.Text; }
            set { lblGia.Text = value; }
        }

        public string ThuongHieu
        {
            get { return lblHang.Text; }
            set { lblHang.Text = value; }
        }

        public Image HinhAnh
        {
            get { return picHinhAnh.Image; }
            set { picHinhAnh.Image = value; }
        }

        public event EventHandler CardClicked;

        public UC_ProductCard()
        {
            InitializeComponent();
            this.Click += UC_Click;
            picHinhAnh.Click += UC_Click;
            lblTenSP.Click += UC_Click;
            lblGia.Click += UC_Click;
            lblHang.Click += UC_Click;
        }

        private void UC_Click(object sender, EventArgs e)
        {
            if (CardClicked != null)
            {
                CardClicked.Invoke(this, e);
            }
        }
    }
}
