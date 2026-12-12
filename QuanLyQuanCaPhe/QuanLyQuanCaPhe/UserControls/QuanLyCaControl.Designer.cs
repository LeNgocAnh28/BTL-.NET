namespace QuanLyQuanCaPhe.UserControls
{
    partial class QuanLyCaControl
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
            this.tabPhienCa = new QuanLyQuanCaPhe.UserControls.PhienCaTab();
            this.tabPagePhienCa = new System.Windows.Forms.TabPage();
            this.tabLoaiCa = new QuanLyQuanCaPhe.UserControls.LoaiCaTab();
            this.tabPageLoaiCa = new System.Windows.Forms.TabPage();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabPagePhienCa.SuspendLayout();
            this.tabPageLoaiCa.SuspendLayout();
            this.tabs.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPhienCa
            // 
            this.tabPhienCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPhienCa.Name = "tabPhienCa";
            this.tabPhienCa.Size = new System.Drawing.Size(1092, 608);
            // 
            // tabPagePhienCa
            // 
            this.tabPagePhienCa.BackColor = System.Drawing.Color.FromArgb(250, 248, 246);
            this.tabPagePhienCa.Location = new System.Drawing.Point(4, 29);
            this.tabPagePhienCa.Name = "tabPagePhienCa";
            this.tabPagePhienCa.Size = new System.Drawing.Size(1092, 608);
            this.tabPagePhienCa.Text = "Quản lý Phiên ca (Mở / Đóng ca)";
            this.tabPagePhienCa.Controls.Add(this.tabPhienCa);
            // 
            // tabLoaiCa
            // 
            this.tabLoaiCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabLoaiCa.Name = "tabLoaiCa";
            this.tabLoaiCa.Size = new System.Drawing.Size(1092, 608);
            // 
            // tabPageLoaiCa
            // 
            this.tabPageLoaiCa.BackColor = System.Drawing.Color.FromArgb(250, 248, 246);
            this.tabPageLoaiCa.Location = new System.Drawing.Point(4, 29);
            this.tabPageLoaiCa.Name = "tabPageLoaiCa";
            this.tabPageLoaiCa.Size = new System.Drawing.Size(1092, 608);
            this.tabPageLoaiCa.Text = "Danh mục Loại ca (Admin)";
            this.tabPageLoaiCa.Controls.Add(this.tabLoaiCa);
            // 
            // tabs
            // 
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.tabs.Name = "tabs";
            this.tabs.Padding = new System.Drawing.Point(10, 4);
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(1100, 640);
            this.tabs.Controls.Add(this.tabPagePhienCa);
            this.tabs.Controls.Add(this.tabPageLoaiCa);
            this.tabs.SelectedIndexChanged += new System.EventHandler(this.tabs_SelectedIndexChanged);
            // 
            // QuanLyCaControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(250, 248, 246);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Name = "QuanLyCaControl";
            this.Size = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.tabs);
            this.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.tabPageLoaiCa.ResumeLayout(false);
            this.tabPagePhienCa.ResumeLayout(false);
        }

        #endregion

        private QuanLyQuanCaPhe.UserControls.PhienCaTab tabPhienCa;
        private System.Windows.Forms.TabPage tabPagePhienCa;
        private QuanLyQuanCaPhe.UserControls.LoaiCaTab tabLoaiCa;
        private System.Windows.Forms.TabPage tabPageLoaiCa;
        private System.Windows.Forms.TabControl tabs;
    }
}
