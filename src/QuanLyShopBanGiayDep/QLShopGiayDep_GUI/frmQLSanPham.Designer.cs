namespace QLShopGiayDep_GUI
{
    partial class frmQLSanPham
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvSanPhan = new System.Windows.Forms.DataGridView();
            this.colMaGiay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHinhAnh = new System.Windows.Forms.DataGridViewImageColumn();
            this.colLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label5 = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.gpoCTSanPham = new System.Windows.Forms.GroupBox();
            this.cboSizeGiay = new System.Windows.Forms.ComboBox();
            this.cboMauGiay = new System.Windows.Forms.ComboBox();
            this.cboLoaiGiay = new System.Windows.Forms.ComboBox();
            this.cboHangGiay = new System.Windows.Forms.ComboBox();
            this.txtTenGiay = new System.Windows.Forms.TextBox();
            this.nudGiaBan = new System.Windows.Forms.NumericUpDown();
            this.rtbMoTa = new System.Windows.Forms.TextBox();
            this.txtMaGiay = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.picAnhSP = new System.Windows.Forms.PictureBox();
            this.cboMauSac = new System.Windows.Forms.ComboBox();
            this.cboSize = new System.Windows.Forms.ComboBox();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.cboHang = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.txtTimSP = new System.Windows.Forms.TextBox();
            this.gpo1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPhan)).BeginInit();
            this.gpoCTSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhSP)).BeginInit();
            this.gpo1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSanPhan
            // 
            this.dgvSanPhan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSanPhan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSanPhan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPhan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaGiay,
            this.colTen,
            this.colHinhAnh,
            this.colLoai,
            this.colMau,
            this.colSize,
            this.colHang,
            this.colGia,
            this.colMoTa});
            this.dgvSanPhan.Location = new System.Drawing.Point(12, 127);
            this.dgvSanPhan.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvSanPhan.MultiSelect = false;
            this.dgvSanPhan.Name = "dgvSanPhan";
            this.dgvSanPhan.RowHeadersVisible = false;
            this.dgvSanPhan.RowHeadersWidth = 51;
            this.dgvSanPhan.RowTemplate.Height = 24;
            this.dgvSanPhan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPhan.Size = new System.Drawing.Size(904, 435);
            this.dgvSanPhan.TabIndex = 10;
            this.dgvSanPhan.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvSanPhan_CellFormatting);
            this.dgvSanPhan.SelectionChanged += new System.EventHandler(this.dgvSanPhan_SelectionChanged);
            // 
            // colMaGiay
            // 
            this.colMaGiay.DataPropertyName = "MaSP";
            this.colMaGiay.HeaderText = "Mã Giày";
            this.colMaGiay.MinimumWidth = 6;
            this.colMaGiay.Name = "colMaGiay";
            // 
            // colTen
            // 
            this.colTen.DataPropertyName = "TenSP";
            this.colTen.HeaderText = "Tên Giày";
            this.colTen.MinimumWidth = 6;
            this.colTen.Name = "colTen";
            // 
            // colHinhAnh
            // 
            this.colHinhAnh.HeaderText = "Hình Ảnh";
            this.colHinhAnh.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.colHinhAnh.MinimumWidth = 6;
            this.colHinhAnh.Name = "colHinhAnh";
            this.colHinhAnh.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colHinhAnh.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colLoai
            // 
            this.colLoai.DataPropertyName = "TenLoai";
            this.colLoai.HeaderText = "Loại Giày";
            this.colLoai.MinimumWidth = 6;
            this.colLoai.Name = "colLoai";
            this.colLoai.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // colMau
            // 
            this.colMau.DataPropertyName = "TenMau";
            this.colMau.HeaderText = "Màu";
            this.colMau.MinimumWidth = 6;
            this.colMau.Name = "colMau";
            // 
            // colSize
            // 
            this.colSize.DataPropertyName = "TenSize";
            this.colSize.HeaderText = "Size";
            this.colSize.MinimumWidth = 6;
            this.colSize.Name = "colSize";
            // 
            // colHang
            // 
            this.colHang.DataPropertyName = "TenTH";
            this.colHang.HeaderText = "Hãng Giày";
            this.colHang.MinimumWidth = 6;
            this.colHang.Name = "colHang";
            // 
            // colGia
            // 
            this.colGia.DataPropertyName = "GiaBan";
            this.colGia.HeaderText = "Giá";
            this.colGia.MinimumWidth = 6;
            this.colGia.Name = "colGia";
            // 
            // colMoTa
            // 
            this.colMoTa.DataPropertyName = "MoTa";
            this.colMoTa.HeaderText = "Mô Tả";
            this.colMoTa.MinimumWidth = 6;
            this.colMoTa.Name = "colMoTa";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkOrange;
            this.label5.Location = new System.Drawing.Point(550, 2);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(254, 32);
            this.label5.TabIndex = 11;
            this.label5.Text = "QUẢN LÝ SẢN PHẨM";
            // 
            // btnThem
            // 
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Location = new System.Drawing.Point(6, 469);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(97, 35);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "✚ Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Location = new System.Drawing.Point(136, 469);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(97, 35);
            this.btnSua.TabIndex = 4;
            this.btnSua.Text = "📝 Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Location = new System.Drawing.Point(266, 469);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(97, 35);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "🗑 Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // gpoCTSanPham
            // 
            this.gpoCTSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gpoCTSanPham.Controls.Add(this.cboSizeGiay);
            this.gpoCTSanPham.Controls.Add(this.cboMauGiay);
            this.gpoCTSanPham.Controls.Add(this.cboLoaiGiay);
            this.gpoCTSanPham.Controls.Add(this.cboHangGiay);
            this.gpoCTSanPham.Controls.Add(this.txtTenGiay);
            this.gpoCTSanPham.Controls.Add(this.nudGiaBan);
            this.gpoCTSanPham.Controls.Add(this.rtbMoTa);
            this.gpoCTSanPham.Controls.Add(this.txtMaGiay);
            this.gpoCTSanPham.Controls.Add(this.label13);
            this.gpoCTSanPham.Controls.Add(this.label12);
            this.gpoCTSanPham.Controls.Add(this.label11);
            this.gpoCTSanPham.Controls.Add(this.label10);
            this.gpoCTSanPham.Controls.Add(this.label9);
            this.gpoCTSanPham.Controls.Add(this.label8);
            this.gpoCTSanPham.Controls.Add(this.label7);
            this.gpoCTSanPham.Controls.Add(this.label6);
            this.gpoCTSanPham.Controls.Add(this.picAnhSP);
            this.gpoCTSanPham.Controls.Add(this.btnXoa);
            this.gpoCTSanPham.Controls.Add(this.btnThem);
            this.gpoCTSanPham.Controls.Add(this.btnSua);
            this.gpoCTSanPham.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpoCTSanPham.ForeColor = System.Drawing.Color.White;
            this.gpoCTSanPham.Location = new System.Drawing.Point(922, 37);
            this.gpoCTSanPham.Name = "gpoCTSanPham";
            this.gpoCTSanPham.Size = new System.Drawing.Size(391, 525);
            this.gpoCTSanPham.TabIndex = 13;
            this.gpoCTSanPham.TabStop = false;
            this.gpoCTSanPham.Text = "Chi Tiết Sản Phẩm";
            // 
            // cboSizeGiay
            // 
            this.cboSizeGiay.FormattingEnabled = true;
            this.cboSizeGiay.Location = new System.Drawing.Point(106, 285);
            this.cboSizeGiay.Name = "cboSizeGiay";
            this.cboSizeGiay.Size = new System.Drawing.Size(173, 29);
            this.cboSizeGiay.TabIndex = 31;
            // 
            // cboMauGiay
            // 
            this.cboMauGiay.FormattingEnabled = true;
            this.cboMauGiay.Location = new System.Drawing.Point(106, 234);
            this.cboMauGiay.Name = "cboMauGiay";
            this.cboMauGiay.Size = new System.Drawing.Size(173, 29);
            this.cboMauGiay.TabIndex = 31;
            // 
            // cboLoaiGiay
            // 
            this.cboLoaiGiay.FormattingEnabled = true;
            this.cboLoaiGiay.Location = new System.Drawing.Point(106, 180);
            this.cboLoaiGiay.Name = "cboLoaiGiay";
            this.cboLoaiGiay.Size = new System.Drawing.Size(173, 29);
            this.cboLoaiGiay.TabIndex = 31;
            // 
            // cboHangGiay
            // 
            this.cboHangGiay.FormattingEnabled = true;
            this.cboHangGiay.Location = new System.Drawing.Point(106, 129);
            this.cboHangGiay.Name = "cboHangGiay";
            this.cboHangGiay.Size = new System.Drawing.Size(173, 29);
            this.cboHangGiay.TabIndex = 31;
            // 
            // txtTenGiay
            // 
            this.txtTenGiay.Location = new System.Drawing.Point(107, 81);
            this.txtTenGiay.Name = "txtTenGiay";
            this.txtTenGiay.Size = new System.Drawing.Size(172, 29);
            this.txtTenGiay.TabIndex = 30;
            // 
            // nudGiaBan
            // 
            this.nudGiaBan.Increment = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudGiaBan.Location = new System.Drawing.Point(107, 336);
            this.nudGiaBan.Maximum = new decimal(new int[] {
            1000000000,
            0,
            0,
            0});
            this.nudGiaBan.Name = "nudGiaBan";
            this.nudGiaBan.Size = new System.Drawing.Size(172, 29);
            this.nudGiaBan.TabIndex = 24;
            // 
            // rtbMoTa
            // 
            this.rtbMoTa.Location = new System.Drawing.Point(89, 390);
            this.rtbMoTa.Multiline = true;
            this.rtbMoTa.Name = "rtbMoTa";
            this.rtbMoTa.Size = new System.Drawing.Size(274, 60);
            this.rtbMoTa.TabIndex = 23;
            // 
            // txtMaGiay
            // 
            this.txtMaGiay.Location = new System.Drawing.Point(107, 30);
            this.txtMaGiay.Name = "txtMaGiay";
            this.txtMaGiay.ReadOnly = true;
            this.txtMaGiay.Size = new System.Drawing.Size(172, 29);
            this.txtMaGiay.TabIndex = 22;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(7, 387);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(56, 21);
            this.label13.TabIndex = 20;
            this.label13.Text = "Mô Tả:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(7, 336);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(36, 21);
            this.label12.TabIndex = 19;
            this.label12.Text = "Giá:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(7, 285);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 21);
            this.label11.TabIndex = 18;
            this.label11.Text = "Size:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(7, 234);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(44, 21);
            this.label10.TabIndex = 17;
            this.label10.Text = "Màu:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 183);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(77, 21);
            this.label9.TabIndex = 16;
            this.label9.Text = "Loại Giày:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(7, 132);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 21);
            this.label8.TabIndex = 15;
            this.label8.Text = "Hãng Giày:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 81);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 21);
            this.label7.TabIndex = 14;
            this.label7.Text = "Tên Giày:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 30);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 21);
            this.label6.TabIndex = 7;
            this.label6.Text = "Mã Giày:";
            // 
            // picAnhSP
            // 
            this.picAnhSP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.picAnhSP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnhSP.Location = new System.Drawing.Point(295, 30);
            this.picAnhSP.Name = "picAnhSP";
            this.picAnhSP.Size = new System.Drawing.Size(90, 90);
            this.picAnhSP.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnhSP.TabIndex = 6;
            this.picAnhSP.TabStop = false;
            this.picAnhSP.Click += new System.EventHandler(this.picAnhSP_Click);
            // 
            // cboMauSac
            // 
            this.cboMauSac.FormattingEnabled = true;
            this.cboMauSac.Location = new System.Drawing.Point(301, 47);
            this.cboMauSac.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboMauSac.Name = "cboMauSac";
            this.cboMauSac.Size = new System.Drawing.Size(123, 27);
            this.cboMauSac.TabIndex = 8;
            // 
            // cboSize
            // 
            this.cboSize.FormattingEnabled = true;
            this.cboSize.Location = new System.Drawing.Point(445, 47);
            this.cboSize.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboSize.Name = "cboSize";
            this.cboSize.Size = new System.Drawing.Size(123, 27);
            this.cboSize.TabIndex = 9;
            // 
            // cboLoai
            // 
            this.cboLoai.FormattingEnabled = true;
            this.cboLoai.Location = new System.Drawing.Point(157, 47);
            this.cboLoai.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(123, 27);
            this.cboLoai.TabIndex = 7;
            // 
            // cboHang
            // 
            this.cboHang.FormattingEnabled = true;
            this.cboHang.Location = new System.Drawing.Point(13, 47);
            this.cboHang.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cboHang.Name = "cboHang";
            this.cboHang.Size = new System.Drawing.Size(123, 27);
            this.cboHang.TabIndex = 6;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Location = new System.Drawing.Point(812, 36);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(40, 43);
            this.btnTimKiem.TabIndex = 0;
            this.btnTimKiem.Text = "🔎";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(858, 35);
            this.btnReset.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(40, 43);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "⟳";
            this.btnReset.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // txtTimSP
            // 
            this.txtTimSP.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimSP.ForeColor = System.Drawing.Color.Gray;
            this.txtTimSP.Location = new System.Drawing.Point(591, 36);
            this.txtTimSP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTimSP.Multiline = true;
            this.txtTimSP.Name = "txtTimSP";
            this.txtTimSP.Size = new System.Drawing.Size(215, 42);
            this.txtTimSP.TabIndex = 1;
            this.txtTimSP.Text = "Nhập tên sản phẩm cần tìm";
            this.txtTimSP.Enter += new System.EventHandler(this.txtTimSP_Enter);
            this.txtTimSP.Leave += new System.EventHandler(this.txtTimSP_Leave);
            // 
            // gpo1
            // 
            this.gpo1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gpo1.Controls.Add(this.txtTimSP);
            this.gpo1.Controls.Add(this.btnReset);
            this.gpo1.Controls.Add(this.btnTimKiem);
            this.gpo1.Controls.Add(this.cboHang);
            this.gpo1.Controls.Add(this.cboLoai);
            this.gpo1.Controls.Add(this.label4);
            this.gpo1.Controls.Add(this.label1);
            this.gpo1.Controls.Add(this.cboSize);
            this.gpo1.Controls.Add(this.label2);
            this.gpo1.Controls.Add(this.label3);
            this.gpo1.Controls.Add(this.cboMauSac);
            this.gpo1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.gpo1.Location = new System.Drawing.Point(12, 37);
            this.gpo1.Name = "gpo1";
            this.gpo1.Size = new System.Drawing.Size(904, 85);
            this.gpo1.TabIndex = 14;
            this.gpo1.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(440, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 21);
            this.label4.TabIndex = 9;
            this.label4.Text = "Size";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(8, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 21);
            this.label1.TabIndex = 4;
            this.label1.Text = "Hãng";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(152, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 21);
            this.label2.TabIndex = 5;
            this.label2.Text = "Loại";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(296, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 21);
            this.label3.TabIndex = 7;
            this.label3.Text = "Màu";
            // 
            // frmQLSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1325, 574);
            this.Controls.Add(this.gpoCTSanPham);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dgvSanPhan);
            this.Controls.Add(this.gpo1);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmQLSanPham";
            this.Text = "FrmQLSanPham";
            this.Load += new System.EventHandler(this.FrmQLSanPham_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPhan)).EndInit();
            this.gpoCTSanPham.ResumeLayout(false);
            this.gpoCTSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiaBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnhSP)).EndInit();
            this.gpo1.ResumeLayout(false);
            this.gpo1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvSanPhan;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaGiay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTen;
        private System.Windows.Forms.DataGridViewImageColumn colHinhAnh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;
        private System.Windows.Forms.GroupBox gpoCTSanPham;
        private System.Windows.Forms.TextBox txtMaGiay;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox picAnhSP;
        private System.Windows.Forms.TextBox txtTenGiay;
        private System.Windows.Forms.NumericUpDown nudGiaBan;
        private System.Windows.Forms.TextBox rtbMoTa;
        private System.Windows.Forms.ComboBox cboSizeGiay;
        private System.Windows.Forms.ComboBox cboMauGiay;
        private System.Windows.Forms.ComboBox cboLoaiGiay;
        private System.Windows.Forms.ComboBox cboHangGiay;
        private System.Windows.Forms.ComboBox cboMauSac;
        private System.Windows.Forms.ComboBox cboSize;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.ComboBox cboHang;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.TextBox txtTimSP;
        private System.Windows.Forms.GroupBox gpo1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}