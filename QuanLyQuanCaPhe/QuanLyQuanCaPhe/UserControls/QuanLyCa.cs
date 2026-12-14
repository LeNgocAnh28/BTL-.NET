using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class QuanLyCa : UserControl
    {
        DataTable tblPhienCa;
        DataTable tblLoaiCa;

        string maPhienDangMo = null;   // mã phiên ca đang mở (null nếu chưa có ca nào mở)
        bool dangSuaLoaiCa = false;    // false: đang thêm mới loại ca, true: đang sửa

        public QuanLyCa()
        {
            InitializeComponent();
            DinhDangBang(dgvPhienCa);
            DinhDangBang(dgvLoaiCa);
        }

        private void QuanLyCa_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            dtpGioBatDau.CustomFormat = "HH:mm";
            dtpGioKetThuc.CustomFormat = "HH:mm";

            PhanQuyenGiaoDien();
            FillComboLoaiCa();
            Load_DataGridViewPhienCa();
            Load_DataGridViewLoaiCa();
            ResetValuesLoaiCa();
        }

        // Tab Loại ca chỉ Admin thấy (việc kiểm tra quyền thật nằm trong ShiftService)
        private void PhanQuyenGiaoDien()
        {
            if (!AuthorizationService.HasPermission(Permission.ManageShiftTypes)
                && tabCaLamViec.TabPages.Contains(tabLoaiCa))
            {
                tabCaLamViec.TabPages.Remove(tabLoaiCa);
            }
        }

        private void DinhDangBang(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 32;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 246);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 204, 200);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
        }

        #region TAB 1: QUẢN LÝ PHIÊN CA (MỞ / ĐÓNG CA)

        private void FillComboLoaiCa()
        {
            try
            {
                cboLoaiCa.DisplayMember = "HienThi";
                cboLoaiCa.ValueMember = "MaCa";
                cboLoaiCa.DataSource = ShiftService.GetShiftTypes();
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        private void Load_DataGridViewPhienCa()
        {
            try
            {
                tblPhienCa = ShiftService.GetSessions();
                dgvPhienCa.DataSource = tblPhienCa;

                dgvPhienCa.Columns["ThoiGianMo"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvPhienCa.Columns["ThoiGianDong"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvPhienCa.Columns["ThoiGianDong"].DefaultCellStyle.NullValue = "-";
                dgvPhienCa.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";

                CapNhatTrangThaiCaMo();
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        // Cập nhật dòng thông báo ca đang mở và bật/tắt nút Mở ca, Đóng ca
        private void CapNhatTrangThaiCaMo()
        {
            ShiftInfo ca = ShiftService.GetCurrentShift();
            bool coQuyen = AuthorizationService.HasPermission(Permission.OpenCloseShift);

            if (ca == null)
            {
                maPhienDangMo = null;
                lblTrangThaiCaMo.ForeColor = Color.FromArgb(198, 40, 40);
                lblTrangThaiCaMo.Text = "Hiện chưa có phiên ca nào đang mở";
            }
            else
            {
                maPhienDangMo = ca.MaPhienCa;
                lblTrangThaiCaMo.ForeColor = Color.FromArgb(46, 125, 50);
                lblTrangThaiCaMo.Text = string.Format(
                    "Đang mở: {0} ({1}) | Mở lúc {2:HH:mm dd/MM} bởi {3} | {4} HĐ ({5:N0} đ)",
                    ca.MaPhienCa, ca.TenCa, ca.ThoiGianMo, ca.TenNhanVienMo, ca.SoHoaDon, ca.DoanhThu);
            }

            btnMoCa.Enabled = coQuyen && ca == null;
            cboLoaiCa.Enabled = btnMoCa.Enabled;
            btnDongCa.Enabled = coQuyen && ca != null;
        }

        // Bấm vào một phiên ca cũ để xem tóm tắt trên dòng thông báo
        private void dgvPhienCa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvPhienCa.Rows[e.RowIndex];

            if (row.Cells["TrangThaiPhien"].Value.ToString() == "DANG_MO")
            {
                CapNhatTrangThaiCaMo();
                return;
            }

            DateTime tgMo = Convert.ToDateTime(row.Cells["ThoiGianMo"].Value);
            string tgDong = "-";
            if (row.Cells["ThoiGianDong"].Value != DBNull.Value)
                tgDong = Convert.ToDateTime(row.Cells["ThoiGianDong"].Value).ToString("HH:mm dd/MM");

            lblTrangThaiCaMo.ForeColor = Color.FromArgb(62, 39, 35);
            lblTrangThaiCaMo.Text = string.Format(
                "[Lịch sử] {0} ({1}) | Mở {2:HH:mm dd/MM} ({3}) - Đóng {4} ({5}) | {6} HĐ ({7:N0} đ)",
                row.Cells["MaPhienCa"].Value, row.Cells["TenCa"].Value, tgMo, row.Cells["MoCa"].Value,
                tgDong, row.Cells["DongCa"].Value, row.Cells["SoHD"].Value,
                Convert.ToDecimal(row.Cells["DoanhThu"].Value));
        }

        private void btnMoCa_Click(object sender, EventArgs e)
        {
            if (cboLoaiCa.SelectedValue == null)
            {
                MessageBox.Show("Bạn phải chọn loại ca cần mở", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLoaiCa.Focus();
                return;
            }

            try
            {
                string ma = ShiftService.OpenShift(cboLoaiCa.SelectedValue.ToString());
                MessageBox.Show("Mở ca thành công! Mã phiên: " + ma, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
            Load_DataGridViewPhienCa();
        }

        private void btnDongCa_Click(object sender, EventArgs e)
        {
            if (maPhienDangMo == null)
            {
                MessageBox.Show("Hiện không có phiên ca nào đang mở", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string thongBao = "Bạn có muốn đóng phiên ca " + maPhienDangMo + " không?";
                int soPhieuChuaThanhToan = ShiftService.CountOpenOrders();
                if (soPhieuChuaThanhToan > 0)
                    thongBao = thongBao + "\n\nCòn " + soPhieuChuaThanhToan
                        + " phiếu gọi món chưa thanh toán, các phiếu này sẽ không tính vào doanh thu của ca này.";

                if (MessageBox.Show(thongBao, "Xác nhận đóng ca", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;

                ShiftService.CloseShift(maPhienDangMo);
                MessageBox.Show("Đã đóng phiên ca " + maPhienDangMo, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
            Load_DataGridViewPhienCa();
        }

        private void btnLamMoiPhienCa_Click(object sender, EventArgs e)
        {
            FillComboLoaiCa();
            Load_DataGridViewPhienCa();
        }

        #endregion

        #region TAB 2: DANH MỤC LOẠI CA (ADMIN)

        private void Load_DataGridViewLoaiCa()
        {
            try
            {
                tblLoaiCa = ShiftService.GetShiftTypes();
                dgvLoaiCa.DataSource = tblLoaiCa;
                dgvLoaiCa.Columns["HienThi"].Visible = false;
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        private void ResetValuesLoaiCa()
        {
            dangSuaLoaiCa = false;
            txtMaCa.ReadOnly = true;
            txtMaCa.BackColor = Color.FromArgb(238, 238, 238);
            txtMaCa.Text = "(tự sinh)";
            txtTenCa.Text = "";
            dtpGioBatDau.Value = DateTime.Today.AddHours(7);
            dtpGioKetThuc.Value = DateTime.Today.AddHours(12);
            txtTenCa.Focus();
        }

        private void dgvLoaiCa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvLoaiCa.Rows[e.RowIndex];

            dangSuaLoaiCa = true;
            txtMaCa.Text = row.Cells["MaCa"].Value.ToString();
            txtTenCa.Text = row.Cells["TenCa"].Value.ToString();
            dtpGioBatDau.Value = DateTime.Today + TimeSpan.Parse(row.Cells["GioBatDau"].Value.ToString());
            dtpGioKetThuc.Value = DateTime.Today + TimeSpan.Parse(row.Cells["GioKetThuc"].Value.ToString());
        }

        private void btnNhapMoiLoaiCa_Click(object sender, EventArgs e)
        {
            ResetValuesLoaiCa();
        }

        private void btnLuuLoaiCa_Click(object sender, EventArgs e)
        {
            if (txtTenCa.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên ca", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenCa.Focus();
                return;
            }

            try
            {
                string ma = ShiftService.SaveShiftType(
                    dangSuaLoaiCa ? txtMaCa.Text : null,
                    txtTenCa.Text,
                    dtpGioBatDau.Value.TimeOfDay,
                    dtpGioKetThuc.Value.TimeOfDay,
                    !dangSuaLoaiCa);

                if (dangSuaLoaiCa)
                    MessageBox.Show("Đã cập nhật loại ca " + ma, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Đã thêm loại ca " + ma, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Load_DataGridViewLoaiCa();
                FillComboLoaiCa();
                ResetValuesLoaiCa();
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        #endregion
    }
}
