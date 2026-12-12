namespace QuanLyQuanCaPhe.UserControls
{
    partial class NhanVienTaiKhoanControl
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
            this.tabNhanVien = new QuanLyQuanCaPhe.UserControls.NhanVienTab();
            this.tabPageNhanVien = new System.Windows.Forms.TabPage();
            this.tabTaiKhoan = new QuanLyQuanCaPhe.UserControls.TaiKhoanTab();
            this.tabPageTaiKhoan = new System.Windows.Forms.TabPage();
            this.tabMaTran = new QuanLyQuanCaPhe.UserControls.MaTranQuyenTab();
            this.tabPageMaTran = new System.Windows.Forms.TabPage();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabPageNhanVien.SuspendLayout();
            this.tabPageTaiKhoan.SuspendLayout();
            this.tabPageMaTran.SuspendLayout();
            this.tabs.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabNhanVien
            // 
            this.tabNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabNhanVien.Name = "tabNhanVien";
            this.tabNhanVien.Size = new System.Drawing.Size(1092, 608);
            // 
            // tabPageNhanVien
            // 
            this.tabPageNhanVien.BackColor = System.Drawing.Color.FromArgb(250, 248, 246);
            this.tabPageNhanVien.Location = new System.Drawing.Point(4, 29);
            this.tabPageNhanVien.Name = "tabPageNhanVien";
            this.tabPageNhanVien.Size = new System.Drawing.Size(1092, 608);
            this.tabPageNhanVien.Text = "Quản lý Nhân viên";
            this.tabPageNhanVien.Controls.Add(this.tabNhanVien);
            // 
            // tabTaiKhoan
            // 
            this.tabTaiKhoan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabTaiKhoan.Name = "tabTaiKhoan";
            this.tabTaiKhoan.Size = new System.Drawing.Size(1092, 608);
            // 
            // tabPageTaiKhoan
            // 
            this.tabPageTaiKhoan.BackColor = System.Drawing.Color.FromArgb(250, 248, 246);
            this.tabPageTaiKhoan.Location = new System.Drawing.Point(4, 29);
            this.tabPageTaiKhoan.Name = "tabPageTaiKhoan";
            this.tabPageTaiKhoan.Size = new System.Drawing.Size(1092, 608);
            this.tabPageTaiKhoan.Text = "Tài khoản & Phân quyền";
            this.tabPageTaiKhoan.Controls.Add(this.tabTaiKhoan);
            // 
            // tabMaTran
            // 
            this.tabMaTran.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMaTran.Name = "tabMaTran";
            this.tabMaTran.Size = new System.Drawing.Size(1092, 608);
            // 
            // tabPageMaTran
            // 
            this.tabPageMaTran.BackColor = System.Drawing.Color.FromArgb(250, 248, 246);
            this.tabPageMaTran.Location = new System.Drawing.Point(4, 29);
            this.tabPageMaTran.Name = "tabPageMaTran";
            this.tabPageMaTran.Size = new System.Drawing.Size(1092, 608);
            this.tabPageMaTran.Text = "Ma trận Phân quyền";
            this.tabPageMaTran.Controls.Add(this.tabMaTran);
            // 
            // tabs
            // 
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.tabs.Name = "tabs";
            this.tabs.Padding = new System.Drawing.Point(10, 4);
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(1100, 640);
            this.tabs.Controls.Add(this.tabPageNhanVien);
            this.tabs.Controls.Add(this.tabPageTaiKhoan);
            this.tabs.Controls.Add(this.tabPageMaTran);
            this.tabs.SelectedIndexChanged += new System.EventHandler(this.tabs_SelectedIndexChanged);
            // 
            // NhanVienTaiKhoanControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(250, 248, 246);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Name = "NhanVienTaiKhoanControl";
            this.Size = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.tabs);
            this.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.tabPageMaTran.ResumeLayout(false);
            this.tabPageTaiKhoan.ResumeLayout(false);
            this.tabPageNhanVien.ResumeLayout(false);
        }

        #endregion

        private QuanLyQuanCaPhe.UserControls.NhanVienTab tabNhanVien;
        private System.Windows.Forms.TabPage tabPageNhanVien;
        private QuanLyQuanCaPhe.UserControls.TaiKhoanTab tabTaiKhoan;
        private System.Windows.Forms.TabPage tabPageTaiKhoan;
        private QuanLyQuanCaPhe.UserControls.MaTranQuyenTab tabMaTran;
        private System.Windows.Forms.TabPage tabPageMaTran;
        private System.Windows.Forms.TabControl tabs;
    }
}
