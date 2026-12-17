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

            // =================================================================
            // TAB 1: QUẢN LÝ NHÂN VIÊN
            // =================================================================
            this.tabNhanVien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.tabNhanVien.Controls.Add(this.tlpNhanVien);
            this.tabNhanVien.Location = new System.Drawing.Point(4, 38);
            this.tabNhanVien.Name = "tabNhanVien";
            this.tabNhanVien.Padding = new System.Windows.Forms.Padding(8);
            this.tabNhanVien.Size = new System.Drawing.Size(892, 468);
            this.tabNhanVien.TabIndex = 0;
            this.tabNhanVien.Text = "Quản lý Nhân viên";

            this.tlpNhanVien.ColumnCount = 2;
            this.tlpNhanVien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNhanVien.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 368F));
            this.tlpNhanVien.Controls.Add(this.pnlLeftNV, 0, 0);
            this.tlpNhanVien.Controls.Add(this.pnlRightNV, 1, 0);
            this.tlpNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNhanVien.Name = "tlpNhanVien";
            this.tlpNhanVien.RowCount = 1;
            this.tlpNhanVien.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.pnlLeftNV.BackColor = System.Drawing.Color.White;
            this.pnlLeftNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeftNV.Controls.Add(this.dgvNhanVien);
            this.pnlLeftNV.Controls.Add(this.pnlFilterNV);
            this.pnlLeftNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftNV.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.pnlLeftNV.Name = "pnlLeftNV";
            this.pnlLeftNV.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeftNV.TabIndex = 0;

            this.pnlFilterNV.BackColor = System.Drawing.Color.White;
            this.pnlFilterNV.Controls.Add(this.tlpFilterNV);
            this.pnlFilterNV.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterNV.Name = "pnlFilterNV";
            this.pnlFilterNV.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlFilterNV.Size = new System.Drawing.Size(477, 42);
            this.pnlFilterNV.TabIndex = 0;

            this.tlpFilterNV.ColumnCount = 3;
            this.tlpFilterNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFilterNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpFilterNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpFilterNV.Controls.Add(this.lblTimNV, 0, 0);
            this.tlpFilterNV.Controls.Add(this.txtTimNV, 1, 0);
            this.tlpFilterNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilterNV.Name = "tlpFilterNV";
            this.tlpFilterNV.RowCount = 1;
            this.tlpFilterNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.lblTimNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimNV.AutoSize = true;
            this.lblTimNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTimNV.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblTimNV.Name = "lblTimNV";
            this.lblTimNV.TabIndex = 1;
            this.lblTimNV.Text = "Tìm kiếm:";

            this.txtTimNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimNV.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.txtTimNV.Name = "txtTimNV";
            this.txtTimNV.TabIndex = 0;
            this.txtTimNV.TextChanged += new System.EventHandler(this.txtTimNV_TextChanged);

            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.AllowUserToDeleteRows = false;
            this.dgvNhanVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhanVien.MultiSelect = false;
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.RowHeadersVisible = false;
            this.dgvNhanVien.RowTemplate.Height = 28;
            this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhanVien.TabIndex = 0;
            this.dgvNhanVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellClick);

            this.pnlRightNV.AutoScroll = true;
            this.pnlRightNV.BackColor = System.Drawing.Color.White;
            this.pnlRightNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightNV.Controls.Add(this.tlpFormNV);
            this.pnlRightNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightNV.Margin = new System.Windows.Forms.Padding(4, 3, 3, 3);
            this.pnlRightNV.Name = "pnlRightNV";
            this.pnlRightNV.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRightNV.TabIndex = 1;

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
            this.tlpFormNV.SetColumnSpan(this.lblTieuDeNV, 2);
            this.tlpFormNV.SetColumnSpan(this.tlpNutNV, 2);

            this.lblTieuDeNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTieuDeNV.AutoSize = true;
            this.lblTieuDeNV.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDeNV.Name = "lblTieuDeNV";
            this.lblTieuDeNV.TabIndex = 14;
            this.lblTieuDeNV.Text = "THÔNG TIN NHÂN VIÊN";

            this.lblMaNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaNV.AutoSize = true;
            this.lblMaNV.Name = "lblMaNV";
            this.lblMaNV.TabIndex = 13;
            this.lblMaNV.Text = "Mã NV:";

            this.txtMaNV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.txtMaNV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaNV.Enabled = false;
            this.txtMaNV.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtMaNV.MaxLength = 20;
            this.txtMaNV.Name = "txtMaNV";
            this.txtMaNV.ReadOnly = true;
            this.txtMaNV.TabIndex = 12;
            this.txtMaNV.TabStop = false;

            this.lblHoTen.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.TabIndex = 11;
            this.lblHoTen.Text = "Họ tên *:";

            this.txtHoTen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHoTen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHoTen.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.TabIndex = 10;

            this.lblSDT.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSDT.AutoSize = true;
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.TabIndex = 9;
            this.lblSDT.Text = "SĐT *:";

            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSDT.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtSDT.MaxLength = 15;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.TabIndex = 8;

            this.lblNgaySinh.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.TabIndex = 7;
            this.lblNgaySinh.Text = "Ngày sinh:";

            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.TabIndex = 6;

            this.lblNgayVaoLam.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNgayVaoLam.AutoSize = true;
            this.lblNgayVaoLam.Name = "lblNgayVaoLam";
            this.lblNgayVaoLam.TabIndex = 5;
            this.lblNgayVaoLam.Text = "Ngày vào làm:";

            this.dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayVaoLam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpNgayVaoLam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayVaoLam.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            this.dtpNgayVaoLam.TabIndex = 4;

            this.lblTrangThaiNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTrangThaiNV.AutoSize = true;
            this.lblTrangThaiNV.Name = "lblTrangThaiNV";
            this.lblTrangThaiNV.TabIndex = 3;
            this.lblTrangThaiNV.Text = "Trạng thái:";

            this.cboTrangThaiNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboTrangThaiNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThaiNV.Items.AddRange(new object[] { "DANG_LAM", "TAM_NGHI", "NGHI_VIEC" });
            this.cboTrangThaiNV.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.cboTrangThaiNV.Name = "cboTrangThaiNV";
            this.cboTrangThaiNV.TabIndex = 2;

            this.tlpNutNV.ColumnCount = 2;
            this.tlpNutNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpNutNV.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpNutNV.Controls.Add(this.btnNhapMoiNV, 0, 0);
            this.tlpNutNV.Controls.Add(this.btnLuuNV, 1, 0);
            this.tlpNutNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNutNV.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpNutNV.Name = "tlpNutNV";
            this.tlpNutNV.RowCount = 1;
            this.tlpNutNV.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.btnNhapMoiNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNhapMoiNV.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.btnNhapMoiNV.Name = "btnNhapMoiNV";
            this.btnNhapMoiNV.TabIndex = 1;
            this.btnNhapMoiNV.Text = "Nhập mới";
            this.btnNhapMoiNV.UseVisualStyleBackColor = true;
            this.btnNhapMoiNV.Click += new System.EventHandler(this.btnNhapMoiNV_Click);

            this.btnLuuNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLuuNV.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnLuuNV.Name = "btnLuuNV";
            this.btnLuuNV.TabIndex = 0;
            this.btnLuuNV.Text = "Lưu nhân viên";
            this.btnLuuNV.UseVisualStyleBackColor = true;
            this.btnLuuNV.Click += new System.EventHandler(this.btnLuuNV_Click);

            // =================================================================
            // TAB 2: TÀI KHOẢN & PHÂN QUYỀN
            // =================================================================
            this.tabTaiKhoan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.tabTaiKhoan.Controls.Add(this.tlpTaiKhoan);
            this.tabTaiKhoan.Location = new System.Drawing.Point(4, 38);
            this.tabTaiKhoan.Name = "tabTaiKhoan";
            this.tabTaiKhoan.Padding = new System.Windows.Forms.Padding(8);
            this.tabTaiKhoan.Size = new System.Drawing.Size(892, 468);
            this.tabTaiKhoan.TabIndex = 1;
            this.tabTaiKhoan.Text = "Tài khoản & Phân quyền";

            this.tlpTaiKhoan.ColumnCount = 2;
            this.tlpTaiKhoan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTaiKhoan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 368F));
            this.tlpTaiKhoan.Controls.Add(this.pnlLeftTK, 0, 0);
            this.tlpTaiKhoan.Controls.Add(this.pnlRightTK, 1, 0);
            this.tlpTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTaiKhoan.Name = "tlpTaiKhoan";
            this.tlpTaiKhoan.RowCount = 1;
            this.tlpTaiKhoan.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.pnlLeftTK.BackColor = System.Drawing.Color.White;
            this.pnlLeftTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeftTK.Controls.Add(this.dgvTaiKhoan);
            this.pnlLeftTK.Controls.Add(this.pnlFilterTK);
            this.pnlLeftTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftTK.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.pnlLeftTK.Name = "pnlLeftTK";
            this.pnlLeftTK.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeftTK.TabIndex = 0;

            this.pnlFilterTK.BackColor = System.Drawing.Color.White;
            this.pnlFilterTK.Controls.Add(this.tlpFilterTK);
            this.pnlFilterTK.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterTK.Name = "pnlFilterTK";
            this.pnlFilterTK.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlFilterTK.Size = new System.Drawing.Size(477, 42);
            this.pnlFilterTK.TabIndex = 1;

            this.tlpFilterTK.ColumnCount = 3;
            this.tlpFilterTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFilterTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpFilterTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpFilterTK.Controls.Add(this.lblTimTK, 0, 0);
            this.tlpFilterTK.Controls.Add(this.txtTimTK, 1, 0);
            this.tlpFilterTK.Controls.Add(this.cboLocVaiTro, 2, 0);
            this.tlpFilterTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilterTK.Name = "tlpFilterTK";
            this.tlpFilterTK.RowCount = 1;
            this.tlpFilterTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.lblTimTK.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTimTK.AutoSize = true;
            this.lblTimTK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTimTK.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblTimTK.Name = "lblTimTK";
            this.lblTimTK.TabIndex = 2;
            this.lblTimTK.Text = "Tìm kiếm:";

            this.txtTimTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimTK.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.txtTimTK.Name = "txtTimTK";
            this.txtTimTK.TabIndex = 1;
            this.txtTimTK.TextChanged += new System.EventHandler(this.txtTimTK_TextChanged);

            this.cboLocVaiTro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboLocVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocVaiTro.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.cboLocVaiTro.Name = "cboLocVaiTro";
            this.cboLocVaiTro.TabIndex = 0;
            this.cboLocVaiTro.SelectedIndexChanged += new System.EventHandler(this.cboLocVaiTro_SelectedIndexChanged);

            this.dgvTaiKhoan.AllowUserToAddRows = false;
            this.dgvTaiKhoan.AllowUserToDeleteRows = false;
            this.dgvTaiKhoan.BackgroundColor = System.Drawing.Color.White;
            this.dgvTaiKhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTaiKhoan.MultiSelect = false;
            this.dgvTaiKhoan.Name = "dgvTaiKhoan";
            this.dgvTaiKhoan.ReadOnly = true;
            this.dgvTaiKhoan.RowHeadersVisible = false;
            this.dgvTaiKhoan.RowTemplate.Height = 28;
            this.dgvTaiKhoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTaiKhoan.TabIndex = 0;
            this.dgvTaiKhoan.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTaiKhoan_CellClick);

            this.pnlRightTK.AutoScroll = true;
            this.pnlRightTK.BackColor = System.Drawing.Color.White;
            this.pnlRightTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightTK.Controls.Add(this.tlpFormTK);
            this.pnlRightTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightTK.Margin = new System.Windows.Forms.Padding(4, 3, 3, 3);
            this.pnlRightTK.Name = "pnlRightTK";
            this.pnlRightTK.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRightTK.TabIndex = 1;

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
            this.tlpFormTK.SetColumnSpan(this.lblTieuDeTK, 2);
            this.tlpFormTK.SetColumnSpan(this.tlpNutTK, 2);

            this.lblTieuDeTK.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTieuDeTK.AutoSize = true;
            this.lblTieuDeTK.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeTK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDeTK.Name = "lblTieuDeTK";
            this.lblTieuDeTK.TabIndex = 14;
            this.lblTieuDeTK.Text = "THÔNG TIN TÀI KHOẢN";

            this.lblMaTK.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaTK.AutoSize = true;
            this.lblMaTK.Name = "lblMaTK";
            this.lblMaTK.TabIndex = 13;
            this.lblMaTK.Text = "Mã TK:";

            this.txtMaTK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.txtMaTK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaTK.Enabled = false;
            this.txtMaTK.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtMaTK.MaxLength = 20;
            this.txtMaTK.Name = "txtMaTK";
            this.txtMaTK.ReadOnly = true;
            this.txtMaTK.TabIndex = 12;
            this.txtMaTK.TabStop = false;

            this.lblTenDN.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTenDN.AutoSize = true;
            this.lblTenDN.Name = "lblTenDN";
            this.lblTenDN.TabIndex = 11;
            this.lblTenDN.Text = "Tên ĐN *:";

            this.txtTenDN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenDN.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenDN.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtTenDN.MaxLength = 50;
            this.txtTenDN.Name = "txtTenDN";
            this.txtTenDN.TabIndex = 10;

            this.lblMatKhau.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.TabIndex = 9;
            this.lblMatKhau.Text = "Mật khẩu *:";

            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMatKhau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtMatKhau.MaxLength = 50;
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.TabIndex = 8;
            this.txtMatKhau.UseSystemPasswordChar = false;

            this.lblChonNV.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblChonNV.AutoSize = true;
            this.lblChonNV.Name = "lblChonNV";
            this.lblChonNV.TabIndex = 7;
            this.lblChonNV.Text = "Nhân viên *:";

            this.cboNhanVienTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboNhanVienTK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVienTK.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.cboNhanVienTK.Name = "cboNhanVienTK";
            this.cboNhanVienTK.TabIndex = 6;

            this.lblChonVaiTro.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblChonVaiTro.AutoSize = true;
            this.lblChonVaiTro.Name = "lblChonVaiTro";
            this.lblChonVaiTro.TabIndex = 5;
            this.lblChonVaiTro.Text = "Vai trò *:";

            this.cboVaiTroTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboVaiTroTK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTroTK.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.cboVaiTroTK.Name = "cboVaiTroTK";
            this.cboVaiTroTK.TabIndex = 4;

            this.chkHoatDong.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkHoatDong.AutoSize = true;
            this.chkHoatDong.Checked = true;
            this.chkHoatDong.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkHoatDong.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.chkHoatDong.Name = "chkHoatDong";
            this.chkHoatDong.TabIndex = 3;
            this.chkHoatDong.Text = "Tài khoản đang hoạt động";

            this.tlpNutTK.ColumnCount = 3;
            this.tlpNutTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpNutTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31F));
            this.tlpNutTK.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tlpNutTK.Controls.Add(this.btnNhapMoiTK, 0, 0);
            this.tlpNutTK.Controls.Add(this.btnLuuTK, 1, 0);
            this.tlpNutTK.Controls.Add(this.btnDatLaiMK, 2, 0);
            this.tlpNutTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNutTK.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpNutTK.Name = "tlpNutTK";
            this.tlpNutTK.RowCount = 1;
            this.tlpNutTK.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this.btnNhapMoiTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNhapMoiTK.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.btnNhapMoiTK.Name = "btnNhapMoiTK";
            this.btnNhapMoiTK.TabIndex = 2;
            this.btnNhapMoiTK.Text = "Nhập mới";
            this.btnNhapMoiTK.UseVisualStyleBackColor = true;
            this.btnNhapMoiTK.Click += new System.EventHandler(this.btnNhapMoiTK_Click);

            this.btnLuuTK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLuuTK.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnLuuTK.Name = "btnLuuTK";
            this.btnLuuTK.TabIndex = 1;
            this.btnLuuTK.Text = "Lưu TK";
            this.btnLuuTK.UseVisualStyleBackColor = true;
            this.btnLuuTK.Click += new System.EventHandler(this.btnLuuTK_Click);

            this.btnDatLaiMK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDatLaiMK.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnDatLaiMK.Name = "btnDatLaiMK";
            this.btnDatLaiMK.TabIndex = 0;
            this.btnDatLaiMK.Text = "Đặt lại MK";
            this.btnDatLaiMK.UseVisualStyleBackColor = true;
            this.btnDatLaiMK.Click += new System.EventHandler(this.btnDatLaiMK_Click);

            // 
            // NhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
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
