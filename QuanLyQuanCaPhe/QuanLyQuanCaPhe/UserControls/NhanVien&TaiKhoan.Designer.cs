using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.UserControls
{
    partial class NhanVien
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabNhanVienTaiKhoan;
        private TabPage tabNhanVien;
        private TabPage tabTaiKhoan;
        private TabPage tabMaTranQuyen;

        // TAB 1: QUẢN LÝ NHÂN VIÊN
        private Panel pnlLeftNV;
        private Panel pnlFilterNV;
        private Label lblTimNV;
        private TextBox txtTimNV;
        private DataGridView dgvNhanVien;
        private Panel pnlRightNV;
        private Label lblTieuDeNV;
        private Label lblMaNV;
        private TextBox txtMaNV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblNgayVaoLam;
        private DateTimePicker dtpNgayVaoLam;
        private Label lblTrangThaiNV;
        private ComboBox cboTrangThaiNV;
        private Button btnNhapMoiNV;
        private Button btnLuuNV;

        // TAB 2: TÀI KHOẢN & PHÂN QUYỀN
        private Panel pnlLeftTK;
        private Panel pnlFilterTK;
        private Label lblTimTK;
        private TextBox txtTimTK;
        private ComboBox cboLocVaiTro;
        private DataGridView dgvTaiKhoan;
        private Panel pnlRightTK;
        private Label lblTieuDeTK;
        private Label lblMaTK;
        private TextBox txtMaTK;
        private Label lblTenDN;
        private TextBox txtTenDN;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblChonNV;
        private ComboBox cboNhanVienTK;
        private Label lblChonVaiTro;
        private ComboBox cboVaiTroTK;
        private CheckBox chkHoatDong;
        private Button btnNhapMoiTK;
        private Button btnLuuTK;
        private Button btnDatLaiMK;

        // TAB 3: MA TRẬN PHÂN QUYỀN
        private DataGridView dgvMaTranQuyen;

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
            this.tabNhanVienTaiKhoan = new System.Windows.Forms.TabControl();
            this.tabNhanVien = new System.Windows.Forms.TabPage();
            this.pnlLeftNV = new System.Windows.Forms.Panel();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.pnlFilterNV = new System.Windows.Forms.Panel();
            this.txtTimNV = new System.Windows.Forms.TextBox();
            this.lblTimNV = new System.Windows.Forms.Label();
            this.pnlRightNV = new System.Windows.Forms.Panel();
            this.btnLuuNV = new System.Windows.Forms.Button();
            this.btnNhapMoiNV = new System.Windows.Forms.Button();
            this.cboTrangThaiNV = new System.Windows.Forms.ComboBox();
            this.lblTrangThaiNV = new System.Windows.Forms.Label();
            this.dtpNgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.lblNgayVaoLam = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.lblMaNV = new System.Windows.Forms.Label();
            this.lblTieuDeNV = new System.Windows.Forms.Label();
            this.tabTaiKhoan = new System.Windows.Forms.TabPage();
            this.pnlLeftTK = new System.Windows.Forms.Panel();
            this.dgvTaiKhoan = new System.Windows.Forms.DataGridView();
            this.pnlFilterTK = new System.Windows.Forms.Panel();
            this.cboLocVaiTro = new System.Windows.Forms.ComboBox();
            this.txtTimTK = new System.Windows.Forms.TextBox();
            this.lblTimTK = new System.Windows.Forms.Label();
            this.pnlRightTK = new System.Windows.Forms.Panel();
            this.btnDatLaiMK = new System.Windows.Forms.Button();
            this.btnLuuTK = new System.Windows.Forms.Button();
            this.btnNhapMoiTK = new System.Windows.Forms.Button();
            this.chkHoatDong = new System.Windows.Forms.CheckBox();
            this.cboVaiTroTK = new System.Windows.Forms.ComboBox();
            this.lblChonVaiTro = new System.Windows.Forms.Label();
            this.cboNhanVienTK = new System.Windows.Forms.ComboBox();
            this.lblChonNV = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtTenDN = new System.Windows.Forms.TextBox();
            this.lblTenDN = new System.Windows.Forms.Label();
            this.txtMaTK = new System.Windows.Forms.TextBox();
            this.lblMaTK = new System.Windows.Forms.Label();
            this.lblTieuDeTK = new System.Windows.Forms.Label();
            this.tabMaTranQuyen = new System.Windows.Forms.TabPage();
            this.dgvMaTranQuyen = new System.Windows.Forms.DataGridView();
            this.tabNhanVienTaiKhoan.SuspendLayout();
            this.tabNhanVien.SuspendLayout();
            this.pnlLeftNV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.pnlFilterNV.SuspendLayout();
            this.pnlRightNV.SuspendLayout();
            this.tabTaiKhoan.SuspendLayout();
            this.pnlLeftTK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).BeginInit();
            this.pnlFilterTK.SuspendLayout();
            this.pnlRightTK.SuspendLayout();
            this.tabMaTranQuyen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaTranQuyen)).BeginInit();
            this.SuspendLayout();
            // 
            // tabNhanVienTaiKhoan
            // 
            this.tabNhanVienTaiKhoan.Controls.Add(this.tabNhanVien);
            this.tabNhanVienTaiKhoan.Controls.Add(this.tabTaiKhoan);
            this.tabNhanVienTaiKhoan.Controls.Add(this.tabMaTranQuyen);
            this.tabNhanVienTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabNhanVienTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.tabNhanVienTaiKhoan.Location = new System.Drawing.Point(16, 15);
            this.tabNhanVienTaiKhoan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabNhanVienTaiKhoan.Name = "tabNhanVienTaiKhoan";
            this.tabNhanVienTaiKhoan.SelectedIndex = 0;
            this.tabNhanVienTaiKhoan.Size = new System.Drawing.Size(1098, 516);
            this.tabNhanVienTaiKhoan.TabIndex = 0;
            // 
            // tabNhanVien
            // 
            this.tabNhanVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.tabNhanVien.Controls.Add(this.pnlLeftNV);
            this.tabNhanVien.Controls.Add(this.pnlRightNV);
            this.tabNhanVien.Location = new System.Drawing.Point(4, 30);
            this.tabNhanVien.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabNhanVien.Name = "tabNhanVien";
            this.tabNhanVien.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.tabNhanVien.Size = new System.Drawing.Size(1090, 482);
            this.tabNhanVien.TabIndex = 0;
            this.tabNhanVien.Text = "Quản lý Nhân viên";
            // 
            // pnlLeftNV
            // 
            this.pnlLeftNV.Controls.Add(this.dgvNhanVien);
            this.pnlLeftNV.Controls.Add(this.pnlFilterNV);
            this.pnlLeftNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftNV.Location = new System.Drawing.Point(13, 12);
            this.pnlLeftNV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlLeftNV.Name = "pnlLeftNV";
            this.pnlLeftNV.Padding = new System.Windows.Forms.Padding(0, 0, 13, 0);
            this.pnlLeftNV.Size = new System.Drawing.Size(611, 458);
            this.pnlLeftNV.TabIndex = 0;
            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.AllowUserToDeleteRows = false;
            this.dgvNhanVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhanVien.Location = new System.Drawing.Point(0, 52);
            this.dgvNhanVien.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvNhanVien.MultiSelect = false;
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.RowHeadersVisible = false;
            this.dgvNhanVien.RowHeadersWidth = 51;
            this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhanVien.Size = new System.Drawing.Size(598, 406);
            this.dgvNhanVien.TabIndex = 0;
            this.dgvNhanVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellClick);
            this.dgvNhanVien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellContentClick);
            // 
            // pnlFilterNV
            // 
            this.pnlFilterNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.pnlFilterNV.Controls.Add(this.txtTimNV);
            this.pnlFilterNV.Controls.Add(this.lblTimNV);
            this.pnlFilterNV.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterNV.Location = new System.Drawing.Point(0, 0);
            this.pnlFilterNV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlFilterNV.Name = "pnlFilterNV";
            this.pnlFilterNV.Size = new System.Drawing.Size(598, 52);
            this.pnlFilterNV.TabIndex = 0;
            // 
            // txtTimNV
            // 
            this.txtTimNV.Location = new System.Drawing.Point(61, 9);
            this.txtTimNV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTimNV.Name = "txtTimNV";
            this.txtTimNV.Size = new System.Drawing.Size(279, 29);
            this.txtTimNV.TabIndex = 0;
            this.txtTimNV.TextChanged += new System.EventHandler(this.txtTimNV_TextChanged);
            // 
            // lblTimNV
            // 
            this.lblTimNV.AutoSize = true;
            this.lblTimNV.Location = new System.Drawing.Point(5, 12);
            this.lblTimNV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTimNV.Name = "lblTimNV";
            this.lblTimNV.Size = new System.Drawing.Size(42, 23);
            this.lblTimNV.TabIndex = 1;
            this.lblTimNV.Text = "Tìm:";
            // 
            // pnlRightNV
            // 
            this.pnlRightNV.BackColor = System.Drawing.Color.White;
            this.pnlRightNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightNV.Controls.Add(this.btnLuuNV);
            this.pnlRightNV.Controls.Add(this.btnNhapMoiNV);
            this.pnlRightNV.Controls.Add(this.cboTrangThaiNV);
            this.pnlRightNV.Controls.Add(this.lblTrangThaiNV);
            this.pnlRightNV.Controls.Add(this.dtpNgayVaoLam);
            this.pnlRightNV.Controls.Add(this.lblNgayVaoLam);
            this.pnlRightNV.Controls.Add(this.dtpNgaySinh);
            this.pnlRightNV.Controls.Add(this.lblNgaySinh);
            this.pnlRightNV.Controls.Add(this.txtSDT);
            this.pnlRightNV.Controls.Add(this.lblSDT);
            this.pnlRightNV.Controls.Add(this.txtHoTen);
            this.pnlRightNV.Controls.Add(this.lblHoTen);
            this.pnlRightNV.Controls.Add(this.txtMaNV);
            this.pnlRightNV.Controls.Add(this.lblMaNV);
            this.pnlRightNV.Controls.Add(this.lblTieuDeNV);
            this.pnlRightNV.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRightNV.Location = new System.Drawing.Point(624, 12);
            this.pnlRightNV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRightNV.Name = "pnlRightNV";
            this.pnlRightNV.Size = new System.Drawing.Size(453, 458);
            this.pnlRightNV.TabIndex = 1;
            // 
            // btnLuuNV
            // 
            this.btnLuuNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnLuuNV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuNV.FlatAppearance.BorderSize = 0;
            this.btnLuuNV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuNV.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLuuNV.ForeColor = System.Drawing.Color.White;
            this.btnLuuNV.Location = new System.Drawing.Point(226, 388);
            this.btnLuuNV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLuuNV.Name = "btnLuuNV";
            this.btnLuuNV.Size = new System.Drawing.Size(193, 44);
            this.btnLuuNV.TabIndex = 0;
            this.btnLuuNV.Text = "Lưu nhân viên";
            this.btnLuuNV.UseVisualStyleBackColor = false;
            this.btnLuuNV.Click += new System.EventHandler(this.btnLuuNV_Click);
            // 
            // btnNhapMoiNV
            // 
            this.btnNhapMoiNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnNhapMoiNV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhapMoiNV.FlatAppearance.BorderSize = 0;
            this.btnNhapMoiNV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapMoiNV.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNhapMoiNV.ForeColor = System.Drawing.Color.White;
            this.btnNhapMoiNV.Location = new System.Drawing.Point(29, 388);
            this.btnNhapMoiNV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNhapMoiNV.Name = "btnNhapMoiNV";
            this.btnNhapMoiNV.Size = new System.Drawing.Size(140, 44);
            this.btnNhapMoiNV.TabIndex = 1;
            this.btnNhapMoiNV.Text = "Nhập mới";
            this.btnNhapMoiNV.UseVisualStyleBackColor = false;
            this.btnNhapMoiNV.Click += new System.EventHandler(this.btnNhapMoiNV_Click);
            // 
            // cboTrangThaiNV
            // 
            this.cboTrangThaiNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiNV.Items.AddRange(new object[] {
            "DANG_LAM",
            "TAM_NGHI",
            "NGHI_VIEC"});
            this.cboTrangThaiNV.Location = new System.Drawing.Point(167, 324);
            this.cboTrangThaiNV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboTrangThaiNV.Name = "cboTrangThaiNV";
            this.cboTrangThaiNV.Size = new System.Drawing.Size(252, 29);
            this.cboTrangThaiNV.TabIndex = 2;
            // 
            // lblTrangThaiNV
            // 
            this.lblTrangThaiNV.AutoSize = true;
            this.lblTrangThaiNV.Location = new System.Drawing.Point(29, 327);
            this.lblTrangThaiNV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrangThaiNV.Name = "lblTrangThaiNV";
            this.lblTrangThaiNV.Size = new System.Drawing.Size(91, 23);
            this.lblTrangThaiNV.TabIndex = 3;
            this.lblTrangThaiNV.Text = "Trạng thái:";
            // 
            // dtpNgayVaoLam
            // 
            this.dtpNgayVaoLam.CustomFormat = "M/d/yyyy";
            this.dtpNgayVaoLam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayVaoLam.Location = new System.Drawing.Point(167, 274);
            this.dtpNgayVaoLam.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            this.dtpNgayVaoLam.Size = new System.Drawing.Size(252, 29);
            this.dtpNgayVaoLam.TabIndex = 4;
            // 
            // lblNgayVaoLam
            // 
            this.lblNgayVaoLam.AutoSize = true;
            this.lblNgayVaoLam.Location = new System.Drawing.Point(29, 278);
            this.lblNgayVaoLam.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgayVaoLam.Name = "lblNgayVaoLam";
            this.lblNgayVaoLam.Size = new System.Drawing.Size(119, 23);
            this.lblNgayVaoLam.TabIndex = 5;
            this.lblNgayVaoLam.Text = "Ngày vào làm:";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.CustomFormat = "M/d/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(167, 225);
            this.dtpNgaySinh.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(252, 29);
            this.dtpNgaySinh.TabIndex = 6;
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Location = new System.Drawing.Point(29, 229);
            this.lblNgaySinh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(90, 23);
            this.lblNgaySinh.TabIndex = 7;
            this.lblNgaySinh.Text = "Ngày sinh:";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(167, 176);
            this.txtSDT.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSDT.MaxLength = 15;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(252, 29);
            this.txtSDT.TabIndex = 8;
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(29, 180);
            this.lblSDT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(56, 23);
            this.lblSDT.TabIndex = 9;
            this.lblSDT.Text = "SĐT *:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(167, 127);
            this.txtHoTen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(252, 29);
            this.txtHoTen.TabIndex = 10;
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(29, 130);
            this.lblHoTen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(78, 23);
            this.lblHoTen.TabIndex = 11;
            this.lblHoTen.Text = "Họ tên *:";
            // 
            // txtMaNV
            // 
            this.txtMaNV.Location = new System.Drawing.Point(167, 78);
            this.txtMaNV.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMaNV.MaxLength = 20;
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.Size = new System.Drawing.Size(252, 29);
            this.txtMaNV.TabIndex = 12;
            this.txtMaNV.TextChanged += new System.EventHandler(this.txtMaNV_TextChanged);
            // 
            // lblMaNV
            // 
            this.lblMaNV.AutoSize = true;
            this.lblMaNV.Location = new System.Drawing.Point(29, 81);
            this.lblMaNV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaNV.Name = "lblMaNV";
            this.lblMaNV.Size = new System.Drawing.Size(79, 23);
            this.lblMaNV.TabIndex = 13;
            this.lblMaNV.Text = "Mã NV *:";
            // 
            // lblTieuDeNV
            // 
            this.lblTieuDeNV.AutoSize = true;
            this.lblTieuDeNV.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTieuDeNV.Location = new System.Drawing.Point(29, 27);
            this.lblTieuDeNV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDeNV.Name = "lblTieuDeNV";
            this.lblTieuDeNV.Size = new System.Drawing.Size(230, 25);
            this.lblTieuDeNV.TabIndex = 14;
            this.lblTieuDeNV.Text = "THÔNG TIN NHÂN VIÊN";
            // 
            // tabTaiKhoan
            // 
            this.tabTaiKhoan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.tabTaiKhoan.Controls.Add(this.pnlLeftTK);
            this.tabTaiKhoan.Controls.Add(this.pnlRightTK);
            this.tabTaiKhoan.Location = new System.Drawing.Point(4, 30);
            this.tabTaiKhoan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabTaiKhoan.Name = "tabTaiKhoan";
            this.tabTaiKhoan.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.tabTaiKhoan.Size = new System.Drawing.Size(1090, 482);
            this.tabTaiKhoan.TabIndex = 1;
            this.tabTaiKhoan.Text = "Tài khoản & Phân quyền";
            // 
            // pnlLeftTK
            // 
            this.pnlLeftTK.Controls.Add(this.dgvTaiKhoan);
            this.pnlLeftTK.Controls.Add(this.pnlFilterTK);
            this.pnlLeftTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftTK.Location = new System.Drawing.Point(13, 12);
            this.pnlLeftTK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlLeftTK.Name = "pnlLeftTK";
            this.pnlLeftTK.Padding = new System.Windows.Forms.Padding(0, 0, 13, 0);
            this.pnlLeftTK.Size = new System.Drawing.Size(611, 458);
            this.pnlLeftTK.TabIndex = 0;
            // 
            // dgvTaiKhoan
            // 
            this.dgvTaiKhoan.AllowUserToAddRows = false;
            this.dgvTaiKhoan.AllowUserToDeleteRows = false;
            this.dgvTaiKhoan.BackgroundColor = System.Drawing.Color.White;
            this.dgvTaiKhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTaiKhoan.Location = new System.Drawing.Point(0, 52);
            this.dgvTaiKhoan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvTaiKhoan.MultiSelect = false;
            this.dgvTaiKhoan.Name = "dgvTaiKhoan";
            this.dgvTaiKhoan.ReadOnly = true;
            this.dgvTaiKhoan.RowHeadersVisible = false;
            this.dgvTaiKhoan.RowHeadersWidth = 51;
            this.dgvTaiKhoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTaiKhoan.Size = new System.Drawing.Size(598, 406);
            this.dgvTaiKhoan.TabIndex = 0;
            this.dgvTaiKhoan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTaiKhoan_CellClick);
            // 
            // pnlFilterTK
            // 
            this.pnlFilterTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.pnlFilterTK.Controls.Add(this.cboLocVaiTro);
            this.pnlFilterTK.Controls.Add(this.txtTimTK);
            this.pnlFilterTK.Controls.Add(this.lblTimTK);
            this.pnlFilterTK.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterTK.Location = new System.Drawing.Point(0, 0);
            this.pnlFilterTK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlFilterTK.Name = "pnlFilterTK";
            this.pnlFilterTK.Size = new System.Drawing.Size(598, 52);
            this.pnlFilterTK.TabIndex = 1;
            // 
            // cboLocVaiTro
            // 
            this.cboLocVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocVaiTro.Location = new System.Drawing.Point(323, 9);
            this.cboLocVaiTro.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboLocVaiTro.Name = "cboLocVaiTro";
            this.cboLocVaiTro.Size = new System.Drawing.Size(219, 29);
            this.cboLocVaiTro.TabIndex = 0;
            this.cboLocVaiTro.SelectedIndexChanged += new System.EventHandler(this.cboLocVaiTro_SelectedIndexChanged);
            // 
            // txtTimTK
            // 
            this.txtTimTK.Location = new System.Drawing.Point(61, 9);
            this.txtTimTK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTimTK.Name = "txtTimTK";
            this.txtTimTK.Size = new System.Drawing.Size(245, 29);
            this.txtTimTK.TabIndex = 1;
            this.txtTimTK.TextChanged += new System.EventHandler(this.txtTimTK_TextChanged);
            // 
            // lblTimTK
            // 
            this.lblTimTK.AutoSize = true;
            this.lblTimTK.Location = new System.Drawing.Point(5, 12);
            this.lblTimTK.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTimTK.Name = "lblTimTK";
            this.lblTimTK.Size = new System.Drawing.Size(42, 23);
            this.lblTimTK.TabIndex = 2;
            this.lblTimTK.Text = "Tìm:";
            // 
            // pnlRightTK
            // 
            this.pnlRightTK.BackColor = System.Drawing.Color.White;
            this.pnlRightTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightTK.Controls.Add(this.btnDatLaiMK);
            this.pnlRightTK.Controls.Add(this.btnLuuTK);
            this.pnlRightTK.Controls.Add(this.btnNhapMoiTK);
            this.pnlRightTK.Controls.Add(this.chkHoatDong);
            this.pnlRightTK.Controls.Add(this.cboVaiTroTK);
            this.pnlRightTK.Controls.Add(this.lblChonVaiTro);
            this.pnlRightTK.Controls.Add(this.cboNhanVienTK);
            this.pnlRightTK.Controls.Add(this.lblChonNV);
            this.pnlRightTK.Controls.Add(this.txtMatKhau);
            this.pnlRightTK.Controls.Add(this.lblMatKhau);
            this.pnlRightTK.Controls.Add(this.txtTenDN);
            this.pnlRightTK.Controls.Add(this.lblTenDN);
            this.pnlRightTK.Controls.Add(this.txtMaTK);
            this.pnlRightTK.Controls.Add(this.lblMaTK);
            this.pnlRightTK.Controls.Add(this.lblTieuDeTK);
            this.pnlRightTK.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRightTK.Location = new System.Drawing.Point(624, 12);
            this.pnlRightTK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRightTK.Name = "pnlRightTK";
            this.pnlRightTK.Size = new System.Drawing.Size(453, 458);
            this.pnlRightTK.TabIndex = 1;
            // 
            // btnDatLaiMK
            // 
            this.btnDatLaiMK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(118)))), ((int)(((byte)(64)))));
            this.btnDatLaiMK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDatLaiMK.FlatAppearance.BorderSize = 0;
            this.btnDatLaiMK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDatLaiMK.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnDatLaiMK.ForeColor = System.Drawing.Color.White;
            this.btnDatLaiMK.Location = new System.Drawing.Point(291, 388);
            this.btnDatLaiMK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDatLaiMK.Name = "btnDatLaiMK";
            this.btnDatLaiMK.Size = new System.Drawing.Size(133, 44);
            this.btnDatLaiMK.TabIndex = 0;
            this.btnDatLaiMK.Text = "Đặt lại MK";
            this.btnDatLaiMK.UseVisualStyleBackColor = false;
            this.btnDatLaiMK.Click += new System.EventHandler(this.btnDatLaiMK_Click);
            // 
            // btnLuuTK
            // 
            this.btnLuuTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnLuuTK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuTK.FlatAppearance.BorderSize = 0;
            this.btnLuuTK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuTK.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnLuuTK.ForeColor = System.Drawing.Color.White;
            this.btnLuuTK.Location = new System.Drawing.Point(163, 388);
            this.btnLuuTK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLuuTK.Name = "btnLuuTK";
            this.btnLuuTK.Size = new System.Drawing.Size(117, 44);
            this.btnLuuTK.TabIndex = 1;
            this.btnLuuTK.Text = "Lưu TK";
            this.btnLuuTK.UseVisualStyleBackColor = false;
            this.btnLuuTK.Click += new System.EventHandler(this.btnLuuTK_Click);
            // 
            // btnNhapMoiTK
            // 
            this.btnNhapMoiTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnNhapMoiTK.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhapMoiTK.FlatAppearance.BorderSize = 0;
            this.btnNhapMoiTK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapMoiTK.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnNhapMoiTK.ForeColor = System.Drawing.Color.White;
            this.btnNhapMoiTK.Location = new System.Drawing.Point(29, 388);
            this.btnNhapMoiTK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNhapMoiTK.Name = "btnNhapMoiTK";
            this.btnNhapMoiTK.Size = new System.Drawing.Size(123, 44);
            this.btnNhapMoiTK.TabIndex = 2;
            this.btnNhapMoiTK.Text = "Nhập mới";
            this.btnNhapMoiTK.UseVisualStyleBackColor = false;
            this.btnNhapMoiTK.Click += new System.EventHandler(this.btnNhapMoiTK_Click);
            // 
            // chkHoatDong
            // 
            this.chkHoatDong.AutoSize = true;
            this.chkHoatDong.Checked = true;
            this.chkHoatDong.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHoatDong.Location = new System.Drawing.Point(180, 326);
            this.chkHoatDong.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkHoatDong.Name = "chkHoatDong";
            this.chkHoatDong.Size = new System.Drawing.Size(233, 27);
            this.chkHoatDong.TabIndex = 3;
            this.chkHoatDong.Text = "Tài khoản đang hoạt động";
            // 
            // cboVaiTroTK
            // 
            this.cboVaiTroTK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTroTK.Location = new System.Drawing.Point(180, 274);
            this.cboVaiTroTK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboVaiTroTK.Name = "cboVaiTroTK";
            this.cboVaiTroTK.Size = new System.Drawing.Size(241, 29);
            this.cboVaiTroTK.TabIndex = 4;
            // 
            // lblChonVaiTro
            // 
            this.lblChonVaiTro.AutoSize = true;
            this.lblChonVaiTro.Location = new System.Drawing.Point(29, 278);
            this.lblChonVaiTro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChonVaiTro.Name = "lblChonVaiTro";
            this.lblChonVaiTro.Size = new System.Drawing.Size(76, 23);
            this.lblChonVaiTro.TabIndex = 5;
            this.lblChonVaiTro.Text = "Vai trò *:";
            // 
            // cboNhanVienTK
            // 
            this.cboNhanVienTK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVienTK.Location = new System.Drawing.Point(180, 225);
            this.cboNhanVienTK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboNhanVienTK.Name = "cboNhanVienTK";
            this.cboNhanVienTK.Size = new System.Drawing.Size(241, 29);
            this.cboNhanVienTK.TabIndex = 6;
            // 
            // lblChonNV
            // 
            this.lblChonNV.AutoSize = true;
            this.lblChonNV.Location = new System.Drawing.Point(29, 229);
            this.lblChonNV.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChonNV.Name = "lblChonNV";
            this.lblChonNV.Size = new System.Drawing.Size(104, 23);
            this.lblChonNV.TabIndex = 7;
            this.lblChonNV.Text = "Nhân viên *:";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(180, 176);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMatKhau.MaxLength = 50;
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(241, 29);
            this.txtMatKhau.TabIndex = 8;
            this.txtMatKhau.UseSystemPasswordChar = true;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Location = new System.Drawing.Point(29, 180);
            this.lblMatKhau.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(134, 23);
            this.lblMatKhau.TabIndex = 9;
            this.lblMatKhau.Text = "Mật khẩu (>=6):";
            // 
            // txtTenDN
            // 
            this.txtTenDN.Location = new System.Drawing.Point(180, 127);
            this.txtTenDN.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTenDN.MaxLength = 50;
            this.txtTenDN.Name = "txtTenDN";
            this.txtTenDN.Size = new System.Drawing.Size(241, 29);
            this.txtTenDN.TabIndex = 10;
            // 
            // lblTenDN
            // 
            this.lblTenDN.AutoSize = true;
            this.lblTenDN.Location = new System.Drawing.Point(29, 130);
            this.lblTenDN.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenDN.Name = "lblTenDN";
            this.lblTenDN.Size = new System.Drawing.Size(82, 23);
            this.lblTenDN.TabIndex = 11;
            this.lblTenDN.Text = "Tên ĐN *:";
            // 
            // txtMaTK
            // 
            this.txtMaTK.Location = new System.Drawing.Point(180, 78);
            this.txtMaTK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMaTK.MaxLength = 20;
            this.txtMaTK.Name = "txtMaTK";
            this.txtMaTK.Size = new System.Drawing.Size(241, 29);
            this.txtMaTK.TabIndex = 12;
            // 
            // lblMaTK
            // 
            this.lblMaTK.AutoSize = true;
            this.lblMaTK.Location = new System.Drawing.Point(29, 81);
            this.lblMaTK.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaTK.Name = "lblMaTK";
            this.lblMaTK.Size = new System.Drawing.Size(74, 23);
            this.lblMaTK.TabIndex = 13;
            this.lblMaTK.Text = "Mã TK *:";
            // 
            // lblTieuDeTK
            // 
            this.lblTieuDeTK.AutoSize = true;
            this.lblTieuDeTK.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeTK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTieuDeTK.Location = new System.Drawing.Point(29, 27);
            this.lblTieuDeTK.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDeTK.Name = "lblTieuDeTK";
            this.lblTieuDeTK.Size = new System.Drawing.Size(226, 25);
            this.lblTieuDeTK.TabIndex = 14;
            this.lblTieuDeTK.Text = "THÔNG TIN TÀI KHOẢN";
            // 
            // tabMaTranQuyen
            // 
            this.tabMaTranQuyen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.tabMaTranQuyen.Controls.Add(this.dgvMaTranQuyen);
            this.tabMaTranQuyen.Location = new System.Drawing.Point(4, 30);
            this.tabMaTranQuyen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabMaTranQuyen.Name = "tabMaTranQuyen";
            this.tabMaTranQuyen.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.tabMaTranQuyen.Size = new System.Drawing.Size(1090, 482);
            this.tabMaTranQuyen.TabIndex = 2;
            this.tabMaTranQuyen.Text = "Ma trận Phân quyền";
            // 
            // dgvMaTranQuyen
            // 
            this.dgvMaTranQuyen.AllowUserToAddRows = false;
            this.dgvMaTranQuyen.AllowUserToDeleteRows = false;
            this.dgvMaTranQuyen.BackgroundColor = System.Drawing.Color.White;
            this.dgvMaTranQuyen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaTranQuyen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMaTranQuyen.Location = new System.Drawing.Point(13, 12);
            this.dgvMaTranQuyen.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvMaTranQuyen.MultiSelect = false;
            this.dgvMaTranQuyen.Name = "dgvMaTranQuyen";
            this.dgvMaTranQuyen.ReadOnly = true;
            this.dgvMaTranQuyen.RowHeadersVisible = false;
            this.dgvMaTranQuyen.RowHeadersWidth = 51;
            this.dgvMaTranQuyen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaTranQuyen.Size = new System.Drawing.Size(1064, 458);
            this.dgvMaTranQuyen.TabIndex = 0;
            // 
            // NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.tabNhanVienTaiKhoan);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "NhanVien";
            this.Padding = new System.Windows.Forms.Padding(16, 15, 16, 15);
            this.Size = new System.Drawing.Size(1130, 546);
            this.Load += new System.EventHandler(this.NhanVien_Load);
            this.tabNhanVienTaiKhoan.ResumeLayout(false);
            this.tabNhanVien.ResumeLayout(false);
            this.pnlLeftNV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.pnlFilterNV.ResumeLayout(false);
            this.pnlFilterNV.PerformLayout();
            this.pnlRightNV.ResumeLayout(false);
            this.pnlRightNV.PerformLayout();
            this.tabTaiKhoan.ResumeLayout(false);
            this.pnlLeftTK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).EndInit();
            this.pnlFilterTK.ResumeLayout(false);
            this.pnlFilterTK.PerformLayout();
            this.pnlRightTK.ResumeLayout(false);
            this.pnlRightTK.PerformLayout();
            this.tabMaTranQuyen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaTranQuyen)).EndInit();
            this.ResumeLayout(false);

        }
    }
}