namespace QLShopGiayDep_GUI
{
    partial class frmAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnQuayLaiPOS = new System.Windows.Forms.Button();
            this.lblUserInfo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlTopBorder = new System.Windows.Forms.Panel();
            this.pnlSideBar = new System.Windows.Forms.Panel();
            this.btnTKBC = new System.Windows.Forms.Button();
            this.pnlMenuDanhMuc = new System.Windows.Forms.Panel();
            this.btnvoucher = new System.Windows.Forms.Button();
            this.pnlMenuThongKe = new System.Windows.Forms.Panel();
            this.btnQLDM = new System.Windows.Forms.Button();
            this.pnlMenuKho = new System.Windows.Forms.Panel();
            this.btnQLK = new System.Windows.Forms.Button();
            this.pnlMenuSanPham = new System.Windows.Forms.Panel();
            this.btnQLSP = new System.Windows.Forms.Button();
            this.pnlMenuNhanVien = new System.Windows.Forms.Panel();
            this.btnQLNV = new System.Windows.Forms.Button();
            this.pnlTopBar.SuspendLayout();
            this.pnlSideBar.SuspendLayout();
            this.pnlMenuDanhMuc.SuspendLayout();
            this.pnlMenuThongKe.SuspendLayout();
            this.pnlMenuKho.SuspendLayout();
            this.pnlMenuSanPham.SuspendLayout();
            this.pnlMenuNhanVien.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.Black;
            this.pnlTopBar.Controls.Add(this.btnQuayLaiPOS);
            this.pnlTopBar.Controls.Add(this.lblUserInfo);
            this.pnlTopBar.Controls.Add(this.lblTitle);
            this.pnlTopBar.Controls.Add(this.pnlTopBorder);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1200, 60);
            this.pnlTopBar.TabIndex = 0;
            // 
            // btnQuayLaiPOS
            // 
            this.btnQuayLaiPOS.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuayLaiPOS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuayLaiPOS.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnQuayLaiPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuayLaiPOS.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuayLaiPOS.ForeColor = System.Drawing.Color.DarkOrange;
            this.btnQuayLaiPOS.Location = new System.Drawing.Point(1030, 12);
            this.btnQuayLaiPOS.Name = "btnQuayLaiPOS";
            this.btnQuayLaiPOS.Size = new System.Drawing.Size(150, 35);
            this.btnQuayLaiPOS.TabIndex = 3;
            this.btnQuayLaiPOS.Text = "← Quay lại POS";
            this.btnQuayLaiPOS.UseVisualStyleBackColor = true;
            this.btnQuayLaiPOS.Click += new System.EventHandler(this.btnQuayLaiPOS_Click);
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserInfo.AutoSize = true;
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblUserInfo.Location = new System.Drawing.Point(921, 22);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(0, 25);
            this.lblUserInfo.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblTitle.Location = new System.Drawing.Point(20, 11);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(246, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "SHOE POS | ADMIN👨🏻‍💻";
            // 
            // pnlTopBorder
            // 
            this.pnlTopBorder.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlTopBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopBorder.Location = new System.Drawing.Point(0, 58);
            this.pnlTopBorder.Name = "pnlTopBorder";
            this.pnlTopBorder.Size = new System.Drawing.Size(1200, 2);
            this.pnlTopBorder.TabIndex = 0;
            // 
            // pnlSideBar
            // 
            this.pnlSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlSideBar.Controls.Add(this.btnTKBC);
            this.pnlSideBar.Controls.Add(this.pnlMenuDanhMuc);
            this.pnlSideBar.Controls.Add(this.pnlMenuThongKe);
            this.pnlSideBar.Controls.Add(this.pnlMenuKho);
            this.pnlSideBar.Controls.Add(this.pnlMenuSanPham);
            this.pnlSideBar.Controls.Add(this.pnlMenuNhanVien);
            this.pnlSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideBar.Location = new System.Drawing.Point(0, 60);
            this.pnlSideBar.Name = "pnlSideBar";
            this.pnlSideBar.Size = new System.Drawing.Size(235, 640);
            this.pnlSideBar.TabIndex = 1;
            // 
            // btnTKBC
            // 
            this.btnTKBC.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnTKBC.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTKBC.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnTKBC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTKBC.Font = new System.Drawing.Font("Segoe UI Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTKBC.ForeColor = System.Drawing.Color.White;
            this.btnTKBC.Location = new System.Drawing.Point(0, 300);
            this.btnTKBC.Name = "btnTKBC";
            this.btnTKBC.Size = new System.Drawing.Size(235, 60);
            this.btnTKBC.TabIndex = 0;
            this.btnTKBC.Text = "📊 Thống kê Báo cáo";
            this.btnTKBC.UseVisualStyleBackColor = false;
            this.btnTKBC.Click += new System.EventHandler(this.btnTKBC_Click);
            // 
            // pnlMenuDanhMuc
            // 
            this.pnlMenuDanhMuc.Controls.Add(this.btnvoucher);
            this.pnlMenuDanhMuc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlMenuDanhMuc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuDanhMuc.Location = new System.Drawing.Point(0, 240);
            this.pnlMenuDanhMuc.Name = "pnlMenuDanhMuc";
            this.pnlMenuDanhMuc.Size = new System.Drawing.Size(235, 60);
            this.pnlMenuDanhMuc.TabIndex = 4;
            // 
            // btnvoucher
            // 
            this.btnvoucher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnvoucher.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnvoucher.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnvoucher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnvoucher.Font = new System.Drawing.Font("Segoe UI Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnvoucher.ForeColor = System.Drawing.Color.White;
            this.btnvoucher.Location = new System.Drawing.Point(0, 0);
            this.btnvoucher.Name = "btnvoucher";
            this.btnvoucher.Size = new System.Drawing.Size(235, 60);
            this.btnvoucher.TabIndex = 5;
            this.btnvoucher.Text = "🎟️ Voucher";
            this.btnvoucher.UseVisualStyleBackColor = false;
            this.btnvoucher.Click += new System.EventHandler(this.btnvoucher_Click);
            // 
            // pnlMenuThongKe
            // 
            this.pnlMenuThongKe.Controls.Add(this.btnQLDM);
            this.pnlMenuThongKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlMenuThongKe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuThongKe.Location = new System.Drawing.Point(0, 180);
            this.pnlMenuThongKe.Name = "pnlMenuThongKe";
            this.pnlMenuThongKe.Size = new System.Drawing.Size(235, 60);
            this.pnlMenuThongKe.TabIndex = 3;
            // 
            // btnQLDM
            // 
            this.btnQLDM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnQLDM.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQLDM.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnQLDM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLDM.Font = new System.Drawing.Font("Segoe UI Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLDM.ForeColor = System.Drawing.Color.White;
            this.btnQLDM.Location = new System.Drawing.Point(0, 0);
            this.btnQLDM.Name = "btnQLDM";
            this.btnQLDM.Size = new System.Drawing.Size(235, 60);
            this.btnQLDM.TabIndex = 0;
            this.btnQLDM.Text = "📁 Quản lý Danh mục";
            this.btnQLDM.UseVisualStyleBackColor = false;
            this.btnQLDM.Click += new System.EventHandler(this.btnQLDM_Click);
            // 
            // pnlMenuKho
            // 
            this.pnlMenuKho.Controls.Add(this.btnQLK);
            this.pnlMenuKho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlMenuKho.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuKho.Location = new System.Drawing.Point(0, 120);
            this.pnlMenuKho.Name = "pnlMenuKho";
            this.pnlMenuKho.Size = new System.Drawing.Size(235, 60);
            this.pnlMenuKho.TabIndex = 2;
            // 
            // btnQLK
            // 
            this.btnQLK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnQLK.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQLK.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnQLK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLK.Font = new System.Drawing.Font("Segoe UI Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLK.ForeColor = System.Drawing.Color.White;
            this.btnQLK.Location = new System.Drawing.Point(0, 0);
            this.btnQLK.Name = "btnQLK";
            this.btnQLK.Size = new System.Drawing.Size(235, 60);
            this.btnQLK.TabIndex = 0;
            this.btnQLK.Text = "📦 Quản lý Kho";
            this.btnQLK.UseVisualStyleBackColor = false;
            this.btnQLK.Click += new System.EventHandler(this.btnQLK_Click);
            // 
            // pnlMenuSanPham
            // 
            this.pnlMenuSanPham.Controls.Add(this.btnQLSP);
            this.pnlMenuSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlMenuSanPham.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuSanPham.Location = new System.Drawing.Point(0, 60);
            this.pnlMenuSanPham.Name = "pnlMenuSanPham";
            this.pnlMenuSanPham.Size = new System.Drawing.Size(235, 60);
            this.pnlMenuSanPham.TabIndex = 1;
            // 
            // btnQLSP
            // 
            this.btnQLSP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnQLSP.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQLSP.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnQLSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLSP.Font = new System.Drawing.Font("Segoe UI Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLSP.ForeColor = System.Drawing.Color.White;
            this.btnQLSP.Location = new System.Drawing.Point(0, 0);
            this.btnQLSP.Name = "btnQLSP";
            this.btnQLSP.Size = new System.Drawing.Size(235, 60);
            this.btnQLSP.TabIndex = 0;
            this.btnQLSP.Text = "👟 Quản lý Sản phẩm";
            this.btnQLSP.UseVisualStyleBackColor = false;
            this.btnQLSP.Click += new System.EventHandler(this.btnQLSP_Click);
            // 
            // pnlMenuNhanVien
            // 
            this.pnlMenuNhanVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.pnlMenuNhanVien.Controls.Add(this.btnQLNV);
            this.pnlMenuNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlMenuNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenuNhanVien.Location = new System.Drawing.Point(0, 0);
            this.pnlMenuNhanVien.Name = "pnlMenuNhanVien";
            this.pnlMenuNhanVien.Size = new System.Drawing.Size(235, 60);
            this.pnlMenuNhanVien.TabIndex = 0;
            // 
            // btnQLNV
            // 
            this.btnQLNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.btnQLNV.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnQLNV.FlatAppearance.BorderColor = System.Drawing.Color.DarkOrange;
            this.btnQLNV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQLNV.Font = new System.Drawing.Font("Segoe UI Light", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQLNV.ForeColor = System.Drawing.Color.White;
            this.btnQLNV.Location = new System.Drawing.Point(0, 0);
            this.btnQLNV.Name = "btnQLNV";
            this.btnQLNV.Size = new System.Drawing.Size(235, 60);
            this.btnQLNV.TabIndex = 0;
            this.btnQLNV.Text = "👥 Quản lý Nhân viên";
            this.btnQLNV.UseVisualStyleBackColor = false;
            this.btnQLNV.Click += new System.EventHandler(this.btnQLNV_Click);
            // 
            // frmAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlSideBar);
            this.Controls.Add(this.pnlTopBar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.IsMdiContainer = true;
            this.Name = "frmAdmin";
            this.Text = "Admin Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmAdmin_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlSideBar.ResumeLayout(false);
            this.pnlMenuDanhMuc.ResumeLayout(false);
            this.pnlMenuThongKe.ResumeLayout(false);
            this.pnlMenuKho.ResumeLayout(false);
            this.pnlMenuSanPham.ResumeLayout(false);
            this.pnlMenuNhanVien.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        // Top Header
        public System.Windows.Forms.Panel pnlTopBar;
        public System.Windows.Forms.Panel pnlTopBorder;
        public System.Windows.Forms.Label lblTitle;
        public System.Windows.Forms.Label lblUserInfo;
        public System.Windows.Forms.Button btnQuayLaiPOS;

        // Side Bar
        public System.Windows.Forms.Panel pnlSideBar;

        // Menu 1: Nhân viên
        public System.Windows.Forms.Panel pnlMenuNhanVien;
        // Menu 2: Sản phẩm
        public System.Windows.Forms.Panel pnlMenuSanPham;

        // Menu 3: Kho
        public System.Windows.Forms.Panel pnlMenuKho;

        // Menu 4: Thống kê
        public System.Windows.Forms.Panel pnlMenuThongKe;

        // Menu 5: Danh mục
        public System.Windows.Forms.Panel pnlMenuDanhMuc;
        private System.Windows.Forms.Button btnQLDM;
        private System.Windows.Forms.Button btnTKBC;
        private System.Windows.Forms.Button btnQLK;
        private System.Windows.Forms.Button btnQLSP;
        private System.Windows.Forms.Button btnQLNV;
        private System.Windows.Forms.Button btnvoucher;
    }
}