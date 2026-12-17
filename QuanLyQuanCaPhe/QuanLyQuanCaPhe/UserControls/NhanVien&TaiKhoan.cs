using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class NhanVien : UserControl
    {
        private DataTable tblNhanVien;
        private DataTable tblTaiKhoan;

        private bool dangSuaNV = false;
        private string trangThaiCuNV = "DANG_LAM";

        private bool dangSuaTK = false;
        private string maVaiTroCu = "";
        private bool hoatDongCu = true;
        private bool dangTaiCombo = false;

        public NhanVien()
        {
            InitializeComponent();
            tabNhanVienTaiKhoan.DrawMode = TabDrawMode.Normal;

            UiTheme.ApplyButtonTheme(this);

            DinhDangBang(dgvNhanVien);
            DinhDangBang(dgvTaiKhoan);

        }

        
        private void NhanVien_Load(object sender, EventArgs e)
        {
            if (this.DesignMode == true)
                return;

            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.MaxDate = DateTime.Today;
            dtpNgayVaoLam.MaxDate = DateTime.Today;
            txtMatKhau.UseSystemPasswordChar = false; // hiện chữ thường để admin xem được

            PhanQuyenGiaoDien();
            FillComboVaiTro();

            Load_DataGridViewNV();
            ResetValuesNV();

            Load_DataGridViewTK();
            ResetValuesTK();
        }

        private void PhanQuyenGiaoDien()
        {
            if (AuthorizationService.HasPermission(Permission.ManageEmployees) == false)
            {
                btnNhapMoiNV.Enabled = false;
                btnLuuNV.Enabled = false;
            }

            if (AuthorizationService.HasPermission(Permission.ManageAccounts) == false)
            {
                if (tabNhanVienTaiKhoan.TabPages.Contains(tabTaiKhoan))
                    tabNhanVienTaiKhoan.TabPages.Remove(tabTaiKhoan);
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

        // Tự động sinh mã tài khoản tiếp theo dạng TK013
        private string TaoMaTaiKhoanKeTiep()
        {
            int maxSo = 0;
            DataTable dtAll = DatabaseHelper.GetData("SELECT MaTaiKhoan FROM dbo.TaiKhoan");

            if (dtAll != null)
            {
                for (int i = 0; i < dtAll.Rows.Count; i++)
                {
                    object val = dtAll.Rows[i]["MaTaiKhoan"];
                    if (val == null || val == DBNull.Value)
                        continue;

                    string ma = val.ToString().Trim();
                    if (ma.Length > 2 && ma.ToUpper().StartsWith("TK"))
                    {
                        int so;
                        if (int.TryParse(ma.Substring(2), out so) && so > maxSo)
                            maxSo = so;
                    }
                }
            }

            return "TK" + (maxSo + 1).ToString("D3");
        }

        private void KhoaOThongTinMaTK()
        {
            txtMaTK.Enabled = false;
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
                tblNhanVien = EmployeeService.Search(txtTimNV.Text.Trim(), "");
                dgvNhanVien.DataSource = tblNhanVien;
                DatTieuDeCotNV();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetValuesNV()
        {
            dangSuaNV = false;
            trangThaiCuNV = "DANG_LAM";
            txtMaNV.Enabled = false;
            txtMaNV.ReadOnly = true;
            txtMaNV.TabStop = false;
            txtMaNV.BackColor = Color.FromArgb(238, 238, 238);
            try
            {
                txtMaNV.Text = EmployeeService.GetNextEmployeeId();
            }
            catch
            {
                txtMaNV.Text = "";
            }
            txtHoTen.Text = "";
            txtSDT.Text = "";
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            dtpNgayVaoLam.Value = DateTime.Today;
            cboTrangThaiNV.SelectedItem = "DANG_LAM";
            txtHoTen.Focus();
        }

        private void txtTimNV_TextChanged(object sender, EventArgs e)
        {
            Load_DataGridViewNV();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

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
                MessageBox.Show("Bạn phải nhập họ tên nhân viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (txtSDT.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập số điện thoại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            string trangThai = cboTrangThaiNV.SelectedItem.ToString();

            if (dangSuaNV == true && trangThaiCuNV == "DANG_LAM" && trangThai != "DANG_LAM")
            {
                DialogResult hoi = MessageBox.Show(
                    "Chuyển sang " + trangThai + " sẽ khóa tài khoản đăng nhập của nhân viên này.\nBạn có muốn tiếp tục không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (hoi == DialogResult.No)
                    return;
            }

            EmployeeInfo nv = new EmployeeInfo();
            if (dangSuaNV == true)
                nv.MaNhanVien = txtMaNV.Text;
            else
                nv.MaNhanVien = null;
            nv.HoTen = txtHoTen.Text;
            nv.SoDienThoai = txtSDT.Text;
            nv.NgaySinh = dtpNgaySinh.Value.Date;
            nv.NgayVaoLam = dtpNgayVaoLam.Value.Date;
            nv.TrangThaiLamViec = trangThai;

            try
            {
                string ma = EmployeeService.Save(nv, !dangSuaNV);
                if (dangSuaNV == true)
                {
                    MessageBox.Show("Đã cập nhật nhân viên " + ma, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Đã thêm nhân viên " + ma, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Load_DataGridViewNV();
                Load_DataGridViewTK();
                ResetValuesNV();
                ResetValuesTK();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region TAB 2: TÀI KHOẢN & PHÂN QUYỀN

        private void FillComboVaiTro()
        {
            dangTaiCombo = true;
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
            dangTaiCombo = false;
        }

        private void FillComboNhanVienTK(bool chiChuaCoTaiKhoan)
        {
            DataTable dt;
            if (chiChuaCoTaiKhoan == true)
                dt = AccountService.GetEmployeesWithoutAccount();
            else
                dt = DatabaseHelper.GetData("SELECT MaNhanVien, MaNhanVien + N' - ' + HoTen AS HienThi FROM dbo.NhanVien ORDER BY MaNhanVien");

            cboNhanVienTK.DisplayMember = "HienThi";
            cboNhanVienTK.ValueMember = "MaNhanVien";
            cboNhanVienTK.DataSource = dt;

            if (chiChuaCoTaiKhoan == true)
            {
                if (dt == null || dt.Rows.Count == 0)
                {
                    cboNhanVienTK.SelectedIndex = -1;
                    cboNhanVienTK.Enabled = false;
                }
                else
                {
                    cboNhanVienTK.Enabled = true;
                    cboNhanVienTK.SelectedIndex = 0;
                }
            }
        }

        private void Load_DataGridViewTK()
        {
            try
            {
                string maVT = "";
                if (cboLocVaiTro.SelectedValue != null && !(cboLocVaiTro.SelectedValue is DataRowView))
                {
                    string giaTri = cboLocVaiTro.SelectedValue.ToString();
                    if (giaTri != "ALL")
                        maVT = giaTri;
                }

                tblTaiKhoan = AccountService.GetAccounts(txtTimTK.Text.Trim(), maVT);
                dgvTaiKhoan.DataSource = tblTaiKhoan;

                if (dgvTaiKhoan.Columns["MatKhau"] != null)
                    dgvTaiKhoan.Columns["MatKhau"].Visible = false;
                if (dgvTaiKhoan.Columns["MaVaiTro"] != null)
                    dgvTaiKhoan.Columns["MaVaiTro"].Visible = false;
                if (dgvTaiKhoan.Columns["TrangThaiTaiKhoan"] != null)
                    dgvTaiKhoan.Columns["TrangThaiTaiKhoan"].Visible = false;

                DatTieuDeCotTK();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài khoản: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            txtMatKhau.ReadOnly = false;
            txtMatKhau.TabStop = true;
            txtMatKhau.BackColor = Color.White;
            txtMatKhau.Enabled = true;
            txtMatKhau.Text = "";

            FillComboNhanVienTK(true);
            if (cboVaiTroTK.Items.Count > 0)
                cboVaiTroTK.SelectedIndex = 0;
            chkHoatDong.Checked = true;

            btnDatLaiMK.Enabled = false;
            txtTenDN.Focus();
        }

        private void txtTimTK_TextChanged(object sender, EventArgs e)
        {
            Load_DataGridViewTK();
        }

        private void cboLocVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiCombo == true)
                return;
            Load_DataGridViewTK();
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

            dangSuaTK = true;
            KhoaOThongTinMaTK();
            txtMaTK.Text = row.Cells["MaTaiKhoan"].Value.ToString();

            txtTenDN.Text = row.Cells["TenDangNhap"].Value.ToString();
            txtTenDN.ReadOnly = true;
            txtTenDN.BackColor = Color.FromArgb(238, 238, 238);

            FillComboNhanVienTK(false);
            cboNhanVienTK.SelectedValue = row.Cells["MaNhanVien"].Value.ToString();
            cboNhanVienTK.Enabled = false;

            maVaiTroCu = row.Cells["MaVaiTro"].Value.ToString();
            cboVaiTroTK.SelectedValue = maVaiTroCu;
            hoatDongCu = Convert.ToBoolean(row.Cells["TrangThaiTaiKhoan"].Value);
            chkHoatDong.Checked = hoatDongCu;

            txtMatKhau.ReadOnly = true;
            txtMatKhau.TabStop = false;
            txtMatKhau.BackColor = Color.FromArgb(238, 238, 238);
            txtMatKhau.Enabled = true;
            // Admin xem mật khẩu hiện tại của tài khoản được chọn
            string mkHienTai;
            try { mkHienTai = AccountService.GetPlainPassword(row.Cells["MaTaiKhoan"].Value.ToString()); }
            catch { mkHienTai = null; }
            txtMatKhau.Text = string.IsNullOrEmpty(mkHienTai) ? "(chưa có - hãy đặt lại mật khẩu)" : mkHienTai;
            btnDatLaiMK.Enabled = AuthorizationService.HasPermission(Permission.ManageAccounts);
        }

        private void btnNhapMoiTK_Click(object sender, EventArgs e)
        {
            ResetValuesTK();
        }

        private void btnLuuTK_Click(object sender, EventArgs e)
        {
            string maVT = "";
            if (cboVaiTroTK.SelectedValue != null)
                maVT = cboVaiTroTK.SelectedValue.ToString();

            try
            {
                if (dangSuaTK == false)
                {
                    string maNV = "";
                    if (cboNhanVienTK.SelectedValue != null)
                        maNV = cboNhanVienTK.SelectedValue.ToString();

                    if (maNV == "")
                    {
                        MessageBox.Show("Hiện không còn nhân viên nào đủ điều kiện cấp tài khoản mới!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (txtTenDN.Text.Trim().Length == 0)
                    {
                        MessageBox.Show("Bạn phải nhập tên đăng nhập!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTenDN.Focus();
                        return;
                    }

                    // Giữ lại để hiện sau khi tạo (form sẽ bị xóa trắng ngay sau đó)
                    string tenDN = txtTenDN.Text.Trim().ToLower(); // service lưu tên đăng nhập dạng chữ thường
                    string matKhauVuaNhap = txtMatKhau.Text;

                    string maTK = AccountService.CreateAccount(maNV, txtTenDN.Text, txtMatKhau.Text, maVT);
                    if (chkHoatDong.Checked == false)
                        AccountService.SetActive(maTK, false);

                    MessageBox.Show(
                        "Đã cấp tài khoản " + maTK +
                        "\nTên đăng nhập: " + tenDN +
                        "\nMật khẩu: " + matKhauVuaNhap +
                        "\n\nHãy gửi cho nhân viên. Nhân viên có thể tự đổi mật khẩu bằng nút Đổi mật khẩu.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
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
                    if (daSua == false)
                    {
                        MessageBox.Show("Bạn chưa thay đổi thông tin nào!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    MessageBox.Show("Đã cập nhật tài khoản " + txtMaTK.Text, "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Load_DataGridViewTK();
                ResetValuesTK();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Load_DataGridViewTK();
            }
        }

        private void btnDatLaiMK_Click(object sender, EventArgs e)
        {
            if (dangSuaTK == false)
                return;

            DialogResult hoi = MessageBox.Show(
                "Đặt lại mật khẩu ngẫu nhiên cho tài khoản " + txtTenDN.Text + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi == DialogResult.No)
                return;

            try
            {
                string mkMoi = AccountService.ResetPasswordRandom(txtMaTK.Text);

                // Hiện mật khẩu mới ở ô Mật khẩu để admin xem và sao chép
                txtMatKhau.Text = mkMoi;

                MessageBox.Show(
                    "Tên đăng nhập: " + txtTenDN.Text + "\nMật khẩu mới: " + mkMoi +
                    "\n\nHãy gửi cho nhân viên. Nhân viên có thể tự đổi mật khẩu bằng nút Đổi mật khẩu.",
                    "Đã đặt lại mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
