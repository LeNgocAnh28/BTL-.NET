using System;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    // Trang "Nhân viên & Tài khoản" trên FrmMain: 3 tab.
    // Giao diện (TabControl + 3 tab) nằm trong NhanVienTaiKhoanControl.Designer.cs.
    // Cách dùng: panelContent.Controls.Add(new NhanVienTaiKhoanControl());
    public partial class NhanVienTaiKhoanControl : UserControl
    {
        public NhanVienTaiKhoanControl()
        {
            InitializeComponent();
        }

        // sang tab nào thì nạp lại dữ liệu tab đó (vd. vừa thêm nhân viên mới)
        private void tabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!UiTheme.IsDesigning(this))
                RefreshData();
        }

        // FrmMain gọi khi bấm nút "Làm mới trang"
        public void RefreshData()
        {
            switch (tabs.SelectedIndex)
            {
                case 0: tabNhanVien.RefreshData(); break;
                case 1: tabTaiKhoan.RefreshData(); break;
                case 2: tabMaTran.RefreshData(); break;
            }
        }
    }
}
