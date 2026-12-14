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
            this.pnlPhieuu = new System.Windows.Forms.Panel();
            this.lblPhieuDangMo = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.pnlTrangThai = new System.Windows.Forms.Panel();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pblTop.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.pnlThongTin.SuspendLayout();
            this.tabBan.SuspendLayout();
            this.tpPhieuDangMo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuTam)).BeginInit();
            this.tpQuanLyBan.SuspendLayout();
            this.pnlPhieuu.SuspendLayout();
            this.pnlTrangThai.SuspendLayout();
            this.SuspendLayout();
            // 
            // pblTop
            // 
            this.pblTop.BackColor = System.Drawing.Color.White;
            this.pblTop.Controls.Add(this.btnLamMoi);
            this.pblTop.Controls.Add(this.txtTimKiem);
            this.pblTop.Controls.Add(this.label1);
            this.pblTop.Controls.Add(this.cboLoc);
            this.pblTop.Controls.Add(this.lblLoc);
            this.pblTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pblTop.Location = new System.Drawing.Point(0, 0);
            this.pblTop.Name = "pblTop";
            this.pblTop.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.pblTop.Size = new System.Drawing.Size(900, 56);
            this.pblTop.TabIndex = 1;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(440, 13);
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
            this.txtTimKiem.Location = new System.Drawing.Point(280, 15);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(150, 25);
            this.txtTimKiem.TabIndex = 3;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.label1.Location = new System.Drawing.Point(214, 19);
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
            this.cboLoc.Location = new System.Drawing.Point(96, 14);
            this.cboLoc.Name = "cboLoc";
            this.cboLoc.Size = new System.Drawing.Size(112, 25);
            this.cboLoc.TabIndex = 1;
            this.cboLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // lblLoc
            // 
            this.lblLoc.AutoSize = true;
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
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.tlpMain.Controls.Add(this.flpSoDoBan, 0, 0);
            this.tlpMain.Controls.Add(this.pnlThongTin, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 56);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(900, 451);
            this.tlpMain.TabIndex = 2;
            // 
            // flpSoDoBan
            // 
            this.flpSoDoBan.AutoScroll = true;
            this.flpSoDoBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSoDoBan.Location = new System.Drawing.Point(3, 3);
            this.flpSoDoBan.Name = "flpSoDoBan";
            this.flpSoDoBan.Padding = new System.Windows.Forms.Padding(10);
            this.flpSoDoBan.Size = new System.Drawing.Size(544, 445);
            this.flpSoDoBan.TabIndex = 0;
            // 
            // pnlThongTin
            // 
            this.pnlThongTin.BackColor = System.Drawing.Color.White;
            this.pnlThongTin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThongTin.Controls.Add(this.tabBan);
            this.pnlThongTin.Controls.Add(this.pnlPhieuu);
            this.pnlThongTin.Controls.Add(this.pnlTrangThai);
            this.pnlThongTin.Controls.Add(this.label2);
            this.pnlThongTin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThongTin.Location = new System.Drawing.Point(553, 3);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.pnlThongTin.Size = new System.Drawing.Size(344, 445);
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
            this.tabBan.Location = new System.Drawing.Point(14, 96);
            this.tabBan.Name = "tabBan";
            this.tabBan.SelectedIndex = 0;
            this.tabBan.Size = new System.Drawing.Size(314, 335);
            this.tabBan.TabIndex = 7;
            // 
            // tpPhieuDangMo
            // 
            this.tpPhieuDangMo.BackColor = System.Drawing.Color.White;
            this.tpPhieuDangMo.Controls.Add(this.btnThanhToan);
            this.tpPhieuDangMo.Controls.Add(this.btnGoiMon);
            this.tpPhieuDangMo.Controls.Add(this.lblTongTamTinh);
            this.tpPhieuDangMo.Controls.Add(this.dgvPhieuTam);
            this.tpPhieuDangMo.Location = new System.Drawing.Point(4, 26);
            this.tpPhieuDangMo.Name = "tpPhieuDangMo";
            this.tpPhieuDangMo.Padding = new System.Windows.Forms.Padding(8);
            this.tpPhieuDangMo.Size = new System.Drawing.Size(306, 305);
            this.tpPhieuDangMo.TabIndex = 0;
            this.tpPhieuDangMo.Text = "Phiếu đang mở";
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThanhToan.Location = new System.Drawing.Point(158, 257);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(140, 38);
            this.btnThanhToan.TabIndex = 3;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.UseVisualStyleBackColor = true;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // btnGoiMon
            // 
            this.btnGoiMon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGoiMon.Location = new System.Drawing.Point(8, 257);
            this.btnGoiMon.Name = "btnGoiMon";
            this.btnGoiMon.Size = new System.Drawing.Size(144, 38);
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
            this.lblTongTamTinh.Location = new System.Drawing.Point(8, 221);
            this.lblTongTamTinh.Name = "lblTongTamTinh";
            this.lblTongTamTinh.Size = new System.Drawing.Size(290, 28);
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
            this.dgvPhieuTam.ColumnHeadersHeight = 30;
            this.dgvPhieuTam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPhieuTam.EnableHeadersVisualStyles = false;
            this.dgvPhieuTam.Location = new System.Drawing.Point(8, 8);
            this.dgvPhieuTam.MultiSelect = false;
            this.dgvPhieuTam.Name = "dgvPhieuTam";
            this.dgvPhieuTam.ReadOnly = true;
            this.dgvPhieuTam.RowHeadersVisible = false;
            this.dgvPhieuTam.RowTemplate.Height = 26;
            this.dgvPhieuTam.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieuTam.Size = new System.Drawing.Size(290, 205);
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
            this.tpQuanLyBan.Location = new System.Drawing.Point(4, 26);
            this.tpQuanLyBan.Name = "tpQuanLyBan";
            this.tpQuanLyBan.Padding = new System.Windows.Forms.Padding(10);
            this.tpQuanLyBan.Size = new System.Drawing.Size(306, 305);
            this.tpQuanLyBan.TabIndex = 1;
            this.tpQuanLyBan.Text = "Quản lý bàn";
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(10, 180);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(138, 36);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnNhapMoi
            // 
            this.btnNhapMoi.Location = new System.Drawing.Point(158, 180);
            this.btnNhapMoi.Name = "btnNhapMoi";
            this.btnNhapMoi.Size = new System.Drawing.Size(138, 36);
            this.btnNhapMoi.TabIndex = 7;
            this.btnNhapMoi.Text = "Nhập mới";
            this.btnNhapMoi.UseVisualStyleBackColor = true;
            this.btnNhapMoi.Click += new System.EventHandler(this.btnNhapMoi_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(158, 136);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(138, 36);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Lưu sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(10, 136);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(138, 36);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // txtTenBan
            // 
            this.txtTenBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenBan.Location = new System.Drawing.Point(10, 94);
            this.txtTenBan.Name = "txtTenBan";
            this.txtTenBan.Size = new System.Drawing.Size(286, 24);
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
            this.txtMaBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaBan.Location = new System.Drawing.Point(10, 36);
            this.txtMaBan.Name = "txtMaBan";
            this.txtMaBan.Size = new System.Drawing.Size(286, 24);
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
            // pnlPhieuu
            // 
            this.pnlPhieuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.pnlPhieuu.Controls.Add(this.lblPhieuDangMo);
            this.pnlPhieuu.Controls.Add(this.label7);
            this.pnlPhieuu.Location = new System.Drawing.Point(174, 36);
            this.pnlPhieuu.Name = "pnlPhieuu";
            this.pnlPhieuu.Size = new System.Drawing.Size(154, 52);
            this.pnlPhieuu.TabIndex = 6;
            // 
            // lblPhieuDangMo
            // 
            this.lblPhieuDangMo.AutoSize = true;
            this.lblPhieuDangMo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhieuDangMo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(33)))), ((int)(((byte)(28)))));
            this.lblPhieuDangMo.Location = new System.Drawing.Point(10, 26);
            this.lblPhieuDangMo.Name = "lblPhieuDangMo";
            this.lblPhieuDangMo.Size = new System.Drawing.Size(21, 17);
            this.lblPhieuDangMo.TabIndex = 1;
            this.lblPhieuDangMo.Text = "—";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(105)))));
            this.label7.Location = new System.Drawing.Point(10, 6);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(88, 15);
            this.label7.TabIndex = 0;
            this.label7.Text = "Phiếu đang mở";
            // 
            // pnlTrangThai
            // 
            this.pnlTrangThai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.pnlTrangThai.Controls.Add(this.lblTrangThai);
            this.pnlTrangThai.Controls.Add(this.label5);
            this.pnlTrangThai.Location = new System.Drawing.Point(14, 36);
            this.pnlTrangThai.Name = "pnlTrangThai";
            this.pnlTrangThai.Size = new System.Drawing.Size(152, 52);
            this.pnlTrangThai.TabIndex = 5;
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(33)))), ((int)(((byte)(28)))));
            this.lblTrangThai.Location = new System.Drawing.Point(10, 26);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(21, 17);
            this.lblTrangThai.TabIndex = 1;
            this.lblTrangThai.Text = "—";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(110)))), ((int)(((byte)(105)))));
            this.label5.Location = new System.Drawing.Point(10, 6);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "Trạng thái sử dụng";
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
            this.tlpMain.ResumeLayout(false);
            this.pnlThongTin.ResumeLayout(false);
            this.pnlThongTin.PerformLayout();
            this.tabBan.ResumeLayout(false);
            this.tpPhieuDangMo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieuTam)).EndInit();
            this.tpQuanLyBan.ResumeLayout(false);
            this.tpQuanLyBan.PerformLayout();
            this.pnlPhieuu.ResumeLayout(false);
            this.pnlPhieuu.PerformLayout();
            this.pnlTrangThai.ResumeLayout(false);
            this.pnlTrangThai.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pblTop;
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
        private System.Windows.Forms.Panel pnlTrangThai;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel pnlPhieuu;
        private System.Windows.Forms.Label lblPhieuDangMo;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblTrangThai;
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
