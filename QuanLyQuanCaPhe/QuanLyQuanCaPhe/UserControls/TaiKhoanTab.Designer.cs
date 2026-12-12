namespace QuanLyQuanCaPhe.UserControls
{
    partial class TaiKhoanTab
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cboRoleFilter = new System.Windows.Forms.ComboBox();
            this.flowSearch = new System.Windows.Forms.FlowLayoutPanel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.tlpLeft = new System.Windows.Forms.TableLayoutPanel();
            this.lblInfoTitle = new System.Windows.Forms.Label();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.txtNhanVienXem = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.cboVaiTro = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.txtTrangThai = new System.Windows.Forms.TextBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnMoi = new System.Windows.Forms.Button();
            this.btnCap = new System.Windows.Forms.Button();
            this.btnDoiVaiTro = new System.Windows.Forms.Button();
            this.btnKhoa = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.flowSearch.SuspendLayout();
            this.tlpLeft.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            this.tlpRoot.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.BackColor = System.Drawing.Color.Transparent;
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Text = "Tìm:";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 6, 18, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(240, 27);
            this.txtSearch.Size = new System.Drawing.Size(240, 27);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.Transparent;
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            this.lblRole.Margin = new System.Windows.Forms.Padding(3, 9, 3, 0);
            this.lblRole.Name = "lblRole";
            this.lblRole.Text = "Vai trò:";
            // 
            // cboRoleFilter
            // 
            this.cboRoleFilter.BackColor = System.Drawing.Color.White;
            this.cboRoleFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoleFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboRoleFilter.FormattingEnabled = true;
            this.cboRoleFilter.Margin = new System.Windows.Forms.Padding(3, 5, 3, 0);
            this.cboRoleFilter.Name = "cboRoleFilter";
            this.cboRoleFilter.Size = new System.Drawing.Size(170, 28);
            this.cboRoleFilter.Size = new System.Drawing.Size(170, 28);
            this.cboRoleFilter.SelectedIndexChanged += new System.EventHandler(this.cboRoleFilter_SelectedIndexChanged);
            // 
            // flowSearch
            // 
            this.flowSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowSearch.Name = "flowSearch";
            this.flowSearch.Size = new System.Drawing.Size(612, 42);
            this.flowSearch.WrapContents = false;
            this.flowSearch.Controls.Add(this.lblSearch);
            this.flowSearch.Controls.Add(this.txtSearch);
            this.flowSearch.Controls.Add(this.lblRole);
            this.flowSearch.Controls.Add(this.cboRoleFilter);
            // 
            // grid
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(62, 39, 35);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(62, 39, 35);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(235, 221, 210);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grid.ColumnHeadersHeight = 44;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.DefaultCellStyle = dataGridViewCellStyle2;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(232, 226, 221);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 40;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
            this.grid.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.grid_CellFormatting);
            // 
            // tlpLeft
            // 
            this.tlpLeft.ColumnCount = 1;
            this.tlpLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLeft.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tlpLeft.Name = "tlpLeft";
            this.tlpLeft.RowCount = 2;
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLeft.Size = new System.Drawing.Size(618, 604);
            this.tlpLeft.Controls.Add(this.flowSearch, 0, 0);
            this.tlpLeft.Controls.Add(this.grid, 0, 1);
            // 
            // lblInfoTitle
            // 
            this.lblInfoTitle.AutoSize = true;
            this.lblInfoTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            this.lblInfoTitle.Location = new System.Drawing.Point(20, 20);
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.Text = "THÔNG TIN TÀI KHOẢN";
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.BackColor = System.Drawing.Color.Transparent;
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            this.lblNhanVien.Location = new System.Drawing.Point(20, 70);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Text = "Nhân viên *:";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.BackColor = System.Drawing.Color.White;
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Location = new System.Drawing.Point(157, 64);
            this.cboNhanVien.Size = new System.Drawing.Size(293, 27);
            this.cboNhanVien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // txtNhanVienXem
            // 
            this.txtNhanVienXem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNhanVienXem.Name = "txtNhanVienXem";
            this.txtNhanVienXem.ReadOnly = true;
            this.txtNhanVienXem.BackColor = System.Drawing.Color.FromArgb(235, 235, 235);
            this.txtNhanVienXem.Location = new System.Drawing.Point(157, 64);
            this.txtNhanVienXem.Size = new System.Drawing.Size(293, 27);
            this.txtNhanVienXem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNhanVienXem.Visible = false;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            this.lblUser.Location = new System.Drawing.Point(20, 113);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "Tên đăng nhập *:";
            // 
            // txtUser
            // 
            this.txtUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUser.MaxLength = 50;
            this.txtUser.Name = "txtUser";
            this.txtUser.Location = new System.Drawing.Point(157, 107);
            this.txtUser.Size = new System.Drawing.Size(293, 27);
            this.txtUser.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // lblPass
            // 
            this.lblPass.AutoSize = true;
            this.lblPass.BackColor = System.Drawing.Color.Transparent;
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            this.lblPass.Location = new System.Drawing.Point(20, 156);
            this.lblPass.Name = "lblPass";
            this.lblPass.Text = "Mật khẩu:";
            // 
            // txtPass
            // 
            this.txtPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPass.MaxLength = 50;
            this.txtPass.Name = "txtPass";
            this.txtPass.UseSystemPasswordChar = true;
            this.txtPass.Location = new System.Drawing.Point(157, 150);
            this.txtPass.Size = new System.Drawing.Size(293, 27);
            this.txtPass.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.AutoSize = true;
            this.lblVaiTro.BackColor = System.Drawing.Color.Transparent;
            this.lblVaiTro.ForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            this.lblVaiTro.Location = new System.Drawing.Point(20, 199);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Text = "Vai trò *:";
            // 
            // cboVaiTro
            // 
            this.cboVaiTro.BackColor = System.Drawing.Color.White;
            this.cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVaiTro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboVaiTro.FormattingEnabled = true;
            this.cboVaiTro.Name = "cboVaiTro";
            this.cboVaiTro.Location = new System.Drawing.Point(157, 193);
            this.cboVaiTro.Size = new System.Drawing.Size(293, 27);
            this.cboVaiTro.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.BackColor = System.Drawing.Color.Transparent;
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(51, 33, 28);
            this.lblTrangThai.Location = new System.Drawing.Point(20, 242);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // txtTrangThai
            // 
            this.txtTrangThai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrangThai.Name = "txtTrangThai";
            this.txtTrangThai.ReadOnly = true;
            this.txtTrangThai.BackColor = System.Drawing.Color.FromArgb(235, 235, 235);
            this.txtTrangThai.Location = new System.Drawing.Point(157, 236);
            this.txtTrangThai.Size = new System.Drawing.Size(293, 27);
            this.txtTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.BackColor = System.Drawing.Color.Transparent;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(120, 110, 105);
            this.lblHint.Location = new System.Drawing.Point(20, 282);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(430, 40);
            this.lblHint.Text = "Mật khẩu dùng khi cấp mới hoặc đặt lại: tối thiểu 8 ký tự, gồm chữ hoa, chữ thường, số và ký tự đặc biệt.";
            // 
            // btnMoi
            // 
            this.btnMoi.BackColor = System.Drawing.Color.FromArgb(117, 117, 117);
            this.btnMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoi.FlatAppearance.BorderSize = 0;
            this.btnMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnMoi.ForeColor = System.Drawing.Color.White;
            this.btnMoi.Location = new System.Drawing.Point(20, 336);
            this.btnMoi.Name = "btnMoi";
            this.btnMoi.Size = new System.Drawing.Size(110, 38);
            this.btnMoi.Text = "Nhập mới";
            this.btnMoi.UseVisualStyleBackColor = false;
            this.btnMoi.Click += new System.EventHandler(this.btnMoi_Click);
            // 
            // btnCap
            // 
            this.btnCap.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.btnCap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCap.FlatAppearance.BorderSize = 0;
            this.btnCap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnCap.ForeColor = System.Drawing.Color.White;
            this.btnCap.Location = new System.Drawing.Point(138, 336);
            this.btnCap.Name = "btnCap";
            this.btnCap.Size = new System.Drawing.Size(150, 38);
            this.btnCap.Text = "Cấp tài khoản";
            this.btnCap.UseVisualStyleBackColor = false;
            this.btnCap.Click += new System.EventHandler(this.btnCap_Click);
            // 
            // btnDoiVaiTro
            // 
            this.btnDoiVaiTro.BackColor = System.Drawing.Color.FromArgb(93, 64, 55);
            this.btnDoiVaiTro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoiVaiTro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoiVaiTro.FlatAppearance.BorderSize = 0;
            this.btnDoiVaiTro.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDoiVaiTro.ForeColor = System.Drawing.Color.White;
            this.btnDoiVaiTro.Location = new System.Drawing.Point(20, 386);
            this.btnDoiVaiTro.Name = "btnDoiVaiTro";
            this.btnDoiVaiTro.Size = new System.Drawing.Size(130, 38);
            this.btnDoiVaiTro.Text = "Đổi vai trò";
            this.btnDoiVaiTro.UseVisualStyleBackColor = false;
            this.btnDoiVaiTro.Click += new System.EventHandler(this.btnDoiVaiTro_Click);
            // 
            // btnKhoa
            // 
            this.btnKhoa.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnKhoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKhoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhoa.FlatAppearance.BorderSize = 0;
            this.btnKhoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnKhoa.ForeColor = System.Drawing.Color.White;
            this.btnKhoa.Location = new System.Drawing.Point(158, 386);
            this.btnKhoa.Name = "btnKhoa";
            this.btnKhoa.Size = new System.Drawing.Size(140, 38);
            this.btnKhoa.Text = "Khóa tài khoản";
            this.btnKhoa.UseVisualStyleBackColor = false;
            this.btnKhoa.Click += new System.EventHandler(this.btnKhoa_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(93, 64, 55);
            this.btnReset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(306, 386);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(125, 38);
            this.btnReset.Text = "Đặt lại MK";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // pnlInfo
            // 
            this.pnlInfo.BackColor = System.Drawing.Color.White;
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(470, 544);
            this.pnlInfo.Controls.Add(this.lblInfoTitle);
            this.pnlInfo.Controls.Add(this.lblNhanVien);
            this.pnlInfo.Controls.Add(this.cboNhanVien);
            this.pnlInfo.Controls.Add(this.txtNhanVienXem);
            this.pnlInfo.Controls.Add(this.lblUser);
            this.pnlInfo.Controls.Add(this.txtUser);
            this.pnlInfo.Controls.Add(this.lblPass);
            this.pnlInfo.Controls.Add(this.txtPass);
            this.pnlInfo.Controls.Add(this.lblVaiTro);
            this.pnlInfo.Controls.Add(this.cboVaiTro);
            this.pnlInfo.Controls.Add(this.lblTrangThai);
            this.pnlInfo.Controls.Add(this.txtTrangThai);
            this.pnlInfo.Controls.Add(this.lblHint);
            this.pnlInfo.Controls.Add(this.btnMoi);
            this.pnlInfo.Controls.Add(this.btnCap);
            this.pnlInfo.Controls.Add(this.btnDoiVaiTro);
            this.pnlInfo.Controls.Add(this.btnKhoa);
            this.pnlInfo.Controls.Add(this.btnReset);
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 2;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 470F));
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.RowCount = 1;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Size = new System.Drawing.Size(1100, 620);
            this.tlpRoot.Controls.Add(this.tlpLeft, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlInfo, 1, 0);
            // 
            // TaiKhoanTab
            // 
            this.BackColor = System.Drawing.Color.FromArgb(250, 248, 246);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Name = "TaiKhoanTab";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Size = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.tlpRoot);
            this.ResumeLayout(false);
            this.tlpRoot.ResumeLayout(false);
            this.tlpRoot.PerformLayout();
            this.pnlInfo.ResumeLayout(false);
            this.tlpLeft.ResumeLayout(false);
            this.tlpLeft.PerformLayout();
            this.flowSearch.ResumeLayout(false);
            this.flowSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
        }

        #endregion

        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRoleFilter;
        private System.Windows.Forms.FlowLayoutPanel flowSearch;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.TableLayoutPanel tlpLeft;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.TextBox txtNhanVienXem;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.ComboBox cboVaiTro;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.TextBox txtTrangThai;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Button btnMoi;
        private System.Windows.Forms.Button btnCap;
        private System.Windows.Forms.Button btnDoiVaiTro;
        private System.Windows.Forms.Button btnKhoa;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
    }
}
