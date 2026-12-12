using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class NhanVien : UserControl
    {
        private bool _dangSuaNV = false;
        private bool _dangSuaTK = false;
        private DataTable _dtNhanVien;
        private DataTable _dtTaiKhoan;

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

            PhanQuyenGiaoDien();
            LoadDanhSachNhanVien();
            LoadComboBoxVaiTro();
            LoadComboBoxNhanVienTK();
            LoadDanhSachTaiKhoan();
            LoadMaTranPhanQuyen();

            ResetFormNV();
            ResetFormTK();
        }

        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = string.Equals(UserSession.TenVaiTro, "Admin", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(UserSession.MaVaiTro, "VT01", StringComparison.OrdinalIgnoreCase);

            if (!laAdmin)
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
        }

        #region TAB 1: QUẢN LÝ NHÂN VIÊN

        private void LoadDanhSachNhanVien()
        {
            string sql = @"
                SELECT MaNhanVien, HoTen, SoDienThoai, NgaySinh, NgayVaoLam, TrangThaiLamViec
                FROM dbo.NhanVien
                ORDER BY MaNhanVien";
            _dtNhanVien = DatabaseHelper.GetData(sql);
            dgvNhanVien.DataSource = _dtNhanVien;

            if (dgvNhanVien.Columns["MaNhanVien"] != null)
                dgvNhanVien.Columns["MaNhanVien"].DefaultCellStyle.ForeColor = Color.FromArgb(21, 101, 192);
            if (dgvNhanVien.Columns["NgaySinh"] != null)
                dgvNhanVien.Columns["NgaySinh"].DefaultCellStyle.Format = "M/d/yyyy";
            if (dgvNhanVien.Columns["NgayVaoLam"] != null)
                dgvNhanVien.Columns["NgayVaoLam"].DefaultCellStyle.Format = "M/d/yyyy";
        }

        private void txtTimNV_TextChanged(object sender, EventArgs e)
        {
            if (_dtNhanVien == null) return;
            string kw = txtTimNV.Text.Trim().Replace("'", "''");
            _dtNhanVien.DefaultView.RowFilter = string.IsNullOrEmpty(kw)
                ? ""
                : string.Format("MaNhanVien LIKE '%{0}%' OR HoTen LIKE '%{0}%' OR SoDienThoai LIKE '%{0}%'", kw);
        }

        private void ResetFormNV()
        {
            _dangSuaNV = false;
            txtMaNV.Enabled = true;
            txtMaNV.BackColor = Color.White;
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            dtpNgayVaoLam.Value = DateTime.Today;
            if (cboTrangThaiNV.Items.Count > 0)
                cboTrangThaiNV.SelectedIndex = 0;
            txtMaNV.Focus();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
            if (row.Cells["MaNhanVien"].Value == null || row.Cells["MaNhanVien"].Value == DBNull.Value) return;

            _dangSuaNV = true;
            txtMaNV.Text = row.Cells["MaNhanVien"].Value.ToString();
            txtMaNV.Enabled = false;
            txtMaNV.BackColor = Color.FromArgb(238, 238, 238);
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";

            if (row.Cells["NgaySinh"].Value != null && row.Cells["NgaySinh"].Value != DBNull.Value)
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            if (row.Cells["NgayVaoLam"].Value != null && row.Cells["NgayVaoLam"].Value != DBNull.Value)
                dtpNgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);

            string trangThai = row.Cells["TrangThaiLamViec"].Value?.ToString() ?? "DANG_LAM";
            cboTrangThaiNV.SelectedItem = trangThai;
        }

        private void btnNhapMoiNV_Click(object sender, EventArgs e)
        {
            ResetFormNV();
        }

        private void btnLuuNV_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string trangThai = cboTrangThaiNV.SelectedItem?.ToString() ?? "DANG_LAM";

            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã NV, Họ tên và SĐT!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpNgaySinh.Value.Date >= DateTime.Today.AddYears(-15))
            {
                MessageBox.Show("Ngày sinh không hợp lệ (nhân viên phải từ 15 tuổi trở lên)!", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!_dangSuaNV)
                {
                    object exists = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.NhanVien WHERE MaNhanVien = @MaNV",
                        new SqlParameter("@MaNV", maNV));

                    if (Convert.ToInt32(exists) > 0)
                    {
                        MessageBox.Show("Mã nhân viên này đã tồn tại!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sqlInsert = @"
                        INSERT INTO dbo.NhanVien (MaNhanVien, HoTen, SoDienThoai, NgaySinh, NgayVaoLam, TrangThaiLamViec)
                        VALUES (@MaNV, @HoTen, @SDT, @NgaySinh, @NgayVaoLam, @TrangThai)";

                    DatabaseHelper.ExecuteNonQuery(sqlInsert,
                        new SqlParameter("@MaNV", maNV),
                        new SqlParameter("@HoTen", hoTen),
                        new SqlParameter("@SDT", sdt),
                        new SqlParameter("@NgaySinh", dtpNgaySinh.Value.Date),
                        new SqlParameter("@NgayVaoLam", dtpNgayVaoLam.Value.Date),
                        new SqlParameter("@TrangThai", trangThai));

                    MessageBox.Show("Thêm nhân viên mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string sqlUpdate = @"
                        UPDATE dbo.NhanVien
                        SET HoTen = @HoTen, SoDienThoai = @SDT, NgaySinh = @NgaySinh,
                            NgayVaoLam = @NgayVaoLam, TrangThaiLamViec = @TrangThai
                        WHERE MaNhanVien = @MaNV";

                    DatabaseHelper.ExecuteNonQuery(sqlUpdate,
                        new SqlParameter("@MaNV", maNV),
                        new SqlParameter("@HoTen", hoTen),
                        new SqlParameter("@SDT", sdt),
                        new SqlParameter("@NgaySinh", dtpNgaySinh.Value.Date),
                        new SqlParameter("@NgayVaoLam", dtpNgayVaoLam.Value.Date),
                        new SqlParameter("@TrangThai", trangThai));

                    MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDanhSachNhanVien();
                LoadComboBoxNhanVienTK();
                LoadDanhSachTaiKhoan();
                ResetFormNV();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region TAB 2: TÀI KHOẢN & PHÂN QUYỀN

        private void LoadComboBoxVaiTro()
        {
            DataTable dt = DatabaseHelper.GetData("SELECT MaVaiTro, TenVaiTro FROM dbo.VaiTro ORDER BY MaVaiTro");

            // ComboBox form bên phải
            cboVaiTroTK.DisplayMember = "TenVaiTro";
            cboVaiTroTK.ValueMember = "MaVaiTro";
            cboVaiTroTK.DataSource = dt.Copy();

            // ComboBox lọc phía trên bên trái (gán DisplayMember/ValueMember trước DataSource để tránh lỗi DataRowView)
            DataTable dtLoc = dt.Copy();
            DataRow allRow = dtLoc.NewRow();
            allRow["MaVaiTro"] = "ALL";
            allRow["TenVaiTro"] = "Tất cả vai trò";
            dtLoc.Rows.InsertAt(allRow, 0);

            cboLocVaiTro.DisplayMember = "TenVaiTro";
            cboLocVaiTro.ValueMember = "MaVaiTro";
            cboLocVaiTro.DataSource = dtLoc;
            cboLocVaiTro.SelectedIndex = 0;
        }

        private void LoadComboBoxNhanVienTK()
        {
            string sql = @"
                SELECT MaNhanVien, MaNhanVien + N' - ' + HoTen AS HienThi
                FROM dbo.NhanVien
                WHERE TrangThaiLamViec <> 'NGHI_VIEC'
                ORDER BY MaNhanVien";
            DataTable dt = DatabaseHelper.GetData(sql);
            cboNhanVienTK.DisplayMember = "HienThi";
            cboNhanVienTK.ValueMember = "MaNhanVien";
            cboNhanVienTK.DataSource = dt;
        }

        private void LoadDanhSachTaiKhoan()
        {
            string sql = @"
                SELECT 
                    tk.MaTaiKhoan,
                    tk.TenDangNhap,
                    tk.MaNhanVien,
                    nv.HoTen,
                    nv.TrangThaiLamViec,
                    tk.MaVaiTro,
                    vt.TenVaiTro,
                    CASE WHEN tk.TrangThaiHoatDong = 1 THEN N'Hoạt động' ELSE N'Khóa' END AS HoatDong,
                    tk.TrangThaiHoatDong
                FROM dbo.TaiKhoan tk
                JOIN dbo.NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                JOIN dbo.VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro
                ORDER BY tk.MaTaiKhoan";

            _dtTaiKhoan = DatabaseHelper.GetData(sql);
            dgvTaiKhoan.DataSource = _dtTaiKhoan;

            if (dgvTaiKhoan.Columns["MaTaiKhoan"] != null)
                dgvTaiKhoan.Columns["MaTaiKhoan"].DefaultCellStyle.ForeColor = Color.FromArgb(21, 101, 192);
            if (dgvTaiKhoan.Columns["TrangThaiHoatDong"] != null)
                dgvTaiKhoan.Columns["TrangThaiHoatDong"].Visible = false;
        }

        private void ApDungBoLocTK()
        {
            if (_dtTaiKhoan == null) return;
            if (cboLocVaiTro.SelectedValue == null || cboLocVaiTro.SelectedValue is DataRowView) return;

            string kw = txtTimTK.Text.Trim().Replace("'", "''");
            string maVT = cboLocVaiTro.SelectedValue.ToString();

            string filter = "";
            if (!string.IsNullOrEmpty(kw))
            {
                filter = string.Format("(MaTaiKhoan LIKE '%{0}%' OR TenDangNhap LIKE '%{0}%' OR HoTen LIKE '%{0}%')", kw);
            }
            if (maVT != "ALL")
            {
                string roleFilter = string.Format("MaVaiTro = '{0}'", maVT);
                filter = string.IsNullOrEmpty(filter) ? roleFilter : filter + " AND " + roleFilter;
            }

            _dtTaiKhoan.DefaultView.RowFilter = filter;
        }

        private void txtTimTK_TextChanged(object sender, EventArgs e)
        {
            ApDungBoLocTK();
        }

        private void cboLocVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungBoLocTK();
        }

        private void ResetFormTK()
        {
            _dangSuaTK = false;
            txtMaTK.Enabled = true;
            txtMaTK.BackColor = Color.White;
            txtMaTK.Clear();
            txtTenDN.Enabled = true;
            txtTenDN.BackColor = Color.White;
            txtTenDN.Clear();
            txtMatKhau.Enabled = true;
            txtMatKhau.BackColor = Color.White;
            txtMatKhau.Clear();

            if (cboNhanVienTK.Items.Count > 0) cboNhanVienTK.SelectedIndex = 0;
            if (cboVaiTroTK.Items.Count > 0) cboVaiTroTK.SelectedIndex = 0;
            chkHoatDong.Checked = true;
            btnDatLaiMK.Enabled = false;
            txtMaTK.Focus();
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];
            if (row.Cells["MaTaiKhoan"].Value == null || row.Cells["MaTaiKhoan"].Value == DBNull.Value) return;

            _dangSuaTK = true;

            txtMaTK.Text = row.Cells["MaTaiKhoan"].Value.ToString();
            txtMaTK.Enabled = false;
            txtMaTK.BackColor = Color.FromArgb(238, 238, 238);

            txtTenDN.Text = row.Cells["TenDangNhap"].Value?.ToString() ?? "";
            txtTenDN.Enabled = false;
            txtTenDN.BackColor = Color.FromArgb(238, 238, 238);

            txtMatKhau.Clear();
            txtMatKhau.Enabled = false;
            txtMatKhau.BackColor = Color.FromArgb(238, 238, 238);

            cboNhanVienTK.SelectedValue = row.Cells["MaNhanVien"].Value?.ToString();
            cboVaiTroTK.SelectedValue = row.Cells["MaVaiTro"].Value?.ToString();
            chkHoatDong.Checked = row.Cells["TrangThaiHoatDong"].Value != DBNull.Value
                               && Convert.ToBoolean(row.Cells["TrangThaiHoatDong"].Value);
            btnDatLaiMK.Enabled = true;
        }

        private void btnNhapMoiTK_Click(object sender, EventArgs e)
        {
            ResetFormTK();
        }

        private void btnLuuTK_Click(object sender, EventArgs e)
        {
            string maTK = txtMaTK.Text.Trim();
            string tenDN = txtTenDN.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string maNV = cboNhanVienTK.SelectedValue?.ToString();
            string maVT = cboVaiTroTK.SelectedValue?.ToString();
            bool hoatDong = chkHoatDong.Checked;

            if (string.IsNullOrEmpty(maTK) || string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(maVT))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin tài khoản!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_dangSuaTK && !hoatDong && string.Equals(tenDN, UserSession.TenTaiKhoan, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không thể tự khóa tài khoản đang đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!_dangSuaTK)
                {
                    if (matKhau.Length < 6)
                    {
                        MessageBox.Show("Mật khẩu phải có từ 6 ký tự trở lên!", "Mật khẩu yếu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMatKhau.Focus();
                        return;
                    }

                    object exists = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.TaiKhoan WHERE MaTaiKhoan = @MaTK OR TenDangNhap = @TenDN",
                        new SqlParameter("@MaTK", maTK),
                        new SqlParameter("@TenDN", tenDN));

                    if (Convert.ToInt32(exists) > 0)
                    {
                        MessageBox.Show("Mã tài khoản hoặc Tên đăng nhập đã tồn tại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string hash = PasswordHelper.HashPassword(matKhau);
                    string sqlInsert = @"
                        INSERT INTO dbo.TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhauHash, MaNhanVien, MaVaiTro, TrangThaiHoatDong)
                        VALUES (@MaTK, @TenDN, @Hash, @MaNV, @MaVT, @HoatDong)";

                    DatabaseHelper.ExecuteNonQuery(sqlInsert,
                        new SqlParameter("@MaTK", maTK),
                        new SqlParameter("@TenDN", tenDN),
                        new SqlParameter("@Hash", hash),
                        new SqlParameter("@MaNV", maNV),
                        new SqlParameter("@MaVT", maVT),
                        new SqlParameter("@HoatDong", hoatDong));

                    MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string sqlUpdate = @"
                        UPDATE dbo.TaiKhoan
                        SET MaNhanVien = @MaNV, MaVaiTro = @MaVT, TrangThaiHoatDong = @HoatDong
                        WHERE MaTaiKhoan = @MaTK";

                    DatabaseHelper.ExecuteNonQuery(sqlUpdate,
                        new SqlParameter("@MaTK", maTK),
                        new SqlParameter("@MaNV", maNV),
                        new SqlParameter("@MaVT", maVT),
                        new SqlParameter("@HoatDong", hoatDong));

                    MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDanhSachTaiKhoan();
                ResetFormTK();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDatLaiMK_Click(object sender, EventArgs e)
        {
            if (!_dangSuaTK || string.IsNullOrEmpty(txtMaTK.Text)) return;

            DialogResult dr = MessageBox.Show(
                "Đặt lại mật khẩu mặc định (123456) cho tài khoản " + txtTenDN.Text + "?",
                "Xác nhận đặt lại mật khẩu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr != DialogResult.Yes) return;

            try
            {
                string defaultHash = PasswordHelper.HashPassword("123456");
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE dbo.TaiKhoan SET MatKhauHash = @Hash WHERE MaTaiKhoan = @MaTK",
                    new SqlParameter("@Hash", defaultHash),
                    new SqlParameter("@MaTK", txtMaTK.Text.Trim()));

                MessageBox.Show("Đã đặt lại mật khẩu về mặc định: 123456", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đặt lại mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region TAB 3: MA TRẬN PHÂN QUYỀN

        private void LoadMaTranPhanQuyen()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Quyen", typeof(string));
            dt.Columns.Add("Admin", typeof(string));
            dt.Columns.Add("ThuNgan", typeof(string));
            dt.Columns.Add("PhucVu", typeof(string));
            dt.Columns.Add("QuanLyKho", typeof(string));

            object[,] matrix = new object[,]
            {
                { "QuanLyNhanVien", "Có", "-", "-", "-" },
                { "QuanLyTaiKhoan", "Có", "-", "-", "-" },
                { "QuanLyNhomMonVaMon", "Có", "-", "-", "-" },
                { "QuanLyBan", "Có", "-", "-", "-" },
                { "XemTinhTrangBan", "Có", "Có", "Có", "-" },
                { "QuanLyCaLamViec", "Có", "-", "-", "-" },
                { "MoDongPhienCa", "Có", "Có", "-", "-" },
                { "TraCuuPhienCa", "Có", "Có", "-", "-" },
                { "QuanLyNguyenLieu", "Có", "-", "-", "Có" },
                { "QuanLyCongThuc", "Có", "-", "-", "Có" },
                { "TraCuuCongThuc", "Có", "-", "Có", "Có" },
                { "QuanLyPhieuNhap", "Có", "-", "-", "Có" },
                { "QuanLyKiemKe", "Có", "-", "-", "Có" },
                { "XemBienDongKho", "Có", "-", "-", "Có" },
                { "TaoCapNhatPhieuGoiMon", "Có", "-", "Có", "-" },
                { "TraCuuPhieuGoiMon", "Có", "Có", "Có", "-" },
                { "XacNhanCheBien", "Có", "-", "Có", "-" },
                { "HuyMonTruocCheBien", "Có", "-", "Có", "-" },
                { "HuyMonSauCheBien", "Có", "-", "-", "-" },
                { "ThanhToanHoaDon", "Có", "Có", "-", "-" },
                { "HuyHoaDonDaThanhToan", "Có", "-", "-", "-" },
                { "TraCuuHoaDon", "Có", "Có", "-", "-" },
                { "XemBaoCaoThongKe", "Có", "-", "-", "-" }
            };

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                dt.Rows.Add(matrix[i, 0], matrix[i, 1], matrix[i, 2], matrix[i, 3], matrix[i, 4]);
            }

            dgvMaTranQuyen.DataSource = dt;
        }

        #endregion

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}