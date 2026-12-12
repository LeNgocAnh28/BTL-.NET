using System;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    // Trang "Quản lý Ca làm việc" trên FrmMain: 2 tab.
    // Giao diện (TabControl + 2 tab) nằm trong QuanLyCaControl.Designer.cs.
    // Cách dùng: panelContent.Controls.Add(new QuanLyCaControl());
    public partial class QuanLyCaControl : UserControl
    {
        public QuanLyCaControl()
        {
            InitializeComponent();

            // Tab danh mục loại ca chỉ dành cho Admin (service cũng kiểm tra lại quyền khi lưu/xóa)
            if (!UiTheme.IsDesigning(this) && !AuthorizationService.HasPermission(Permission.ManageShiftTypes))
                tabs.TabPages.Remove(tabPageLoaiCa);
        }

        private void tabs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!UiTheme.IsDesigning(this))
                RefreshData();
        }

        // FrmMain gọi khi bấm nút "Làm mới trang"
        public void RefreshData()
        {
            if (tabs.SelectedTab == tabPageLoaiCa) tabLoaiCa.RefreshData();
            else tabPhienCa.RefreshData();
        }
    }
}
