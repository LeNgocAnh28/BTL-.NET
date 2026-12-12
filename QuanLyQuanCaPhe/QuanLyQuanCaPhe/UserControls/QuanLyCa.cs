using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class QuanLyCa : UserControl
    {
        private string _maPhienDangMo = null;
        private bool _dangSuaLoaiCa = false;

        public QuanLyCa()
        {
            InitializeComponent();
            DinhDangBang(dgvPhienCa);
            DinhDangBang(dgvLoaiCa);
        }

        private void QuanLyCa_Load(object sender, EventArgs e)
        {
            if (this.DesignMode) return;

            PhanQuyenGiaoDien();
            LoadComboBoxLoaiCa();
            LoadDanhSachPhienCa();
            LoadDanhMucLoaiCa();
            ResetFormLoaiCa();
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

        private void PhanQuyenGiaoDien()
        {
            if (!AuthorizationService.HasPermission(Permission.ManageShiftTypes))
            {
                if (tabCaLamViec.TabPages.Contains(tabLoaiCa))
                    tabCaLamViec.TabPages.Remove(tabLoaiCa);
            }

            bool coQuyenMoDongCa = AuthorizationService.HasPermission(Permission.OpenCloseShift);
            btnMoCa.Visible = coQuyenMoDongCa;
            btnDongCa.Visible = coQuyenMoDongCa;
            cboLoaiCa.Enabled = coQuyenMoDongCa;
        }

        #region TAB 1: QUẢN LÝ PHIÊN CA (MỞ / ĐÓNG CA)

        private void LoadComboBoxLoaiCa()
        {
            string sql = @"
                SELECT MaCa,
                       TenCa + ' (' + LEFT(CONVERT(VARCHAR(8), GioBatDau), 5) + ' - ' + LEFT(CONVERT(VARCHAR(8), GioKetThuc), 5) + ')' AS HienThi
                FROM dbo.CaLamViec
                ORDER BY GioBatDau";
            DataTable dt = DatabaseHelper.GetData(sql);
            cboLoaiCa.DataSource = dt;
            cboLoaiCa.DisplayMember = "HienThi";
            cboLoaiCa.ValueMember = "MaCa";
        }

        public void LoadDanhSachPhienCa()
        {
            string sql = @"
                SELECT 
                    p.MaPhienCa,
                    c.TenCa,
                    nvMo.HoTen AS MoCa,
                    FORMAT(p.ThoiGianMo, 'dd/MM/yyyy HH:mm') AS ThoiGianMo,
                    ISNULL(nvDong.HoTen, '-') AS DongCa,
                    ISNULL(FORMAT(p.ThoiGianDong, 'dd/MM/yyyy HH:mm'), '-') AS ThoiGianDong,
                    p.TrangThaiPhien,
                    COUNT(h.MaHoaDon) AS SoHD,
                    ISNULL(SUM(h.TongTien), 0) AS DoanhThu
                FROM dbo.PhienCa p
                JOIN dbo.CaLamViec c ON p.MaCa = c.MaCa
                JOIN dbo.NhanVien nvMo ON p.MaNhanVienMoCa = nvMo.MaNhanVien
                LEFT JOIN dbo.NhanVien nvDong ON p.MaNhanVienDongCa = nvDong.MaNhanVien
                LEFT JOIN dbo.HoaDon h ON h.MaPhienCa = p.MaPhienCa AND h.TrangThaiThanhToan = 'DA_THANH_TOAN'
                GROUP BY p.MaPhienCa, c.TenCa, nvMo.HoTen, p.ThoiGianMo, nvDong.HoTen, p.ThoiGianDong, p.TrangThaiPhien
                ORDER BY p.ThoiGianMo DESC";

            DataTable dt = DatabaseHelper.GetData(sql);
            dgvPhienCa.DataSource = dt;

            if (dgvPhienCa.Columns["MaPhienCa"] != null)
            {
                dgvPhienCa.Columns["MaPhienCa"].DefaultCellStyle.ForeColor = Color.FromArgb(21, 101, 192);
            }
            if (dgvPhienCa.Columns["DoanhThu"] != null)
            {
                dgvPhienCa.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
                dgvPhienCa.Columns["DoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvPhienCa.Columns["SoHD"] != null)
            {
                dgvPhienCa.Columns["SoHD"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            DataRow[] rowsMo = dt.Select("TrangThaiPhien = 'DANG_MO'");
            bool coQuyenMoDongCa = AuthorizationService.HasPermission(Permission.OpenCloseShift);

            if (rowsMo.Length > 0)
            {
                DataRow r = rowsMo[0];
                _maPhienDangMo = r["MaPhienCa"].ToString();
                decimal doanhThuHienTai = Convert.ToDecimal(r["DoanhThu"]);

                lblTrangThaiCa.ForeColor = Color.FromArgb(46, 125, 50);
                lblTrangThaiCa.Text = string.Format(
                    "Đang mở: {0} ({1}) | Mở lúc {2} bởi {3} | {4} HĐ ({5:N0} đ)",
                    _maPhienDangMo, r["TenCa"], r["ThoiGianMo"], r["MoCa"], r["SoHD"], doanhThuHienTai);

                btnMoCa.Enabled = false;
                cboLoaiCa.Enabled = false;
                btnDongCa.Enabled = coQuyenMoDongCa;
            }
            else
            {
                _maPhienDangMo = null;
                lblTrangThaiCa.ForeColor = Color.FromArgb(198, 40, 40);
                lblTrangThaiCa.Text = "Chưa có phiên ca nào đang mở. Vui lòng chọn loại ca để mở ca làm việc.";

                btnMoCa.Enabled = coQuyenMoDongCa;
                cboLoaiCa.Enabled = coQuyenMoDongCa;
                btnDongCa.Enabled = false;
            }
        }

        private void btnMoCa_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.OpenCloseShift))
            {
                MessageBox.Show("Bạn không có quyền mở ca làm việc!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboLoaiCa.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại ca!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maCa = cboLoaiCa.SelectedValue.ToString();
                string prefix = "PC" + DateTime.Now.ToString("yyyyMMdd");

                object countObj = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.PhienCa WHERE MaPhienCa LIKE @Prefix + '%'",
                    new SqlParameter("@Prefix", prefix));

                int stt = Convert.ToInt32(countObj) + 1;
                string maPhienMoi = prefix + stt.ToString("D2");

                string sqlInsert = @"
                    INSERT INTO dbo.PhienCa (MaPhienCa, MaCa, MaNhanVienMoCa, ThoiGianMo, TrangThaiPhien)
                    VALUES (@MaPhienCa, @MaCa, @MaNV, GETDATE(), 'DANG_MO')";

                DatabaseHelper.ExecuteNonQuery(sqlInsert,
                    new SqlParameter("@MaPhienCa", maPhienMoi),
                    new SqlParameter("@MaCa", maCa),
                    new SqlParameter("@MaNV", UserSession.MaNhanVien));

                MessageBox.Show("Mở ca làm việc thành công (" + maPhienMoi + ")!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhienCa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDongCa_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.OpenCloseShift))
            {
                MessageBox.Show("Bạn không có quyền đóng ca làm việc!", "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(_maPhienDangMo)) return;

            DialogResult dr = MessageBox.Show(
                "Xác nhận đóng phiên ca " + _maPhienDangMo + "?",
                "Xác nhận đóng ca",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr != DialogResult.Yes) return;

            try
            {
                string sqlUpdate = @"
                    UPDATE dbo.PhienCa
                    SET TrangThaiPhien = 'DA_DONG',
                        ThoiGianDong = GETDATE(),
                        MaNhanVienDongCa = @MaNV
                    WHERE MaPhienCa = @MaPhienCa AND TrangThaiPhien = 'DANG_MO'";

                DatabaseHelper.ExecuteNonQuery(sqlUpdate,
                    new SqlParameter("@MaNV", UserSession.MaNhanVien),
                    new SqlParameter("@MaPhienCa", _maPhienDangMo));

                MessageBox.Show("Đã đóng phiên ca thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhienCa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đóng ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadComboBoxLoaiCa();
            LoadDanhSachPhienCa();
        }

        #endregion

        #region TAB 2: DANH MỤC LOẠI CA (ADMIN)

        private void LoadDanhMucLoaiCa()
        {
            string sql = "SELECT MaCa, TenCa, GioBatDau, GioKetThuc FROM dbo.CaLamViec ORDER BY GioBatDau";
            dgvLoaiCa.DataSource = DatabaseHelper.GetData(sql);

            if (dgvLoaiCa.Columns["MaCa"] != null)
            {
                dgvLoaiCa.Columns["MaCa"].HeaderText = "MaCa";
                dgvLoaiCa.Columns["MaCa"].DefaultCellStyle.ForeColor = Color.FromArgb(21, 101, 192);
            }
            if (dgvLoaiCa.Columns["TenCa"] != null) dgvLoaiCa.Columns["TenCa"].HeaderText = "TenCa";
            if (dgvLoaiCa.Columns["GioBatDau"] != null) dgvLoaiCa.Columns["GioBatDau"].HeaderText = "GioBatDau";
            if (dgvLoaiCa.Columns["GioKetThuc"] != null) dgvLoaiCa.Columns["GioKetThuc"].HeaderText = "GioKetThuc";
        }

        private void ResetFormLoaiCa()
        {
            _dangSuaLoaiCa = false;
            txtMaCa.Enabled = true;
            txtMaCa.BackColor = Color.White;
            txtMaCa.Clear();
            txtTenCa.Clear();
            dtpGioBatDau.Value = DateTime.Today.AddHours(7);
            dtpGioKetThuc.Value = DateTime.Today.AddHours(12);
            txtMaCa.Focus();
        }

        private void dgvLoaiCa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvLoaiCa.Rows[e.RowIndex];
            _dangSuaLoaiCa = true;
            txtMaCa.Text = row.Cells["MaCa"].Value.ToString();
            txtMaCa.Enabled = false;
            txtMaCa.BackColor = Color.FromArgb(238, 238, 238);
            txtTenCa.Text = row.Cells["TenCa"].Value.ToString();

            TimeSpan gioBD = (TimeSpan)row.Cells["GioBatDau"].Value;
            TimeSpan gioKT = (TimeSpan)row.Cells["GioKetThuc"].Value;
            dtpGioBatDau.Value = DateTime.Today.Add(gioBD);
            dtpGioKetThuc.Value = DateTime.Today.Add(gioKT);
        }

        private void btnNhapMoiCa_Click(object sender, EventArgs e)
        {
            ResetFormLoaiCa();
        }

        private void btnLuuCa_Click(object sender, EventArgs e)
        {
            string maCa = txtMaCa.Text.Trim();
            string tenCa = txtTenCa.Text.Trim();
            TimeSpan gioBD = dtpGioBatDau.Value.TimeOfDay;
            TimeSpan gioKT = dtpGioKetThuc.Value.TimeOfDay;

            if (string.IsNullOrEmpty(maCa) || string.IsNullOrEmpty(tenCa))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã ca và Tên ca!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (gioBD >= gioKT)
            {
                MessageBox.Show("Giờ bắt đầu phải nhỏ hơn Giờ kết thúc!", "Sai khung giờ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!_dangSuaLoaiCa)
                {
                    object exists = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.CaLamViec WHERE MaCa = @MaCa",
                        new SqlParameter("@MaCa", maCa));

                    if (Convert.ToInt32(exists) > 0)
                    {
                        MessageBox.Show("Mã ca này đã tồn tại!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sqlInsert = "INSERT INTO dbo.CaLamViec (MaCa, TenCa, GioBatDau, GioKetThuc) VALUES (@MaCa, @TenCa, @GioBD, @GioKT)";
                    DatabaseHelper.ExecuteNonQuery(sqlInsert,
                        new SqlParameter("@MaCa", maCa),
                        new SqlParameter("@TenCa", tenCa),
                        new SqlParameter("@GioBD", gioBD),
                        new SqlParameter("@GioKT", gioKT));

                    MessageBox.Show("Thêm loại ca mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string sqlUpdate = "UPDATE dbo.CaLamViec SET TenCa = @TenCa, GioBatDau = @GioBD, GioKetThuc = @GioKT WHERE MaCa = @MaCa";
                    DatabaseHelper.ExecuteNonQuery(sqlUpdate,
                        new SqlParameter("@MaCa", maCa),
                        new SqlParameter("@TenCa", tenCa),
                        new SqlParameter("@GioBD", gioBD),
                        new SqlParameter("@GioKT", gioKT));

                    MessageBox.Show("Cập nhật loại ca thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDanhMucLoaiCa();
                LoadComboBoxLoaiCa();
                ResetFormLoaiCa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu loại ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}