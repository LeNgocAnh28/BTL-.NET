namespace QuanLyQuanCaPhe.UserControls
{
    partial class UcQuanLyMon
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
            this.tabDanhMuc = new System.Windows.Forms.TabControl();
            this.tpDoUong = new System.Windows.Forms.TabPage();
            this.tlpDoUongRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBoLoc = new System.Windows.Forms.Panel();
            this.chkDangKD = new System.Windows.Forms.CheckBox();
            this.cboLoctheonhom = new System.Windows.Forms.ComboBox();
            this.txtTimkiem = new System.Windows.Forms.TextBox();
            this.lblLoc = new System.Windows.Forms.Label();
            this.pnlDanhSachMon = new System.Windows.Forms.Panel();
            this.DataGridViewDanhSach = new System.Windows.Forms.DataGridView();
            this.pnlChiTietMon = new System.Windows.Forms.Panel();
            this.tabChiTietMon = new System.Windows.Forms.TabControl();
            this.tpThongTinMon = new System.Windows.Forms.TabPage();
            this.tpCongThuc = new System.Windows.Forms.TabPage();
            this.tpNhomMon = new System.Windows.Forms.TabPage();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.btnSuaMon = new System.Windows.Forms.Button();
            this.btnNgungKinhDoanh = new System.Windows.Forms.Button();
            this.btnXoamon = new System.Windows.Forms.Button();
            this.tabDanhMuc.SuspendLayout();
            this.tpDoUong.SuspendLayout();
            this.tlpDoUongRoot.SuspendLayout();
            this.pnlBoLoc.SuspendLayout();
            this.pnlDanhSachMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridViewDanhSach)).BeginInit();
            this.pnlChiTietMon.SuspendLayout();
            this.tabChiTietMon.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabDanhMuc
            // 
            this.tabDanhMuc.Controls.Add(this.tpDoUong);
            this.tabDanhMuc.Controls.Add(this.tpNhomMon);
            this.tabDanhMuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDanhMuc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabDanhMuc.ItemSize = new System.Drawing.Size(135, 38);
            this.tabDanhMuc.Location = new System.Drawing.Point(0, 0);
            this.tabDanhMuc.Name = "tabDanhMuc";
            this.tabDanhMuc.SelectedIndex = 0;
            this.tabDanhMuc.Size = new System.Drawing.Size(1200, 750);
            this.tabDanhMuc.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabDanhMuc.TabIndex = 0;
            // 
            // tpDoUong
            // 
            this.tpDoUong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.tpDoUong.Controls.Add(this.tlpDoUongRoot);
            this.tpDoUong.Location = new System.Drawing.Point(4, 42);
            this.tpDoUong.Name = "tpDoUong";
            this.tpDoUong.Padding = new System.Windows.Forms.Padding(3);
            this.tpDoUong.Size = new System.Drawing.Size(1192, 704);
            this.tpDoUong.TabIndex = 0;
            this.tpDoUong.Text = "Đồ uống";
            // 
            // tlpDoUongRoot
            // 
            this.tlpDoUongRoot.ColumnCount = 2;
            this.tlpDoUongRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpDoUongRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpDoUongRoot.Controls.Add(this.pnlBoLoc, 0, 0);
            this.tlpDoUongRoot.Controls.Add(this.pnlDanhSachMon, 0, 1);
            this.tlpDoUongRoot.Controls.Add(this.pnlChiTietMon, 1, 0);
            this.tlpDoUongRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDoUongRoot.Location = new System.Drawing.Point(3, 3);
            this.tlpDoUongRoot.Name = "tlpDoUongRoot";
            this.tlpDoUongRoot.Padding = new System.Windows.Forms.Padding(8);
            this.tlpDoUongRoot.RowCount = 2;
            this.tlpDoUongRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpDoUongRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDoUongRoot.Size = new System.Drawing.Size(1186, 698);
            this.tlpDoUongRoot.TabIndex = 0;
            // 
            // pnlBoLoc
            // 
            this.pnlBoLoc.BackColor = System.Drawing.Color.White;
            this.pnlBoLoc.Controls.Add(this.chkDangKD);
            this.pnlBoLoc.Controls.Add(this.cboLoctheonhom);
            this.pnlBoLoc.Controls.Add(this.txtTimkiem);
            this.pnlBoLoc.Controls.Add(this.lblLoc);
            this.pnlBoLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBoLoc.Location = new System.Drawing.Point(11, 11);
            this.pnlBoLoc.Name = "pnlBoLoc";
            this.pnlBoLoc.Padding = new System.Windows.Forms.Padding(8, 5, 8, 5);
            this.pnlBoLoc.Size = new System.Drawing.Size(696, 54);
            this.pnlBoLoc.TabIndex = 0;
            // 
            // chkDangKD
            // 
            this.chkDangKD.AutoSize = true;
            this.chkDangKD.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDangKD.Location = new System.Drawing.Point(522, 13);
            this.chkDangKD.Name = "chkDangKD";
            this.chkDangKD.Size = new System.Drawing.Size(111, 29);
            this.chkDangKD.TabIndex = 3;
            this.chkDangKD.Text = "Đang KD";
            this.chkDangKD.UseVisualStyleBackColor = true;
            // 
            // cboLoctheonhom
            // 
            this.cboLoctheonhom.FormattingEnabled = true;
            this.cboLoctheonhom.Location = new System.Drawing.Point(296, 11);
            this.cboLoctheonhom.Name = "cboLoctheonhom";
            this.cboLoctheonhom.Size = new System.Drawing.Size(176, 33);
            this.cboLoctheonhom.TabIndex = 2;
            // 
            // txtTimkiem
            // 
            this.txtTimkiem.Location = new System.Drawing.Point(71, 11);
            this.txtTimkiem.Name = "txtTimkiem";
            this.txtTimkiem.Size = new System.Drawing.Size(174, 31);
            this.txtTimkiem.TabIndex = 1;
            // 
            // lblLoc
            // 
            this.lblLoc.AutoSize = true;
            this.lblLoc.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoc.Location = new System.Drawing.Point(11, 17);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(52, 25);
            this.lblLoc.TabIndex = 0;
            this.lblLoc.Text = "Tìm: ";
            // 
            // pnlDanhSachMon
            // 
            this.pnlDanhSachMon.BackColor = System.Drawing.Color.White;
            this.pnlDanhSachMon.Controls.Add(this.btnXoamon);
            this.pnlDanhSachMon.Controls.Add(this.btnNgungKinhDoanh);
            this.pnlDanhSachMon.Controls.Add(this.btnSuaMon);
            this.pnlDanhSachMon.Controls.Add(this.btnThemMon);
            this.pnlDanhSachMon.Controls.Add(this.DataGridViewDanhSach);
            this.pnlDanhSachMon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDanhSachMon.Location = new System.Drawing.Point(11, 71);
            this.pnlDanhSachMon.Name = "pnlDanhSachMon";
            this.pnlDanhSachMon.Padding = new System.Windows.Forms.Padding(8);
            this.pnlDanhSachMon.Size = new System.Drawing.Size(696, 616);
            this.pnlDanhSachMon.TabIndex = 1;
            // 
            // DataGridViewDanhSach
            // 
            this.DataGridViewDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DataGridViewDanhSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DataGridViewDanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridViewDanhSach.Location = new System.Drawing.Point(8, 8);
            this.DataGridViewDanhSach.Name = "DataGridViewDanhSach";
            this.DataGridViewDanhSach.RowHeadersWidth = 62;
            this.DataGridViewDanhSach.RowTemplate.Height = 28;
            this.DataGridViewDanhSach.Size = new System.Drawing.Size(680, 471);
            this.DataGridViewDanhSach.TabIndex = 0;
            // 
            // pnlChiTietMon
            // 
            this.pnlChiTietMon.BackColor = System.Drawing.Color.White;
            this.pnlChiTietMon.Controls.Add(this.tabChiTietMon);
            this.pnlChiTietMon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChiTietMon.Location = new System.Drawing.Point(713, 11);
            this.pnlChiTietMon.Name = "pnlChiTietMon";
            this.pnlChiTietMon.Padding = new System.Windows.Forms.Padding(8);
            this.tlpDoUongRoot.SetRowSpan(this.pnlChiTietMon, 2);
            this.pnlChiTietMon.Size = new System.Drawing.Size(462, 676);
            this.pnlChiTietMon.TabIndex = 2;
            // 
            // tabChiTietMon
            // 
            this.tabChiTietMon.Controls.Add(this.tpThongTinMon);
            this.tabChiTietMon.Controls.Add(this.tpCongThuc);
            this.tabChiTietMon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabChiTietMon.ItemSize = new System.Drawing.Size(155, 40);
            this.tabChiTietMon.Location = new System.Drawing.Point(8, 8);
            this.tabChiTietMon.Name = "tabChiTietMon";
            this.tabChiTietMon.Padding = new System.Drawing.Point(25, 6);
            this.tabChiTietMon.SelectedIndex = 0;
            this.tabChiTietMon.Size = new System.Drawing.Size(446, 660);
            this.tabChiTietMon.TabIndex = 0;
            // 
            // tpThongTinMon
            // 
            this.tpThongTinMon.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tpThongTinMon.Location = new System.Drawing.Point(4, 44);
            this.tpThongTinMon.Name = "tpThongTinMon";
            this.tpThongTinMon.Padding = new System.Windows.Forms.Padding(3);
            this.tpThongTinMon.Size = new System.Drawing.Size(438, 612);
            this.tpThongTinMon.TabIndex = 0;
            this.tpThongTinMon.Text = "Thông tin món";
            // 
            // tpCongThuc
            // 
            this.tpCongThuc.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.tpCongThuc.Location = new System.Drawing.Point(4, 44);
            this.tpCongThuc.Name = "tpCongThuc";
            this.tpCongThuc.Padding = new System.Windows.Forms.Padding(3);
            this.tpCongThuc.Size = new System.Drawing.Size(438, 612);
            this.tpCongThuc.TabIndex = 1;
            this.tpCongThuc.Text = "Công thức";
            // 
            // tpNhomMon
            // 
            this.tpNhomMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.tpNhomMon.Location = new System.Drawing.Point(4, 42);
            this.tpNhomMon.Name = "tpNhomMon";
            this.tpNhomMon.Padding = new System.Windows.Forms.Padding(3);
            this.tpNhomMon.Size = new System.Drawing.Size(1192, 704);
            this.tpNhomMon.TabIndex = 1;
            this.tpNhomMon.Text = "Nhóm món";
            // 
            // btnThemMon
            // 
            this.btnThemMon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThemMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(127)))), ((int)(((byte)(53)))));
            this.btnThemMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemMon.ForeColor = System.Drawing.Color.White;
            this.btnThemMon.Location = new System.Drawing.Point(15, 520);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(142, 44);
            this.btnThemMon.TabIndex = 1;
            this.btnThemMon.Text = "+  Thêm món";
            this.btnThemMon.UseVisualStyleBackColor = false;
            // 
            // btnSuaMon
            // 
            this.btnSuaMon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSuaMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(70)))), ((int)(((byte)(53)))));
            this.btnSuaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuaMon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSuaMon.ForeColor = System.Drawing.Color.White;
            this.btnSuaMon.Location = new System.Drawing.Point(183, 520);
            this.btnSuaMon.Name = "btnSuaMon";
            this.btnSuaMon.Size = new System.Drawing.Size(133, 44);
            this.btnSuaMon.TabIndex = 2;
            this.btnSuaMon.Text = "✎  Sửa món";
            this.btnSuaMon.UseVisualStyleBackColor = false;
            // 
            // btnNgungKinhDoanh
            // 
            this.btnNgungKinhDoanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNgungKinhDoanh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.btnNgungKinhDoanh.FlatAppearance.BorderSize = 0;
            this.btnNgungKinhDoanh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNgungKinhDoanh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNgungKinhDoanh.ForeColor = System.Drawing.Color.White;
            this.btnNgungKinhDoanh.Location = new System.Drawing.Point(344, 520);
            this.btnNgungKinhDoanh.Name = "btnNgungKinhDoanh";
            this.btnNgungKinhDoanh.Size = new System.Drawing.Size(145, 44);
            this.btnNgungKinhDoanh.TabIndex = 3;
            this.btnNgungKinhDoanh.Text = "⊖  Ngừng KD";
            this.btnNgungKinhDoanh.UseVisualStyleBackColor = false;
            // 
            // btnXoamon
            // 
            this.btnXoamon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoamon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(247)))));
            this.btnXoamon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(106)))), ((int)(((byte)(99)))));
            this.btnXoamon.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(232)))), ((int)(((byte)(230)))));
            this.btnXoamon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(211)))), ((int)(((byte)(208)))));
            this.btnXoamon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoamon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoamon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(38)))), ((int)(((byte)(30)))));
            this.btnXoamon.Location = new System.Drawing.Point(522, 520);
            this.btnXoamon.Name = "btnXoamon";
            this.btnXoamon.Size = new System.Drawing.Size(140, 44);
            this.btnXoamon.TabIndex = 4;
            this.btnXoamon.Text = "🗑 Xóa món";
            this.btnXoamon.UseVisualStyleBackColor = false;
            // 
            // UcQuanLyMon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.Controls.Add(this.tabDanhMuc);
            this.Name = "UcQuanLyMon";
            this.Size = new System.Drawing.Size(1200, 750);
            this.tabDanhMuc.ResumeLayout(false);
            this.tpDoUong.ResumeLayout(false);
            this.tlpDoUongRoot.ResumeLayout(false);
            this.pnlBoLoc.ResumeLayout(false);
            this.pnlBoLoc.PerformLayout();
            this.pnlDanhSachMon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridViewDanhSach)).EndInit();
            this.pnlChiTietMon.ResumeLayout(false);
            this.tabChiTietMon.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabDanhMuc;
        private System.Windows.Forms.TabPage tpDoUong;
        private System.Windows.Forms.TabPage tpNhomMon;
        private System.Windows.Forms.TableLayoutPanel tlpDoUongRoot;
        private System.Windows.Forms.Panel pnlBoLoc;
        private System.Windows.Forms.Panel pnlDanhSachMon;
        private System.Windows.Forms.Panel pnlChiTietMon;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.TabControl tabChiTietMon;
        private System.Windows.Forms.TabPage tpThongTinMon;
        private System.Windows.Forms.TabPage tpCongThuc;
        private System.Windows.Forms.CheckBox chkDangKD;
        private System.Windows.Forms.ComboBox cboLoctheonhom;
        private System.Windows.Forms.TextBox txtTimkiem;
        private System.Windows.Forms.DataGridView DataGridViewDanhSach;
        private System.Windows.Forms.Button btnXoamon;
        private System.Windows.Forms.Button btnNgungKinhDoanh;
        private System.Windows.Forms.Button btnSuaMon;
        private System.Windows.Forms.Button btnThemMon;
    }
}
