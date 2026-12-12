using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    // Tab "Quản lý Phiên ca (Mở / Đóng ca)".
    // Giao diện nằm trong PhienCaTab.Designer.cs -> mở bằng Design view.
    public partial class PhienCaTab : UserControl
    {
        private ShiftInfo _current;

        public PhienCaTab()
        {
            InitializeComponent();
            UiTheme.AttachDisabledLook(btnMo, btnDong, btnLamMoi);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!UiTheme.IsDesigning(this))
                RefreshData();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        // ---------- Dữ liệu ----------
        public void RefreshData()
        {
            try
            {
                LoadShiftTypes();
                _current = ShiftService.GetCurrentShift();
                ShowStatus();

                grid.DataSource = ShiftService.GetSessions();
                SetFormat("ThoiGianMo", "dd/MM/yyyy HH:mm");
                SetFormat("ThoiGianDong", "dd/MM/yyyy HH:mm");
                SetFormat("DoanhThu", "N0");
                if (grid.Columns.Contains("ThoiGianDong"))
                    grid.Columns["ThoiGianDong"].DefaultCellStyle.NullValue = "-";
                grid.ClearSelection();
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        private void SetFormat(string column, string format)
        {
            if (grid.Columns.Contains(column))
                grid.Columns[column].DefaultCellStyle.Format = format;
        }

        private void LoadShiftTypes()
        {
            object selected = cboCa.SelectedValue;
            cboCa.DataSource = ShiftService.GetShiftTypes();
            cboCa.DisplayMember = "HienThi";
            cboCa.ValueMember = "MaCa";
            if (selected != null)
                cboCa.SelectedValue = selected;
        }

        private void ShowStatus()
        {
            bool canOpenClose = AuthorizationService.HasPermission(Permission.OpenCloseShift);

            if (_current == null)
            {
                lblStatus.Text = "Hiện chưa có ca nào đang mở";
                lblStatus.ForeColor = UiTheme.Red;
            }
            else
            {
                lblStatus.Text = string.Format(
                    "Đang mở: {0} ({1}) | Mở lúc {2:HH:mm dd/MM} bởi {3} | {4} HD ({5:N0} đ)",
                    _current.MaPhienCa, _current.TenCa, _current.ThoiGianMo,
                    _current.TenNhanVienMo, _current.SoHoaDon, _current.DoanhThu);
                lblStatus.ForeColor = UiTheme.Green;
            }

            // Chỉ mở được khi chưa có ca nào mở; chỉ đóng được khi đang có ca mở
            btnMo.Enabled = canOpenClose && _current == null && cboCa.Items.Count > 0;
            cboCa.Enabled = btnMo.Enabled;
            btnDong.Enabled = canOpenClose && _current != null;
        }

        // ---------- Thao tác ----------
        private void btnMo_Click(object sender, EventArgs e)
        {
            if (cboCa.SelectedValue == null)
            {
                UiTheme.Warn(this, "Vui lòng chọn loại ca cần mở.");
                return;
            }

            try
            {
                string id = ShiftService.OpenShift(Convert.ToString(cboCa.SelectedValue));
                UiTheme.Info(this, "Đã mở ca " + id + ".");
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
            RefreshData();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            // lấy lại trạng thái mới nhất phòng khi máy khác vừa đóng ca
            try
            {
                _current = ShiftService.GetCurrentShift();
                if (_current == null)
                {
                    UiTheme.Warn(this, "Hiện không có ca nào đang mở.");
                    RefreshData();
                    return;
                }

                int openOrders = ShiftService.CountOpenOrders();
                string msg = string.Format(
                    "Đóng ca {0} ({1})?\nSố hóa đơn: {2} - Doanh thu: {3:N0} đ.",
                    _current.MaPhienCa, _current.TenCa, _current.SoHoaDon, _current.DoanhThu);
                if (openOrders > 0)
                    msg += string.Format(
                        "\n\nCòn {0} phiếu gọi món chưa thanh toán, chúng sẽ không tính vào doanh thu của ca này.",
                        openOrders);

                if (!UiTheme.Confirm(this, msg))
                    return;

                ShiftService.CloseShift(_current.MaPhienCa);
                UiTheme.Info(this, "Đã đóng ca " + _current.MaPhienCa + ".");
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
            RefreshData();
        }
    }
}
