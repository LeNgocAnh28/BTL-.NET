namespace QuanLyQuanCaPhe.Forms
{
    partial class FrmDangNhap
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlThuongHieu = new System.Windows.Forms.Panel();
            this.pnlVienThuongHieu = new System.Windows.Forms.Panel();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblTenQuan = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.pnlTheDangNhap = new System.Windows.Forms.Panel();
            this.tlpDangNhap = new System.Windows.Forms.TableLayoutPanel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.pnlThuongHieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlNoiDung.SuspendLayout();
            this.pnlTheDangNhap.SuspendLayout();
            this.tlpDangNhap.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlThuongHieu
            // 
            this.pnlThuongHieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(58)))), ((int)(((byte)(36)))));
            this.pnlThuongHieu.Controls.Add(this.pnlVienThuongHieu);
            this.pnlThuongHieu.Controls.Add(this.lblSlogan);
            this.pnlThuongHieu.Controls.Add(this.lblTenQuan);
            this.pnlThuongHieu.Controls.Add(this.picLogo);
            this.pnlThuongHieu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlThuongHieu.Location = new System.Drawing.Point(0, 0);
            this.pnlThuongHieu.Name = "pnlThuongHieu";
            this.pnlThuongHieu.Size = new System.Drawing.Size(242, 360);
            this.pnlThuongHieu.TabIndex = 0;
            // 
            // pnlVienThuongHieu
            // 
            this.pnlVienThuongHieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.pnlVienThuongHieu.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlVienThuongHieu.Location = new System.Drawing.Point(240, 0);
            this.pnlVienThuongHieu.Name = "pnlVienThuongHieu";
            this.pnlVienThuongHieu.Size = new System.Drawing.Size(2, 360);
            this.pnlVienThuongHieu.TabIndex = 3;
            // 
            // lblSlogan
            // 
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSlogan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(221)))), ((int)(((byte)(200)))));
            this.lblSlogan.Location = new System.Drawing.Point(16, 214);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(208, 48);
            this.lblSlogan.TabIndex = 2;
            this.lblSlogan.Text = "Quản lý quán cà phê dễ dàng hơn mỗi ngày!";
            this.lblSlogan.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblTenQuan
            // 
            this.lblTenQuan.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(245)))), ((int)(((byte)(236)))));
            this.lblTenQuan.Location = new System.Drawing.Point(10, 176);
            this.lblTenQuan.Name = "lblTenQuan";
            this.lblTenQuan.Size = new System.Drawing.Size(220, 32);
            this.lblTenQuan.TabIndex = 1;
            this.lblTenQuan.Text = "Aura Coffee";
            this.lblTenQuan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::QuanLyQuanCaPhe.Properties.Resources.Minimalist_Coffee_Cup_Icon;
            this.picLogo.Location = new System.Drawing.Point(72, 72);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(96, 96);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // pnlNoiDung
            // 
            this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.pnlNoiDung.Controls.Add(this.pnlTheDangNhap);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(242, 0);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Padding = new System.Windows.Forms.Padding(26);
            this.pnlNoiDung.Size = new System.Drawing.Size(438, 360);
            this.pnlNoiDung.TabIndex = 1;
            // 
            // pnlTheDangNhap
            // 
            this.pnlTheDangNhap.BackColor = System.Drawing.Color.White;
            this.pnlTheDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTheDangNhap.Controls.Add(this.tlpDangNhap);
            this.pnlTheDangNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTheDangNhap.Location = new System.Drawing.Point(26, 26);
            this.pnlTheDangNhap.Name = "pnlTheDangNhap";
            this.pnlTheDangNhap.Padding = new System.Windows.Forms.Padding(22, 18, 22, 18);
            this.pnlTheDangNhap.Size = new System.Drawing.Size(386, 308);
            this.pnlTheDangNhap.TabIndex = 0;
            // 
            // tlpDangNhap
            // 
            this.tlpDangNhap.AutoSize = true;
            this.tlpDangNhap.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpDangNhap.ColumnCount = 2;
            this.tlpDangNhap.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDangNhap.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDangNhap.Controls.Add(this.lblTieuDe, 0, 0);
            this.tlpDangNhap.Controls.Add(this.lblTenDangNhap, 0, 1);
            this.tlpDangNhap.Controls.Add(this.txtTenDangNhap, 0, 2);
            this.tlpDangNhap.Controls.Add(this.lblMatKhau, 0, 3);
            this.tlpDangNhap.Controls.Add(this.txtMatKhau, 0, 4);
            this.tlpDangNhap.Controls.Add(this.chkHienMatKhau, 0, 5);
            this.tlpDangNhap.Controls.Add(this.btnDangNhap, 0, 6);
            this.tlpDangNhap.Controls.Add(this.btnThoat, 1, 6);
            this.tlpDangNhap.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpDangNhap.Location = new System.Drawing.Point(22, 18);
            this.tlpDangNhap.Name = "tlpDangNhap";
            this.tlpDangNhap.RowCount = 7;
            this.tlpDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tlpDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpDangNhap.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpDangNhap.Size = new System.Drawing.Size(340, 248);
            this.tlpDangNhap.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.tlpDangNhap.SetColumnSpan(this.lblTieuDe, 2);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(340, 42);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "ĐĂNG NHẬP";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTenDangNhap
            // 
            this.lblTenDangNhap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTenDangNhap.AutoSize = true;
            this.tlpDangNhap.SetColumnSpan(this.lblTenDangNhap, 2);
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblTenDangNhap.Location = new System.Drawing.Point(0, 51);
            this.lblTenDangNhap.Margin = new System.Windows.Forms.Padding(0);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(104, 17);
            this.lblTenDangNhap.TabIndex = 1;
            this.lblTenDangNhap.Text = "Tên đăng nhập:";
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpDangNhap.SetColumnSpan(this.txtTenDangNhap, 2);
            this.txtTenDangNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenDangNhap.Location = new System.Drawing.Point(0, 72);
            this.txtTenDangNhap.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(340, 25);
            this.txtTenDangNhap.TabIndex = 0;
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMatKhau.AutoSize = true;
            this.tlpDangNhap.SetColumnSpan(this.lblMatKhau, 2);
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.lblMatKhau.Location = new System.Drawing.Point(0, 113);
            this.lblMatKhau.Margin = new System.Windows.Forms.Padding(0);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(70, 17);
            this.lblMatKhau.TabIndex = 2;
            this.lblMatKhau.Text = "Mật khẩu:";
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tlpDangNhap.SetColumnSpan(this.txtMatKhau, 2);
            this.txtMatKhau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatKhau.Location = new System.Drawing.Point(0, 134);
            this.txtMatKhau.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(340, 25);
            this.txtMatKhau.TabIndex = 1;
            // 
            // chkHienMatKhau
            // 
            this.chkHienMatKhau.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkHienMatKhau.AutoSize = true;
            this.tlpDangNhap.SetColumnSpan(this.chkHienMatKhau, 2);
            this.chkHienMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHienMatKhau.Location = new System.Drawing.Point(0, 172);
            this.chkHienMatKhau.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.Size = new System.Drawing.Size(110, 21);
            this.chkHienMatKhau.TabIndex = 2;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(64)))), ((int)(((byte)(55)))));
            this.btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDangNhap.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(39)))), ((int)(((byte)(35)))));
            this.btnDangNhap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(52)))), ((int)(((byte)(46)))));
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.Location = new System.Drawing.Point(0, 210);
            this.btnDangNhap.Margin = new System.Windows.Forms.Padding(0, 10, 5, 0);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(165, 38);
            this.btnDangNhap.TabIndex = 3;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.Location = new System.Drawing.Point(175, 210);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(5, 10, 0, 0);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(165, 38);
            this.btnThoat.TabIndex = 4;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // FrmDangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(680, 360);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlThuongHieu);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - Aura Coffee";
            this.pnlThuongHieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlNoiDung.ResumeLayout(false);
            this.pnlTheDangNhap.ResumeLayout(false);
            this.pnlTheDangNhap.PerformLayout();
            this.tlpDangNhap.ResumeLayout(false);
            this.tlpDangNhap.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlThuongHieu;
        private System.Windows.Forms.Panel pnlVienThuongHieu;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTenQuan;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.Panel pnlTheDangNhap;
        private System.Windows.Forms.TableLayoutPanel tlpDangNhap;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Button btnThoat;
    }
}
