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
        private TableLayoutPanel tlpPhienCa;
        private Panel pnlTopPhienCa;
        private TableLayoutPanel tlpTopPhienCa;
        private Label lblTrangThaiCaMo;
        private Label lblChonLoaiCa;
        private ComboBox cboLoaiCa;
        private Button btnMoCa;
        private Button btnDongCa;
        private Button btnLamMoiPhienCa;
        private Panel pnlBangPhienCa;
        private Label lblTieuDePhienCa;
        private DataGridView dgvPhienCa;

        // TAB 2: DANH MỤC LOẠI CA (ADMIN)
        private TableLayoutPanel tlpLoaiCa;
        private Panel pnlLeftLoaiCa;
        private Label lblTieuDeBangLoaiCa;
        private DataGridView dgvLoaiCa;
        private Panel pnlRightLoaiCa;
        private TableLayoutPanel tlpFormLoaiCa;
        private Label lblTieuDeLoaiCa;
        private Label lblMaCa;
        private TextBox txtMaCa;
        private Label lblTenCa;
        private TextBox txtTenCa;
        private Label lblGioBatDau;
        private DateTimePicker dtpGioBatDau;
        private Label lblGioKetThuc;
        private DateTimePicker dtpGioKetThuc;
        private TableLayoutPanel tlpNutLoaiCa;
        private Button btnNhapMoiLoaiCa;
        private Button btnLuuLoaiCa;
        private Button btnXoaLoaiCa;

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
            this.tlpPhienCa = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTopPhienCa = new System.Windows.Forms.Panel();
            this.tlpTopPhienCa = new System.Windows.Forms.TableLayoutPanel();
            this.lblTrangThaiCaMo = new System.Windows.Forms.Label();
            this.lblChonLoaiCa = new System.Windows.Forms.Label();
            this.cboLoaiCa = new System.Windows.Forms.ComboBox();
            this.btnMoCa = new System.Windows.Forms.Button();
            this.btnDongCa = new System.Windows.Forms.Button();
            this.btnLamMoiPhienCa = new System.Windows.Forms.Button();
            this.pnlBangPhienCa = new System.Windows.Forms.Panel();
            this.dgvPhienCa = new System.Windows.Forms.DataGridView();
            this.lblTieuDePhienCa = new System.Windows.Forms.Label();
            this.tabLoaiCa = new System.Windows.Forms.TabPage();
            this.tlpLoaiCa = new System.Windows.Forms.TableLayoutPanel();
            this.pnlLeftLoaiCa = new System.Windows.Forms.Panel();
            this.dgvLoaiCa = new System.Windows.Forms.DataGridView();
            this.lblTieuDeBangLoaiCa = new System.Windows.Forms.Label();
            this.pnlRightLoaiCa = new System.Windows.Forms.Panel();
            this.tlpFormLoaiCa = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDeLoaiCa = new System.Windows.Forms.Label();
            this.lblMaCa = new System.Windows.Forms.Label();
            this.txtMaCa = new System.Windows.Forms.TextBox();
            this.lblTenCa = new System.Windows.Forms.Label();
            this.txtTenCa = new System.Windows.Forms.TextBox();
            this.lblGioBatDau = new System.Windows.Forms.Label();
            this.dtpGioBatDau = new System.Windows.Forms.DateTimePicker();
            this.lblGioKetThuc = new System.Windows.Forms.Label();
            this.dtpGioKetThuc = new System.Windows.Forms.DateTimePicker();
            this.tlpNutLoaiCa = new System.Windows.Forms.TableLayoutPanel();
            this.btnNhapMoiLoaiCa = new System.Windows.Forms.Button();
            this.btnLuuLoaiCa = new System.Windows.Forms.Button();
            this.btnXoaLoaiCa = new System.Windows.Forms.Button();
            this.tabCaLamViec.SuspendLayout();
            this.tabPhienCa.SuspendLayout();
            this.tlpPhienCa.SuspendLayout();
            this.pnlTopPhienCa.SuspendLayout();
            this.tlpTopPhienCa.SuspendLayout();
            this.pnlBangPhienCa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhienCa)).BeginInit();
            this.tabLoaiCa.SuspendLayout();
            this.tlpLoaiCa.SuspendLayout();
            this.pnlLeftLoaiCa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiCa)).BeginInit();
            this.pnlRightLoaiCa.SuspendLayout();
            this.tlpFormLoaiCa.SuspendLayout();
            this.tlpNutLoaiCa.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabCaLamViec
            // 
            this.tabCaLamViec.Controls.Add(this.tabPhienCa);
            this.tabCaLamViec.Controls.Add(this.tabLoaiCa);
            this.tabCaLamViec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCaLamViec.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabCaLamViec.ItemSize = new System.Drawing.Size(220, 34);
            this.tabCaLamViec.Location = new System.Drawing.Point(0, 0);
            this.tabCaLamViec.Name = "tabCaLamViec";
            this.tabCaLamViec.Padding = new System.Drawing.Point(8, 5);
            this.tabCaLamViec.SelectedIndex = 0;
            this.tabCaLamViec.Size = new System.Drawing.Size(900, 510);
            this.tabCaLamViec.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabCaLamViec.TabIndex = 0;
            // 
            // tabPhienCa
            // 
            this.tabPhienCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.tabPhienCa.Controls.Add(this.tlpPhienCa);
            this.tabPhienCa.Location = new System.Drawing.Point(4, 38);
            this.tabPhienCa.Name = "tabPhienCa";
            this.tabPhienCa.Padding = new System.Windows.Forms.Padding(8);
            this.tabPhienCa.Size = new System.Drawing.Size(892, 468);
            this.tabPhienCa.TabIndex = 0;
            this.tabPhienCa.Text = "Quản lý Phiên ca (Mở / Đóng ca)";
            // 
            // tlpPhienCa
            // 
            this.tlpPhienCa.ColumnCount = 1;
            this.tlpPhienCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPhienCa.Controls.Add(this.pnlTopPhienCa, 0, 0);
            this.tlpPhienCa.Controls.Add(this.pnlBangPhienCa, 0, 1);
            this.tlpPhienCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPhienCa.Location = new System.Drawing.Point(8, 8);
            this.tlpPhienCa.Name = "tlpPhienCa";
            this.tlpPhienCa.RowCount = 2;
            this.tlpPhienCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpPhienCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPhienCa.Size = new System.Drawing.Size(876, 452);
            this.tlpPhienCa.TabIndex = 0;
            // 
            // pnlTopPhienCa
            // 
            this.pnlTopPhienCa.BackColor = System.Drawing.Color.White;
            this.pnlTopPhienCa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTopPhienCa.Controls.Add(this.tlpTopPhienCa);
            this.pnlTopPhienCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTopPhienCa.Location = new System.Drawing.Point(3, 3);
            this.pnlTopPhienCa.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.pnlTopPhienCa.Name = "pnlTopPhienCa";
            this.pnlTopPhienCa.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlTopPhienCa.Size = new System.Drawing.Size(870, 87);
            this.pnlTopPhienCa.TabIndex = 0;
            // 
            // tlpTopPhienCa
            // 
            this.tlpTopPhienCa.ColumnCount = 5;
            this.tlpTopPhienCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpTopPhienCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTopPhienCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this.tlpTopPhienCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpTopPhienCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpTopPhienCa.Controls.Add(this.lblTrangThaiCaMo, 0, 0);
            this.tlpTopPhienCa.Controls.Add(this.lblChonLoaiCa, 0, 1);
            this.tlpTopPhienCa.Controls.Add(this.cboLoaiCa, 1, 1);
            this.tlpTopPhienCa.Controls.Add(this.btnMoCa, 2, 1);
            this.tlpTopPhienCa.Controls.Add(this.btnDongCa, 3, 1);
            this.tlpTopPhienCa.Controls.Add(this.btnLamMoiPhienCa, 4, 1);
            this.tlpTopPhienCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTopPhienCa.Location = new System.Drawing.Point(10, 8);
            this.tlpTopPhienCa.Name = "tlpTopPhienCa";
            this.tlpTopPhienCa.RowCount = 2;
            this.tlpTopPhienCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpTopPhienCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTopPhienCa.Size = new System.Drawing.Size(848, 69);
            this.tlpTopPhienCa.TabIndex = 0;
            // 
            // lblTrangThaiCaMo
            // 
            this.lblTrangThaiCaMo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTrangThaiCaMo.AutoSize = true;
            this.tlpTopPhienCa.SetColumnSpan(this.lblTrangThaiCaMo, 5);
            this.lblTrangThaiCaMo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTrangThaiCaMo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblTrangThaiCaMo.Location = new System.Drawing.Point(0, 3);
            this.lblTrangThaiCaMo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblTrangThaiCaMo.Name = "lblTrangThaiCaMo";
            this.lblTrangThaiCaMo.Size = new System.Drawing.Size(258, 23);
            this.lblTrangThaiCaMo.TabIndex = 5;
            this.lblTrangThaiCaMo.Text = "Chưa có phiên ca nào đang mở";
            // 
            // lblChonLoaiCa
            // 
            this.lblChonLoaiCa.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblChonLoaiCa.AutoSize = true;
            this.lblChonLoaiCa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblChonLoaiCa.Location = new System.Drawing.Point(0, 40);
            this.lblChonLoaiCa.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblChonLoaiCa.Name = "lblChonLoaiCa";
            this.lblChonLoaiCa.Size = new System.Drawing.Size(98, 21);
            this.lblChonLoaiCa.TabIndex = 4;
            this.lblChonLoaiCa.Text = "Chọn loại ca:";
            // 
            // cboLoaiCa
            // 
            this.cboLoaiCa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboLoaiCa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiCa.FormattingEnabled = true;
            this.cboLoaiCa.Location = new System.Drawing.Point(106, 38);
            this.cboLoaiCa.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cboLoaiCa.Name = "cboLoaiCa";
            this.cboLoaiCa.Size = new System.Drawing.Size(326, 29);
            this.cboLoaiCa.TabIndex = 3;
            // 
            // btnMoCa
            // 
            this.btnMoCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMoCa.Location = new System.Drawing.Point(442, 34);
            this.btnMoCa.Margin = new System.Windows.Forms.Padding(0, 2, 6, 2);
            this.btnMoCa.Name = "btnMoCa";
            this.btnMoCa.Size = new System.Drawing.Size(140, 33);
            this.btnMoCa.TabIndex = 2;
            this.btnMoCa.Text = "Mở ca làm việc";
            this.btnMoCa.UseVisualStyleBackColor = true;
            this.btnMoCa.Click += new System.EventHandler(this.btnMoCa_Click);
            // 
            // btnDongCa
            // 
            this.btnDongCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDongCa.Location = new System.Drawing.Point(590, 34);
            this.btnDongCa.Margin = new System.Windows.Forms.Padding(2, 2, 6, 2);
            this.btnDongCa.Name = "btnDongCa";
            this.btnDongCa.Size = new System.Drawing.Size(142, 33);
            this.btnDongCa.TabIndex = 1;
            this.btnDongCa.Text = "Đóng ca hiện tại";
            this.btnDongCa.UseVisualStyleBackColor = true;
            this.btnDongCa.Click += new System.EventHandler(this.btnDongCa_Click);
            // 
            // btnLamMoiPhienCa
            // 
            this.btnLamMoiPhienCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLamMoiPhienCa.Location = new System.Drawing.Point(740, 34);
            this.btnLamMoiPhienCa.Margin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.btnLamMoiPhienCa.Name = "btnLamMoiPhienCa";
            this.btnLamMoiPhienCa.Size = new System.Drawing.Size(108, 33);
            this.btnLamMoiPhienCa.TabIndex = 0;
            this.btnLamMoiPhienCa.Text = "Làm mới";
            this.btnLamMoiPhienCa.UseVisualStyleBackColor = true;
            this.btnLamMoiPhienCa.Click += new System.EventHandler(this.btnLamMoiPhienCa_Click);
            // 
            // pnlBangPhienCa
            // 
            this.pnlBangPhienCa.BackColor = System.Drawing.Color.White;
            this.pnlBangPhienCa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBangPhienCa.Controls.Add(this.dgvPhienCa);
            this.pnlBangPhienCa.Controls.Add(this.lblTieuDePhienCa);
            this.pnlBangPhienCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBangPhienCa.Location = new System.Drawing.Point(3, 100);
            this.pnlBangPhienCa.Margin = new System.Windows.Forms.Padding(3, 4, 3, 3);
            this.pnlBangPhienCa.Name = "pnlBangPhienCa";
            this.pnlBangPhienCa.Padding = new System.Windows.Forms.Padding(10);
            this.pnlBangPhienCa.Size = new System.Drawing.Size(870, 349);
            this.pnlBangPhienCa.TabIndex = 1;
            // 
            // dgvPhienCa
            // 
            this.dgvPhienCa.AllowUserToAddRows = false;
            this.dgvPhienCa.AllowUserToDeleteRows = false;
            this.dgvPhienCa.BackgroundColor = System.Drawing.Color.White;
            this.dgvPhienCa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhienCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhienCa.Location = new System.Drawing.Point(10, 38);
            this.dgvPhienCa.MultiSelect = false;
            this.dgvPhienCa.Name = "dgvPhienCa";
            this.dgvPhienCa.ReadOnly = true;
            this.dgvPhienCa.RowHeadersVisible = false;
            this.dgvPhienCa.RowHeadersWidth = 51;
            this.dgvPhienCa.RowTemplate.Height = 28;
            this.dgvPhienCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhienCa.Size = new System.Drawing.Size(848, 299);
            this.dgvPhienCa.TabIndex = 0;
            this.dgvPhienCa.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhienCa_CellClick);
            // 
            // lblTieuDePhienCa
            // 
            this.lblTieuDePhienCa.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDePhienCa.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDePhienCa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDePhienCa.Location = new System.Drawing.Point(10, 10);
            this.lblTieuDePhienCa.Name = "lblTieuDePhienCa";
            this.lblTieuDePhienCa.Size = new System.Drawing.Size(848, 28);
            this.lblTieuDePhienCa.TabIndex = 1;
            this.lblTieuDePhienCa.Text = "DANH SÁCH PHIÊN CA";
            // 
            // tabLoaiCa
            // 
            this.tabLoaiCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.tabLoaiCa.Controls.Add(this.tlpLoaiCa);
            this.tabLoaiCa.Location = new System.Drawing.Point(4, 38);
            this.tabLoaiCa.Name = "tabLoaiCa";
            this.tabLoaiCa.Padding = new System.Windows.Forms.Padding(8);
            this.tabLoaiCa.Size = new System.Drawing.Size(892, 468);
            this.tabLoaiCa.TabIndex = 1;
            this.tabLoaiCa.Text = "Danh mục Loại ca (Admin)";
            // 
            // tlpLoaiCa
            // 
            this.tlpLoaiCa.ColumnCount = 2;
            this.tlpLoaiCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLoaiCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 368F));
            this.tlpLoaiCa.Controls.Add(this.pnlLeftLoaiCa, 0, 0);
            this.tlpLoaiCa.Controls.Add(this.pnlRightLoaiCa, 1, 0);
            this.tlpLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLoaiCa.Location = new System.Drawing.Point(8, 8);
            this.tlpLoaiCa.Name = "tlpLoaiCa";
            this.tlpLoaiCa.RowCount = 1;
            this.tlpLoaiCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLoaiCa.Size = new System.Drawing.Size(876, 452);
            this.tlpLoaiCa.TabIndex = 0;
            // 
            // pnlLeftLoaiCa
            // 
            this.pnlLeftLoaiCa.BackColor = System.Drawing.Color.White;
            this.pnlLeftLoaiCa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeftLoaiCa.Controls.Add(this.dgvLoaiCa);
            this.pnlLeftLoaiCa.Controls.Add(this.lblTieuDeBangLoaiCa);
            this.pnlLeftLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeftLoaiCa.Location = new System.Drawing.Point(3, 3);
            this.pnlLeftLoaiCa.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.pnlLeftLoaiCa.Name = "pnlLeftLoaiCa";
            this.pnlLeftLoaiCa.Padding = new System.Windows.Forms.Padding(10);
            this.pnlLeftLoaiCa.Size = new System.Drawing.Size(499, 446);
            this.pnlLeftLoaiCa.TabIndex = 0;
            // 
            // dgvLoaiCa
            // 
            this.dgvLoaiCa.AllowUserToAddRows = false;
            this.dgvLoaiCa.AllowUserToDeleteRows = false;
            this.dgvLoaiCa.BackgroundColor = System.Drawing.Color.White;
            this.dgvLoaiCa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoaiCa.Location = new System.Drawing.Point(10, 38);
            this.dgvLoaiCa.MultiSelect = false;
            this.dgvLoaiCa.Name = "dgvLoaiCa";
            this.dgvLoaiCa.ReadOnly = true;
            this.dgvLoaiCa.RowHeadersVisible = false;
            this.dgvLoaiCa.RowHeadersWidth = 51;
            this.dgvLoaiCa.RowTemplate.Height = 28;
            this.dgvLoaiCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoaiCa.Size = new System.Drawing.Size(477, 396);
            this.dgvLoaiCa.TabIndex = 0;
            this.dgvLoaiCa.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoaiCa_CellClick);
            // 
            // lblTieuDeBangLoaiCa
            // 
            this.lblTieuDeBangLoaiCa.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeBangLoaiCa.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeBangLoaiCa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDeBangLoaiCa.Location = new System.Drawing.Point(10, 10);
            this.lblTieuDeBangLoaiCa.Name = "lblTieuDeBangLoaiCa";
            this.lblTieuDeBangLoaiCa.Size = new System.Drawing.Size(477, 28);
            this.lblTieuDeBangLoaiCa.TabIndex = 1;
            this.lblTieuDeBangLoaiCa.Text = "DANH SÁCH LOẠI CA";
            // 
            // pnlRightLoaiCa
            // 
            this.pnlRightLoaiCa.AutoScroll = true;
            this.pnlRightLoaiCa.BackColor = System.Drawing.Color.White;
            this.pnlRightLoaiCa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightLoaiCa.Controls.Add(this.tlpFormLoaiCa);
            this.pnlRightLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightLoaiCa.Location = new System.Drawing.Point(512, 3);
            this.pnlRightLoaiCa.Margin = new System.Windows.Forms.Padding(4, 3, 3, 3);
            this.pnlRightLoaiCa.Name = "pnlRightLoaiCa";
            this.pnlRightLoaiCa.Padding = new System.Windows.Forms.Padding(12);
            this.pnlRightLoaiCa.Size = new System.Drawing.Size(361, 446);
            this.pnlRightLoaiCa.TabIndex = 1;
            // 
            // tlpFormLoaiCa
            // 
            this.tlpFormLoaiCa.AutoSize = true;
            this.tlpFormLoaiCa.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpFormLoaiCa.ColumnCount = 2;
            this.tlpFormLoaiCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpFormLoaiCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFormLoaiCa.Controls.Add(this.lblTieuDeLoaiCa, 0, 0);
            this.tlpFormLoaiCa.Controls.Add(this.lblMaCa, 0, 1);
            this.tlpFormLoaiCa.Controls.Add(this.txtMaCa, 1, 1);
            this.tlpFormLoaiCa.Controls.Add(this.lblTenCa, 0, 2);
            this.tlpFormLoaiCa.Controls.Add(this.txtTenCa, 1, 2);
            this.tlpFormLoaiCa.Controls.Add(this.lblGioBatDau, 0, 3);
            this.tlpFormLoaiCa.Controls.Add(this.dtpGioBatDau, 1, 3);
            this.tlpFormLoaiCa.Controls.Add(this.lblGioKetThuc, 0, 4);
            this.tlpFormLoaiCa.Controls.Add(this.dtpGioKetThuc, 1, 4);
            this.tlpFormLoaiCa.Controls.Add(this.tlpNutLoaiCa, 0, 5);
            this.tlpFormLoaiCa.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpFormLoaiCa.Location = new System.Drawing.Point(12, 12);
            this.tlpFormLoaiCa.Name = "tlpFormLoaiCa";
            this.tlpFormLoaiCa.RowCount = 6;
            this.tlpFormLoaiCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpFormLoaiCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormLoaiCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormLoaiCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormLoaiCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFormLoaiCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpFormLoaiCa.Size = new System.Drawing.Size(335, 236);
            this.tlpFormLoaiCa.TabIndex = 0;
            // 
            // lblTieuDeLoaiCa
            // 
            this.lblTieuDeLoaiCa.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTieuDeLoaiCa.AutoSize = true;
            this.tlpFormLoaiCa.SetColumnSpan(this.lblTieuDeLoaiCa, 2);
            this.lblTieuDeLoaiCa.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeLoaiCa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDeLoaiCa.Location = new System.Drawing.Point(3, 5);
            this.lblTieuDeLoaiCa.Name = "lblTieuDeLoaiCa";
            this.lblTieuDeLoaiCa.Size = new System.Drawing.Size(178, 25);
            this.lblTieuDeLoaiCa.TabIndex = 10;
            this.lblTieuDeLoaiCa.Text = "CẤU HÌNH LOẠI CA";
            // 
            // lblMaCa
            // 
            this.lblMaCa.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMaCa.AutoSize = true;
            this.lblMaCa.Location = new System.Drawing.Point(3, 44);
            this.lblMaCa.Name = "lblMaCa";
            this.lblMaCa.Size = new System.Drawing.Size(54, 21);
            this.lblMaCa.TabIndex = 9;
            this.lblMaCa.Text = "Mã ca:";
            // 
            // txtMaCa
            // 
            this.txtMaCa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.txtMaCa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMaCa.Enabled = false;
            this.txtMaCa.Location = new System.Drawing.Point(110, 41);
            this.txtMaCa.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtMaCa.MaxLength = 20;
            this.txtMaCa.Name = "txtMaCa";
            this.txtMaCa.ReadOnly = true;
            this.txtMaCa.Size = new System.Drawing.Size(225, 29);
            this.txtMaCa.TabIndex = 8;
            this.txtMaCa.TabStop = false;
            // 
            // lblTenCa
            // 
            this.lblTenCa.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTenCa.AutoSize = true;
            this.lblTenCa.Location = new System.Drawing.Point(3, 82);
            this.lblTenCa.Name = "lblTenCa";
            this.lblTenCa.Size = new System.Drawing.Size(66, 21);
            this.lblTenCa.TabIndex = 7;
            this.lblTenCa.Text = "Tên ca *:";
            // 
            // txtTenCa
            // 
            this.txtTenCa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenCa.Location = new System.Drawing.Point(110, 79);
            this.txtTenCa.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.txtTenCa.MaxLength = 50;
            this.txtTenCa.Name = "txtTenCa";
            this.txtTenCa.Size = new System.Drawing.Size(225, 29);
            this.txtTenCa.TabIndex = 6;
            // 
            // lblGioBatDau
            // 
            this.lblGioBatDau.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGioBatDau.AutoSize = true;
            this.lblGioBatDau.Location = new System.Drawing.Point(3, 120);
            this.lblGioBatDau.Name = "lblGioBatDau";
            this.lblGioBatDau.Size = new System.Drawing.Size(94, 21);
            this.lblGioBatDau.TabIndex = 5;
            this.lblGioBatDau.Text = "Giờ bắt đầu:";
            // 
            // dtpGioBatDau
            // 
            this.dtpGioBatDau.CustomFormat = "HH:mm";
            this.dtpGioBatDau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpGioBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpGioBatDau.Location = new System.Drawing.Point(110, 117);
            this.dtpGioBatDau.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.dtpGioBatDau.Name = "dtpGioBatDau";
            this.dtpGioBatDau.ShowUpDown = true;
            this.dtpGioBatDau.Size = new System.Drawing.Size(225, 29);
            this.dtpGioBatDau.TabIndex = 4;
            // 
            // lblGioKetThuc
            // 
            this.lblGioKetThuc.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblGioKetThuc.AutoSize = true;
            this.lblGioKetThuc.Location = new System.Drawing.Point(3, 158);
            this.lblGioKetThuc.Name = "lblGioKetThuc";
            this.lblGioKetThuc.Size = new System.Drawing.Size(97, 21);
            this.lblGioKetThuc.TabIndex = 3;
            this.lblGioKetThuc.Text = "Giờ kết thúc:";
            // 
            // dtpGioKetThuc
            // 
            this.dtpGioKetThuc.CustomFormat = "HH:mm";
            this.dtpGioKetThuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpGioKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpGioKetThuc.Location = new System.Drawing.Point(110, 155);
            this.dtpGioKetThuc.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.dtpGioKetThuc.Name = "dtpGioKetThuc";
            this.dtpGioKetThuc.ShowUpDown = true;
            this.dtpGioKetThuc.Size = new System.Drawing.Size(225, 29);
            this.dtpGioKetThuc.TabIndex = 2;
            // 
            // tlpNutLoaiCa
            // 
            this.tlpNutLoaiCa.ColumnCount = 3;
            this.tlpFormLoaiCa.SetColumnSpan(this.tlpNutLoaiCa, 2);
            this.tlpNutLoaiCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpNutLoaiCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpNutLoaiCa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpNutLoaiCa.Controls.Add(this.btnNhapMoiLoaiCa, 0, 0);
            this.tlpNutLoaiCa.Controls.Add(this.btnLuuLoaiCa, 1, 0);
            this.tlpNutLoaiCa.Controls.Add(this.btnXoaLoaiCa, 2, 0);
            this.tlpNutLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNutLoaiCa.Location = new System.Drawing.Point(0, 196);
            this.tlpNutLoaiCa.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tlpNutLoaiCa.Name = "tlpNutLoaiCa";
            this.tlpNutLoaiCa.RowCount = 1;
            this.tlpNutLoaiCa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNutLoaiCa.Size = new System.Drawing.Size(335, 40);
            this.tlpNutLoaiCa.TabIndex = 11;
            // 
            // btnNhapMoiLoaiCa
            // 
            this.btnNhapMoiLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnNhapMoiLoaiCa.Location = new System.Drawing.Point(0, 0);
            this.btnNhapMoiLoaiCa.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.btnNhapMoiLoaiCa.Name = "btnNhapMoiLoaiCa";
            this.btnNhapMoiLoaiCa.Size = new System.Drawing.Size(103, 40);
            this.btnNhapMoiLoaiCa.TabIndex = 1;
            this.btnNhapMoiLoaiCa.Text = "Nhập mới";
            this.btnNhapMoiLoaiCa.UseVisualStyleBackColor = true;
            this.btnNhapMoiLoaiCa.Click += new System.EventHandler(this.btnNhapMoiLoaiCa_Click);
            // 
            // btnLuuLoaiCa
            // 
            this.btnLuuLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLuuLoaiCa.Location = new System.Drawing.Point(109, 0);
            this.btnLuuLoaiCa.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnLuuLoaiCa.Name = "btnLuuLoaiCa";
            this.btnLuuLoaiCa.Size = new System.Drawing.Size(123, 40);
            this.btnLuuLoaiCa.TabIndex = 0;
            this.btnLuuLoaiCa.Text = "Lưu loại ca";
            this.btnLuuLoaiCa.UseVisualStyleBackColor = true;
            this.btnLuuLoaiCa.Click += new System.EventHandler(this.btnLuuLoaiCa_Click);
            // 
            // btnXoaLoaiCa
            // 
            this.btnXoaLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnXoaLoaiCa.Location = new System.Drawing.Point(238, 0);
            this.btnXoaLoaiCa.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.btnXoaLoaiCa.Name = "btnXoaLoaiCa";
            this.btnXoaLoaiCa.Size = new System.Drawing.Size(97, 40);
            this.btnXoaLoaiCa.TabIndex = 11;
            this.btnXoaLoaiCa.Text = "Xóa";
            this.btnXoaLoaiCa.UseVisualStyleBackColor = true;
            this.btnXoaLoaiCa.Click += new System.EventHandler(this.btnXoaLoaiCa_Click);
            // 
            // QuanLyCa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.Controls.Add(this.tabCaLamViec);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "QuanLyCa";
            this.Size = new System.Drawing.Size(900, 510);
            this.Load += new System.EventHandler(this.QuanLyCa_Load);
            this.tabCaLamViec.ResumeLayout(false);
            this.tabPhienCa.ResumeLayout(false);
            this.tlpPhienCa.ResumeLayout(false);
            this.pnlTopPhienCa.ResumeLayout(false);
            this.tlpTopPhienCa.ResumeLayout(false);
            this.tlpTopPhienCa.PerformLayout();
            this.pnlBangPhienCa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhienCa)).EndInit();
            this.tabLoaiCa.ResumeLayout(false);
            this.tlpLoaiCa.ResumeLayout(false);
            this.pnlLeftLoaiCa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiCa)).EndInit();
            this.pnlRightLoaiCa.ResumeLayout(false);
            this.pnlRightLoaiCa.PerformLayout();
            this.tlpFormLoaiCa.ResumeLayout(false);
            this.tlpFormLoaiCa.PerformLayout();
            this.tlpNutLoaiCa.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
