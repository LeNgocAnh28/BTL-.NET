using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class QuanLyCa : UserControl
    {
        private DataTable tblPhienCa;
        private DataTable tblLoaiCa;

        private string maPhienDangMo = null;
        private bool dangSuaLoaiCa = false;

        public QuanLyCa()
        {
            InitializeComponent();
            UiTheme.ApplyButtonTheme(this);

            DinhDangBang(dgvPhienCa);
            DinhDangBang(dgvLoaiCa);

        }

        private void QuanLyCa_Load(object sender, EventArgs e)
        {
            if (this.DesignMode == true)
                return;

            dtpGioBatDau.CustomFormat = "HH:mm";
            dtpGioKetThuc.CustomFormat = "HH:mm";

            PhanQuyenGiaoDien();
            FillComboLoaiCa();
            Load_DataGridViewPhienCa();
            Load_DataGridViewLoaiCa();
            ResetValuesLoaiCa();
        }

        private void PhanQuyenGiaoDien()
        {
            if (AuthorizationService.HasPermission(Permission.ManageShiftTypes) == false)
            {
                if (tabCaLamViec.TabPages.Contains(tabLoaiCa))
                    tabCaLamViec.TabPages.Remove(tabLoaiCa);
            }
        }

        private void DinhDangBang(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.RowTemplate.Height = 28;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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
                MessageBox.Show("Lỗi tải danh sách loại ca: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Load_DataGridViewPhienCa()
        {
            try
            {
                tblPhienCa = ShiftService.GetSessions();
                dgvPhienCa.DataSource = tblPhienCa;

                if (dgvPhienCa.Columns.Contains("MaPhienCa"))
                    dgvPhienCa.Columns["MaPhienCa"].HeaderText = "Mã phiên ca";
                if (dgvPhienCa.Columns.Contains("TenCa"))
                    dgvPhienCa.Columns["TenCa"].HeaderText = "Tên ca";
                if (dgvPhienCa.Columns.Contains("MoCa"))
                    dgvPhienCa.Columns["MoCa"].HeaderText = "NV mở ca";
                if (dgvPhienCa.Columns.Contains("ThoiGianMo"))
                {
                    dgvPhienCa.Columns["ThoiGianMo"].HeaderText = "Thời gian mở";
                    dgvPhienCa.Columns["ThoiGianMo"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvPhienCa.Columns.Contains("DongCa"))
                    dgvPhienCa.Columns["DongCa"].HeaderText = "NV đóng ca";
                if (dgvPhienCa.Columns.Contains("ThoiGianDong"))
                {
                    dgvPhienCa.Columns["ThoiGianDong"].HeaderText = "Thời gian đóng";
                    dgvPhienCa.Columns["ThoiGianDong"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvPhienCa.Columns["ThoiGianDong"].DefaultCellStyle.NullValue = "-";
                }
                if (dgvPhienCa.Columns.Contains("TrangThaiPhien"))
                    dgvPhienCa.Columns["TrangThaiPhien"].HeaderText = "Trạng thái";
                if (dgvPhienCa.Columns.Contains("SoHD"))
                    dgvPhienCa.Columns["SoHD"].HeaderText = "Số hóa đơn";
                if (dgvPhienCa.Columns.Contains("DoanhThu"))
                {
                    dgvPhienCa.Columns["DoanhThu"].HeaderText = "Doanh thu";
                    dgvPhienCa.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
                    dgvPhienCa.Columns["DoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                CapNhatTrangThaiCaMo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phiên ca: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatTrangThaiCaMo()
        {
            ShiftInfo ca = ShiftService.GetCurrentShift();
            bool coQuyen = AuthorizationService.HasPermission(Permission.OpenCloseShift);

            if (ca == null)
            {
                maPhienDangMo = null;
                lblTrangThaiCaMo.ForeColor = Color.FromArgb(198, 40, 40);
                lblTrangThaiCaMo.Text = "Hiện chưa có phiên ca nào đang mở";

                btnMoCa.Enabled = coQuyen;
                cboLoaiCa.Enabled = coQuyen;
                btnDongCa.Enabled = false;
            }
            else
            {
                maPhienDangMo = ca.MaPhienCa;
                lblTrangThaiCaMo.ForeColor = Color.FromArgb(46, 125, 50);
                lblTrangThaiCaMo.Text = "Đang mở: " + ca.MaPhienCa + " (" + ca.TenCa + ") | Mở lúc "
                    + ca.ThoiGianMo.ToString("HH:mm dd/MM") + " bởi " + ca.TenNhanVienMo
                    + " | " + ca.SoHoaDon + " HĐ (" + ca.DoanhThu.ToString("N0") + " đ)";

                btnMoCa.Enabled = false;
                cboLoaiCa.Enabled = false;
                btnDongCa.Enabled = coQuyen;
            }
        }

        private void dgvPhienCa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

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
            lblTrangThaiCaMo.Text = "[Lịch sử] " + row.Cells["MaPhienCa"].Value + " (" + row.Cells["TenCa"].Value
                + ") | Mở " + tgMo.ToString("HH:mm dd/MM") + " (" + row.Cells["MoCa"].Value
                + ") - Đóng " + tgDong + " (" + row.Cells["DongCa"].Value
                + ") | " + row.Cells["SoHD"].Value + " HĐ ("
                + Convert.ToDecimal(row.Cells["DoanhThu"].Value).ToString("N0") + " đ)";
        }

        private void btnMoCa_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.OpenCloseShift))
            {
                MessageBox.Show("Bạn không có quyền mở ca!", "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboLoaiCa.SelectedValue == null)
            {
                MessageBox.Show("Bạn phải chọn loại ca cần mở!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLoaiCa.Focus();
                return;
            }

            try
            {
                string ma = ShiftService.OpenShift(cboLoaiCa.SelectedValue.ToString());
                MessageBox.Show("Mở ca thành công! Mã phiên: " + ma, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Load_DataGridViewPhienCa();
        }

        private void btnDongCa_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.OpenCloseShift))
            {
                MessageBox.Show("Bạn không có quyền đóng ca!", "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (maPhienDangMo == null)
            {
                MessageBox.Show("Hiện không có phiên ca nào đang mở!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string thongBao = "Bạn có muốn đóng phiên ca " + maPhienDangMo + " không?";
                int soPhieuChuaThanhToan = ShiftService.CountOpenOrders();
                if (soPhieuChuaThanhToan > 0)
                {
                    thongBao = thongBao + "\n\nCòn " + soPhieuChuaThanhToan
                        + " phiếu gọi món chưa thanh toán, các phiếu này sẽ không tính vào doanh thu của ca này.";
                }

                DialogResult hoi = MessageBox.Show(thongBao, "Xác nhận đóng ca",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (hoi == DialogResult.No)
                    return;

                ShiftService.CloseShift(maPhienDangMo);
                MessageBox.Show("Đã đóng phiên ca " + maPhienDangMo, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                if (dgvLoaiCa.Columns.Contains("MaCa"))
                    dgvLoaiCa.Columns["MaCa"].HeaderText = "Mã ca";
                if (dgvLoaiCa.Columns.Contains("TenCa"))
                    dgvLoaiCa.Columns["TenCa"].HeaderText = "Tên ca";
                if (dgvLoaiCa.Columns.Contains("GioBatDau"))
                    dgvLoaiCa.Columns["GioBatDau"].HeaderText = "Giờ bắt đầu";
                if (dgvLoaiCa.Columns.Contains("GioKetThuc"))
                    dgvLoaiCa.Columns["GioKetThuc"].HeaderText = "Giờ kết thúc";
                if (dgvLoaiCa.Columns.Contains("HienThi"))
                    dgvLoaiCa.Columns["HienThi"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách loại ca: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetValuesLoaiCa()
        {
            dangSuaLoaiCa = false;
            txtMaCa.Enabled = false;
            txtMaCa.ReadOnly = true;
            txtMaCa.TabStop = false;
            try
            {
                txtMaCa.Text = ShiftService.GetNextShiftTypeId();
            }
            catch
            {
                txtMaCa.Text = "";
            }
            txtTenCa.Text = "";
            dtpGioBatDau.Value = DateTime.Today.AddHours(7);
            dtpGioKetThuc.Value = DateTime.Today.AddHours(12);
            btnXoaLoaiCa.Enabled = false;
            txtTenCa.Focus();
        }

        private void dgvLoaiCa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLoaiCa.Rows[e.RowIndex];

            dangSuaLoaiCa = true;
            txtMaCa.Text = row.Cells["MaCa"].Value.ToString();
            txtTenCa.Text = row.Cells["TenCa"].Value.ToString();
            dtpGioBatDau.Value = DateTime.Today + TimeSpan.Parse(row.Cells["GioBatDau"].Value.ToString());
            dtpGioKetThuc.Value = DateTime.Today + TimeSpan.Parse(row.Cells["GioKetThuc"].Value.ToString());
            btnXoaLoaiCa.Enabled = true;
        }

        private void btnNhapMoiLoaiCa_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageShiftTypes))
            {
                MessageBox.Show("Bạn không có quyền quản lý loại ca!");
                return;
            }
            ResetValuesLoaiCa();
        }

        private void btnLuuLoaiCa_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageShiftTypes))
            {
                MessageBox.Show("Bạn không có quyền thêm hoặc sửa loại ca!", "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtTenCa.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên ca!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenCa.Focus();
                return;
            }

            try
            {
                string maInput = null;
                if (dangSuaLoaiCa == true)
                    maInput = txtMaCa.Text;

                string ma = ShiftService.SaveShiftType(
                    maInput,
                    txtTenCa.Text,
                    dtpGioBatDau.Value.TimeOfDay,
                    dtpGioKetThuc.Value.TimeOfDay,
                    !dangSuaLoaiCa);

                if (dangSuaLoaiCa == true)
                {
                    MessageBox.Show("Đã cập nhật loại ca " + ma, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Đã thêm loại ca " + ma, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Load_DataGridViewLoaiCa();
                FillComboLoaiCa();
                ResetValuesLoaiCa();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaLoaiCa_Click(object sender, EventArgs e)
        {
            if (dangSuaLoaiCa == false)
                return;

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa loại ca '" + txtTenCa.Text + "' (" + txtMaCa.Text + ") không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (hoi != DialogResult.Yes)
                return;

            try
            {
                ShiftService.DeleteShiftType(txtMaCa.Text);
                MessageBox.Show("Đã xóa loại ca " + txtMaCa.Text, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Load_DataGridViewLoaiCa();
                FillComboLoaiCa();
                ResetValuesLoaiCa();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion
    }
}
