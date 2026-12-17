namespace QuanLyQuanCaPhe.UserControls
{
    partial class UcPhieuGoiMon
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnHuyPhieu = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.lblThoiGianLap = new System.Windows.Forms.Label();
            this.lblNhanVienLap = new System.Windows.Forms.Label();
            this.lblBan = new System.Windows.Forms.Label();
            this.lblMaPhieu = new System.Windows.Forms.Label();
            this.btnQuayLai = new System.Windows.Forms.Button();
            this.tlpNoiDung = new System.Windows.Forms.TableLayoutPanel();
            this.pnlThucDon = new System.Windows.Forms.Panel();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtSoLuong = new System.Windows.Forms.TextBox();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.dgvThucDon = new System.Windows.Forms.DataGridView();
            this.txtTimMon = new System.Windows.Forms.TextBox();
            this.cboNhomMon = new System.Windows.Forms.ComboBox();
            this.lblTieuDeThucDon = new System.Windows.Forms.Label();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.btnHuyMon = new System.Windows.Forms.Button();
            this.btnSuaSoLuong = new System.Windows.Forms.Button();
            this.txtSuaSL = new System.Windows.Forms.TextBox();
            this.lblSuaSL = new System.Windows.Forms.Label();
            this.btnXacNhanCheBien = new System.Windows.Forms.Button();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.dgvChiTietMon = new System.Windows.Forms.DataGridView();
            this.lblTieuDeChiTiet = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.tlpNoiDung.SuspendLayout();
            this.pnlThucDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThucDon)).BeginInit();
            this.pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietMon)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTop.Controls.Add(this.btnHuyPhieu);
            this.pnlTop.Controls.Add(this.btnThanhToan);
            this.pnlTop.Controls.Add(this.lblThoiGianLap);
            this.pnlTop.Controls.Add(this.lblNhanVienLap);
            this.pnlTop.Controls.Add(this.lblBan);
            this.pnlTop.Controls.Add(this.lblMaPhieu);
            this.pnlTop.Controls.Add(this.btnQuayLai);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(900, 62);
            this.pnlTop.TabIndex = 0;
            // 
            // btnHuyPhieu
            // 
            this.btnHuyPhieu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuyPhieu.Location = new System.Drawing.Point(742, 14);
            this.btnHuyPhieu.Name = "btnHuyPhieu";
            this.btnHuyPhieu.Size = new System.Drawing.Size(138, 34);
            this.btnHuyPhieu.TabIndex = 6;
            this.btnHuyPhieu.Text = "Hủy toàn bộ phiếu";
            this.btnHuyPhieu.UseVisualStyleBackColor = true;
            this.btnHuyPhieu.Click += new System.EventHandler(this.btnHuyPhieu_Click);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThanhToan.Location = new System.Drawing.Point(636, 14);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(100, 34);
            this.btnThanhToan.TabIndex = 5;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.UseVisualStyleBackColor = true;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // lblThoiGianLap
            // 
            this.lblThoiGianLap.AutoSize = true;
            this.lblThoiGianLap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThoiGianLap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblThoiGianLap.Location = new System.Drawing.Point(335, 34);
            this.lblThoiGianLap.Name = "lblThoiGianLap";
            this.lblThoiGianLap.Size = new System.Drawing.Size(62, 15);
            this.lblThoiGianLap.TabIndex = 4;
            this.lblThoiGianLap.Text = "Giờ lập: —";
            // 
            // lblNhanVienLap
            // 
            this.lblNhanVienLap.AutoSize = true;
            this.lblNhanVienLap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhanVienLap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblNhanVienLap.Location = new System.Drawing.Point(132, 34);
            this.lblNhanVienLap.Name = "lblNhanVienLap";
            this.lblNhanVienLap.Size = new System.Drawing.Size(60, 15);
            this.lblNhanVienLap.TabIndex = 3;
            this.lblNhanVienLap.Text = "NV lập: —";
            // 
            // lblBan
            // 
            this.lblBan.AutoSize = true;
            this.lblBan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblBan.Location = new System.Drawing.Point(280, 10);
            this.lblBan.Name = "lblBan";
            this.lblBan.Size = new System.Drawing.Size(52, 17);
            this.lblBan.TabIndex = 2;
            this.lblBan.Text = "Bàn: —";
            // 
            // lblMaPhieu
            // 
            this.lblMaPhieu.AutoSize = true;
            this.lblMaPhieu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaPhieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblMaPhieu.Location = new System.Drawing.Point(132, 10);
            this.lblMaPhieu.Name = "lblMaPhieu";
            this.lblMaPhieu.Size = new System.Drawing.Size(87, 17);
            this.lblMaPhieu.TabIndex = 1;
            this.lblMaPhieu.Text = "Mã phiếu: —";
            // 
            // btnQuayLai
            // 
            this.btnQuayLai.Location = new System.Drawing.Point(10, 14);
            this.btnQuayLai.Name = "btnQuayLai";
            this.btnQuayLai.Size = new System.Drawing.Size(112, 34);
            this.btnQuayLai.TabIndex = 0;
            this.btnQuayLai.Text = "← Quay lại bàn";
            this.btnQuayLai.UseVisualStyleBackColor = true;
            this.btnQuayLai.Click += new System.EventHandler(this.btnQuayLai_Click);
            // 
            // tlpNoiDung
            // 
            this.tlpNoiDung.ColumnCount = 2;
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpNoiDung.Controls.Add(this.pnlThucDon, 0, 0);
            this.tlpNoiDung.Controls.Add(this.pnlChiTiet, 1, 0);
            this.tlpNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNoiDung.Location = new System.Drawing.Point(0, 62);
            this.tlpNoiDung.Name = "tlpNoiDung";
            this.tlpNoiDung.Padding = new System.Windows.Forms.Padding(6);
            this.tlpNoiDung.RowCount = 1;
            this.tlpNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNoiDung.Size = new System.Drawing.Size(900, 445);
            this.tlpNoiDung.TabIndex = 1;
            // 
            // pnlThucDon
            // 
            this.pnlThucDon.BackColor = System.Drawing.Color.White;
            this.pnlThucDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThucDon.Controls.Add(this.btnThemMon);
            this.pnlThucDon.Controls.Add(this.txtGhiChu);
            this.pnlThucDon.Controls.Add(this.lblGhiChu);
            this.pnlThucDon.Controls.Add(this.txtSoLuong);
            this.pnlThucDon.Controls.Add(this.lblSoLuong);
            this.pnlThucDon.Controls.Add(this.dgvThucDon);
            this.pnlThucDon.Controls.Add(this.txtTimMon);
            this.pnlThucDon.Controls.Add(this.cboNhomMon);
            this.pnlThucDon.Controls.Add(this.lblTieuDeThucDon);
            this.pnlThucDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThucDon.Location = new System.Drawing.Point(9, 9);
            this.pnlThucDon.Name = "pnlThucDon";
            this.pnlThucDon.Size = new System.Drawing.Size(366, 427);
            this.pnlThucDon.TabIndex = 0;
            // 
            // btnThemMon
            // 
            this.btnThemMon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemMon.Location = new System.Drawing.Point(10, 376);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(344, 36);
            this.btnThemMon.TabIndex = 8;
            this.btnThemMon.Text = "Thêm món vào phiếu";
            this.btnThemMon.UseVisualStyleBackColor = true;
            this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGhiChu.Location = new System.Drawing.Point(204, 340);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(150, 25);
            this.txtGhiChu.TabIndex = 7;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(144, 343);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(54, 17);
            this.lblGhiChu.TabIndex = 6;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // txtSoLuong
            // 
            this.txtSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtSoLuong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoLuong.Location = new System.Drawing.Point(82, 340);
            this.txtSoLuong.Name = "txtSoLuong";
            this.txtSoLuong.Size = new System.Drawing.Size(54, 25);
            this.txtSoLuong.TabIndex = 5;
            this.txtSoLuong.Text = "1";
            this.txtSoLuong.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ChiNhapSo_KeyPress);
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(10, 343);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(64, 17);
            this.lblSoLuong.TabIndex = 4;
            this.lblSoLuong.Text = "Số lượng:";
            // 
            // dgvThucDon
            // 
            this.dgvThucDon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvThucDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvThucDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThucDon.Location = new System.Drawing.Point(10, 64);
            this.dgvThucDon.Name = "dgvThucDon";
            this.dgvThucDon.Size = new System.Drawing.Size(344, 268);
            this.dgvThucDon.TabIndex = 3;
            // 
            // txtTimMon
            // 
            this.txtTimMon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimMon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimMon.ForeColor = System.Drawing.Color.Gray;
            this.txtTimMon.Location = new System.Drawing.Point(183, 32);
            this.txtTimMon.Name = "txtTimMon";
            this.txtTimMon.Size = new System.Drawing.Size(171, 25);
            this.txtTimMon.TabIndex = 2;
            this.txtTimMon.Text = "Tìm tên món...";
            this.txtTimMon.TextChanged += new System.EventHandler(this.txtTimMon_TextChanged);
            this.txtTimMon.Enter += new System.EventHandler(this.txtTimMon_Enter);
            this.txtTimMon.Leave += new System.EventHandler(this.txtTimMon_Leave);
            // 
            // cboNhomMon
            // 
            this.cboNhomMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhomMon.FormattingEnabled = true;
            this.cboNhomMon.Location = new System.Drawing.Point(10, 32);
            this.cboNhomMon.Name = "cboNhomMon";
            this.cboNhomMon.Size = new System.Drawing.Size(165, 25);
            this.cboNhomMon.TabIndex = 1;
            this.cboNhomMon.SelectedIndexChanged += new System.EventHandler(this.cboNhomMon_SelectedIndexChanged);
            // 
            // lblTieuDeThucDon
            // 
            this.lblTieuDeThucDon.AutoSize = true;
            this.lblTieuDeThucDon.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeThucDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDeThucDon.Location = new System.Drawing.Point(10, 8);
            this.lblTieuDeThucDon.Name = "lblTieuDeThucDon";
            this.lblTieuDeThucDon.Size = new System.Drawing.Size(152, 19);
            this.lblTieuDeThucDon.TabIndex = 0;
            this.lblTieuDeThucDon.Text = "THỰC ĐƠN GỌI MÓN";
            // 
            // pnlChiTiet
            // 
            this.pnlChiTiet.BackColor = System.Drawing.Color.White;
            this.pnlChiTiet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChiTiet.Controls.Add(this.btnHuyMon);
            this.pnlChiTiet.Controls.Add(this.btnSuaSoLuong);
            this.pnlChiTiet.Controls.Add(this.txtSuaSL);
            this.pnlChiTiet.Controls.Add(this.lblSuaSL);
            this.pnlChiTiet.Controls.Add(this.btnXacNhanCheBien);
            this.pnlChiTiet.Controls.Add(this.lblTongTien);
            this.pnlChiTiet.Controls.Add(this.dgvChiTietMon);
            this.pnlChiTiet.Controls.Add(this.lblTieuDeChiTiet);
            this.pnlChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChiTiet.Location = new System.Drawing.Point(381, 9);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(510, 427);
            this.pnlChiTiet.TabIndex = 1;
            // 
            // btnHuyMon
            // 
            this.btnHuyMon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuyMon.Location = new System.Drawing.Point(393, 376);
            this.btnHuyMon.Name = "btnHuyMon";
            this.btnHuyMon.Size = new System.Drawing.Size(105, 36);
            this.btnHuyMon.TabIndex = 7;
            this.btnHuyMon.Text = "Hủy món";
            this.btnHuyMon.UseVisualStyleBackColor = true;
            this.btnHuyMon.Click += new System.EventHandler(this.btnHuyMon_Click);
            // 
            // btnSuaSoLuong
            // 
            this.btnSuaSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSuaSoLuong.Location = new System.Drawing.Point(307, 376);
            this.btnSuaSoLuong.Name = "btnSuaSoLuong";
            this.btnSuaSoLuong.Size = new System.Drawing.Size(80, 36);
            this.btnSuaSoLuong.TabIndex = 6;
            this.btnSuaSoLuong.Text = "Sửa SL";
            this.btnSuaSoLuong.UseVisualStyleBackColor = true;
            this.btnSuaSoLuong.Click += new System.EventHandler(this.btnSuaSoLuong_Click);
            // 
            // txtSuaSL
            // 
            this.txtSuaSL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSuaSL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuaSL.Location = new System.Drawing.Point(255, 382);
            this.txtSuaSL.Name = "txtSuaSL";
            this.txtSuaSL.Size = new System.Drawing.Size(46, 25);
            this.txtSuaSL.TabIndex = 5;
            this.txtSuaSL.Text = "1";
            this.txtSuaSL.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ChiNhapSo_KeyPress);
            // 
            // lblSuaSL
            // 
            this.lblSuaSL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSuaSL.AutoSize = true;
            this.lblSuaSL.Location = new System.Drawing.Point(199, 385);
            this.lblSuaSL.Name = "lblSuaSL";
            this.lblSuaSL.Size = new System.Drawing.Size(50, 17);
            this.lblSuaSL.TabIndex = 4;
            this.lblSuaSL.Text = "SL mới:";
            // 
            // btnXacNhanCheBien
            // 
            this.btnXacNhanCheBien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXacNhanCheBien.Location = new System.Drawing.Point(10, 376);
            this.btnXacNhanCheBien.Name = "btnXacNhanCheBien";
            this.btnXacNhanCheBien.Size = new System.Drawing.Size(148, 36);
            this.btnXacNhanCheBien.TabIndex = 3;
            this.btnXacNhanCheBien.Text = "Xác nhận chế biến";
            this.btnXacNhanCheBien.UseVisualStyleBackColor = true;
            this.btnXacNhanCheBien.Click += new System.EventHandler(this.btnXacNhanCheBien_Click);
            // 
            // lblTongTien
            // 
            this.lblTongTien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTongTien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.lblTongTien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblTongTien.Location = new System.Drawing.Point(10, 340);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(488, 26);
            this.lblTongTien.TabIndex = 2;
            this.lblTongTien.Text = "Đã chế biến: 0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvChiTietMon
            // 
            this.dgvChiTietMon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvChiTietMon.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTietMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietMon.Location = new System.Drawing.Point(10, 32);
            this.dgvChiTietMon.Name = "dgvChiTietMon";
            this.dgvChiTietMon.Size = new System.Drawing.Size(488, 300);
            this.dgvChiTietMon.TabIndex = 1;
            this.dgvChiTietMon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTietMon_CellClick);
            // 
            // lblTieuDeChiTiet
            // 
            this.lblTieuDeChiTiet.AutoSize = true;
            this.lblTieuDeChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDeChiTiet.Location = new System.Drawing.Point(10, 8);
            this.lblTieuDeChiTiet.Name = "lblTieuDeChiTiet";
            this.lblTieuDeChiTiet.Size = new System.Drawing.Size(156, 19);
            this.lblTieuDeChiTiet.TabIndex = 0;
            this.lblTieuDeChiTiet.Text = "CHI TIẾT MÓN ĐÃ GỌI";
            // 
            // UcPhieuGoiMon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.Controls.Add(this.tlpNoiDung);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UcPhieuGoiMon";
            this.Size = new System.Drawing.Size(900, 507);
            this.Load += new System.EventHandler(this.UcPhieuGoiMon_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tlpNoiDung.ResumeLayout(false);
            this.pnlThucDon.ResumeLayout(false);
            this.pnlThucDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThucDon)).EndInit();
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietMon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnQuayLai;
        private System.Windows.Forms.Label lblMaPhieu;
        private System.Windows.Forms.Label lblBan;
        private System.Windows.Forms.Label lblNhanVienLap;
        private System.Windows.Forms.Label lblThoiGianLap;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnHuyPhieu;
        private System.Windows.Forms.TableLayoutPanel tlpNoiDung;
        private System.Windows.Forms.Panel pnlThucDon;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblTieuDeThucDon;
        private System.Windows.Forms.ComboBox cboNhomMon;
        private System.Windows.Forms.TextBox txtTimMon;
        private System.Windows.Forms.DataGridView dgvThucDon;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.Label lblTieuDeChiTiet;
        private System.Windows.Forms.DataGridView dgvChiTietMon;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXacNhanCheBien;
        private System.Windows.Forms.Label lblSuaSL;
        private System.Windows.Forms.TextBox txtSuaSL;
        private System.Windows.Forms.Button btnSuaSoLuong;
        private System.Windows.Forms.Button btnHuyMon;
    }
}
