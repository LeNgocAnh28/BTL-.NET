namespace QuanLyQuanCaPhe.UserControls
{
    partial class UcBan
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pblTop = new System.Windows.Forms.Panel();
            this.flpThongKeBan = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTongBan = new System.Windows.Forms.Label();
            this.lblBanTrong = new System.Windows.Forms.Label();
            this.lblBanDangPhucVu = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboLoc = new System.Windows.Forms.ComboBox();
            this.lblLoc = new System.Windows.Forms.Label();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.flpSoDoBan = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.tabBan = new System.Windows.Forms.TabControl();
            this.tpPhieuDangMo = new System.Windows.Forms.TabPage();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnGoiMon = new System.Windows.Forms.Button();
            this.lblTongTamTinh = new System.Windows.Forms.Label();
            this.dgvPhieuTam = new System.Windows.Forms.DataGridView();
            this.tpQuanLyBan = new System.Windows.Forms.TabPage();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnNhapMoi = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.txtTenBan = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMaBan = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pblTop.SuspendLayout();
            this.flpThongKeBan.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.pnlThongTin.SuspendLayout();
            this.tabBan.SuspendLayout();
            this.tpPhieuDangMo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuTam)).BeginInit();
            this.tpQuanLyBan.SuspendLayout();
            this.SuspendLayout();
            // 
            // pblTop
            // 
            this.pblTop.BackColor = System.Drawing.Color.White;
            this.pblTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pblTop.Controls.Add(this.flpThongKeBan);
            this.pblTop.Controls.Add(this.btnLamMoi);
            this.pblTop.Controls.Add(this.txtTimKiem);
            this.pblTop.Controls.Add(this.label1);
            this.pblTop.Controls.Add(this.cboLoc);
            this.pblTop.Controls.Add(this.lblLoc);
            this.pblTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pblTop.Location = new System.Drawing.Point(0, 0);
            this.pblTop.Name = "pblTop";
            this.pblTop.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.pblTop.Size = new System.Drawing.Size(900, 54);
            this.pblTop.TabIndex = 1;
            // 
            // btnLamMoi
            // 
            this.flpThongKeBan.AutoSize = true;
            this.flpThongKeBan.Controls.Add(this.lblTongBan);
            this.flpThongKeBan.Controls.Add(this.lblBanTrong);
            this.flpThongKeBan.Controls.Add(this.lblBanDangPhucVu);
            this.flpThongKeBan.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpThongKeBan.Location = new System.Drawing.Point(600, 5);
            this.flpThongKeBan.Name = "flpThongKeBan";
            this.flpThongKeBan.Padding = new System.Windows.Forms.Padding(0, 7, 0, 0);
            this.flpThongKeBan.Size = new System.Drawing.Size(290, 44);
            this.flpThongKeBan.TabIndex = 5;
            this.flpThongKeBan.WrapContents = false;
            // 
            // lblTongBan
            // 
            this.lblTongBan.AutoSize = true;
            this.lblTongBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.lblTongBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTongBan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(52)))), ((int)(((byte)(46)))));
            this.lblTongBan.Location = new System.Drawing.Point(3, 7);
            this.lblTongBan.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblTongBan.Name = "lblTongBan";
            this.lblTongBan.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblTongBan.Size = new System.Drawing.Size(65, 25);
            this.lblTongBan.TabIndex = 0;
            this.lblTongBan.Text = "Tổng: 0";
            // 
            // lblBanTrong
            // 
            this.lblBanTrong.AutoSize = true;
            this.lblBanTrong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(201)))));
            this.lblBanTrong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBanTrong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBanTrong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.lblBanTrong.Location = new System.Drawing.Point(74, 7);
            this.lblBanTrong.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblBanTrong.Name = "lblBanTrong";
            this.lblBanTrong.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblBanTrong.Size = new System.Drawing.Size(70, 25);
            this.lblBanTrong.TabIndex = 1;
            this.lblBanTrong.Text = "Trống: 0";
            // 
            // lblBanDangPhucVu
            // 
            this.lblBanDangPhucVu.AutoSize = true;
            this.lblBanDangPhucVu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(178)))));
            this.lblBanDangPhucVu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBanDangPhucVu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBanDangPhucVu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(81)))), ((int)(((byte)(0)))));
            this.lblBanDangPhucVu.Location = new System.Drawing.Point(150, 7);
            this.lblBanDangPhucVu.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.lblBanDangPhucVu.Name = "lblBanDangPhucVu";
            this.lblBanDangPhucVu.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblBanDangPhucVu.Size = new System.Drawing.Size(116, 25);
            this.lblBanDangPhucVu.TabIndex = 2;
            this.lblBanDangPhucVu.Text = "Đang phục vụ: 0";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(471, 15);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(76, 28);
            this.btnLamMoi.TabIndex = 4;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.ForeColor = System.Drawing.Color.Gray;
            this.txtTimKiem.Location = new System.Drawing.Point(315, 17);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(150, 25);
            this.txtTimKiem.TabIndex = 3;
            this.txtTimKiem.Text = "Tìm mã, tên bàn...";
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            this.txtTimKiem.Enter += new System.EventHandler(this.txtTimKiem_Enter);
            this.txtTimKiem.Leave += new System.EventHandler(this.txtTimKiem_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.label1.Location = new System.Drawing.Point(235, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 17);
            this.label1.TabIndex = 2;
            this.label1.Text = "Tìm kiếm:";
            // 
            // cboLoc
            // 
            this.cboLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoc.FormattingEnabled = true;
            this.cboLoc.Items.AddRange(new object[] {
            "Tất cả",
            "Bàn trống",
            "Đang sử dụng"});
            this.cboLoc.Location = new System.Drawing.Point(107, 14);
            this.cboLoc.Name = "cboLoc";
            this.cboLoc.Size = new System.Drawing.Size(112, 25);
            this.cboLoc.TabIndex = 1;
            this.cboLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // lblLoc
            // 
            this.lblLoc.AutoSize = true;
            this.lblLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblLoc.Location = new System.Drawing.Point(10, 19);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(91, 17);
            this.lblLoc.TabIndex = 0;
            this.lblLoc.Text = "Lọc trạng thái:";
            // 
            // tlpMain
            // 
            this.tlpMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 368F));
            this.tlpMain.Controls.Add(this.flpSoDoBan, 0, 0);
            this.tlpMain.Controls.Add(this.pnlThongTin, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 54);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(6);
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(900, 453);
            this.tlpMain.TabIndex = 2;
            // 
            // flpSoDoBan
            // 
            this.flpSoDoBan.AutoScroll = true;
            this.flpSoDoBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSoDoBan.Location = new System.Drawing.Point(9, 9);
            this.flpSoDoBan.Name = "flpSoDoBan";
            this.flpSoDoBan.Padding = new System.Windows.Forms.Padding(10);
            this.flpSoDoBan.Size = new System.Drawing.Size(514, 435);
            this.flpSoDoBan.TabIndex = 0;
            // 
            // pnlThongTin
            // 
            this.pnlThongTin.BackColor = System.Drawing.Color.White;
            this.pnlThongTin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThongTin.Controls.Add(this.tabBan);
            this.pnlThongTin.Controls.Add(this.label2);
            this.pnlThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThongTin.Location = new System.Drawing.Point(529, 9);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.pnlThongTin.Size = new System.Drawing.Size(362, 435);
            this.pnlThongTin.TabIndex = 1;
            // 
            // tabBan
            // 
            this.tabBan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabBan.Controls.Add(this.tpPhieuDangMo);
            this.tabBan.Controls.Add(this.tpQuanLyBan);
            this.tabBan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabBan.ItemSize = new System.Drawing.Size(158, 32);
            this.tabBan.Location = new System.Drawing.Point(14, 38);
            this.tabBan.Name = "tabBan";
            this.tabBan.Padding = new System.Drawing.Point(8, 4);
            this.tabBan.SelectedIndex = 0;
            this.tabBan.Size = new System.Drawing.Size(332, 391);
            this.tabBan.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabBan.TabIndex = 7;
            // 
            // tpPhieuDangMo
            // 
            this.tpPhieuDangMo.BackColor = System.Drawing.Color.White;
            this.tpPhieuDangMo.Controls.Add(this.btnThanhToan);
            this.tpPhieuDangMo.Controls.Add(this.btnGoiMon);
            this.tpPhieuDangMo.Controls.Add(this.lblTongTamTinh);
            this.tpPhieuDangMo.Controls.Add(this.dgvPhieuTam);
            this.tpPhieuDangMo.Location = new System.Drawing.Point(4, 36);
            this.tpPhieuDangMo.Name = "tpPhieuDangMo";
            this.tpPhieuDangMo.Padding = new System.Windows.Forms.Padding(8);
            this.tpPhieuDangMo.Size = new System.Drawing.Size(324, 351);
            this.tpPhieuDangMo.TabIndex = 0;
            this.tpPhieuDangMo.Text = "Phiếu đang mở";
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThanhToan.Location = new System.Drawing.Point(166, 303);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(150, 38);
            this.btnThanhToan.TabIndex = 3;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.UseVisualStyleBackColor = true;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // btnGoiMon
            // 
            this.btnGoiMon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGoiMon.Location = new System.Drawing.Point(8, 303);
            this.btnGoiMon.Name = "btnGoiMon";
            this.btnGoiMon.Size = new System.Drawing.Size(150, 38);
            this.btnGoiMon.TabIndex = 2;
            this.btnGoiMon.Text = "Gọi món / Xử lý";
            this.btnGoiMon.UseVisualStyleBackColor = true;
            this.btnGoiMon.Click += new System.EventHandler(this.btnGoiMon_Click);
            // 
            // lblTongTamTinh
            // 
            this.lblTongTamTinh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTongTamTinh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.lblTongTamTinh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTongTamTinh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongTamTinh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblTongTamTinh.Location = new System.Drawing.Point(8, 268);
            this.lblTongTamTinh.Name = "lblTongTamTinh";
            this.lblTongTamTinh.Size = new System.Drawing.Size(308, 28);
            this.lblTongTamTinh.TabIndex = 1;
            this.lblTongTamTinh.Text = "Chưa có phiếu đang mở";
            this.lblTongTamTinh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvPhieuTam
            // 
            this.dgvPhieuTam.AllowUserToAddRows = false;
            this.dgvPhieuTam.AllowUserToDeleteRows = false;
            this.dgvPhieuTam.AllowUserToResizeRows = false;
            this.dgvPhieuTam.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPhieuTam.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieuTam.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPhieuTam.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPhieuTam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieuTam.EnableHeadersVisualStyles = false;
            this.dgvPhieuTam.Location = new System.Drawing.Point(8, 8);
            this.dgvPhieuTam.MultiSelect = false;
            this.dgvPhieuTam.Name = "dgvPhieuTam";
            this.dgvPhieuTam.ReadOnly = true;
            this.dgvPhieuTam.RowHeadersVisible = false;
            this.dgvPhieuTam.RowTemplate.Height = 28;
            this.dgvPhieuTam.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuTam.Size = new System.Drawing.Size(308, 255);
            this.dgvPhieuTam.TabIndex = 0;
            // 
            // tpQuanLyBan
            // 
            this.tpQuanLyBan.BackColor = System.Drawing.Color.White;
            this.tpQuanLyBan.Controls.Add(this.btnXoa);
            this.tpQuanLyBan.Controls.Add(this.btnNhapMoi);
            this.tpQuanLyBan.Controls.Add(this.btnSua);
            this.tpQuanLyBan.Controls.Add(this.btnThem);
            this.tpQuanLyBan.Controls.Add(this.txtTenBan);
            this.tpQuanLyBan.Controls.Add(this.label4);
            this.tpQuanLyBan.Controls.Add(this.txtMaBan);
            this.tpQuanLyBan.Controls.Add(this.label3);
            this.tpQuanLyBan.Location = new System.Drawing.Point(4, 36);
            this.tpQuanLyBan.Name = "tpQuanLyBan";
            this.tpQuanLyBan.Padding = new System.Windows.Forms.Padding(10);
            this.tpQuanLyBan.Size = new System.Drawing.Size(324, 351);
            this.tpQuanLyBan.TabIndex = 1;
            this.tpQuanLyBan.Text = "Quản lý bàn";
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(10, 180);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(148, 36);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnNhapMoi
            // 
            this.btnNhapMoi.Location = new System.Drawing.Point(166, 180);
            this.btnNhapMoi.Name = "btnNhapMoi";
            this.btnNhapMoi.Size = new System.Drawing.Size(148, 36);
            this.btnNhapMoi.TabIndex = 7;
            this.btnNhapMoi.Text = "Nhập mới";
            this.btnNhapMoi.UseVisualStyleBackColor = true;
            this.btnNhapMoi.Click += new System.EventHandler(this.btnNhapMoi_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(166, 136);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(148, 36);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Lưu sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(10, 136);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(148, 36);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // txtTenBan
            // 
            this.txtTenBan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenBan.Location = new System.Drawing.Point(10, 94);
            this.txtTenBan.Name = "txtTenBan";
            this.txtTenBan.Size = new System.Drawing.Size(304, 24);
            this.txtTenBan.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 74);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 17);
            this.label4.TabIndex = 2;
            this.label4.Text = "Tên bàn";
            // 
            // txtMaBan
            // 
            this.txtMaBan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMaBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaBan.Location = new System.Drawing.Point(10, 36);
            this.txtMaBan.Name = "txtMaBan";
            this.txtMaBan.Size = new System.Drawing.Size(304, 24);
            this.txtMaBan.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "Mã bàn";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.label2.Location = new System.Drawing.Point(14, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 19);
            this.label2.TabIndex = 0;
            this.label2.Text = "THÔNG TIN BÀN";
            // 
            // UcBan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.pblTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UcBan";
            this.Size = new System.Drawing.Size(900, 507);
            this.Load += new System.EventHandler(this.UcBan_Load);
            this.pblTop.ResumeLayout(false);
            this.pblTop.PerformLayout();
            this.flpThongKeBan.ResumeLayout(false);
            this.flpThongKeBan.PerformLayout();
            this.tlpMain.ResumeLayout(false);
            this.pnlThongTin.ResumeLayout(false);
            this.pnlThongTin.PerformLayout();
            this.tabBan.ResumeLayout(false);
            this.tpPhieuDangMo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuTam)).EndInit();
            this.tpQuanLyBan.ResumeLayout(false);
            this.tpQuanLyBan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pblTop;
        private System.Windows.Forms.FlowLayoutPanel flpThongKeBan;
        private System.Windows.Forms.Label lblTongBan;
        private System.Windows.Forms.Label lblBanTrong;
        private System.Windows.Forms.Label lblBanDangPhucVu;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.FlowLayoutPanel flpSoDoBan;
        private System.Windows.Forms.Panel pnlThongTin;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.ComboBox cboLoc;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaBan;
        private System.Windows.Forms.TextBox txtTenBan;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnNhapMoi;
        private System.Windows.Forms.Button btnGoiMon;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.TabControl tabBan;
        private System.Windows.Forms.TabPage tpPhieuDangMo;
        private System.Windows.Forms.TabPage tpQuanLyBan;
        private System.Windows.Forms.DataGridView dgvPhieuTam;
        private System.Windows.Forms.Label lblTongTamTinh;
    }
}
