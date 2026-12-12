using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    // Tab "Ma trận Phân quyền": chỉ xem, đọc trực tiếp từ AuthorizationService nên luôn khớp với quyền thật.
    // Giao diện nằm trong MaTranQuyenTab.Designer.cs -> mở bằng Design view.
    public partial class MaTranQuyenTab : UserControl
    {
        private static readonly UserRole[] Roles =
            { UserRole.Admin, UserRole.ThuNgan, UserRole.PhucVu, UserRole.QuanLyKho };

        private static readonly string[] RoleTitles =
            { "Admin", "Thu ngân", "Phục vụ", "Quản lý kho" };

        private static readonly Dictionary<Permission, string> Names =
            new Dictionary<Permission, string>
            {
                { Permission.ManageEmployees, "Quản lý nhân viên" },
                { Permission.ManageAccounts, "Quản lý tài khoản & phân quyền" },
                { Permission.ManageMenuGroups, "Quản lý nhóm món & món" },
                { Permission.ManageShiftTypes, "Quản lý danh mục loại ca" },
                { Permission.ViewShiftSessions, "Xem phiên ca" },
                { Permission.ManageTables, "Quản lý bàn" },
                { Permission.ViewTableStatus, "Xem trạng thái bàn" },
                { Permission.ManageIngredients, "Quản lý nguyên liệu" },
                { Permission.ManageRecipes, "Quản lý công thức" },
                { Permission.LookupRecipes, "Tra cứu công thức" },
                { Permission.ManageUnconfirmedReceipts, "Lập/sửa phiếu nhập chưa xác nhận" },
                { Permission.CreateOrUpdateOrders, "Lập/cập nhật phiếu gọi món" },
                { Permission.LookupOrders, "Tra cứu phiếu gọi món" },
                { Permission.ConfirmPreparation, "Xác nhận chế biến" },
                { Permission.CancelUnpreparedItems, "Hủy món chưa chế biến" },
                { Permission.CancelPreparedItems, "Hủy món đã chế biến" },
                { Permission.CancelOrdersWithPreparedItems, "Hủy phiếu có món đã chế biến" },
                { Permission.PayInvoices, "Thanh toán hóa đơn" },
                { Permission.LookupInvoices, "Tra cứu hóa đơn" },
                { Permission.ViewRevenueByCashierAndShift, "Xem doanh thu theo thu ngân / ca" },
                { Permission.ViewWholeRestaurantRevenue, "Xem doanh thu toàn quán" },
                { Permission.ViewBestSellingItems, "Xem món bán chạy" },
                { Permission.ViewIngredientReports, "Xem báo cáo nguyên liệu" },
                { Permission.OpenCloseShift, "Mở / đóng ca" },
                { Permission.ViewInventoryWasteReports, "Xem báo cáo hao hụt kho" }
            };

        private const string Yes = "✓";
        private const string No = "–";

        public MaTranQuyenTab()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!UiTheme.IsDesigning(this))
                RefreshData();
        }

        public void RefreshData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Chức năng");
            foreach (string title in RoleTitles)
                dt.Columns.Add(title);

            foreach (Permission p in Enum.GetValues(typeof(Permission)))
            {
                DataRow row = dt.NewRow();
                string name;
                row[0] = Names.TryGetValue(p, out name) ? name : p.ToString();
                for (int i = 0; i < Roles.Length; i++)
                    row[i + 1] = AuthorizationService.RoleHasPermission(Roles[i], p) ? Yes : No;
                dt.Rows.Add(row);
            }

            grid.DataSource = dt;
            grid.Columns[0].FillWeight = 220;
            for (int i = 1; i < grid.Columns.Count; i++)
            {
                grid.Columns[i].FillWeight = 60;
                grid.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            grid.ClearSelection();
        }

        // Tô màu ô: ✓ xanh đậm, – xám
        private void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 1) return;
            bool granted = Convert.ToString(e.Value) == Yes;
            e.CellStyle.ForeColor = granted ? UiTheme.Green : Color.FromArgb(170, 165, 160);
            if (granted) e.CellStyle.Font = UiTheme.BoldFont;
        }
    }
}
