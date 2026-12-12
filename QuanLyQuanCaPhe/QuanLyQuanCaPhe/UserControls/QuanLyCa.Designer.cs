using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.UserControls
{
    partial class QuanLyCa
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabCaLamViec;
        private TabPage tabPhienCa;
        private TabPage tabLoaiCa;

        // Tab 1: Quản lý Phiên ca (Mở / Đóng ca)
        private Panel pnlTopPhienCa;
        private Label lblTrangThaiCa;
        private Label lblChonLoaiCa;
        private ComboBox cboLoaiCa;
        private Button btnMoCa;
        private Button btnDongCa;
        private Button btnLamMoi;
        private DataGridView dgvPhienCa;

        // Tab 2: Danh mục Loại ca (Admin)
        private DataGridView dgvLoaiCa;
        private Panel pnlRightLoaiCa;
        private Label lblTieuDeLoaiCa;
        private Label lblMaCa;
        private TextBox txtMaCa;
        private Label lblTenCa;
        private TextBox txtTenCa;
        private Label lblGioBatDau;
        private DateTimePicker dtpGioBatDau;
        private Label lblGioKetThuc;
        private DateTimePicker dtpGioKetThuc;
        private Button btnNhapMoiCa;
        private Button btnLuuCa;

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
            this.tabCaLamViec = new System.Windows.Forms.TabControl();
            this.tabPhienCa = new System.Windows.Forms.TabPage();
            this.dgvPhienCa = new System.Windows.Forms.DataGridView();
            this.pnlTopPhienCa = new System.Windows.Forms.Panel();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDongCa = new System.Windows.Forms.Button();
            this.btnMoCa = new System.Windows.Forms.Button();
            this.cboLoaiCa = new System.Windows.Forms.ComboBox();
            this.lblChonLoaiCa = new System.Windows.Forms.Label();
            this.lblTrangThaiCa = new System.Windows.Forms.Label();
            this.tabLoaiCa = new System.Windows.Forms.TabPage();
            this.dgvLoaiCa = new System.Windows.Forms.DataGridView();
            this.pnlRightLoaiCa = new System.Windows.Forms.Panel();
            this.btnLuuCa = new System.Windows.Forms.Button();
            this.btnNhapMoiCa = new System.Windows.Forms.Button();
            this.dtpGioKetThuc = new System.Windows.Forms.DateTimePicker();
            this.lblGioKetThuc = new System.Windows.Forms.Label();
            this.dtpGioBatDau = new System.Windows.Forms.DateTimePicker();
            this.lblGioBatDau = new System.Windows.Forms.Label();
            this.txtTenCa = new System.Windows.Forms.TextBox();
            this.lblTenCa = new System.Windows.Forms.Label();
            this.txtMaCa = new System.Windows.Forms.TextBox();
            this.lblMaCa = new System.Windows.Forms.Label();
            this.lblTieuDeLoaiCa = new System.Windows.Forms.Label();
            this.tabCaLamViec.SuspendLayout();
            this.tabPhienCa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhienCa)).BeginInit();
            this.pnlTopPhienCa.SuspendLayout();
            this.tabLoaiCa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiCa)).BeginInit();
            this.pnlRightLoaiCa.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabCaLamViec
            // 
            this.tabCaLamViec.Controls.Add(this.tabPhienCa);
            this.tabCaLamViec.Controls.Add(this.tabLoaiCa);
            this.tabCaLamViec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCaLamViec.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabCaLamViec.Location = new System.Drawing.Point(16, 15);
            this.tabCaLamViec.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabCaLamViec.Name = "tabCaLamViec";
            this.tabCaLamViec.SelectedIndex = 0;
            this.tabCaLamViec.Size = new System.Drawing.Size(1093, 500);
            this.tabCaLamViec.TabIndex = 0;
            // 
            // tabPhienCa
            // 
            this.tabPhienCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.tabPhienCa.Controls.Add(this.dgvPhienCa);
            this.tabPhienCa.Controls.Add(this.pnlTopPhienCa);
            this.tabPhienCa.Location = new System.Drawing.Point(4, 30);
            this.tabPhienCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPhienCa.Name = "tabPhienCa";
            this.tabPhienCa.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.tabPhienCa.Size = new System.Drawing.Size(1085, 466);
            this.tabPhienCa.TabIndex = 0;
            this.tabPhienCa.Text = "Quản lý Phiên ca (Mở / Đóng ca)";
            // 
            // dgvPhienCa
            // 
            this.dgvPhienCa.AllowUserToAddRows = false;
            this.dgvPhienCa.AllowUserToDeleteRows = false;
            this.dgvPhienCa.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhienCa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhienCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhienCa.Location = new System.Drawing.Point(13, 142);
            this.dgvPhienCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvPhienCa.MultiSelect = false;
            this.dgvPhienCa.Name = "dgvPhienCa";
            this.dgvPhienCa.ReadOnly = true;
            this.dgvPhienCa.RowHeadersVisible = false;
            this.dgvPhienCa.RowHeadersWidth = 51;
            this.dgvPhienCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhienCa.Size = new System.Drawing.Size(1059, 312);
            this.dgvPhienCa.TabIndex = 1;
            // 
            // pnlTopPhienCa
            // 
            this.pnlTopPhienCa.BackColor = System.Drawing.Color.White;
            this.pnlTopPhienCa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTopPhienCa.Controls.Add(this.btnLamMoi);
            this.pnlTopPhienCa.Controls.Add(this.btnDongCa);
            this.pnlTopPhienCa.Controls.Add(this.btnMoCa);
            this.pnlTopPhienCa.Controls.Add(this.cboLoaiCa);
            this.pnlTopPhienCa.Controls.Add(this.lblChonLoaiCa);
            this.pnlTopPhienCa.Controls.Add(this.lblTrangThaiCa);
            this.pnlTopPhienCa.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopPhienCa.Location = new System.Drawing.Point(13, 12);
            this.pnlTopPhienCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTopPhienCa.Name = "pnlTopPhienCa";
            this.pnlTopPhienCa.Size = new System.Drawing.Size(1059, 130);
            this.pnlTopPhienCa.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(52)))), ((int)(((byte)(46)))));
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(888, 62);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(140, 42);
            this.btnLamMoi.TabIndex = 5;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnDongCa
            // 
            this.btnDongCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnDongCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDongCa.FlatAppearance.BorderSize = 0;
            this.btnDongCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDongCa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnDongCa.ForeColor = System.Drawing.Color.White;
            this.btnDongCa.Location = new System.Drawing.Point(677, 62);
            this.btnDongCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDongCa.Name = "btnDongCa";
            this.btnDongCa.Size = new System.Drawing.Size(193, 42);
            this.btnDongCa.TabIndex = 4;
            this.btnDongCa.Text = "Đóng ca hiện tại";
            this.btnDongCa.UseVisualStyleBackColor = false;
            this.btnDongCa.Click += new System.EventHandler(this.btnDongCa_Click);
            // 
            // btnMoCa
            // 
            this.btnMoCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnMoCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoCa.FlatAppearance.BorderSize = 0;
            this.btnMoCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoCa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnMoCa.ForeColor = System.Drawing.Color.White;
            this.btnMoCa.Location = new System.Drawing.Point(467, 62);
            this.btnMoCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMoCa.Name = "btnMoCa";
            this.btnMoCa.Size = new System.Drawing.Size(193, 42);
            this.btnMoCa.TabIndex = 3;
            this.btnMoCa.Text = "Mở ca làm việc";
            this.btnMoCa.UseVisualStyleBackColor = false;
            this.btnMoCa.Click += new System.EventHandler(this.btnMoCa_Click);
            // 
            // cboLoaiCa
            // 
            this.cboLoaiCa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiCa.FormattingEnabled = true;
            this.cboLoaiCa.Location = new System.Drawing.Point(149, 66);
            this.cboLoaiCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboLoaiCa.Name = "cboLoaiCa";
            this.cboLoaiCa.Size = new System.Drawing.Size(292, 29);
            this.cboLoaiCa.TabIndex = 2;
            // 
            // lblChonLoaiCa
            // 
            this.lblChonLoaiCa.AutoSize = true;
            this.lblChonLoaiCa.Location = new System.Drawing.Point(24, 71);
            this.lblChonLoaiCa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChonLoaiCa.Name = "lblChonLoaiCa";
            this.lblChonLoaiCa.Size = new System.Drawing.Size(109, 23);
            this.lblChonLoaiCa.TabIndex = 1;
            this.lblChonLoaiCa.Text = "Chọn loại ca:";
            // 
            // lblTrangThaiCa
            // 
            this.lblTrangThaiCa.AutoSize = true;
            this.lblTrangThaiCa.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTrangThaiCa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblTrangThaiCa.Location = new System.Drawing.Point(24, 20);
            this.lblTrangThaiCa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrangThaiCa.Name = "lblTrangThaiCa";
            this.lblTrangThaiCa.Size = new System.Drawing.Size(265, 25);
            this.lblTrangThaiCa.TabIndex = 0;
            this.lblTrangThaiCa.Text = "Đang tải trạng thái phiên ca...";
            // 
            // tabLoaiCa
            // 
            this.tabLoaiCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.tabLoaiCa.Controls.Add(this.dgvLoaiCa);
            this.tabLoaiCa.Controls.Add(this.pnlRightLoaiCa);
            this.tabLoaiCa.Location = new System.Drawing.Point(4, 30);
            this.tabLoaiCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabLoaiCa.Name = "tabLoaiCa";
            this.tabLoaiCa.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.tabLoaiCa.Size = new System.Drawing.Size(1085, 466);
            this.tabLoaiCa.TabIndex = 1;
            this.tabLoaiCa.Text = "Danh mục Loại ca (Admin)";
            // 
            // dgvLoaiCa
            // 
            this.dgvLoaiCa.AllowUserToAddRows = false;
            this.dgvLoaiCa.AllowUserToDeleteRows = false;
            this.dgvLoaiCa.BackgroundColor = System.Drawing.Color.White;
            this.dgvLoaiCa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoaiCa.Location = new System.Drawing.Point(13, 12);
            this.dgvLoaiCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvLoaiCa.MultiSelect = false;
            this.dgvLoaiCa.Name = "dgvLoaiCa";
            this.dgvLoaiCa.ReadOnly = true;
            this.dgvLoaiCa.RowHeadersVisible = false;
            this.dgvLoaiCa.RowHeadersWidth = 51;
            this.dgvLoaiCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoaiCa.Size = new System.Drawing.Size(606, 442);
            this.dgvLoaiCa.TabIndex = 0;
            this.dgvLoaiCa.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoaiCa_CellClick);
            // 
            // pnlRightLoaiCa
            // 
            this.pnlRightLoaiCa.BackColor = System.Drawing.Color.White;
            this.pnlRightLoaiCa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightLoaiCa.Controls.Add(this.btnLuuCa);
            this.pnlRightLoaiCa.Controls.Add(this.btnNhapMoiCa);
            this.pnlRightLoaiCa.Controls.Add(this.dtpGioKetThuc);
            this.pnlRightLoaiCa.Controls.Add(this.lblGioKetThuc);
            this.pnlRightLoaiCa.Controls.Add(this.dtpGioBatDau);
            this.pnlRightLoaiCa.Controls.Add(this.lblGioBatDau);
            this.pnlRightLoaiCa.Controls.Add(this.txtTenCa);
            this.pnlRightLoaiCa.Controls.Add(this.lblTenCa);
            this.pnlRightLoaiCa.Controls.Add(this.txtMaCa);
            this.pnlRightLoaiCa.Controls.Add(this.lblMaCa);
            this.pnlRightLoaiCa.Controls.Add(this.lblTieuDeLoaiCa);
            this.pnlRightLoaiCa.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRightLoaiCa.Location = new System.Drawing.Point(619, 12);
            this.pnlRightLoaiCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRightLoaiCa.Name = "pnlRightLoaiCa";
            this.pnlRightLoaiCa.Size = new System.Drawing.Size(453, 442);
            this.pnlRightLoaiCa.TabIndex = 1;
            // 
            // btnLuuCa
            // 
            this.btnLuuCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnLuuCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuCa.FlatAppearance.BorderSize = 0;
            this.btnLuuCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuCa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLuuCa.ForeColor = System.Drawing.Color.White;
            this.btnLuuCa.Location = new System.Drawing.Point(184, 300);
            this.btnLuuCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLuuCa.Name = "btnLuuCa";
            this.btnLuuCa.Size = new System.Drawing.Size(180, 44);
            this.btnLuuCa.TabIndex = 10;
            this.btnLuuCa.Text = "Lưu loại ca";
            this.btnLuuCa.UseVisualStyleBackColor = false;
            this.btnLuuCa.Click += new System.EventHandler(this.btnLuuCa_Click);
            // 
            // btnNhapMoiCa
            // 
            this.btnNhapMoiCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnNhapMoiCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhapMoiCa.FlatAppearance.BorderSize = 0;
            this.btnNhapMoiCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapMoiCa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNhapMoiCa.ForeColor = System.Drawing.Color.White;
            this.btnNhapMoiCa.Location = new System.Drawing.Point(29, 300);
            this.btnNhapMoiCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNhapMoiCa.Name = "btnNhapMoiCa";
            this.btnNhapMoiCa.Size = new System.Drawing.Size(140, 44);
            this.btnNhapMoiCa.TabIndex = 9;
            this.btnNhapMoiCa.Text = "Nhập mới";
            this.btnNhapMoiCa.UseVisualStyleBackColor = false;
            this.btnNhapMoiCa.Click += new System.EventHandler(this.btnNhapMoiCa_Click);
            // 
            // dtpGioKetThuc
            // 
            this.dtpGioKetThuc.CustomFormat = "hh:mm:ss tt";
            this.dtpGioKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpGioKetThuc.Location = new System.Drawing.Point(163, 233);
            this.dtpGioKetThuc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpGioKetThuc.Name = "dtpGioKetThuc";
            this.dtpGioKetThuc.ShowUpDown = true;
            this.dtpGioKetThuc.Size = new System.Drawing.Size(165, 29);
            this.dtpGioKetThuc.TabIndex = 8;
            // 
            // lblGioKetThuc
            // 
            this.lblGioKetThuc.AutoSize = true;
            this.lblGioKetThuc.Location = new System.Drawing.Point(29, 236);
            this.lblGioKetThuc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGioKetThuc.Name = "lblGioKetThuc";
            this.lblGioKetThuc.Size = new System.Drawing.Size(107, 23);
            this.lblGioKetThuc.TabIndex = 7;
            this.lblGioKetThuc.Text = "Giờ kết thúc:";
            // 
            // dtpGioBatDau
            // 
            this.dtpGioBatDau.CustomFormat = "hh:mm:ss tt";
            this.dtpGioBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpGioBatDau.Location = new System.Drawing.Point(163, 181);
            this.dtpGioBatDau.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpGioBatDau.Name = "dtpGioBatDau";
            this.dtpGioBatDau.ShowUpDown = true;
            this.dtpGioBatDau.Size = new System.Drawing.Size(165, 29);
            this.dtpGioBatDau.TabIndex = 6;
            // 
            // lblGioBatDau
            // 
            this.lblGioBatDau.AutoSize = true;
            this.lblGioBatDau.Location = new System.Drawing.Point(29, 185);
            this.lblGioBatDau.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGioBatDau.Name = "lblGioBatDau";
            this.lblGioBatDau.Size = new System.Drawing.Size(104, 23);
            this.lblGioBatDau.TabIndex = 5;
            this.lblGioBatDau.Text = "Giờ bắt đầu:";
            // 
            // txtTenCa
            // 
            this.txtTenCa.Location = new System.Drawing.Point(163, 129);
            this.txtTenCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTenCa.MaxLength = 50;
            this.txtTenCa.Name = "txtTenCa";
            this.txtTenCa.Size = new System.Drawing.Size(255, 29);
            this.txtTenCa.TabIndex = 4;
            // 
            // lblTenCa
            // 
            this.lblTenCa.AutoSize = true;
            this.lblTenCa.Location = new System.Drawing.Point(29, 133);
            this.lblTenCa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenCa.Name = "lblTenCa";
            this.lblTenCa.Size = new System.Drawing.Size(74, 23);
            this.lblTenCa.TabIndex = 3;
            this.lblTenCa.Text = "Tên ca *:";
            // 
            // txtMaCa
            // 
            this.txtMaCa.Location = new System.Drawing.Point(163, 78);
            this.txtMaCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMaCa.MaxLength = 20;
            this.txtMaCa.Name = "txtMaCa";
            this.txtMaCa.Size = new System.Drawing.Size(255, 29);
            this.txtMaCa.TabIndex = 2;
            // 
            // lblMaCa
            // 
            this.lblMaCa.AutoSize = true;
            this.lblMaCa.Location = new System.Drawing.Point(29, 81);
            this.lblMaCa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaCa.Name = "lblMaCa";
            this.lblMaCa.Size = new System.Drawing.Size(72, 23);
            this.lblMaCa.TabIndex = 1;
            this.lblMaCa.Text = "Mã ca *:";
            // 
            // lblTieuDeLoaiCa
            // 
            this.lblTieuDeLoaiCa.AutoSize = true;
            this.lblTieuDeLoaiCa.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeLoaiCa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.lblTieuDeLoaiCa.Location = new System.Drawing.Point(29, 27);
            this.lblTieuDeLoaiCa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDeLoaiCa.Name = "lblTieuDeLoaiCa";
            this.lblTieuDeLoaiCa.Size = new System.Drawing.Size(185, 25);
            this.lblTieuDeLoaiCa.TabIndex = 0;
            this.lblTieuDeLoaiCa.Text = "CẤU HÌNH LOẠI CA";
            // 
            // QuanLyCa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.tabCaLamViec);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "QuanLyCa";
            this.Padding = new System.Windows.Forms.Padding(16, 15, 16, 15);
            this.Size = new System.Drawing.Size(1125, 530);
            this.Load += new System.EventHandler(this.QuanLyCa_Load);
            this.tabCaLamViec.ResumeLayout(false);
            this.tabPhienCa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhienCa)).EndInit();
            this.pnlTopPhienCa.ResumeLayout(false);
            this.pnlTopPhienCa.PerformLayout();
            this.tabLoaiCa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiCa)).EndInit();
            this.pnlRightLoaiCa.ResumeLayout(false);
            this.pnlRightLoaiCa.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}