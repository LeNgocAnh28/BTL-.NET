using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    // Tab "Quản lý Nhân viên".
    // Giao diện nằm trong NhanVienTab.Designer.cs -> mở bằng Design view (chuột phải > View Designer).
    public partial class NhanVienTab : UserControl
    {
        private bool _loading;
        private bool _isNew = true;
        private string _origStatus = EmployeeService.DangLam;

        public NhanVienTab()
        {
            InitializeComponent();

            // MaxDate phải đặt lúc chạy: đặt trong Designer sẽ bị "đóng băng" theo ngày thiết kế
            dtpNgaySinh.MaxDate = DateTime.Today;
            dtpNgayVaoLam.MaxDate = DateTime.Today;
            UiTheme.AttachDisabledLook(btnMoi, btnLuu);

            // Dữ liệu cố định cho 2 combo trạng thái (đặt _loading để không kích hoạt nạp dữ liệu)
            _loading = true;
            cboFilter.Items.Add("Tất cả");
            cboFilter.Items.AddRange(EmployeeService.Statuses);
            cboFilter.SelectedIndex = 0;
            cboTrangThai.Items.AddRange(EmployeeService.Statuses);
            _loading = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (UiTheme.IsDesigning(this)) return;

            bool canManage = AuthorizationService.HasPermission(Permission.ManageEmployees);
            btnLuu.Enabled = canManage;
            btnMoi.Enabled = canManage;
            LoadData(null);
        }

        public void RefreshData()
        {
            LoadData(CurrentId());
        }

        // ---------- Sự kiện giao diện (được nối trong Designer) ----------
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (!_loading) LoadData(CurrentId());
        }

        private void cboFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loading) LoadData(CurrentId());
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (!_loading) ShowSelected();
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            StartNew();
        }

        // ---------- Dữ liệu ----------
        private string CurrentId()
        {
            if (_isNew || grid == null || grid.CurrentRow == null) return null;
            return txtMa.Text;
        }

        private void LoadData(string keepId)
        {
            _loading = true;
            try
            {
                string status = cboFilter.SelectedIndex <= 0 ? "" : (string)cboFilter.SelectedItem;
                grid.DataSource = EmployeeService.Search(txtSearch.Text, status);

                if (grid.Columns.Contains("NgaySinh"))
                    grid.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                if (grid.Columns.Contains("NgayVaoLam"))
                    grid.Columns["NgayVaoLam"].DefaultCellStyle.Format = "dd/MM/yyyy";

                SelectRow(keepId);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
            finally
            {
                _loading = false;
            }
            ShowSelected();
        }

        private void SelectRow(string id)
        {
            if (grid.Rows.Count == 0) return;

            DataGridViewRow target = grid.Rows[0];
            if (id != null)
            {
                foreach (DataGridViewRow r in grid.Rows)
                {
                    if ((string)r.Cells["MaNhanVien"].Value == id)
                    {
                        target = r;
                        break;
                    }
                }
            }
            grid.ClearSelection();
            grid.CurrentCell = target.Cells[0];
            target.Selected = true;
        }

        private void ShowSelected()
        {
            DataGridViewRow row = grid.CurrentRow;
            if (row == null || !row.Selected)
            {
                StartNew();
                return;
            }

            _isNew = false;
            txtMa.Text = Convert.ToString(row.Cells["MaNhanVien"].Value);
            txtHoTen.Text = Convert.ToString(row.Cells["HoTen"].Value);
            txtSdt.Text = Convert.ToString(row.Cells["SoDienThoai"].Value);
            dtpNgaySinh.Value = ClampDate((DateTime)row.Cells["NgaySinh"].Value);
            dtpNgayVaoLam.Value = ClampDate((DateTime)row.Cells["NgayVaoLam"].Value);
            _origStatus = Convert.ToString(row.Cells["TrangThaiLamViec"].Value);
            cboTrangThai.SelectedItem = _origStatus;
        }

        private static DateTime ClampDate(DateTime d)
        {
            if (d > DateTime.Today) return DateTime.Today;
            if (d < new DateTime(1753, 1, 1)) return new DateTime(1753, 1, 1);
            return d;
        }

        private void StartNew()
        {
            _isNew = true;
            _origStatus = EmployeeService.DangLam;
            txtMa.Text = "(tự sinh)";
            txtHoTen.Clear();
            txtSdt.Clear();
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
            dtpNgayVaoLam.Value = DateTime.Today;
            cboTrangThai.SelectedItem = EmployeeService.DangLam;
            bool prevLoading = _loading;
            _loading = true;
            grid.ClearSelection();
            _loading = prevLoading;
            txtHoTen.Focus();
        }

        // ---------- Lưu ----------
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string newStatus = (string)cboTrangThai.SelectedItem;

            if (!_isNew && _origStatus == EmployeeService.DangLam && newStatus != EmployeeService.DangLam)
            {
                if (!UiTheme.Confirm(this,
                    "Chuyển nhân viên sang " + newStatus + " sẽ khóa tài khoản đăng nhập của họ.\nTiếp tục?"))
                    return;
            }

            EmployeeInfo info = new EmployeeInfo();
            info.MaNhanVien = _isNew ? null : txtMa.Text;
            info.HoTen = txtHoTen.Text;
            info.SoDienThoai = txtSdt.Text;
            info.NgaySinh = dtpNgaySinh.Value.Date;
            info.NgayVaoLam = dtpNgayVaoLam.Value.Date;
            info.TrangThaiLamViec = newStatus;

            try
            {
                bool wasNew = _isNew;
                string id = EmployeeService.Save(info, wasNew);
                UiTheme.Info(this, wasNew
                    ? "Đã thêm nhân viên " + id + "."
                    : "Đã cập nhật nhân viên " + id + ".");
                LoadData(id);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }
    }
}
