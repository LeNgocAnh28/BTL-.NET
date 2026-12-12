using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    // Tab "Tài khoản & Phân quyền".
    // Giao diện nằm trong TaiKhoanTab.Designer.cs -> mở bằng Design view.
    public partial class TaiKhoanTab : UserControl
    {
        private bool _loading;
        private bool _isNew = true;
        private string _maTK, _maNV, _maVaiTro;
        private bool _active;

        public TaiKhoanTab()
        {
            InitializeComponent();
            UiTheme.AttachDisabledLook(btnMoi, btnCap, btnDoiVaiTro, btnKhoa, btnReset);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (UiTheme.IsDesigning(this)) return;

            LoadRoles();
            LoadData(null);
        }

        public void RefreshData()
        {
            LoadRoles();
            LoadData(_isNew ? null : _maTK);
        }

        // ---------- Sự kiện giao diện (được nối trong Designer) ----------
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (!_loading) LoadData(_isNew ? null : _maTK);
        }

        private void cboRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loading) LoadData(_isNew ? null : _maTK);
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
        private void LoadRoles()
        {
            _loading = true;
            try
            {
                DataTable forFilter = AccountService.GetRoles();
                DataRow all = forFilter.NewRow();
                all["MaVaiTro"] = "";
                all["TenVaiTro"] = "Tất cả";
                forFilter.Rows.InsertAt(all, 0);
                cboRoleFilter.DataSource = forFilter;
                cboRoleFilter.DisplayMember = "TenVaiTro";
                cboRoleFilter.ValueMember = "MaVaiTro";

                // mỗi combo dùng một DataTable riêng để không bị đồng bộ vị trí chọn
                cboVaiTro.DataSource = AccountService.GetRoles();
                cboVaiTro.DisplayMember = "TenVaiTro";
                cboVaiTro.ValueMember = "MaVaiTro";
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
            finally
            {
                _loading = false;
            }
        }

        private void LoadEmployeeCombo()
        {
            cboNhanVien.DataSource = AccountService.GetEmployeesWithoutAccount();
            cboNhanVien.DisplayMember = "HienThi";
            cboNhanVien.ValueMember = "MaNhanVien";
            cboNhanVien.SelectedIndex = -1;
        }

        private void LoadData(string keepMaTK)
        {
            _loading = true;
            try
            {
                string role = cboRoleFilter.SelectedValue == null ? "" : Convert.ToString(cboRoleFilter.SelectedValue);
                grid.DataSource = AccountService.GetAccounts(txtSearch.Text, role);

                if (grid.Columns.Contains("MaVaiTro")) grid.Columns["MaVaiTro"].Visible = false;
                if (grid.Columns.Contains("TrangThaiTaiKhoan")) grid.Columns["TrangThaiTaiKhoan"].Visible = false;

                if (keepMaTK != null && grid.Rows.Count > 0)
                {
                    foreach (DataGridViewRow r in grid.Rows)
                    {
                        if ((string)r.Cells["MaTaiKhoan"].Value == keepMaTK)
                        {
                            grid.ClearSelection();
                            grid.CurrentCell = r.Cells[0];
                            r.Selected = true;
                            break;
                        }
                    }
                }
                else
                {
                    grid.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
            finally
            {
                _loading = false;
            }

            DataGridViewRow cur = grid.CurrentRow;
            if (keepMaTK != null && cur != null && cur.Selected)
                ShowSelected();
            else
                StartNew();
        }

        private void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !grid.Columns.Contains("TrangThai")) return;
            if (Convert.ToString(grid.Rows[e.RowIndex].Cells["TrangThai"].Value) == "Bị khóa")
                e.CellStyle.ForeColor = UiTheme.TextMuted;
        }

        // ---------- Chuyển chế độ ----------
        private void StartNew()
        {
            _isNew = true;
            _maTK = _maNV = _maVaiTro = null;
            bool prevLoading = _loading;
            _loading = true;
            grid.ClearSelection();
            _loading = prevLoading;

            try { LoadEmployeeCombo(); }
            catch (Exception ex) { UiTheme.ShowException(this, ex); }

            cboNhanVien.Visible = true;
            txtNhanVienXem.Visible = false;
            txtUser.Clear();
            txtUser.ReadOnly = false;
            txtUser.BackColor = Color.White;
            txtPass.Clear();
            if (cboVaiTro.Items.Count > 0) cboVaiTro.SelectedIndex = 0;
            txtTrangThai.Text = "";
            ApplyButtons();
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
            _maTK = Convert.ToString(row.Cells["MaTaiKhoan"].Value);
            _maNV = Convert.ToString(row.Cells["MaNhanVien"].Value);
            _maVaiTro = Convert.ToString(row.Cells["MaVaiTro"].Value);
            _active = Convert.ToBoolean(row.Cells["TrangThaiTaiKhoan"].Value);

            cboNhanVien.Visible = false;
            txtNhanVienXem.Visible = true;
            txtNhanVienXem.Text = _maNV + " - " + Convert.ToString(row.Cells["HoTen"].Value);
            txtUser.Text = Convert.ToString(row.Cells["TenDangNhap"].Value);
            txtUser.ReadOnly = true;
            txtUser.BackColor = Color.FromArgb(235, 235, 235);
            txtPass.Clear();
            cboVaiTro.SelectedValue = _maVaiTro;
            txtTrangThai.Text = Convert.ToString(row.Cells["TrangThai"].Value);
            ApplyButtons();
        }

        private void ApplyButtons()
        {
            bool canManage = AuthorizationService.HasPermission(Permission.ManageAccounts);

            btnMoi.Enabled = canManage;
            btnCap.Enabled = canManage && _isNew;
            btnDoiVaiTro.Enabled = canManage && !_isNew;
            btnReset.Enabled = canManage && !_isNew;
            btnKhoa.Enabled = canManage && !_isNew;

            btnKhoa.Text = _active || _isNew ? "Khóa tài khoản" : "Mở khóa";
            btnKhoa.BackColor = btnKhoa.Enabled
                ? (_active || _isNew ? UiTheme.Red : UiTheme.Green)
                : Color.FromArgb(190, 184, 180);
        }

        // ---------- Thao tác ----------
        private void btnCap_Click(object sender, EventArgs e)
        {
            string maNV = cboNhanVien.SelectedValue == null ? null : Convert.ToString(cboNhanVien.SelectedValue);
            string maVT = cboVaiTro.SelectedValue == null ? null : Convert.ToString(cboVaiTro.SelectedValue);

            try
            {
                string maTK = AccountService.CreateAccount(maNV, txtUser.Text, txtPass.Text, maVT);
                UiTheme.Info(this, "Đã cấp tài khoản " + maTK + " cho nhân viên " + maNV + ".");
                LoadData(maTK);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        private void btnDoiVaiTro_Click(object sender, EventArgs e)
        {
            if (_isNew || cboVaiTro.SelectedValue == null) return;
            string maVT = Convert.ToString(cboVaiTro.SelectedValue);

            if (!UiTheme.Confirm(this, "Đổi vai trò của tài khoản " + txtUser.Text +
                " sang \"" + cboVaiTro.Text + "\"?"))
                return;

            try
            {
                AccountService.ChangeRole(_maTK, maVT);
                UiTheme.Info(this, "Đã đổi vai trò. Người dùng cần đăng nhập lại để áp dụng.");
                LoadData(_maTK);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
                cboVaiTro.SelectedValue = _maVaiTro;
            }
        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            if (_isNew) return;
            bool newActive = !_active;

            if (!UiTheme.Confirm(this, (newActive ? "Mở khóa" : "Khóa") +
                " tài khoản " + txtUser.Text + "?"))
                return;

            try
            {
                AccountService.SetActive(_maTK, newActive);
                LoadData(_maTK);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (_isNew) return;
            if (txtPass.Text.Length == 0)
            {
                UiTheme.Warn(this, "Nhập mật khẩu mới vào ô \"Mật khẩu\" rồi bấm Đặt lại MK.");
                txtPass.Focus();
                return;
            }

            if (!UiTheme.Confirm(this, "Đặt lại mật khẩu cho tài khoản " + txtUser.Text + "?"))
                return;

            try
            {
                AccountService.ResetPassword(_maTK, txtPass.Text);
                txtPass.Clear();
                UiTheme.Info(this, "Đã đặt lại mật khẩu cho tài khoản " + txtUser.Text + ".");
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }
    }
}
