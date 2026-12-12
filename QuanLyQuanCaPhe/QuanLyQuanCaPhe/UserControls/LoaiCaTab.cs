using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    // Tab "Danh mục Loại ca (Admin)".
    // Giao diện nằm trong LoaiCaTab.Designer.cs -> mở bằng Design view.
    public partial class LoaiCaTab : UserControl
    {
        private bool _loading;
        private bool _isNew = true;

        public LoaiCaTab()
        {
            InitializeComponent();
            UiTheme.AttachDisabledLook(btnMoi, btnLuu, btnXoa);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (UiTheme.IsDesigning(this)) return;

            bool canManage = AuthorizationService.HasPermission(Permission.ManageShiftTypes);
            btnMoi.Enabled = canManage;
            btnLuu.Enabled = canManage;
            btnXoa.Enabled = canManage;
            LoadData(null);
        }

        public void RefreshData()
        {
            LoadData(_isNew ? null : txtMa.Text);
        }

        // ---------- Sự kiện giao diện (được nối trong Designer) ----------
        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (!_loading) ShowSelected();
        }

        private void btnMoi_Click(object sender, EventArgs e)
        {
            StartNew();
        }

        // ---------- Dữ liệu ----------
        private void LoadData(string keepId)
        {
            _loading = true;
            try
            {
                grid.DataSource = ShiftService.GetShiftTypes();
                if (grid.Columns.Contains("HienThi"))
                    grid.Columns["HienThi"].Visible = false;

                grid.ClearSelection();
                if (keepId != null)
                {
                    foreach (DataGridViewRow r in grid.Rows)
                    {
                        if ((string)r.Cells["MaCa"].Value == keepId)
                        {
                            grid.CurrentCell = r.Cells[0];
                            r.Selected = true;
                            break;
                        }
                    }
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

            if (keepId != null && grid.CurrentRow != null && grid.CurrentRow.Selected)
                ShowSelected();
            else
                StartNew();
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
            txtMa.Text = Convert.ToString(row.Cells["MaCa"].Value);
            txtTen.Text = Convert.ToString(row.Cells["TenCa"].Value);
            dtpBatDau.Value = DateTime.Today + TimeSpan.Parse(Convert.ToString(row.Cells["GioBatDau"].Value));
            dtpKetThuc.Value = DateTime.Today + TimeSpan.Parse(Convert.ToString(row.Cells["GioKetThuc"].Value));
            btnXoa.Enabled = AuthorizationService.HasPermission(Permission.ManageShiftTypes);
        }

        private void StartNew()
        {
            _isNew = true;
            txtMa.Text = "(tự sinh)";
            txtTen.Clear();
            dtpBatDau.Value = DateTime.Today.AddHours(7);
            dtpKetThuc.Value = DateTime.Today.AddHours(12);
            bool prevLoading = _loading;
            _loading = true;
            grid.ClearSelection();
            _loading = prevLoading;
            btnXoa.Enabled = false;
            txtTen.Focus();
        }

        // ---------- Thao tác ----------
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                bool wasNew = _isNew;
                string id = ShiftService.SaveShiftType(
                    wasNew ? null : txtMa.Text,
                    txtTen.Text,
                    dtpBatDau.Value.TimeOfDay,
                    dtpKetThuc.Value.TimeOfDay,
                    wasNew);

                UiTheme.Info(this, wasNew
                    ? "Đã thêm loại ca " + id + "."
                    : "Đã cập nhật loại ca " + id + ".");
                LoadData(id);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_isNew) return;
            if (!UiTheme.Confirm(this, "Xóa loại ca " + txtMa.Text + " - " + txtTen.Text + "?"))
                return;

            try
            {
                ShiftService.DeleteShiftType(txtMa.Text);
                UiTheme.Info(this, "Đã xóa loại ca.");
                LoadData(null);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }
    }
}
