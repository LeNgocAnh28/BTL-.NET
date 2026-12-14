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
            DinhDangBang(dgvMaTranQuyen);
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

            Load_MaTranQuyen();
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
                if (tabNhanVienTaiKhoan.TabPages.Contains(tabMaTranQuyen))
                    tabNhanVienTaiKhoan.TabPages.Remove(tabMaTranQuyen);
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

        #region TAB 1: QUẢN LÝ NHÂN VIÊN

        private void Load_DataGridViewNV()
        {
            try
            {
                tblNhanVien = EmployeeService.Search("", "");
                dgvNhanVien.DataSource = tblNhanVien;

                dgvNhanVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvNhanVien.Columns["NgayVaoLam"].DefaultCellStyle.Format = "dd/MM/yyyy";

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
        }

        private void Load_DataGridViewTK()
        {
            try
            {
                tblTaiKhoan = AccountService.GetAccounts("", "");
                dgvTaiKhoan.DataSource = tblTaiKhoan;

                dgvTaiKhoan.Columns["MaVaiTro"].Visible = false;
                dgvTaiKhoan.Columns["TrangThaiTaiKhoan"].Visible = false;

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

            txtMaTK.ReadOnly = true;
            txtMaTK.BackColor = Color.FromArgb(238, 238, 238);
            txtMaTK.Text = "(tự sinh)";

            txtTenDN.ReadOnly = false;
            txtTenDN.BackColor = Color.White;
            txtTenDN.Text = "";
            txtMatKhau.Enabled = true;
            txtMatKhau.Text = "";

            FillComboNhanVienTK(true);
            cboNhanVienTK.Enabled = true;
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
                        MessageBox.Show("Bạn phải chọn nhân viên cần cấp tài khoản", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cboNhanVienTK.Focus();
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

        #region TAB 3: MA TRẬN PHÂN QUYỀN

        // Bảng này khớp với các danh sách quyền trong AuthorizationService (Admin có tất cả quyền).
        // Nếu AuthorizationService thay đổi thì sửa lại bảng này.
        private void Load_MaTranQuyen()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Quyen", typeof(string));
            dt.Columns.Add("Admin", typeof(string));
            dt.Columns.Add("ThuNgan", typeof(string));
            dt.Columns.Add("PhucVu", typeof(string));
            dt.Columns.Add("QuanLyKho", typeof(string));

            string[,] matrix = new string[,]
            {
                { "Quản lý nhân viên", "Có", "-", "-", "-" },
                { "Quản lý tài khoản & phân quyền", "Có", "-", "-", "-" },
                { "Quản lý nhóm món & món", "Có", "-", "-", "-" },
                { "Quản lý danh mục loại ca", "Có", "-", "-", "-" },
                { "Xem / tra cứu phiên ca", "Có", "Có", "-", "-" },
                { "Quản lý bàn", "Có", "-", "-", "-" },
                { "Xem trạng thái bàn", "Có", "Có", "Có", "-" },
                { "Quản lý nguyên liệu", "Có", "-", "-", "Có" },
                { "Quản lý công thức", "Có", "-", "-", "-" },
                { "Tra cứu công thức", "Có", "-", "-", "Có" },
                { "Lập / sửa phiếu nhập chưa xác nhận", "Có", "-", "-", "Có" },
                { "Lập / cập nhật phiếu gọi món", "Có", "-", "Có", "-" },
                { "Tra cứu phiếu gọi món", "Có", "Có", "Có", "-" },
                { "Xác nhận chế biến", "Có", "-", "Có", "-" },
                { "Hủy món chưa chế biến", "Có", "-", "Có", "-" },
                { "Hủy món đã chế biến", "Có", "-", "-", "-" },
                { "Hủy phiếu có món đã chế biến", "Có", "-", "-", "-" },
                { "Thanh toán hóa đơn", "Có", "Có", "-", "-" },
                { "Tra cứu hóa đơn", "Có", "Có", "-", "-" },
                { "Xem doanh thu theo thu ngân / ca", "Có", "Có", "-", "-" },
                { "Xem doanh thu toàn quán", "Có", "-", "-", "-" },
                { "Xem món bán chạy", "Có", "-", "-", "-" },
                { "Xem báo cáo nguyên liệu", "Có", "-", "-", "Có" },
                { "Mở / đóng ca", "Có", "Có", "-", "-" },
                { "Xem báo cáo hao hụt kho", "Có", "-", "-", "Có" },
                { "Kiểm kê kho", "Có", "-", "-", "Có" },
                { "Xem lịch sử kiểm kê", "Có", "-", "-", "Có" }
            };

            for (int i = 0; i < matrix.GetLength(0); i++)
                dt.Rows.Add(matrix[i, 0], matrix[i, 1], matrix[i, 2], matrix[i, 3], matrix[i, 4]);

            dgvMaTranQuyen.DataSource = dt;
            dgvMaTranQuyen.Columns["Quyen"].FillWeight = 220;
            foreach (string cot in new string[] { "Admin", "ThuNgan", "PhucVu", "QuanLyKho" })
                dgvMaTranQuyen.Columns[cot].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        #endregion
    }
}
