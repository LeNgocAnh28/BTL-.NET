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

            // Đưa DateTimePicker về định dạng 24h cho đồng bộ với bảng SQL
            dtpGioBatDau.CustomFormat = "HH:mm";
            dtpGioKetThuc.CustomFormat = "HH:mm";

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
            bool laAdmin = string.Equals(UserSession.TenVaiTro, "Admin", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(UserSession.MaVaiTro, "VT01", StringComparison.OrdinalIgnoreCase);

            if (!laAdmin && tabCaLamViec.TabPages.Contains(tabLoaiCa))
            {
                tabCaLamViec.TabPages.Remove(tabLoaiCa);
            }
        }

        #region TAB 1: QUẢN LÝ PHIÊN CA (MỞ / ĐÓNG CA)

        private void LoadComboBoxLoaiCa()
        {
            string sql = @"
                SELECT MaCa, 
                       TenCa + N' (' + LEFT(CONVERT(VARCHAR(8), GioBatDau, 108), 5) + N' - ' + LEFT(CONVERT(VARCHAR(8), GioKetThuc, 108), 5) + N')' AS HienThi
                FROM dbo.LoaiCa
                ORDER BY MaCa";
            DataTable dt = DatabaseHelper.GetData(sql);
            cboLoaiCa.DataSource = dt;
            cboLoaiCa.DisplayMember = "HienThi";
            cboLoaiCa.ValueMember = "MaCa";
        }

        private void LoadDanhSachPhienCa()
        {
            string sql = @"
                SELECT 
                    pc.MaPhienCa,
                    lc.TenCa,
                    nvMo.HoTen AS MoCa,
                    pc.ThoiGianMo,
                    ISNULL(nvDong.HoTen, N'-') AS DongCa,
                    pc.ThoiGianDong,
                    pc.TrangThaiPhien,
                    COUNT(DISTINCT hd.MaHoaDon) AS SoHD,
                    ISNULL(SUM(CASE WHEN hd.TrangThaiHoaDon = 'DA_THANH_TOAN' THEN hd.TongThanhToan ELSE 0 END), 0) AS DoanhThu
                FROM dbo.PhienCa pc
                JOIN dbo.LoaiCa lc ON pc.MaCa = lc.MaCa
                JOIN dbo.NhanVien nvMo ON pc.MaNhanVienMo = nvMo.MaNhanVien
                LEFT JOIN dbo.NhanVien nvDong ON pc.MaNhanVienDong = nvDong.MaNhanVien
                LEFT JOIN dbo.HoaDon hd ON pc.MaPhienCa = hd.MaPhienCa
                GROUP BY pc.MaPhienCa, lc.TenCa, nvMo.HoTen, pc.ThoiGianMo, nvDong.HoTen, pc.ThoiGianDong, pc.TrangThaiPhien
                ORDER BY pc.ThoiGianMo DESC, pc.MaPhienCa DESC";

            DataTable dt = DatabaseHelper.GetData(sql);
            dgvPhienCa.DataSource = dt;

            if (dgvPhienCa.Columns["MaPhienCa"] != null)
                dgvPhienCa.Columns["MaPhienCa"].DefaultCellStyle.ForeColor = Color.FromArgb(21, 101, 192);
            if (dgvPhienCa.Columns["ThoiGianMo"] != null)
                dgvPhienCa.Columns["ThoiGianMo"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (dgvPhienCa.Columns["ThoiGianDong"] != null)
                dgvPhienCa.Columns["ThoiGianDong"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (dgvPhienCa.Columns["DoanhThu"] != null)
            {
                dgvPhienCa.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
                dgvPhienCa.Columns["DoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            CapNhatThanhTrangThaiCaMo(dt);
        }

        private void CapNhatThanhTrangThaiCaMo(DataTable dt)
        {
            _maPhienDangMo = null;
            foreach (DataRow row in dt.Rows)
            {
                if (row["TrangThaiPhien"].ToString() == "DANG_MO")
                {
                    _maPhienDangMo = row["MaPhienCa"].ToString();
                    string tenCa = row["TenCa"].ToString();
                    DateTime tgMo = Convert.ToDateTime(row["ThoiGianMo"]);
                    string nguoiMo = row["MoCa"].ToString();
                    int soHD = Convert.ToInt32(row["SoHD"]);
                    decimal doanhThu = Convert.ToDecimal(row["DoanhThu"]);

                    lblTrangThaiCaMo.ForeColor = Color.FromArgb(46, 125, 50);
                    lblTrangThaiCaMo.Text = string.Format(
                        "Đang mở: {0} ({1}) | Mở lúc {2:HH:mm dd/MM} bởi {3} | {4} HĐ ({5:N0} đ)",
                        _maPhienDangMo, tenCa, tgMo, nguoiMo, soHD, doanhThu);
                    break;
                }
            }

            if (string.IsNullOrEmpty(_maPhienDangMo))
            {
                lblTrangThaiCaMo.ForeColor = Color.FromArgb(198, 40, 40);
                lblTrangThaiCaMo.Text = "Hiện chưa có phiên ca nào đang mở";
                cboLoaiCa.Enabled = true;
                btnMoCa.Enabled = true;
                btnDongCa.Enabled = false;
            }
            else
            {
                cboLoaiCa.Enabled = false;
                btnMoCa.Enabled = false;
                btnDongCa.Enabled = true;
            }
        }

        private void dgvPhienCa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvPhienCa.Rows[e.RowIndex];
            if (row.Cells["MaPhienCa"].Value == null || row.Cells["MaPhienCa"].Value == DBNull.Value) return;

            string maPhien = row.Cells["MaPhienCa"].Value.ToString();
            string tenCa = row.Cells["TenCa"].Value?.ToString() ?? "";
            DateTime tgMo = Convert.ToDateTime(row.Cells["ThoiGianMo"].Value);
            string nguoiMo = row.Cells["MoCa"].Value?.ToString() ?? "";
            string trangThai = row.Cells["TrangThaiPhien"].Value?.ToString() ?? "";
            int soHD = row.Cells["SoHD"].Value != DBNull.Value ? Convert.ToInt32(row.Cells["SoHD"].Value) : 0;
            decimal doanhThu = row.Cells["DoanhThu"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["DoanhThu"].Value) : 0;

            if (trangThai == "DANG_MO")
            {
                lblTrangThaiCaMo.ForeColor = Color.FromArgb(46, 125, 50);
                lblTrangThaiCaMo.Text = string.Format(
                    "Đang mở: {0} ({1}) | Mở lúc {2:HH:mm dd/MM} bởi {3} | {4} HĐ ({5:N0} đ)",
                    maPhien, tenCa, tgMo, nguoiMo, soHD, doanhThu);
            }
            else
            {
                string nguoiDong = row.Cells["DongCa"].Value?.ToString() ?? "-";
                string tgDongStr = row.Cells["ThoiGianDong"].Value != null && row.Cells["ThoiGianDong"].Value != DBNull.Value
                    ? Convert.ToDateTime(row.Cells["ThoiGianDong"].Value).ToString("HH:mm dd/MM")
                    : "-";

                lblTrangThaiCaMo.ForeColor = Color.FromArgb(62, 39, 35);
                lblTrangThaiCaMo.Text = string.Format(
                    "[Xem lịch sử] {0} ({1}) | Mở: {2:HH:mm dd/MM} ({3}) - Đóng: {4} ({5}) | {6} HĐ ({7:N0} đ)",
                    maPhien, tenCa, tgMo, nguoiMo, tgDongStr, nguoiDong, soHD, doanhThu);
            }
        }

        private string TaoMaPhienCaMoi()
        {
            string prefix = "PC" + DateTime.Now.ToString("yyyyMMdd");
            string sql = "SELECT COUNT(*) FROM dbo.PhienCa WHERE MaPhienCa LIKE @Prefix + '%'";
            object countObj = DatabaseHelper.ExecuteScalar(sql, new SqlParameter("@Prefix", prefix));
            int stt = (countObj != null ? Convert.ToInt32(countObj) : 0) + 1;
            return prefix + stt.ToString("D2");
        }

        private string LayMaNhanVienHopLe()
        {
            if (!string.IsNullOrEmpty(UserSession.MaNhanVien))
                return UserSession.MaNhanVien;

            object fallback = DatabaseHelper.ExecuteScalar("SELECT TOP 1 MaNhanVien FROM dbo.NhanVien ORDER BY MaNhanVien");
            return fallback?.ToString();
        }

        private void btnMoCa_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_maPhienDangMo))
            {
                MessageBox.Show("Đang có phiên ca mở (" + _maPhienDangMo + "). Vui lòng đóng ca hiện tại trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboLoaiCa.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại ca!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNV = LayMaNhanVienHopLe();
            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Không tìm thấy thông tin nhân viên hợp lệ trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string maCa = cboLoaiCa.SelectedValue.ToString();
            string maPhienMoi = TaoMaPhienCaMoi();

            try
            {
                string sql = @"
                    INSERT INTO dbo.PhienCa (MaPhienCa, MaCa, MaNhanVienMo, ThoiGianMo, TrangThaiPhien)
                    VALUES (@MaPhien, @MaCa, @MaNV, GETDATE(), 'DANG_MO')";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@MaPhien", maPhienMoi),
                    new SqlParameter("@MaCa", maCa),
                    new SqlParameter("@MaNV", maNV));

                MessageBox.Show("Mở ca làm việc thành công! Mã phiên: " + maPhienMoi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhienCa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDongCa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maPhienDangMo))
            {
                MessageBox.Show("Hiện không có phiên ca nào đang mở!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show(
                "Xác nhận đóng phiên ca " + _maPhienDangMo + "?",
                "Xác nhận đóng ca",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dr != DialogResult.Yes) return;

            string maNVDong = LayMaNhanVienHopLe();
            if (string.IsNullOrEmpty(maNVDong))
            {
                MessageBox.Show("Không tìm thấy thông tin nhân viên hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string sql = @"
                    UPDATE dbo.PhienCa
                    SET MaNhanVienDong = @MaNV,
                        ThoiGianDong = GETDATE(),
                        TrangThaiPhien = 'DA_DONG'
                    WHERE MaPhienCa = @MaPhien";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@MaNV", maNVDong),
                    new SqlParameter("@MaPhien", _maPhienDangMo));

                MessageBox.Show("Đã đóng phiên ca " + _maPhienDangMo + "!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhienCa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đóng ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoiPhienCa_Click(object sender, EventArgs e)
        {
            LoadComboBoxLoaiCa();
            LoadDanhSachPhienCa();
        }

        #endregion

        #region TAB 2: DANH MỤC LOẠI CA (ADMIN)

        private void LoadDanhMucLoaiCa()
        {
            string sql = "SELECT MaCa, TenCa, GioBatDau, GioKetThuc FROM dbo.LoaiCa ORDER BY MaCa";
            dgvLoaiCa.DataSource = DatabaseHelper.GetData(sql);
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
            if (row.Cells["MaCa"].Value == null || row.Cells["MaCa"].Value == DBNull.Value) return;

            _dangSuaLoaiCa = true;

            txtMaCa.Text = row.Cells["MaCa"].Value.ToString();
            txtMaCa.Enabled = false;
            txtMaCa.BackColor = Color.FromArgb(238, 238, 238);
            txtTenCa.Text = row.Cells["TenCa"].Value?.ToString() ?? "";

            if (row.Cells["GioBatDau"].Value != DBNull.Value && TimeSpan.TryParse(row.Cells["GioBatDau"].Value.ToString(), out TimeSpan tsBD))
                dtpGioBatDau.Value = DateTime.Today.Add(tsBD);
            if (row.Cells["GioKetThuc"].Value != DBNull.Value && TimeSpan.TryParse(row.Cells["GioKetThuc"].Value.ToString(), out TimeSpan tsKT))
                dtpGioKetThuc.Value = DateTime.Today.Add(tsKT);
        }

        private void btnNhapMoiLoaiCa_Click(object sender, EventArgs e)
        {
            ResetFormLoaiCa();
        }

        private void btnLuuLoaiCa_Click(object sender, EventArgs e)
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

            if (gioKT <= gioBD)
            {
                MessageBox.Show("Giờ kết thúc phải lớn hơn giờ bắt đầu!", "Thời gian không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!_dangSuaLoaiCa)
                {
                    object exists = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.LoaiCa WHERE MaCa = @MaCa",
                        new SqlParameter("@MaCa", maCa));

                    if (Convert.ToInt32(exists) > 0)
                    {
                        MessageBox.Show("Mã ca này đã tồn tại!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sqlInsert = @"
                        INSERT INTO dbo.LoaiCa (MaCa, TenCa, GioBatDau, GioKetThuc)
                        VALUES (@MaCa, @TenCa, @GioBD, @GioKT)";

                    DatabaseHelper.ExecuteNonQuery(sqlInsert,
                        new SqlParameter("@MaCa", maCa),
                        new SqlParameter("@TenCa", tenCa),
                        new SqlParameter("@GioBD", gioBD),
                        new SqlParameter("@GioKT", gioKT));

                    MessageBox.Show("Thêm loại ca mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string sqlUpdate = @"
                        UPDATE dbo.LoaiCa
                        SET TenCa = @TenCa, GioBatDau = @GioBD, GioKetThuc = @GioKT
                        WHERE MaCa = @MaCa";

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

        private void dtpGioKetThuc_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}