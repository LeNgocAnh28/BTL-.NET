using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.UserControls
{
    partial class NhanVien
    {
        private System.ComponentModel.IContainer components = null;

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
            this.tlpNhanVien = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLeftNV = new System.Windows.Forms.Panel();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.pnlFilterNV = new System.Windows.Forms.Panel();
            this.tlpFilterNV = new System.Windows.Forms.TableLayoutPanel();
            this.lblTimNV = new System.Windows.Forms.Label();
            this.txtTimNV = new System.Windows.Forms.TextBox();
            this.pnlRightNV = new System.Windows.Forms.Panel();
            this.tlpFormNV = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDeNV = new System.Windows.Forms.Label();
            this.lblMaNV = new System.Windows.Forms.Label();
            this.txtMaNV = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblNgayVaoLam = new System.Windows.Forms.Label();
            this.dtpNgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.lblTrangThaiNV = new System.Windows.Forms.Label();
            this.cboTrangThaiNV = new System.Windows.Forms.ComboBox();
            this.tlpNutNV = new System.Windows.Forms.TableLayoutPanel();
            this.btnNhapMoiNV = new System.Windows.Forms.Button();
            this.btnLuuNV = new System.Windows.Forms.Button();
            this.tabTaiKhoan = new System.Windows.Forms.TabPage();
            this.tlpTaiKhoan = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLeftTK = new System.Windows.Forms.Panel();
            this.dgvTaiKhoan = new System.Windows.Forms.DataGridView();
            this.pnlFilterTK = new System.Windows.Forms.Panel();
            this.tlpFilterTK = new System.Windows.Forms.TableLayoutPanel();
            this.lblTimTK = new System.Windows.Forms.Label();
            this.txtTimTK = new System.Windows.Forms.TextBox();
            this.cboLocVaiTro = new System.Windows.Forms.ComboBox();
            this.pnlRightTK = new System.Windows.Forms.Panel();
            this.tlpFormTK = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDeTK = new System.Windows.Forms.Label();
            this.lblMaTK = new System.Windows.Forms.Label();
            this.txtMaTK = new System.Windows.Forms.TextBox();
            this.lblTenDN = new System.Windows.Forms.Label();
            this.txtTenDN = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblChonNV = new System.Windows.Forms.Label();
            this.cboNhanVienTK = new System.Windows.Forms.ComboBox();
            this.lblChonVaiTro = new System.Windows.Forms.Label();
            this.cboVaiTroTK = new System.Windows.Forms.ComboBox();
            this.chkHoatDong = new System.Windows.Forms.CheckBox();
            this.tlpNutTK = new System.Windows.Forms.TableLayoutPanel();
            this.btnNhapMoiTK = new System.Windows.Forms.Button();
            this.btnLuuTK = new System.Windows.Forms.Button();
            this.btnDatLaiMK = new System.Windows.Forms.Button();
            this.tabNhanVienTaiKhoan.SuspendLayout();
            this.tabNhanVien.SuspendLayout();
            this.tlpNhanVien.SuspendLayout();
            this.pnlLeftNV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.pnlFilterNV.SuspendLayout();
            this.tlpFilterNV.SuspendLayout();
            this.pnlRightNV.SuspendLayout();
            this.tlpFormNV.SuspendLayout();
            this.tlpNutNV.SuspendLayout();
            this.tabTaiKhoan.SuspendLayout();
            this.tlpTaiKhoan.SuspendLayout();
            this.pnlLeftTK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).BeginInit();
            this.pnlFilterTK.SuspendLayout();
            this.tlpFilterTK.SuspendLayout();
            this.pnlRightTK.SuspendLayout();
            this.tlpFormTK.SuspendLayout();
            this.tlpNutTK.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabNhanVienTaiKhoan
            // 
            this.tabNhanVienTaiKhoan.Controls.Add(this.tabNhanVien);
            this.tabNhanVienTaiKhoan.Controls.Add(this.tabTaiKhoan);
            this.tabNhanVienTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabNhanVienTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabNhanVienTaiKhoan.ItemSize = new System.Drawing.Size(200, 34);
            this.tabNhanVienTaiKhoan.Location = new System.Drawing.Point(0, 0);
            this.tabNhanVienTaiKhoan.Name = "tabNhanVienTaiKhoan";
            this.tabNhanVienTaiKhoan.Padding = new System.Drawing.Point(8, 5);
            this.tabNhanVienTaiKhoan.SelectedIndex = 0;
            this.tabNhanVienTaiKhoan.Size = new System.Drawing.Size(900, 510);
            this.tabNhanVienTaiKhoan.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabNhanVienTaiKhoan.TabIndex = 0;
            // 
            // tabNhanVien
            // 
            this.tabNhanVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.tabNhanVien.Controls.Add(this.tlpNhanVien);
            this.tabNhanVien.Location = new System.Drawing.Point(4, 38);
            this.tabNhanVien.Name = "tabNhanVien";
            this.tabNhanVien.Padding = new System.Windows.Forms.Padding(8);
            this.tabNhanVien.Size = new System.Drawing.Size(892, 468);
            this.tabNhanVien.TabIndex = 0;
            this.tabNhanVien.Text = "Quản lý Nhân viên";
            // 
            // tlpNhanVien
            // 
            this.tlpNhanVien.ColumnCount = 2;
            this.tlpNhanVien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNhanVien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 368F));
            this.tlpNhanVien.Controls.Add(this.pnlLeftNV, 0, 0);
            this.tlpNhanVien.Controls.Add(this.pnlRightNV, 1, 0);
            this.tlpNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNhanVien.Location = new System.Drawing.Point(8, 8);
            this.tlpNhanVien.Name = "tlpNhanVien";
            this.tlpNhanVien.RowCount = 1;
            this.tlpNhanVien.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNhanVien.Size = new System.Drawing.Size(876, 452);
            this.tlpNhanVien.TabIndex = 0;
            // 
            // pnlLeftNV
            // 
            this.pnlLeftNV.BackColor = System.Drawing.Color.White;
            this.pnlLeftNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeftNV.Controls.Add(this.dgvNhanVien);
            this.pnlLeftNV.Controls.Add(this.pnlFilterNV);
            this.pnlLeftNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftNV.Location = new System.Drawing.Point(3, 3);
            this.pnlLeftNV.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.pnlLeftNV.Name = "pnlLeftNV";
            this.pnlLeftNV.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeftNV.Size = new System.Drawing.Size(499, 446);
            this.pnlLeftNV.TabIndex = 0;
            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.AllowUserToDeleteRows = false;
            this.dgvNhanVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhanVien.Location = new System.Drawing.Point(10, 52);
            this.dgvNhanVien.MultiSelect = false;
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.RowHeadersVisible = false;
            this.dgvNhanVien.RowHeadersWidth = 51;
            this.dgvNhanVien.RowTemplate.Height = 28;
            this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhanVien.Size = new System.Drawing.Size(477, 382);
            this.dgvNhanVien.TabIndex = 0;
            this.dgvNhanVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellClick);
            // 
            // pnlFilterNV
            // 
            this.pnlFilterNV.BackColor = System.Drawing.Color.White;
            this.pnlFilterNV.Controls.Add(this.tlpFilterNV);
            this.pnlFilterNV.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterNV.Location = new System.Drawing.Point(10, 10);
            this.pnlFilterNV.Name = "pnlFilterNV";
            this.pnlFilterNV.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlFilterNV.Size = new System.Drawing.Size(477, 42);
            this.pnlFilterNV.TabIndex = 0;
            // 
            // tlpFilterNV
            // 
            this.tlpFilterNV.ColumnCount = 3;
            this.tlpFilterNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFilterNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpFilterNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpFilterNV.Controls.Add(this.lblTimNV, 0, 0);
            this.tlpFilterNV.Controls.Add(this.txtTimNV, 1, 0);
            this.tlpFilterNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilterNV.Location = new System.Drawing.Point(0, 0);
            this.tlpFilterNV.Name = "tlpFilterNV";
            this.tlpFilterNV.RowCount = 1;
            this.tlpFilterNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFilterNV.Size = new System.Drawing.Size(477, 36);
            this.tlpFilterNV.TabIndex = 0;
            // 
            // lblTimNV
            // 
            this.lblTimNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimNV.AutoSize = true;
            this.lblTimNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTimNV.Location = new System.Drawing.Point(0, 7);
            this.lblTimNV.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblTimNV.Name = "lblTimNV";
            this.lblTimNV.Size = new System.Drawing.Size(77, 21);
            this.lblTimNV.TabIndex = 1;
            this.lblTimNV.Text = "Tìm kiếm:";
            // 
            // txtTimNV
            // 
            this.txtTimNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimNV.Location = new System.Drawing.Point(83, 4);
            this.txtTimNV.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.txtTimNV.Name = "txtTimNV";
            this.txtTimNV.Size = new System.Drawing.Size(220, 29);
            this.txtTimNV.TabIndex = 0;
            this.txtTimNV.TextChanged += new System.EventHandler(this.txtTimNV_TextChanged);
            // 
            // pnlRightNV
            // 
            this.pnlRightNV.AutoScroll = true;
            this.pnlRightNV.BackColor = System.Drawing.Color.White;
            this.pnlRightNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightNV.Controls.Add(this.tlpFormNV);
            this.pnlRightNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightNV.Location = new System.Drawing.Point(512, 3);
            this.pnlRightNV.Margin = new System.Windows.Forms.Padding(4, 3, 3, 3);
            this.pnlRightNV.Name = "pnlRightNV";
            this.pnlRightNV.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRightNV.Size = new System.Drawing.Size(361, 446);
            this.pnlRightNV.TabIndex = 1;
            // 
            // tlpFormNV
            // 
            this.tlpFormNV.AutoSize = true;
            this.tlpFormNV.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpFormNV.ColumnCount = 2;
            this.tlpFormNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.tlpFormNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFormNV.Controls.Add(this.lblTieuDeNV, 0, 0);
            this.tlpFormNV.Controls.Add(this.lblMaNV, 0, 1);
            this.tlpFormNV.Controls.Add(this.txtMaNV, 1, 1);
            this.tlpFormNV.Controls.Add(this.lblHoTen, 0, 2);
            this.tlpFormNV.Controls.Add(this.txtHoTen, 1, 2);
            this.tlpFormNV.Controls.Add(this.lblSDT, 0, 3);
            this.tlpFormNV.Controls.Add(this.txtSDT, 1, 3);
            this.tlpFormNV.Controls.Add(this.lblNgaySinh, 0, 4);
            this.tlpFormNV.Controls.Add(this.dtpNgaySinh, 1, 4);
            this.tlpFormNV.Controls.Add(this.lblNgayVaoLam, 0, 5);
            this.tlpFormNV.Controls.Add(this.dtpNgayVaoLam, 1, 5);
            this.tlpFormNV.Controls.Add(this.lblTrangThaiNV, 0, 6);
            this.tlpFormNV.Controls.Add(this.cboTrangThaiNV, 1, 6);
            this.tlpFormNV.Controls.Add(this.tlpNutNV, 0, 7);
            this.tlpFormNV.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFormNV.Location = new System.Drawing.Point(12, 12);
            this.tlpFormNV.Name = "tlpFormNV";
            this.tlpFormNV.RowCount = 8;
            this.tlpFormNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpFormNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpFormNV.Size = new System.Drawing.Size(335, 312);
            this.tlpFormNV.TabIndex = 0;
            // 
            // lblTieuDeNV
            // 
            this.lblTieuDeNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTieuDeNV.AutoSize = true;
            this.tlpFormNV.SetColumnSpan(this.lblTieuDeNV, 2);
            this.lblTieuDeNV.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDeNV.Location = new System.Drawing.Point(3, 5);
            this.lblTieuDeNV.Name = "lblTieuDeNV";
            this.lblTieuDeNV.Size = new System.Drawing.Size(221, 25);
            this.lblTieuDeNV.TabIndex = 14;
            this.lblTieuDeNV.Text = "THÔNG TIN NHÂN VIÊN";
            // 
            // lblMaNV
            // 
            this.lblMaNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaNV.AutoSize = true;
            this.lblMaNV.Location = new System.Drawing.Point(3, 44);
            this.lblMaNV.Name = "lblMaNV";
            this.lblMaNV.Size = new System.Drawing.Size(61, 21);
            this.lblMaNV.TabIndex = 13;
            this.lblMaNV.Text = "Mã NV:";
            // 
            // txtMaNV
            // 
            this.txtMaNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.txtMaNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaNV.Enabled = false;
            this.txtMaNV.Location = new System.Drawing.Point(114, 41);
            this.txtMaNV.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtMaNV.MaxLength = 20;
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.ReadOnly = true;
            this.txtMaNV.Size = new System.Drawing.Size(221, 29);
            this.txtMaNV.TabIndex = 12;
            this.txtMaNV.TabStop = false;
            // 
            // lblHoTen
            // 
            this.lblHoTen.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(3, 82);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(70, 21);
            this.lblHoTen.TabIndex = 11;
            this.lblHoTen.Text = "Họ tên *:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHoTen.Location = new System.Drawing.Point(114, 79);
            this.txtHoTen.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(221, 29);
            this.txtHoTen.TabIndex = 10;
            // 
            // lblSDT
            // 
            this.lblSDT.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(3, 120);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(52, 21);
            this.lblSDT.TabIndex = 9;
            this.lblSDT.Text = "SĐT *:";
            // 
            // txtSDT
            // 
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSDT.Location = new System.Drawing.Point(114, 117);
            this.txtSDT.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtSDT.MaxLength = 15;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(221, 29);
            this.txtSDT.TabIndex = 8;
            // 
            // lblNgaySinh
            // 
            this.lblNgaySinh.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Location = new System.Drawing.Point(3, 158);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Size = new System.Drawing.Size(83, 21);
            this.lblNgaySinh.TabIndex = 7;
            this.lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(114, 155);
            this.dtpNgaySinh.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(221, 29);
            this.dtpNgaySinh.TabIndex = 6;
            // 
            // lblNgayVaoLam
            // 
            this.lblNgayVaoLam.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNgayVaoLam.AutoSize = true;
            this.lblNgayVaoLam.Location = new System.Drawing.Point(3, 188);
            this.lblNgayVaoLam.Name = "lblNgayVaoLam";
            this.lblNgayVaoLam.Size = new System.Drawing.Size(80, 38);
            this.lblNgayVaoLam.TabIndex = 5;
            this.lblNgayVaoLam.Text = "Ngày vào làm:";
            // 
            // dtpNgayVaoLam
            // 
            this.dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayVaoLam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpNgayVaoLam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayVaoLam.Location = new System.Drawing.Point(114, 193);
            this.dtpNgayVaoLam.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            this.dtpNgayVaoLam.Size = new System.Drawing.Size(221, 29);
            this.dtpNgayVaoLam.TabIndex = 4;
            // 
            // lblTrangThaiNV
            // 
            this.lblTrangThaiNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTrangThaiNV.AutoSize = true;
            this.lblTrangThaiNV.Location = new System.Drawing.Point(3, 234);
            this.lblTrangThaiNV.Name = "lblTrangThaiNV";
            this.lblTrangThaiNV.Size = new System.Drawing.Size(82, 21);
            this.lblTrangThaiNV.TabIndex = 3;
            this.lblTrangThaiNV.Text = "Trạng thái:";
            // 
            // cboTrangThaiNV
            // 
            this.cboTrangThaiNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboTrangThaiNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiNV.Items.AddRange(new object[] {
            "DANG_LAM",
            "TAM_NGHI",
            "NGHI_VIEC"});
            this.cboTrangThaiNV.Location = new System.Drawing.Point(114, 231);
            this.cboTrangThaiNV.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.cboTrangThaiNV.Name = "cboTrangThaiNV";
            this.cboTrangThaiNV.Size = new System.Drawing.Size(221, 29);
            this.cboTrangThaiNV.TabIndex = 2;
            // 
            // tlpNutNV
            // 
            this.tlpNutNV.ColumnCount = 2;
            this.tlpFormNV.SetColumnSpan(this.tlpNutNV, 2);
            this.tlpNutNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpNutNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpNutNV.Controls.Add(this.btnNhapMoiNV, 0, 0);
            this.tlpNutNV.Controls.Add(this.btnLuuNV, 1, 0);
            this.tlpNutNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNutNV.Location = new System.Drawing.Point(0, 272);
            this.tlpNutNV.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpNutNV.Name = "tlpNutNV";
            this.tlpNutNV.RowCount = 1;
            this.tlpNutNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNutNV.Size = new System.Drawing.Size(335, 40);
            this.tlpNutNV.TabIndex = 15;
            // 
            // btnNhapMoiNV
            // 
            this.btnNhapMoiNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNhapMoiNV.Location = new System.Drawing.Point(0, 0);
            this.btnNhapMoiNV.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.btnNhapMoiNV.Name = "btnNhapMoiNV";
            this.btnNhapMoiNV.Size = new System.Drawing.Size(146, 40);
            this.btnNhapMoiNV.TabIndex = 1;
            this.btnNhapMoiNV.Text = "Nhập mới";
            this.btnNhapMoiNV.UseVisualStyleBackColor = true;
            this.btnNhapMoiNV.Click += new System.EventHandler(this.btnNhapMoiNV_Click);
            // 
            // btnLuuNV
            // 
            this.btnLuuNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLuuNV.Location = new System.Drawing.Point(154, 0);
            this.btnLuuNV.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnLuuNV.Name = "btnLuuNV";
            this.btnLuuNV.Size = new System.Drawing.Size(181, 40);
            this.btnLuuNV.TabIndex = 0;
            this.btnLuuNV.Text = "Lưu nhân viên";
            this.btnLuuNV.UseVisualStyleBackColor = true;
            this.btnLuuNV.Click += new System.EventHandler(this.btnLuuNV_Click);
            // 
            // tabTaiKhoan
            // 
            this.tabTaiKhoan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.tabTaiKhoan.Controls.Add(this.tlpTaiKhoan);
            this.tabTaiKhoan.Location = new System.Drawing.Point(4, 38);
            this.tabTaiKhoan.Name = "tabTaiKhoan";
            this.tabTaiKhoan.Padding = new System.Windows.Forms.Padding(8);
            this.tabTaiKhoan.Size = new System.Drawing.Size(892, 468);
            this.tabTaiKhoan.TabIndex = 1;
            this.tabTaiKhoan.Text = "Tài khoản && Phân quyền";
            // 
            // tlpTaiKhoan
            // 
            this.tlpTaiKhoan.ColumnCount = 2;
            this.tlpTaiKhoan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTaiKhoan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 368F));
            this.tlpTaiKhoan.Controls.Add(this.pnlLeftTK, 0, 0);
            this.tlpTaiKhoan.Controls.Add(this.pnlRightTK, 1, 0);
            this.tlpTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTaiKhoan.Location = new System.Drawing.Point(8, 8);
            this.tlpTaiKhoan.Name = "tlpTaiKhoan";
            this.tlpTaiKhoan.RowCount = 1;
            this.tlpTaiKhoan.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTaiKhoan.Size = new System.Drawing.Size(876, 452);
            this.tlpTaiKhoan.TabIndex = 0;
            // 
            // pnlLeftTK
            // 
            this.pnlLeftTK.BackColor = System.Drawing.Color.White;
            this.pnlLeftTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeftTK.Controls.Add(this.dgvTaiKhoan);
            this.pnlLeftTK.Controls.Add(this.pnlFilterTK);
            this.pnlLeftTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftTK.Location = new System.Drawing.Point(3, 3);
            this.pnlLeftTK.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.pnlLeftTK.Name = "pnlLeftTK";
            this.pnlLeftTK.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeftTK.Size = new System.Drawing.Size(499, 446);
            this.pnlLeftTK.TabIndex = 0;
            // 
            // dgvTaiKhoan
            // 
            this.dgvTaiKhoan.AllowUserToAddRows = false;
            this.dgvTaiKhoan.AllowUserToDeleteRows = false;
            this.dgvTaiKhoan.BackgroundColor = System.Drawing.Color.White;
            this.dgvTaiKhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTaiKhoan.Location = new System.Drawing.Point(10, 52);
            this.dgvTaiKhoan.MultiSelect = false;
            this.dgvTaiKhoan.Name = "dgvTaiKhoan";
            this.dgvTaiKhoan.ReadOnly = true;
            this.dgvTaiKhoan.RowHeadersVisible = false;
            this.dgvTaiKhoan.RowHeadersWidth = 51;
            this.dgvTaiKhoan.RowTemplate.Height = 28;
            this.dgvTaiKhoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTaiKhoan.Size = new System.Drawing.Size(477, 382);
            this.dgvTaiKhoan.TabIndex = 0;
            this.dgvTaiKhoan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTaiKhoan_CellClick);
            // 
            // pnlFilterTK
            // 
            this.pnlFilterTK.BackColor = System.Drawing.Color.White;
            this.pnlFilterTK.Controls.Add(this.tlpFilterTK);
            this.pnlFilterTK.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterTK.Location = new System.Drawing.Point(10, 10);
            this.pnlFilterTK.Name = "pnlFilterTK";
            this.pnlFilterTK.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlFilterTK.Size = new System.Drawing.Size(477, 42);
            this.pnlFilterTK.TabIndex = 1;
            // 
            // tlpFilterTK
            // 
            this.tlpFilterTK.ColumnCount = 3;
            this.tlpFilterTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpFilterTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpFilterTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpFilterTK.Controls.Add(this.lblTimTK, 0, 0);
            this.tlpFilterTK.Controls.Add(this.txtTimTK, 1, 0);
            this.tlpFilterTK.Controls.Add(this.cboLocVaiTro, 2, 0);
            this.tlpFilterTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilterTK.Location = new System.Drawing.Point(0, 0);
            this.tlpFilterTK.Name = "tlpFilterTK";
            this.tlpFilterTK.RowCount = 1;
            this.tlpFilterTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFilterTK.Size = new System.Drawing.Size(477, 36);
            this.tlpFilterTK.TabIndex = 0;
            // 
            // lblTimTK
            // 
            this.lblTimTK.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimTK.AutoSize = true;
            this.lblTimTK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTimTK.Location = new System.Drawing.Point(0, 7);
            this.lblTimTK.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblTimTK.Name = "lblTimTK";
            this.lblTimTK.Size = new System.Drawing.Size(77, 21);
            this.lblTimTK.TabIndex = 2;
            this.lblTimTK.Text = "Tìm kiếm:";
            // 
            // txtTimTK
            // 
            this.txtTimTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimTK.Location = new System.Drawing.Point(83, 4);
            this.txtTimTK.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.txtTimTK.Name = "txtTimTK";
            this.txtTimTK.Size = new System.Drawing.Size(220, 29);
            this.txtTimTK.TabIndex = 1;
            this.txtTimTK.TextChanged += new System.EventHandler(this.txtTimTK_TextChanged);
            // 
            // cboLocVaiTro
            // 
            this.cboLocVaiTro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboLocVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocVaiTro.Location = new System.Drawing.Point(311, 4);
            this.cboLocVaiTro.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.cboLocVaiTro.Name = "cboLocVaiTro";
            this.cboLocVaiTro.Size = new System.Drawing.Size(166, 29);
            this.cboLocVaiTro.TabIndex = 0;
            this.cboLocVaiTro.SelectedIndexChanged += new System.EventHandler(this.cboLocVaiTro_SelectedIndexChanged);
            // 
            // pnlRightTK
            // 
            this.pnlRightTK.AutoScroll = true;
            this.pnlRightTK.BackColor = System.Drawing.Color.White;
            this.pnlRightTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightTK.Controls.Add(this.tlpFormTK);
            this.pnlRightTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightTK.Location = new System.Drawing.Point(512, 3);
            this.pnlRightTK.Margin = new System.Windows.Forms.Padding(4, 3, 3, 3);
            this.pnlRightTK.Name = "pnlRightTK";
            this.pnlRightTK.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRightTK.Size = new System.Drawing.Size(361, 446);
            this.pnlRightTK.TabIndex = 1;
            // 
            // tlpFormTK
            // 
            this.tlpFormTK.AutoSize = true;
            this.tlpFormTK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpFormTK.ColumnCount = 2;
            this.tlpFormTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this.tlpFormTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFormTK.Controls.Add(this.lblTieuDeTK, 0, 0);
            this.tlpFormTK.Controls.Add(this.lblMaTK, 0, 1);
            this.tlpFormTK.Controls.Add(this.txtMaTK, 1, 1);
            this.tlpFormTK.Controls.Add(this.lblTenDN, 0, 2);
            this.tlpFormTK.Controls.Add(this.txtTenDN, 1, 2);
            this.tlpFormTK.Controls.Add(this.lblMatKhau, 0, 3);
            this.tlpFormTK.Controls.Add(this.txtMatKhau, 1, 3);
            this.tlpFormTK.Controls.Add(this.lblChonNV, 0, 4);
            this.tlpFormTK.Controls.Add(this.cboNhanVienTK, 1, 4);
            this.tlpFormTK.Controls.Add(this.lblChonVaiTro, 0, 5);
            this.tlpFormTK.Controls.Add(this.cboVaiTroTK, 1, 5);
            this.tlpFormTK.Controls.Add(this.chkHoatDong, 1, 6);
            this.tlpFormTK.Controls.Add(this.tlpNutTK, 0, 7);
            this.tlpFormTK.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFormTK.Location = new System.Drawing.Point(12, 12);
            this.tlpFormTK.Name = "tlpFormTK";
            this.tlpFormTK.RowCount = 8;
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpFormTK.Size = new System.Drawing.Size(335, 312);
            this.tlpFormTK.TabIndex = 0;
            // 
            // lblTieuDeTK
            // 
            this.lblTieuDeTK.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTieuDeTK.AutoSize = true;
            this.tlpFormTK.SetColumnSpan(this.lblTieuDeTK, 2);
            this.lblTieuDeTK.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeTK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDeTK.Location = new System.Drawing.Point(3, 5);
            this.lblTieuDeTK.Name = "lblTieuDeTK";
            this.lblTieuDeTK.Size = new System.Drawing.Size(220, 25);
            this.lblTieuDeTK.TabIndex = 14;
            this.lblTieuDeTK.Text = "THÔNG TIN TÀI KHOẢN";
            // 
            // lblMaTK
            // 
            this.lblMaTK.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaTK.AutoSize = true;
            this.lblMaTK.Location = new System.Drawing.Point(3, 44);
            this.lblMaTK.Name = "lblMaTK";
            this.lblMaTK.Size = new System.Drawing.Size(56, 21);
            this.lblMaTK.TabIndex = 13;
            this.lblMaTK.Text = "Mã TK:";
            // 
            // txtMaTK
            // 
            this.txtMaTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.txtMaTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaTK.Enabled = false;
            this.txtMaTK.Location = new System.Drawing.Point(114, 41);
            this.txtMaTK.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtMaTK.MaxLength = 20;
            this.txtMaTK.Name = "txtMaTK";
            this.txtMaTK.ReadOnly = true;
            this.txtMaTK.Size = new System.Drawing.Size(221, 29);
            this.txtMaTK.TabIndex = 12;
            this.txtMaTK.TabStop = false;
            // 
            // lblTenDN
            // 
            this.lblTenDN.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTenDN.AutoSize = true;
            this.lblTenDN.Location = new System.Drawing.Point(3, 82);
            this.lblTenDN.Name = "lblTenDN";
            this.lblTenDN.Size = new System.Drawing.Size(74, 21);
            this.lblTenDN.TabIndex = 11;
            this.lblTenDN.Text = "Tên ĐN *:";
            // 
            // txtTenDN
            // 
            this.txtTenDN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenDN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenDN.Location = new System.Drawing.Point(114, 79);
            this.txtTenDN.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtTenDN.MaxLength = 50;
            this.txtTenDN.Name = "txtTenDN";
            this.txtTenDN.Size = new System.Drawing.Size(221, 29);
            this.txtTenDN.TabIndex = 10;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Location = new System.Drawing.Point(3, 120);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(89, 21);
            this.lblMatKhau.TabIndex = 9;
            this.lblMatKhau.Text = "Mật khẩu *:";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMatKhau.Location = new System.Drawing.Point(114, 117);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtMatKhau.MaxLength = 50;
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(221, 29);
            this.txtMatKhau.TabIndex = 8;
            // 
            // lblChonNV
            // 
            this.lblChonNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblChonNV.AutoSize = true;
            this.lblChonNV.Location = new System.Drawing.Point(3, 158);
            this.lblChonNV.Name = "lblChonNV";
            this.lblChonNV.Size = new System.Drawing.Size(95, 21);
            this.lblChonNV.TabIndex = 7;
            this.lblChonNV.Text = "Nhân viên *:";
            // 
            // cboNhanVienTK
            // 
            this.cboNhanVienTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboNhanVienTK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVienTK.Location = new System.Drawing.Point(114, 155);
            this.cboNhanVienTK.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.cboNhanVienTK.Name = "cboNhanVienTK";
            this.cboNhanVienTK.Size = new System.Drawing.Size(221, 29);
            this.cboNhanVienTK.TabIndex = 6;
            // 
            // lblChonVaiTro
            // 
            this.lblChonVaiTro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblChonVaiTro.AutoSize = true;
            this.lblChonVaiTro.Location = new System.Drawing.Point(3, 196);
            this.lblChonVaiTro.Name = "lblChonVaiTro";
            this.lblChonVaiTro.Size = new System.Drawing.Size(69, 21);
            this.lblChonVaiTro.TabIndex = 5;
            this.lblChonVaiTro.Text = "Vai trò *:";
            // 
            // cboVaiTroTK
            // 
            this.cboVaiTroTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboVaiTroTK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTroTK.Location = new System.Drawing.Point(114, 193);
            this.cboVaiTroTK.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.cboVaiTroTK.Name = "cboVaiTroTK";
            this.cboVaiTroTK.Size = new System.Drawing.Size(221, 29);
            this.cboVaiTroTK.TabIndex = 4;
            // 
            // chkHoatDong
            // 
            this.chkHoatDong.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkHoatDong.AutoSize = true;
            this.chkHoatDong.Checked = true;
            this.chkHoatDong.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHoatDong.Location = new System.Drawing.Point(114, 232);
            this.chkHoatDong.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.chkHoatDong.Name = "chkHoatDong";
            this.chkHoatDong.Size = new System.Drawing.Size(211, 25);
            this.chkHoatDong.TabIndex = 3;
            this.chkHoatDong.Text = "Tài khoản đang hoạt động";
            // 
            // tlpNutTK
            // 
            this.tlpNutTK.ColumnCount = 3;
            this.tlpFormTK.SetColumnSpan(this.tlpNutTK, 2);
            this.tlpNutTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpNutTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31F));
            this.tlpNutTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tlpNutTK.Controls.Add(this.btnNhapMoiTK, 0, 0);
            this.tlpNutTK.Controls.Add(this.btnLuuTK, 1, 0);
            this.tlpNutTK.Controls.Add(this.btnDatLaiMK, 2, 0);
            this.tlpNutTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNutTK.Location = new System.Drawing.Point(0, 272);
            this.tlpNutTK.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpNutTK.Name = "tlpNutTK";
            this.tlpNutTK.RowCount = 1;
            this.tlpNutTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNutTK.Size = new System.Drawing.Size(335, 40);
            this.tlpNutTK.TabIndex = 15;
            // 
            // btnNhapMoiTK
            // 
            this.btnNhapMoiTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNhapMoiTK.Location = new System.Drawing.Point(0, 0);
            this.btnNhapMoiTK.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.btnNhapMoiTK.Name = "btnNhapMoiTK";
            this.btnNhapMoiTK.Size = new System.Drawing.Size(106, 40);
            this.btnNhapMoiTK.TabIndex = 2;
            this.btnNhapMoiTK.Text = "Nhập mới";
            this.btnNhapMoiTK.UseVisualStyleBackColor = true;
            this.btnNhapMoiTK.Click += new System.EventHandler(this.btnNhapMoiTK_Click);
            // 
            // btnLuuTK
            // 
            this.btnLuuTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLuuTK.Location = new System.Drawing.Point(112, 0);
            this.btnLuuTK.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnLuuTK.Name = "btnLuuTK";
            this.btnLuuTK.Size = new System.Drawing.Size(99, 40);
            this.btnLuuTK.TabIndex = 1;
            this.btnLuuTK.Text = "Lưu TK";
            this.btnLuuTK.UseVisualStyleBackColor = true;
            this.btnLuuTK.Click += new System.EventHandler(this.btnLuuTK_Click);
            // 
            // btnDatLaiMK
            // 
            this.btnDatLaiMK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDatLaiMK.Location = new System.Drawing.Point(217, 0);
            this.btnDatLaiMK.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnDatLaiMK.Name = "btnDatLaiMK";
            this.btnDatLaiMK.Size = new System.Drawing.Size(118, 40);
            this.btnDatLaiMK.TabIndex = 0;
            this.btnDatLaiMK.Text = "Đặt lại MK";
            this.btnDatLaiMK.UseVisualStyleBackColor = true;
            this.btnDatLaiMK.Click += new System.EventHandler(this.btnDatLaiMK_Click);
            // 
            // NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.Controls.Add(this.tabNhanVienTaiKhoan);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "NhanVien";
            this.Size = new System.Drawing.Size(900, 510);
            this.Load += new System.EventHandler(this.NhanVien_Load);
            this.tabNhanVienTaiKhoan.ResumeLayout(false);
            this.tabNhanVien.ResumeLayout(false);
            this.tlpNhanVien.ResumeLayout(false);
            this.pnlLeftNV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.pnlFilterNV.ResumeLayout(false);
            this.tlpFilterNV.ResumeLayout(false);
            this.tlpFilterNV.PerformLayout();
            this.pnlRightNV.ResumeLayout(false);
            this.pnlRightNV.PerformLayout();
            this.tlpFormNV.ResumeLayout(false);
            this.tlpFormNV.PerformLayout();
            this.tlpNutNV.ResumeLayout(false);
            this.tabTaiKhoan.ResumeLayout(false);
            this.tlpTaiKhoan.ResumeLayout(false);
            this.pnlLeftTK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTaiKhoan)).EndInit();
            this.pnlFilterTK.ResumeLayout(false);
            this.tlpFilterTK.ResumeLayout(false);
            this.tlpFilterTK.PerformLayout();
            this.pnlRightTK.ResumeLayout(false);
            this.pnlRightTK.PerformLayout();
            this.tlpFormTK.ResumeLayout(false);
            this.tlpFormTK.PerformLayout();
            this.tlpNutTK.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private TabControl tabNhanVienTaiKhoan;

        private TabPage tabNhanVien;
        private TableLayoutPanel tlpNhanVien;
        private Panel pnlLeftNV;
        private DataGridView dgvNhanVien;
        private Panel pnlFilterNV;
        private TableLayoutPanel tlpFilterNV;
        private TextBox txtTimNV;
        private Label lblTimNV;
        private Panel pnlRightNV;
        private TableLayoutPanel tlpFormNV;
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
        private TableLayoutPanel tlpNutNV;
        private Button btnNhapMoiNV;
        private Button btnLuuNV;

        private TabPage tabTaiKhoan;
        private TableLayoutPanel tlpTaiKhoan;
        private Panel pnlLeftTK;
        private DataGridView dgvTaiKhoan;
        private Panel pnlFilterTK;
        private TableLayoutPanel tlpFilterTK;
        private ComboBox cboLocVaiTro;
        private TextBox txtTimTK;
        private Label lblTimTK;
        private Panel pnlRightTK;
        private TableLayoutPanel tlpFormTK;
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
        private TableLayoutPanel tlpNutTK;
        private Button btnNhapMoiTK;
        private Button btnLuuTK;
        private Button btnDatLaiMK;
    }
}
