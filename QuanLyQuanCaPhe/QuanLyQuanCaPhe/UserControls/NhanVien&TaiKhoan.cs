using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class NhanVien : UserControl
    {
        DataTable tblNhanVien;
        DataTable tblTaiKhoan;

        bool dangSuaNV = false;        // false: đang thêm mới nhân viên, true: đang sửa
        string trangThaiCuNV = "DANG_LAM";

        bool dangSuaTK = false;        // false: đang cấp tài khoản mới, true: đang sửa
        string maVaiTroCu = "";
        bool hoatDongCu = true;

        public NhanVien()
        {
            InitializeComponent();
            DinhDangBang(dgvNhanVien);
            DinhDangBang(dgvTaiKhoan);
        }

        private void NhanVien_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.MaxDate = DateTime.Today;
            dtpNgayVaoLam.MaxDate = DateTime.Today;
            txtMatKhau.UseSystemPasswordChar = true;

            PhanQuyenGiaoDien();
            FillComboVaiTro();

            Load_DataGridViewNV();
            ResetValuesNV();

            Load_DataGridViewTK();
            ResetValuesTK();
        }

        // Ẩn tab / tắt nút theo quyền (việc kiểm tra quyền thật nằm trong EmployeeService, AccountService)
        private void PhanQuyenGiaoDien()
        {
            if (!AuthorizationService.HasPermission(Permission.ManageEmployees))
            {
                btnNhapMoiNV.Enabled = false;
                btnLuuNV.Enabled = false;
            }

            if (!AuthorizationService.HasPermission(Permission.ManageAccounts))
            {
                if (tabNhanVienTaiKhoan.TabPages.Contains(tabTaiKhoan))
                    tabNhanVienTaiKhoan.TabPages.Remove(tabTaiKhoan);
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

        private void DatTieuDeCotNV()
        {
            if (dgvNhanVien.Columns["MaNhanVien"] != null)
                dgvNhanVien.Columns["MaNhanVien"].HeaderText = "Mã nhân viên";
            if (dgvNhanVien.Columns["HoTen"] != null)
                dgvNhanVien.Columns["HoTen"].HeaderText = "Họ và tên";
            if (dgvNhanVien.Columns["SoDienThoai"] != null)
                dgvNhanVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            if (dgvNhanVien.Columns["NgaySinh"] != null)
            {
                dgvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dgvNhanVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvNhanVien.Columns["NgayVaoLam"] != null)
            {
                dgvNhanVien.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";
                dgvNhanVien.Columns["NgayVaoLam"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvNhanVien.Columns["TrangThaiLamViec"] != null)
                dgvNhanVien.Columns["TrangThaiLamViec"].HeaderText = "Trạng thái làm việc";
        }

        private void DatTieuDeCotTK()
        {
            if (dgvTaiKhoan.Columns["MaTaiKhoan"] != null)
                dgvTaiKhoan.Columns["MaTaiKhoan"].HeaderText = "Mã tài khoản";
            if (dgvTaiKhoan.Columns["TenDangNhap"] != null)
                dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            if (dgvTaiKhoan.Columns["MaNhanVien"] != null)
                dgvTaiKhoan.Columns["MaNhanVien"].HeaderText = "Mã nhân viên";
            if (dgvTaiKhoan.Columns["HoTen"] != null)
                dgvTaiKhoan.Columns["HoTen"].HeaderText = "Họ và tên";
            if (dgvTaiKhoan.Columns["TenVaiTro"] != null)
                dgvTaiKhoan.Columns["TenVaiTro"].HeaderText = "Vai trò";
            if (dgvTaiKhoan.Columns["TrangThai"] != null)
                dgvTaiKhoan.Columns["TrangThai"].HeaderText = "Trạng thái";
            if (dgvTaiKhoan.Columns["TrangThaiTaiKhoan"] != null)
                dgvTaiKhoan.Columns["TrangThaiTaiKhoan"].HeaderText = "Trạng thái tài khoản";
        }

        // Tự động sinh mã tiếp theo dạng TK013 khi mã cao nhất hiện có là TK012
        private string TaoMaTaiKhoanKeTiep()
        {
            int maxSo = 0;

            if (tblTaiKhoan != null && tblTaiKhoan.Columns.Contains("MaTaiKhoan"))
            {
                foreach (DataRow row in tblTaiKhoan.Rows)
                {
                    string ma = row["MaTaiKhoan"]?.ToString().Trim() ?? "";
                    if (ma.StartsWith("TK", StringComparison.OrdinalIgnoreCase))
                    {
                        string phanSo = ma.Substring(2);
                        if (int.TryParse(phanSo, out int so) && so > maxSo)
                            maxSo = so;
                    }
                }
            }

            if (maxSo == 0)
            {
                DataTable dtAll = DatabaseHelper.GetData("SELECT MaTaiKhoan FROM dbo.TaiKhoan");
                if (dtAll != null)
                {
                    foreach (DataRow row in dtAll.Rows)
                    {
                        string ma = row["MaTaiKhoan"]?.ToString().Trim() ?? "";
                        if (ma.StartsWith("TK", StringComparison.OrdinalIgnoreCase))
                        {
                            string phanSo = ma.Substring(2);
                            if (int.TryParse(phanSo, out int so) && so > maxSo)
                                maxSo = so;
                        }
                    }
                }
            }

            int soTiepTheo = maxSo + 1;
            int doRongSo = Math.Max(3, (maxSo > 0 ? maxSo.ToString().Length : 3));
            return "TK" + soTiepTheo.ToString().PadLeft(doRongSo, '0');
        }

        private void KhoaOThongTinMaTK()
        {
            txtMaTK.ReadOnly = true;
            txtMaTK.TabStop = false;
            txtMaTK.BackColor = Color.FromArgb(238, 238, 238);
            txtMaTK.ForeColor = Color.FromArgb(90, 90, 90);
        }

        #region TAB 1: QUẢN LÝ NHÂN VIÊN

        private void Load_DataGridViewNV()
        {
            try
            {
                tblNhanVien = EmployeeService.Search("", "");
                dgvNhanVien.DataSource = tblNhanVien;
                DatTieuDeCotNV();

                txtTimNV_TextChanged(null, null);   // giữ nguyên bộ lọc đang gõ
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        private void ResetValuesNV()
        {
            dangSuaNV = false;
            trangThaiCuNV = "DANG_LAM";
            txtMaNV.ReadOnly = true;
            txtMaNV.BackColor = Color.FromArgb(238, 238, 238);
            txtMaNV.Text = "(tự sinh)";
            txtHoTen.Text = "";
            txtSDT.Text = "";
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            dtpNgayVaoLam.Value = DateTime.Today;
            cboTrangThaiNV.SelectedItem = "DANG_LAM";
            txtHoTen.Focus();
        }

        private void txtTimNV_TextChanged(object sender, EventArgs e)
        {
            if (tblNhanVien == null) return;
            string kw = txtTimNV.Text.Trim().Replace("'", "''");
            if (kw == "")
                tblNhanVien.DefaultView.RowFilter = "";
            else
                tblNhanVien.DefaultView.RowFilter = string.Format(
                    "MaNhanVien LIKE '%{0}%' OR HoTen LIKE '%{0}%' OR SoDienThoai LIKE '%{0}%'", kw);
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

            dangSuaNV = true;
            txtMaNV.Text = row.Cells["MaNhanVien"].Value.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
            txtSDT.Text = row.Cells["SoDienThoai"].Value.ToString();
            dtpNgaySinh.Value = NgayHopLe(row.Cells["NgaySinh"].Value);
            dtpNgayVaoLam.Value = NgayHopLe(row.Cells["NgayVaoLam"].Value);
            trangThaiCuNV = row.Cells["TrangThaiLamViec"].Value.ToString();
            cboTrangThaiNV.SelectedItem = trangThaiCuNV;
        }

        // Ngày lớn hơn hôm nay thì lấy hôm nay (tránh lỗi khi đồng hồ máy chậm hơn dữ liệu mẫu)
        private DateTime NgayHopLe(object giaTri)
        {
            DateTime ngay = Convert.ToDateTime(giaTri);
            if (ngay > DateTime.Today)
                ngay = DateTime.Today;
            return ngay;
        }

        private void btnNhapMoiNV_Click(object sender, EventArgs e)
        {
            ResetValuesNV();
        }

        private void btnLuuNV_Click(object sender, EventArgs e)
        {
            if (txtHoTen.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập họ tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (txtSDT.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập số điện thoại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            string trangThai = cboTrangThaiNV.SelectedItem.ToString();

            // Nhân viên nghỉ thì tài khoản bị khóa theo
            if (dangSuaNV && trangThaiCuNV == "DANG_LAM" && trangThai != "DANG_LAM")
            {
                if (MessageBox.Show("Chuyển sang " + trangThai + " sẽ khóa tài khoản đăng nhập của nhân viên này.\nBạn có muốn tiếp tục không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;
            }

            EmployeeInfo nv = new EmployeeInfo();
            nv.MaNhanVien = dangSuaNV ? txtMaNV.Text : null;
            nv.HoTen = txtHoTen.Text;
            nv.SoDienThoai = txtSDT.Text;
            nv.NgaySinh = dtpNgaySinh.Value.Date;
            nv.NgayVaoLam = dtpNgayVaoLam.Value.Date;
            nv.TrangThaiLamViec = trangThai;

            try
            {
                string ma = EmployeeService.Save(nv, !dangSuaNV);
                if (dangSuaNV)
                    MessageBox.Show("Đã cập nhật nhân viên " + ma, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Đã thêm nhân viên " + ma, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Load_DataGridViewNV();
                Load_DataGridViewTK();      // trạng thái nhân viên có thể làm đổi trạng thái tài khoản
                ResetValuesNV();
                ResetValuesTK();
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        #endregion

        #region TAB 2: TÀI KHOẢN & PHÂN QUYỀN

        private void FillComboVaiTro()
        {
            DataTable dt = AccountService.GetRoles();

            cboVaiTroTK.DisplayMember = "TenVaiTro";
            cboVaiTroTK.ValueMember = "MaVaiTro";
            cboVaiTroTK.DataSource = dt.Copy();

            DataTable dtLoc = dt.Copy();
            DataRow rowAll = dtLoc.NewRow();
            rowAll["MaVaiTro"] = "ALL";
            rowAll["TenVaiTro"] = "Tất cả vai trò";
            dtLoc.Rows.InsertAt(rowAll, 0);

            cboLocVaiTro.DisplayMember = "TenVaiTro";
            cboLocVaiTro.ValueMember = "MaVaiTro";
            cboLocVaiTro.DataSource = dtLoc;
            cboLocVaiTro.SelectedIndex = 0;
        }

        // chiChuaCoTaiKhoan = true  : khi cấp tài khoản mới (chỉ nhân viên đang làm và chưa có tài khoản)
        // chiChuaCoTaiKhoan = false : khi xem tài khoản có sẵn (cần hiện đúng nhân viên của tài khoản đó)
        private void FillComboNhanVienTK(bool chiChuaCoTaiKhoan)
        {
            DataTable dt;
            if (chiChuaCoTaiKhoan)
                dt = AccountService.GetEmployeesWithoutAccount();
            else
                dt = DatabaseHelper.GetData(
                    "SELECT MaNhanVien, MaNhanVien + N' - ' + HoTen AS HienThi FROM dbo.NhanVien ORDER BY MaNhanVien");

            cboNhanVienTK.DisplayMember = "HienThi";
            cboNhanVienTK.ValueMember = "MaNhanVien";
            cboNhanVienTK.DataSource = dt;

            if (chiChuaCoTaiKhoan && (dt == null || dt.Rows.Count == 0))
            {
                cboNhanVienTK.SelectedIndex = -1;
                cboNhanVienTK.Enabled = false;
            }
            else if (chiChuaCoTaiKhoan)
            {
                cboNhanVienTK.Enabled = true;
                cboNhanVienTK.SelectedIndex = 0;
            }
        }

        private void Load_DataGridViewTK()
        {
            try
            {
                tblTaiKhoan = AccountService.GetAccounts("", "");
                dgvTaiKhoan.DataSource = tblTaiKhoan;

                if (dgvTaiKhoan.Columns["MaVaiTro"] != null)
                    dgvTaiKhoan.Columns["MaVaiTro"].Visible = false;
                if (dgvTaiKhoan.Columns["TrangThaiTaiKhoan"] != null)
                    dgvTaiKhoan.Columns["TrangThaiTaiKhoan"].Visible = false;

                DatTieuDeCotTK();
                LocTaiKhoan();
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        private void ResetValuesTK()
        {
            dangSuaTK = false;
            maVaiTroCu = "";
            hoatDongCu = true;

            KhoaOThongTinMaTK();
            txtMaTK.Text = TaoMaTaiKhoanKeTiep();

            txtTenDN.ReadOnly = false;
            txtTenDN.BackColor = Color.White;
            txtTenDN.Text = "";
            txtMatKhau.Enabled = true;
            txtMatKhau.Text = "";

            FillComboNhanVienTK(true);
            if (cboVaiTroTK.Items.Count > 0) cboVaiTroTK.SelectedIndex = 0;
            chkHoatDong.Checked = true;

            btnDatLaiMK.Enabled = false;
            txtTenDN.Focus();
        }

        private void LocTaiKhoan()
        {
            if (tblTaiKhoan == null) return;
            if (cboLocVaiTro.SelectedValue == null || cboLocVaiTro.SelectedValue is DataRowView) return;

            string kw = txtTimTK.Text.Trim().Replace("'", "''");
            string maVT = cboLocVaiTro.SelectedValue.ToString();

            string filter = "";
            if (kw != "")
                filter = string.Format("(MaTaiKhoan LIKE '%{0}%' OR TenDangNhap LIKE '%{0}%' OR HoTen LIKE '%{0}%')", kw);
            if (maVT != "ALL")
            {
                if (filter != "") filter = filter + " AND ";
                filter = filter + "MaVaiTro = '" + maVT + "'";
            }
            tblTaiKhoan.DefaultView.RowFilter = filter;
        }

        private void txtTimTK_TextChanged(object sender, EventArgs e)
        {
            LocTaiKhoan();
        }

        private void cboLocVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocTaiKhoan();
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

            dangSuaTK = true;
            KhoaOThongTinMaTK();
            txtMaTK.Text = row.Cells["MaTaiKhoan"].Value.ToString();

            txtTenDN.Text = row.Cells["TenDangNhap"].Value.ToString();
            txtTenDN.ReadOnly = true;
            txtTenDN.BackColor = Color.FromArgb(238, 238, 238);

            FillComboNhanVienTK(false);
            cboNhanVienTK.SelectedValue = row.Cells["MaNhanVien"].Value.ToString();
            cboNhanVienTK.Enabled = false;           // không đổi nhân viên của tài khoản đã cấp

            maVaiTroCu = row.Cells["MaVaiTro"].Value.ToString();
            cboVaiTroTK.SelectedValue = maVaiTroCu;
            hoatDongCu = Convert.ToBoolean(row.Cells["TrangThaiTaiKhoan"].Value);
            chkHoatDong.Checked = hoatDongCu;

            txtMatKhau.Text = "";
            txtMatKhau.Enabled = false;              // mật khẩu chỉ đổi bằng nút Đặt lại MK
            btnDatLaiMK.Enabled = AuthorizationService.HasPermission(Permission.ManageAccounts);
        }

        private void btnNhapMoiTK_Click(object sender, EventArgs e)
        {
            ResetValuesTK();
        }

        private void btnLuuTK_Click(object sender, EventArgs e)
        {
            string maVT = cboVaiTroTK.SelectedValue == null ? "" : cboVaiTroTK.SelectedValue.ToString();

            try
            {
                if (!dangSuaTK)
                {
                    // ----- Cấp tài khoản mới -----
                    string maNV = cboNhanVienTK.SelectedValue == null ? "" : cboNhanVienTK.SelectedValue.ToString();
                    if (maNV == "")
                    {
                        MessageBox.Show("Hiện không còn nhân viên nào đủ điều kiện cấp tài khoản mới", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (txtTenDN.Text.Trim().Length == 0)
                    {
                        MessageBox.Show("Bạn phải nhập tên đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTenDN.Focus();
                        return;
                    }

                    string maTK = AccountService.CreateAccount(maNV, txtTenDN.Text, txtMatKhau.Text, maVT);
                    if (!chkHoatDong.Checked)
                        AccountService.SetActive(maTK, false);

                    MessageBox.Show("Đã cấp tài khoản " + maTK, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // ----- Sửa tài khoản: chỉ đổi vai trò và trạng thái -----
                    bool daSua = false;
                    if (maVT != maVaiTroCu)
                    {
                        AccountService.ChangeRole(txtMaTK.Text, maVT);
                        daSua = true;
                    }
                    if (chkHoatDong.Checked != hoatDongCu)
                    {
                        AccountService.SetActive(txtMaTK.Text, chkHoatDong.Checked);
                        daSua = true;
                    }
                    if (!daSua)
                    {
                        MessageBox.Show("Bạn chưa thay đổi thông tin nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    MessageBox.Show("Đã cập nhật tài khoản " + txtMaTK.Text, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Load_DataGridViewTK();
                ResetValuesTK();
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
                Load_DataGridViewTK();
            }
        }

        private void btnDatLaiMK_Click(object sender, EventArgs e)
        {
            if (!dangSuaTK) return;

            if (MessageBox.Show("Đặt lại mật khẩu về mặc định (123456) cho tài khoản " + txtTenDN.Text + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            try
            {
                AccountService.ResetPassword(txtMaTK.Text, "123456");
                MessageBox.Show("Đã đặt lại mật khẩu về 123456", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UiTheme.ShowException(this, ex);
            }
        }

        #endregion
    }
}