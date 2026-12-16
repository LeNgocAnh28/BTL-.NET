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

        // TAB 1: QUẢN LÝ PHIÊN CA
        private Panel pnlTopPhienCa;
        private Label lblTrangThaiCaMo;
        private Label lblChonLoaiCa;
        private ComboBox cboLoaiCa;
        private Button btnMoCa;
        private Button btnDongCa;
        private Button btnLamMoiPhienCa;
        private DataGridView dgvPhienCa;

        // TAB 2: DANH MỤC LOẠI CA (ADMIN)
        private Panel pnlLeftLoaiCa;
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
        private Button btnNhapMoiLoaiCa;
        private Button btnLuuLoaiCa;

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
            this.btnLamMoiPhienCa = new System.Windows.Forms.Button();
            this.btnDongCa = new System.Windows.Forms.Button();
            this.btnMoCa = new System.Windows.Forms.Button();
            this.cboLoaiCa = new System.Windows.Forms.ComboBox();
            this.lblChonLoaiCa = new System.Windows.Forms.Label();
            this.lblTrangThaiCaMo = new System.Windows.Forms.Label();
            this.tabLoaiCa = new System.Windows.Forms.TabPage();
            this.pnlLeftLoaiCa = new System.Windows.Forms.Panel();
            this.dgvLoaiCa = new System.Windows.Forms.DataGridView();
            this.pnlRightLoaiCa = new System.Windows.Forms.Panel();
            this.btnLuuLoaiCa = new System.Windows.Forms.Button();
            this.btnNhapMoiLoaiCa = new System.Windows.Forms.Button();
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
            this.pnlLeftLoaiCa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiCa)).BeginInit();
            this.pnlRightLoaiCa.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabCaLamViec
            // 
            this.tabCaLamViec.Controls.Add(this.tabPhienCa);
            this.tabCaLamViec.Controls.Add(this.tabLoaiCa);
            this.tabCaLamViec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCaLamViec.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.tabCaLamViec.Location = new System.Drawing.Point(16, 15);
            this.tabCaLamViec.Margin = new System.Windows.Forms.Padding(4);
            this.tabCaLamViec.Name = "tabCaLamViec";
            this.tabCaLamViec.SelectedIndex = 0;
            this.tabCaLamViec.Size = new System.Drawing.Size(1368, 770);
            this.tabCaLamViec.TabIndex = 0;
            // 
            // tabPhienCa
            // 
            this.tabPhienCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.tabPhienCa.Controls.Add(this.dgvPhienCa);
            this.tabPhienCa.Controls.Add(this.pnlTopPhienCa);
            this.tabPhienCa.Location = new System.Drawing.Point(4, 30);
            this.tabPhienCa.Margin = new System.Windows.Forms.Padding(4);
            this.tabPhienCa.Name = "tabPhienCa";
            this.tabPhienCa.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.tabPhienCa.Size = new System.Drawing.Size(1360, 736);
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
            this.dgvPhienCa.Location = new System.Drawing.Point(13, 125);
            this.dgvPhienCa.Margin = new System.Windows.Forms.Padding(4);
            this.dgvPhienCa.MultiSelect = false;
            this.dgvPhienCa.Name = "dgvPhienCa";
            this.dgvPhienCa.ReadOnly = true;
            this.dgvPhienCa.RowHeadersVisible = false;
            this.dgvPhienCa.RowHeadersWidth = 51;
            this.dgvPhienCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhienCa.Size = new System.Drawing.Size(1334, 599);
            this.dgvPhienCa.TabIndex = 0;
            this.dgvPhienCa.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhienCa_CellClick);
            //   this.dgvPhienCa.Click += new System.EventHandler(this.dgvPhienCa_Click);
            // 
            // pnlTopPhienCa
            // 
            this.pnlTopPhienCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.pnlTopPhienCa.Controls.Add(this.btnLamMoiPhienCa);
            this.pnlTopPhienCa.Controls.Add(this.btnDongCa);
            this.pnlTopPhienCa.Controls.Add(this.btnMoCa);
            this.pnlTopPhienCa.Controls.Add(this.cboLoaiCa);
            this.pnlTopPhienCa.Controls.Add(this.lblChonLoaiCa);
            this.pnlTopPhienCa.Controls.Add(this.lblTrangThaiCaMo);
            this.pnlTopPhienCa.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopPhienCa.Location = new System.Drawing.Point(13, 12);
            this.pnlTopPhienCa.Margin = new System.Windows.Forms.Padding(4);
            this.pnlTopPhienCa.Name = "pnlTopPhienCa";
            this.pnlTopPhienCa.Size = new System.Drawing.Size(1334, 113);
            this.pnlTopPhienCa.TabIndex = 1;
            // 
            // btnLamMoiPhienCa
            // 
            this.btnLamMoiPhienCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.btnLamMoiPhienCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoiPhienCa.FlatAppearance.BorderSize = 0;
            this.btnLamMoiPhienCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoiPhienCa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLamMoiPhienCa.ForeColor = System.Drawing.Color.White;
            this.btnLamMoiPhienCa.Location = new System.Drawing.Point(844, 54);
            this.btnLamMoiPhienCa.Margin = new System.Windows.Forms.Padding(4);
            this.btnLamMoiPhienCa.Name = "btnLamMoiPhienCa";
            this.btnLamMoiPhienCa.Size = new System.Drawing.Size(140, 43);
            this.btnLamMoiPhienCa.TabIndex = 0;
            this.btnLamMoiPhienCa.Text = "Làm mới";
            this.btnLamMoiPhienCa.UseVisualStyleBackColor = false;
            this.btnLamMoiPhienCa.Click += new System.EventHandler(this.btnLamMoiPhienCa_Click);
            // 
            // btnDongCa
            // 
            this.btnDongCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnDongCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDongCa.FlatAppearance.BorderSize = 0;
            this.btnDongCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDongCa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDongCa.ForeColor = System.Drawing.Color.White;
            this.btnDongCa.Location = new System.Drawing.Point(637, 54);
            this.btnDongCa.Margin = new System.Windows.Forms.Padding(4);
            this.btnDongCa.Name = "btnDongCa";
            this.btnDongCa.Size = new System.Drawing.Size(193, 43);
            this.btnDongCa.TabIndex = 1;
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
            this.btnMoCa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMoCa.ForeColor = System.Drawing.Color.White;
            this.btnMoCa.Location = new System.Drawing.Point(437, 54);
            this.btnMoCa.Margin = new System.Windows.Forms.Padding(4);
            this.btnMoCa.Name = "btnMoCa";
            this.btnMoCa.Size = new System.Drawing.Size(187, 43);
            this.btnMoCa.TabIndex = 2;
            this.btnMoCa.Text = "Mở ca làm việc";
            this.btnMoCa.UseVisualStyleBackColor = false;
            this.btnMoCa.Click += new System.EventHandler(this.btnMoCa_Click);
            // 
            // cboLoaiCa
            // 
            this.cboLoaiCa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiCa.Location = new System.Drawing.Point(131, 60);
            this.cboLoaiCa.Margin = new System.Windows.Forms.Padding(4);
            this.cboLoaiCa.Name = "cboLoaiCa";
            this.cboLoaiCa.Size = new System.Drawing.Size(285, 29);
            this.cboLoaiCa.TabIndex = 3;
            //            this.cboLoaiCa.SelectedIndexChanged += new System.EventHandler(this.cboLoaiCa_SelectedIndexChanged);
            // 
            // lblChonLoaiCa
            // 
            this.lblChonLoaiCa.AutoSize = true;
            this.lblChonLoaiCa.Location = new System.Drawing.Point(5, 64);
            this.lblChonLoaiCa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChonLoaiCa.Name = "lblChonLoaiCa";
            this.lblChonLoaiCa.Size = new System.Drawing.Size(109, 23);
            this.lblChonLoaiCa.TabIndex = 4;
            this.lblChonLoaiCa.Text = "Chọn loại ca:";
            // 
            // lblTrangThaiCaMo
            // 
            this.lblTrangThaiCaMo.AutoSize = true;
            this.lblTrangThaiCaMo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTrangThaiCaMo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblTrangThaiCaMo.Location = new System.Drawing.Point(5, 12);
            this.lblTrangThaiCaMo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTrangThaiCaMo.Name = "lblTrangThaiCaMo";
            this.lblTrangThaiCaMo.Size = new System.Drawing.Size(275, 25);
            this.lblTrangThaiCaMo.TabIndex = 5;
            this.lblTrangThaiCaMo.Text = "Chưa có phiên ca nào đang mở";
            // 
            // tabLoaiCa
            // 
            this.tabLoaiCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.tabLoaiCa.Controls.Add(this.pnlLeftLoaiCa);
            this.tabLoaiCa.Controls.Add(this.pnlRightLoaiCa);
            this.tabLoaiCa.Location = new System.Drawing.Point(4, 30);
            this.tabLoaiCa.Margin = new System.Windows.Forms.Padding(4);
            this.tabLoaiCa.Name = "tabLoaiCa";
            this.tabLoaiCa.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.tabLoaiCa.Size = new System.Drawing.Size(1360, 736);
            this.tabLoaiCa.TabIndex = 1;
            this.tabLoaiCa.Text = "Danh mục Loại ca (Admin)";
            // 
            // pnlLeftLoaiCa
            // 
            this.pnlLeftLoaiCa.Controls.Add(this.dgvLoaiCa);
            this.pnlLeftLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftLoaiCa.Location = new System.Drawing.Point(13, 12);
            this.pnlLeftLoaiCa.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLeftLoaiCa.Name = "pnlLeftLoaiCa";
            this.pnlLeftLoaiCa.Padding = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.pnlLeftLoaiCa.Size = new System.Drawing.Size(881, 712);
            this.pnlLeftLoaiCa.TabIndex = 0;
            // 
            // dgvLoaiCa
            // 
            this.dgvLoaiCa.AllowUserToAddRows = false;
            this.dgvLoaiCa.AllowUserToDeleteRows = false;
            this.dgvLoaiCa.BackgroundColor = System.Drawing.Color.White;
            this.dgvLoaiCa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoaiCa.Location = new System.Drawing.Point(0, 0);
            this.dgvLoaiCa.Margin = new System.Windows.Forms.Padding(4);
            this.dgvLoaiCa.MultiSelect = false;
            this.dgvLoaiCa.Name = "dgvLoaiCa";
            this.dgvLoaiCa.ReadOnly = true;
            this.dgvLoaiCa.RowHeadersVisible = false;
            this.dgvLoaiCa.RowHeadersWidth = 51;
            this.dgvLoaiCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoaiCa.Size = new System.Drawing.Size(865, 712);
            this.dgvLoaiCa.TabIndex = 0;
            this.dgvLoaiCa.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoaiCa_CellClick);
            // 
            // pnlRightLoaiCa
            // 
            this.pnlRightLoaiCa.BackColor = System.Drawing.Color.White;
            this.pnlRightLoaiCa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightLoaiCa.Controls.Add(this.btnLuuLoaiCa);
            this.pnlRightLoaiCa.Controls.Add(this.btnNhapMoiLoaiCa);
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
            this.pnlRightLoaiCa.Location = new System.Drawing.Point(894, 12);
            this.pnlRightLoaiCa.Margin = new System.Windows.Forms.Padding(4);
            this.pnlRightLoaiCa.Name = "pnlRightLoaiCa";
            this.pnlRightLoaiCa.Size = new System.Drawing.Size(453, 712);
            this.pnlRightLoaiCa.TabIndex = 1;
            // 
            // btnLuuLoaiCa
            // 
            this.btnLuuLoaiCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnLuuLoaiCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuLoaiCa.FlatAppearance.BorderSize = 0;
            this.btnLuuLoaiCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuLoaiCa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLuuLoaiCa.ForeColor = System.Drawing.Color.White;
            this.btnLuuLoaiCa.Location = new System.Drawing.Point(176, 293);
            this.btnLuuLoaiCa.Margin = new System.Windows.Forms.Padding(4);
            this.btnLuuLoaiCa.Name = "btnLuuLoaiCa";
            this.btnLuuLoaiCa.Size = new System.Drawing.Size(180, 44);
            this.btnLuuLoaiCa.TabIndex = 0;
            this.btnLuuLoaiCa.Text = "Lưu loại ca";
            this.btnLuuLoaiCa.UseVisualStyleBackColor = false;
            this.btnLuuLoaiCa.Click += new System.EventHandler(this.btnLuuLoaiCa_Click);
            // 
            // btnNhapMoiLoaiCa
            // 
            this.btnNhapMoiLoaiCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.btnNhapMoiLoaiCa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhapMoiLoaiCa.FlatAppearance.BorderSize = 0;
            this.btnNhapMoiLoaiCa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhapMoiLoaiCa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNhapMoiLoaiCa.ForeColor = System.Drawing.Color.White;
            this.btnNhapMoiLoaiCa.Location = new System.Drawing.Point(29, 293);
            this.btnNhapMoiLoaiCa.Margin = new System.Windows.Forms.Padding(4);
            this.btnNhapMoiLoaiCa.Name = "btnNhapMoiLoaiCa";
            this.btnNhapMoiLoaiCa.Size = new System.Drawing.Size(133, 44);
            this.btnNhapMoiLoaiCa.TabIndex = 1;
            this.btnNhapMoiLoaiCa.Text = "Nhập mới";
            this.btnNhapMoiLoaiCa.UseVisualStyleBackColor = false;
            this.btnNhapMoiLoaiCa.Click += new System.EventHandler(this.btnNhapMoiLoaiCa_Click);
            // 
            // dtpGioKetThuc
            // 
            this.dtpGioKetThuc.CustomFormat = "h:mm:ss tt";
            this.dtpGioKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpGioKetThuc.Location = new System.Drawing.Point(167, 225);
            this.dtpGioKetThuc.Margin = new System.Windows.Forms.Padding(4);
            this.dtpGioKetThuc.Name = "dtpGioKetThuc";
            this.dtpGioKetThuc.ShowUpDown = true;
            this.dtpGioKetThuc.Size = new System.Drawing.Size(165, 29);
            this.dtpGioKetThuc.TabIndex = 2;
            // this.dtpGioKetThuc.ValueChanged += new System.EventHandler(this.dtpGioKetThuc_ValueChanged);
            // 
            // lblGioKetThuc
            // 
            this.lblGioKetThuc.AutoSize = true;
            this.lblGioKetThuc.Location = new System.Drawing.Point(29, 229);
            this.lblGioKetThuc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGioKetThuc.Name = "lblGioKetThuc";
            this.lblGioKetThuc.Size = new System.Drawing.Size(107, 23);
            this.lblGioKetThuc.TabIndex = 3;
            this.lblGioKetThuc.Text = "Giờ kết thúc:";
            // 
            // dtpGioBatDau
            // 
            this.dtpGioBatDau.CustomFormat = "h:mm:ss tt";
            this.dtpGioBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpGioBatDau.Location = new System.Drawing.Point(167, 176);
            this.dtpGioBatDau.Margin = new System.Windows.Forms.Padding(4);
            this.dtpGioBatDau.Name = "dtpGioBatDau";
            this.dtpGioBatDau.ShowUpDown = true;
            this.dtpGioBatDau.Size = new System.Drawing.Size(165, 29);
            this.dtpGioBatDau.TabIndex = 4;
            // 
            // lblGioBatDau
            // 
            this.lblGioBatDau.AutoSize = true;
            this.lblGioBatDau.Location = new System.Drawing.Point(29, 180);
            this.lblGioBatDau.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGioBatDau.Name = "lblGioBatDau";
            this.lblGioBatDau.Size = new System.Drawing.Size(104, 23);
            this.lblGioBatDau.TabIndex = 5;
            this.lblGioBatDau.Text = "Giờ bắt đầu:";
            // 
            // txtTenCa
            // 
            this.txtTenCa.Location = new System.Drawing.Point(167, 127);
            this.txtTenCa.Margin = new System.Windows.Forms.Padding(4);
            this.txtTenCa.MaxLength = 50;
            this.txtTenCa.Name = "txtTenCa";
            this.txtTenCa.Size = new System.Drawing.Size(245, 29);
            this.txtTenCa.TabIndex = 6;
            // 
            // lblTenCa
            // 
            this.lblTenCa.AutoSize = true;
            this.lblTenCa.Location = new System.Drawing.Point(29, 130);
            this.lblTenCa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTenCa.Name = "lblTenCa";
            this.lblTenCa.Size = new System.Drawing.Size(74, 23);
            this.lblTenCa.TabIndex = 7;
            this.lblTenCa.Text = "Tên ca *:";
            // 
            // txtMaCa
            // 
            this.txtMaCa.Location = new System.Drawing.Point(167, 78);
            this.txtMaCa.Margin = new System.Windows.Forms.Padding(4);
            this.txtMaCa.MaxLength = 20;
            this.txtMaCa.Name = "txtMaCa";
            this.txtMaCa.Size = new System.Drawing.Size(245, 29);
            this.txtMaCa.TabIndex = 8;
            // 
            // lblMaCa
            // 
            this.lblMaCa.AutoSize = true;
            this.lblMaCa.Location = new System.Drawing.Point(29, 81);
            this.lblMaCa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaCa.Name = "lblMaCa";
            this.lblMaCa.Size = new System.Drawing.Size(72, 23);
            this.lblMaCa.TabIndex = 9;
            this.lblMaCa.Text = "Mã ca:";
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
            this.lblTieuDeLoaiCa.TabIndex = 10;
            this.lblTieuDeLoaiCa.Text = "CẤU HÌNH LOẠI CA";
            // 
            // QuanLyCa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.tabCaLamViec);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "QuanLyCa";
            this.Padding = new System.Windows.Forms.Padding(16, 15, 16, 15);
            this.Size = new System.Drawing.Size(1400, 800);
            this.Load += new System.EventHandler(this.QuanLyCa_Load);
            this.tabCaLamViec.ResumeLayout(false);
            this.tabPhienCa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhienCa)).EndInit();
            this.pnlTopPhienCa.ResumeLayout(false);
            this.pnlTopPhienCa.PerformLayout();
            this.tabLoaiCa.ResumeLayout(false);
            this.pnlLeftLoaiCa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiCa)).EndInit();
            this.pnlRightLoaiCa.ResumeLayout(false);
            this.pnlRightLoaiCa.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
