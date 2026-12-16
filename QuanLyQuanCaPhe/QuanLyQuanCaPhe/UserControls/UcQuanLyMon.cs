using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class UcQuanLyMon : UserControl
    {
        // DataTable dung de luu danh sach mon doc tu CSDL.
        private DataTable tblMon;

        // DataTable dung de luu danh sach nhom mon.
        private DataTable tblNhomMon;

        // Hai bien nay cho biet nguoi dung dang o che do Them hay Sua.
        private bool dangThemMon = false;
        private bool dangSuaMon = false;

        // Luu ma mon va ma nhom cua dong dang duoc chon.
        private string maMonDangChon = "";
        private string maNhomBanDau = "";

        // Dung de khong chay loc du lieu khi dang nap ComboBox.
        private bool dangNapDuLieu = false;

        private RecipeService recipeService;

        // Bảng lưu chi tiết công thức đang thao tác
        private DataTable tblChiTietCongThuc;

        // Bảng danh sách nguyên liệu
        private DataTable tblNguyenLieu;

        // Kiểm tra trạng thái tạo và sửa công thức
        private bool dangTaoCongThuc = false;
        private bool dangSuaCongThuc = false;
        private bool dangChuyenTabBangCode = false;
        public UcQuanLyMon()
        {
            InitializeComponent();
            GanSuKien();

            recipeService = new RecipeService(DatabaseHelper.GetConnection);
        }

        // Gan su kien cho cac dieu khien tren giao dien.
        // Khong can sua file UcQuanLyMon.Designer.cs.
        private void GanSuKien()
        {
            this.Load += UcQuanLyMon_Load;

            btnThemMon.Click += btnThemMon_Click;
            btnSuaMon.Click += btnSuaMon_Click;
            btnLuuMon.Click += btnLuuMon_Click;
            btnNgungKinhDoanh.Click += btnNgungKinhDoanh_Click;
            btnXoamon.Click += btnXoamon_Click;
            btnXemCongThuc.Click += btnXemCongThuc_Click;

            DataGridViewDanhSach.CellClick += DataGridViewDanhSach_CellClick;
            txtTimkiem.TextChanged += txtTimkiem_TextChanged;
            cboLoctheonhom.SelectedIndexChanged += cboLoctheonhom_SelectedIndexChanged;
            chkDangKD.CheckedChanged += chkDangKD_CheckedChanged;
        }

        // =========================================================
        // 1. KHOI DONG TAB DO UONG
        // =========================================================

        private void UcQuanLyMon_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            try
            {
                PhanQuyenGiaoDien();
                LoadDanhSachNhomMon();
                Load_DataGridView();
                ResetValues();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách đồ uống: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Chi Admin moi duoc them, sua va ngung kinh doanh do uong.
        // Cac vai tro khac van duoc xem danh sach mon.
        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = AuthorizationService.HasPermission(Permission.ManageMenuGroups);

            btnThemMon.Enabled = laAdmin;
            btnSuaMon.Enabled = false;
            btnLuuMon.Enabled = false;
            btnNgungKinhDoanh.Enabled = false;
            btnXoamon.Enabled = false;
            // Trang thai ban dau cua tab Nhom mon
            btnNhapMoiNhom.Enabled = laAdmin;
            btnLuuNhom.Enabled = false;
            btnXoaNhom.Enabled = false;

            txtMaNhom.Enabled = false;
            txtTennhom.Enabled = false;
            chkTrangThaiHoatDong.Enabled = false;

            btnLuuNhom.Text = "Lưu nhóm";

            // Thu ngan khong co quyen tra cuu cong thuc theo ma tran phan quyen.
            bool duocXemCongThuc = UserSession.MaVaiTro == "VT01"
                                || UserSession.MaVaiTro == "VT03"
                                || UserSession.MaVaiTro == "VT04";
            btnXemCongThuc.Enabled = duocXemCongThuc;
            btnTaoCongThuc.Enabled = laAdmin;
            btnSuaCongThuc.Enabled = laAdmin;

            txtMaMon.Enabled = false;
            txtTenMon.Enabled = false;
            cboNhomMon.Enabled = false;
            numGiaBan.Enabled = false;
            chkTrangThaiKinhDoanh.Enabled = false;
        }

        // =========================================================
        // 2. TAI DANH SACH NHOM MON VA DO UONG
        // =========================================================

        private void LoadDanhSachNhomMon()
        {
            string sql = @"
                SELECT MaNhom, TenNhom, TrangThaiHoatDong
                FROM dbo.NhomMon
                ORDER BY TenNhom";

            tblNhomMon = DatabaseHelper.GetData(sql);
            DataGridViewDSNhommon.DataSource = tblNhomMon;

            DataGridViewDSNhommon.Columns["MaNhom"].HeaderText = "Mã nhóm";
            DataGridViewDSNhommon.Columns["TenNhom"].HeaderText = "Tên nhóm";
            DataGridViewDSNhommon.Columns["TrangThaiHoatDong"].HeaderText = "Đang hoạt động";

            DataGridViewDSNhommon.AllowUserToAddRows = false;
            DataGridViewDSNhommon.ReadOnly = true;
            DataGridViewDSNhommon.MultiSelect = false;
            DataGridViewDSNhommon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dangNapDuLieu = true;

            // ComboBox loc: co them dong 'Tat ca nhom mon'.
            DataTable tblLoc = tblNhomMon.Copy();
            DataRow dongTatCa = tblLoc.NewRow();
            dongTatCa["MaNhom"] = "ALL";
            dongTatCa["TenNhom"] = "Tất cả nhóm món";
            dongTatCa["TrangThaiHoatDong"] = true;
            tblLoc.Rows.InsertAt(dongTatCa, 0);

            cboLoctheonhom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoctheonhom.DisplayMember = "TenNhom";
            cboLoctheonhom.ValueMember = "MaNhom";
            cboLoctheonhom.DataSource = tblLoc;
            cboLoctheonhom.SelectedIndex = 0;

            
            cboNhomMon.DisplayMember = "TenNhom";
            cboNhomMon.ValueMember = "MaNhom";
            cboNhomMon.DataSource = tblNhomMon.Copy();
            cboNhomMon.SelectedIndex = -1;

            dangNapDuLieu = false;
        }

 
        private void Load_DataGridView()
        {
            string sql = @"
                SELECT
                    m.MaMon,
                    m.TenMon,
                    m.MaNhom,
                    n.TenNhom,
                    m.GiaBan,
                    m.TrangThaiKinhDoanh,
                    CASE
                        WHEN m.TrangThaiKinhDoanh = 1 THEN N'Đang KD'
                        ELSE N'Ngừng KD'
                    END AS TrangThai
                FROM dbo.Mon AS m
                INNER JOIN dbo.NhomMon AS n ON m.MaNhom = n.MaNhom
                ORDER BY m.MaMon";

            tblMon = DatabaseHelper.GetData(sql);
            DataGridViewDanhSach.DataSource = tblMon;

            // Dat tieu de cac cot.
            DataGridViewDanhSach.Columns["MaMon"].HeaderText = "Mã món";
            DataGridViewDanhSach.Columns["TenMon"].HeaderText = "Tên món";
            DataGridViewDanhSach.Columns["TenNhom"].HeaderText = "Nhóm món";
            DataGridViewDanhSach.Columns["GiaBan"].HeaderText = "Giá bán (đ)";
            DataGridViewDanhSach.Columns["TrangThai"].HeaderText = "Trạng thái";

            // Hai cot nay can cho viec loc va do du lieu len form, khong can hien thi.
            DataGridViewDanhSach.Columns["MaNhom"].Visible = false;
            DataGridViewDanhSach.Columns["TrangThaiKinhDoanh"].Visible = false;

            DataGridViewDanhSach.Columns["MaMon"].FillWeight = 75;
            DataGridViewDanhSach.Columns["TenMon"].FillWeight = 145;
            DataGridViewDanhSach.Columns["TenNhom"].FillWeight = 145;
            DataGridViewDanhSach.Columns["GiaBan"].FillWeight = 95;
            DataGridViewDanhSach.Columns["TrangThai"].FillWeight = 90;
            DataGridViewDanhSach.Columns["GiaBan"].DefaultCellStyle.Format = "N0";

            DataGridViewDanhSach.AllowUserToAddRows = false;
            DataGridViewDanhSach.ReadOnly = true;
            DataGridViewDanhSach.MultiSelect = false;
            DataGridViewDanhSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            ApDungBoLocMon();
        }

        // =========================================================
        // 3. TIM KIEM VA LOC DO UONG
        // =========================================================

        private void txtTimkiem_TextChanged(object sender, EventArgs e)
        {
            ApDungBoLocMon();
        }

        private void cboLoctheonhom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu) return;
            ApDungBoLocMon();
        }

        private void chkDangKD_CheckedChanged(object sender, EventArgs e)
        {
            ApDungBoLocMon();
        }

        private void ApDungBoLocMon()
        {
            if (tblMon == null) return;

            List<string> dieuKien = new List<string>();
            string tuKhoa = txtTimkiem.Text.Trim();

            if (tuKhoa.Length > 0)
            {
                // Thay cac ky tu dac biet de tranh loi RowFilter.
                tuKhoa = tuKhoa.Replace("'", "''");
                tuKhoa = tuKhoa.Replace("[", "[[]");
                tuKhoa = tuKhoa.Replace("%", "[%]");
                tuKhoa = tuKhoa.Replace("*", "[*]");

                dieuKien.Add("(MaMon LIKE '%" + tuKhoa + "%' OR TenMon LIKE '%" + tuKhoa + "%')");
            }

            if (cboLoctheonhom.SelectedValue != null
                && !(cboLoctheonhom.SelectedValue is DataRowView))
            {
                string maNhomLoc = cboLoctheonhom.SelectedValue.ToString();
                if (maNhomLoc != "ALL")
                {
                    maNhomLoc = maNhomLoc.Replace("'", "''");
                    dieuKien.Add("MaNhom = '" + maNhomLoc + "'");
                }
            }

            if (chkDangKD.Checked)
            {
                dieuKien.Add("TrangThaiKinhDoanh = true");
            }

            tblMon.DefaultView.RowFilter = string.Join(" AND ", dieuKien);
        }

        // =========================================================
        // 4. CHON MOT MON TREN DATAGRIDVIEW
        // =========================================================

        private void DataGridViewDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dangThemMon || dangSuaMon || dangTaoCongThuc || dangSuaCongThuc)
            {
                MessageBox.Show(
                    "Bạn hãy lưu thao tác đang thực hiện trước khi chọn món khác!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (DataGridViewDanhSach.CurrentRow == null) return;

            DataGridViewRow dong = DataGridViewDanhSach.Rows[e.RowIndex];
            if (dong.Cells["MaMon"].Value == null || dong.Cells["MaMon"].Value == DBNull.Value)
                return;

            maMonDangChon = dong.Cells["MaMon"].Value.ToString();
            maNhomBanDau = dong.Cells["MaNhom"].Value.ToString();

            txtMaMon.Text = maMonDangChon;
            txtTenMon.Text = dong.Cells["TenMon"].Value.ToString();
            cboNhomMon.SelectedValue = maNhomBanDau;
            numGiaBan.Value = Convert.ToDecimal(dong.Cells["GiaBan"].Value);
            chkTrangThaiKinhDoanh.Checked = Convert.ToBoolean(dong.Cells["TrangThaiKinhDoanh"].Value);

            _KhoaThongTinMon();

            bool laAdmin = AuthorizationService.HasPermission(Permission.ManageMenuGroups);
            btnThemMon.Enabled = laAdmin;
            btnSuaMon.Enabled = laAdmin;
            btnLuuMon.Enabled = false;
            btnNgungKinhDoanh.Enabled = laAdmin && chkTrangThaiKinhDoanh.Checked;
            btnXoamon.Enabled = laAdmin;

            bool duocXemCongThuc = UserSession.MaVaiTro == "VT01"
                                || UserSession.MaVaiTro == "VT03"
                                || UserSession.MaVaiTro == "VT04";
            btnXemCongThuc.Enabled = duocXemCongThuc;
            btnTaoCongThuc.Enabled = laAdmin;
            btnSuaCongThuc.Enabled = laAdmin;
            // Neu dang mo tab Cong thuc thi tai lai theo mon vua chon.
            if (tabChiTietMon.SelectedTab == tpCongThuc
                && btnXemCongThuc.Enabled)
            {
                btnXemCongThuc_Click(null, EventArgs.Empty);
            }
        }

        // =========================================================
        // 5. THEM MON
        // =========================================================

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền thêm đồ uống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dangThemMon = true;
            dangSuaMon = false;
            maMonDangChon = "";
            maNhomBanDau = "";

            ResetValues();
            txtMaMon.Enabled = true;
            txtTenMon.Enabled = true;
            cboNhomMon.Enabled = true;
            numGiaBan.Enabled = true;
            chkTrangThaiKinhDoanh.Enabled = true;

            btnThemMon.Enabled = false;
            btnSuaMon.Enabled = false;
            btnNgungKinhDoanh.Enabled = false;
            btnXoamon.Enabled = false;
            btnLuuMon.Enabled = true;
            btnXemCongThuc.Enabled = false;

            if (cboNhomMon.Items.Count > 0)
                cboNhomMon.SelectedIndex = -1;

            txtMaMon.Focus();
        }

        // =========================================================
        // 6. SUA MON
        // =========================================================

        private void btnSuaMon_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền sửa đồ uống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn chưa chọn món cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dangSuaMon = true;
            dangThemMon = false;

            txtMaMon.Enabled = false;
            txtTenMon.Enabled = true;
            cboNhomMon.Enabled = true;
            numGiaBan.Enabled = true;
            chkTrangThaiKinhDoanh.Enabled = true;

            btnThemMon.Enabled = false;
            btnSuaMon.Enabled = false;
            btnNgungKinhDoanh.Enabled = false;
            btnXoamon.Enabled = false;
            btnLuuMon.Enabled = true;
            btnXemCongThuc.Enabled = false;

            txtTenMon.Focus();
        }

        // =========================================================
        // 7. LUU MON (INSERT HOAC UPDATE)
        // =========================================================

        private void btnLuuMon_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền lưu thông tin đồ uống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!dangThemMon && !dangSuaMon)
            {
                MessageBox.Show("Bạn hãy chọn Thêm món hoặc Sửa món trước khi lưu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string maMon = txtMaMon.Text.Trim();
            string tenMon = txtTenMon.Text.Trim();
            string maNhom = "";

            if (maMon.Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaMon.Focus();
                return;
            }

            if (maMon.Length > 20)
            {
                MessageBox.Show("Mã món không được vượt quá 20 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaMon.Focus();
                return;
            }

            if (tenMon.Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return;
            }

            if (tenMon.Length > 100)
            {
                MessageBox.Show("Tên món không được vượt quá 100 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenMon.Focus();
                return;
            }

            if (cboNhomMon.SelectedValue == null || cboNhomMon.SelectedValue is DataRowView)
            {
                MessageBox.Show("Bạn phải chọn nhóm món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhomMon.Focus();
                return;
            }
            maNhom = cboNhomMon.SelectedValue.ToString();

            if (numGiaBan.Value <= 0)
            {
                MessageBox.Show("Giá bán phải lớn hơn 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numGiaBan.Focus();
                return;
            }

            try
            {
                // Kiem tra nhom mon co ton tai va dang hoat dong khong.
                object ketQuaNhom = DatabaseHelper.ExecuteScalar(
                    "SELECT TrangThaiHoatDong FROM dbo.NhomMon WHERE MaNhom = @MaNhom",
                    new SqlParameter("@MaNhom", SqlDbType.VarChar, 20) { Value = maNhom });

                if (ketQuaNhom == null || ketQuaNhom == DBNull.Value)
                {
                    MessageBox.Show("Nhóm món không tồn tại!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadDanhSachNhomMon();
                    return;
                }

                bool nhomDangHoatDong = Convert.ToBoolean(ketQuaNhom);
                if (!nhomDangHoatDong && (dangThemMon || maNhom != maNhomBanDau))
                {
                    MessageBox.Show("Nhóm món này đã ngừng hoạt động. Bạn hãy chọn nhóm món đang hoạt động!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dangThemMon)
                {
                    // Kiem tra trung ma mon truoc khi them.
                    object ketQua = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.Mon WHERE MaMon = @MaMon",
                        new SqlParameter("@MaMon", SqlDbType.VarChar, 20) { Value = maMon });

                    if (Convert.ToInt32(ketQua) > 0)
                    {
                        MessageBox.Show("Mã món này đã tồn tại, bạn hãy nhập mã khác!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaMon.Focus();
                        return;
                    }

                    string sqlThem = @"
                        INSERT INTO dbo.Mon
                            (MaMon, TenMon, GiaBan, TrangThaiKinhDoanh, MaNhom)
                        VALUES
                            (@MaMon, @TenMon, @GiaBan, @TrangThai, @MaNhom)";

                    DatabaseHelper.ExecuteNonQuery(sqlThem,
                        new SqlParameter("@MaMon", SqlDbType.VarChar, 20) { Value = maMon },
                        new SqlParameter("@TenMon", SqlDbType.NVarChar, 100) { Value = tenMon },
                        TaoThamSoGiaBan(numGiaBan.Value),
                        new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = chkTrangThaiKinhDoanh.Checked },
                        new SqlParameter("@MaNhom", SqlDbType.VarChar, 20) { Value = maNhom });

                    MessageBox.Show("Thêm món mới thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string sqlSua = @"
                        UPDATE dbo.Mon
                        SET TenMon = @TenMon,
                            GiaBan = @GiaBan,
                            TrangThaiKinhDoanh = @TrangThai,
                            MaNhom = @MaNhom
                        WHERE MaMon = @MaMon";

                    DatabaseHelper.ExecuteNonQuery(sqlSua,
                        new SqlParameter("@MaMon", SqlDbType.VarChar, 20) { Value = maMon },
                        new SqlParameter("@TenMon", SqlDbType.NVarChar, 100) { Value = tenMon },
                        TaoThamSoGiaBan(numGiaBan.Value),
                        new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = chkTrangThaiKinhDoanh.Checked },
                        new SqlParameter("@MaNhom", SqlDbType.VarChar, 20) { Value = maNhom });

                    MessageBox.Show("Cập nhật thông tin món thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Load_DataGridView();
                ResetValues();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thông tin món: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private SqlParameter TaoThamSoGiaBan(decimal giaBan)
        {
            SqlParameter thamSo = new SqlParameter("@GiaBan", SqlDbType.Decimal);
            thamSo.Precision = 18;
            thamSo.Scale = 2;
            thamSo.Value = giaBan;
            return thamSo;
        }

        // =========================================================
        // 8. NGUNG KINH DOANH MON
        // =========================================================

        private void btnNgungKinhDoanh_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền ngừng kinh doanh món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn chưa chọn món cần ngừng kinh doanh!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!chkTrangThaiKinhDoanh.Checked)
            {
                MessageBox.Show("Món này hiện đã ngừng kinh doanh!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult luaChon = MessageBox.Show(
                "Bạn có chắc chắn muốn ngừng kinh doanh món " + txtTenMon.Text + " không?",
                "Xác nhận ngừng kinh doanh", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (luaChon == DialogResult.Yes)
            {
                try
                {
                    string sql = @"
                        UPDATE dbo.Mon
                        SET TrangThaiKinhDoanh = 0
                        WHERE MaMon = @MaMon";

                    DatabaseHelper.ExecuteNonQuery(sql,
                        new SqlParameter("@MaMon", SqlDbType.VarChar, 20) { Value = maMonDangChon });

                    MessageBox.Show("Đã chuyển món sang trạng thái ngừng kinh doanh!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Load_DataGridView();
                    ResetValues();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi ngừng kinh doanh món: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =========================================================
        // 9. NUT XOA MON
        // =========================================================

        private void btnXoamon_Click(object sender, EventArgs e)
        {
            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn chưa chọn món cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Theo quy tac BR07 va ma tran phan quyen cua CSDL, Mon khong duoc xoa vat ly.
            // Chi cap nhat TrangThaiKinhDoanh de giu lai lich su giao dich.
            MessageBox.Show(
                "Cơ sở dữ liệu của nhóm không cho phép xóa hẳn đồ uống để bảo toàn lịch sử giao dịch.\n\n" +
                "Bạn hãy sử dụng nút 'Ngừng KD' để chuyển món sang trạng thái ngừng kinh doanh.",
                "Không thể xóa món", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =========================================================
        // 10. XEM CONG THUC CUA MON DANG CHON
        // =========================================================

        private void btnXemCongThuc_Click(object sender, EventArgs e)
        {
            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn hãy chọn một món trước khi xem công thức!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DataTable tblCongThuc = recipeService.GetRecipeByMaMon(
                    maMonDangChon, UserSession.MaVaiTro);

                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = tblCongThuc;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dataGridView1.Columns["MaCongThuc"] != null)
                    dataGridView1.Columns["MaCongThuc"].Visible = false;
                if (dataGridView1.Columns["MaMon"] != null)
                    dataGridView1.Columns["MaMon"].Visible = false;
                if (dataGridView1.Columns["TenMon"] != null)
                    dataGridView1.Columns["TenMon"].Visible = false;
                if (dataGridView1.Columns["MaNguyenLieu"] != null)
                    dataGridView1.Columns["MaNguyenLieu"].Visible = false;
                if (dataGridView1.Columns["TrangThaiSuDung"] != null)
                    dataGridView1.Columns["TrangThaiSuDung"].Visible = false;
                if (dataGridView1.Columns["SoLuongTon"] != null)
                    dataGridView1.Columns["SoLuongTon"].Visible = false;

                if (dataGridView1.Columns["TenNguyenLieu"] != null)
                    dataGridView1.Columns["TenNguyenLieu"].HeaderText = "Nguyên liệu";
                if (dataGridView1.Columns["DonViTinh"] != null)
                    dataGridView1.Columns["DonViTinh"].HeaderText = "ĐVT";
                if (dataGridView1.Columns["DinhLuong"] != null)
                {
                    dataGridView1.Columns["DinhLuong"].HeaderText = "Định lượng";
                    dataGridView1.Columns["DinhLuong"].DefaultCellStyle.Format = "N0";
                    // Dieu chinh do rong cac cot trong bang cong thuc.
                    dataGridView1.Columns["TenNguyenLieu"].FillWeight = 55;
                    dataGridView1.Columns["DonViTinh"].FillWeight = 20;
                    dataGridView1.Columns["DinhLuong"].FillWeight = 25;
                }

                lblMonDangChon.Text = "Món: " + txtTenMon.Text + " (" + maMonDangChon + ")";
                dangChuyenTabBangCode = true;
                tabChiTietMon.SelectedTab = tpCongThuc;
                dangChuyenTabBangCode = false;

                if (tblCongThuc.Rows.Count == 0)
                {
                    MessageBox.Show("Món này chưa được thiết lập công thức chế biến!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải công thức: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // 11. RESET FORM VA KHOA THONG TIN
        // =========================================================

        private void ResetValues()
        {
            dangThemMon = false;
            dangSuaMon = false;
            maMonDangChon = "";
            maNhomBanDau = "";

            txtMaMon.Text = "";
            txtTenMon.Text = "";
            numGiaBan.Value = 0;
            chkTrangThaiKinhDoanh.Checked = true;

            if (cboNhomMon.Items.Count > 0)
                cboNhomMon.SelectedIndex = -1;

            _KhoaThongTinMon();

            bool laAdmin = AuthorizationService.HasPermission(Permission.ManageMenuGroups);
            btnThemMon.Enabled = laAdmin;
            btnSuaMon.Enabled = false;
            btnLuuMon.Enabled = false;
            btnNgungKinhDoanh.Enabled = false;
            btnXoamon.Enabled = false;

            bool duocXemCongThuc = UserSession.MaVaiTro == "VT01"
                                || UserSession.MaVaiTro == "VT03"
                                || UserSession.MaVaiTro == "VT04";
            btnXemCongThuc.Enabled = duocXemCongThuc;

            dataGridView1.DataSource = null;
            lblMonDangChon.Text = "Món:";
            txtGhichu.Clear();
            DataGridViewDanhSach.ClearSelection();
        }

        private void _KhoaThongTinMon()
        {
            txtMaMon.Enabled = false;
            txtTenMon.Enabled = false;
            cboNhomMon.Enabled = false;
            numGiaBan.Enabled = false;
            chkTrangThaiKinhDoanh.Enabled = false;
            btnLuuMon.Enabled = false;
        }

        private void HienThiBangNhapCongThuc()
        {
            // Tao cot hien thi ten nguyen lieu kem don vi tinh.
            if (!tblNguyenLieu.Columns.Contains("TenHienThi"))
            {
                tblNguyenLieu.Columns.Add("TenHienThi", typeof(string));
            }

            foreach (DataRow row in tblNguyenLieu.Rows)
            {
                row["TenHienThi"] = row["TenNguyenLieu"].ToString()
                                    + " (" + row["DonViTinh"].ToString() + ")";
            }

            // Xoa cau hinh cot cu.
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = false;

            // Cot chon nguyen lieu.
            DataGridViewComboBoxColumn colNguyenLieu =
                new DataGridViewComboBoxColumn();

            colNguyenLieu.Name = "colNguyenLieu";
            colNguyenLieu.HeaderText = "Nguyên liệu";
            colNguyenLieu.DataPropertyName = "MaNguyenLieu";
            colNguyenLieu.DataSource = tblNguyenLieu;
            colNguyenLieu.DisplayMember = "TenHienThi";
            colNguyenLieu.ValueMember = "MaNguyenLieu";
            colNguyenLieu.FillWeight = 75;

            dataGridView1.Columns.Add(colNguyenLieu);

            // Cot nhap dinh luong.
            DataGridViewTextBoxColumn colDinhLuong =
                new DataGridViewTextBoxColumn();

            colDinhLuong.Name = "colDinhLuong";
            colDinhLuong.HeaderText = "Định lượng";
            colDinhLuong.DataPropertyName = "DinhLuong";
            colDinhLuong.DefaultCellStyle.Format = "N3";
            colDinhLuong.FillWeight = 25;

            dataGridView1.Columns.Add(colDinhLuong);

            // Gan du lieu va cho phep nhap.
            dataGridView1.DataSource = tblChiTietCongThuc;
            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.AllowUserToDeleteRows = true;
            dataGridView1.ReadOnly = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnTaoCongThuc_Click(object sender, EventArgs e)
        {
            // Neu dang o che do tao moi thi lan nhan tiep theo se luu cong thuc.
            if (dangTaoCongThuc)
            {
                try
                {
                    dataGridView1.EndEdit();
                    dataGridView1.BindingContext[tblChiTietCongThuc].EndCurrentEdit();

                    string maCongThuc = recipeService.SaveRecipe(
                        maMonDangChon,
                        tblChiTietCongThuc,
                        UserSession.MaVaiTro);

                    MessageBox.Show(
                        "Tạo công thức thành công!\nMã công thức: " + maCongThuc,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    dangTaoCongThuc = false;
                    btnTaoCongThuc.Text = "+ Tạo mới";
                    btnSuaCongThuc.Enabled = true;

                    btnXemCongThuc_Click(null, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể lưu công thức: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                return;
            }

            // Kiem tra da chon mon chua.
            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn hãy chọn một món trước khi tạo công thức!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Chi Admin duoc tao cong thuc.
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền tạo công thức!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Kiem tra mon da co cong thuc hay chua.
                DataTable tblKiemTra = recipeService.GetRecipeByMaMon(
                    maMonDangChon, UserSession.MaVaiTro);

                if (tblKiemTra.Rows.Count > 0)
                {
                    MessageBox.Show(
                        "Món này đã có công thức. Bạn hãy sử dụng nút Sửa công thức!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Lay danh sach nguyen lieu dang su dung.
                tblNguyenLieu = recipeService.GetActiveIngredients(UserSession.MaVaiTro);

                if (tblNguyenLieu.Rows.Count == 0)
                {
                    MessageBox.Show("Hiện chưa có nguyên liệu nào đang được sử dụng!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tao bang chi tiet cong thuc de nhap lieu.
                tblChiTietCongThuc = new DataTable();
                tblChiTietCongThuc.Columns.Add("MaNguyenLieu", typeof(string));
                tblChiTietCongThuc.Columns.Add("DinhLuong", typeof(decimal));

                HienThiBangNhapCongThuc();

                dangTaoCongThuc = true;
                dangSuaCongThuc = false;

                btnTaoCongThuc.Text = "Lưu công thức";
                btnSuaCongThuc.Enabled = false;

                lblMonDangChon.Text = "Món: " + txtTenMon.Text
                                      + " (" + maMonDangChon + ")";

                tabChiTietMon.SelectedTab = tpCongThuc;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tạo công thức: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSuaCongThuc_Click(object sender, EventArgs e)
        {
            // Neu dang sua thi lan nhan tiep theo se luu thay doi.
            if (dangSuaCongThuc)
            {
                try
                {
                    dataGridView1.EndEdit();
                    dataGridView1.BindingContext[tblChiTietCongThuc].EndCurrentEdit();

                    string maCongThuc = recipeService.SaveRecipe(
                        maMonDangChon,
                        tblChiTietCongThuc,
                        UserSession.MaVaiTro);

                    MessageBox.Show(
                        "Cập nhật công thức thành công!\nMã công thức: " + maCongThuc,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    dangSuaCongThuc = false;
                    btnSuaCongThuc.Text = "Sửa";
                    btnTaoCongThuc.Enabled = true;

                    btnXemCongThuc_Click(null, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể cập nhật công thức: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                return;
            }

            // Kiem tra da chon mon chua.
            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn hãy chọn một món trước khi sửa công thức!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Chi Admin duoc sua cong thuc.
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền sửa công thức!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Lay cong thuc hien tai.
                DataTable tblCongThuc = recipeService.GetRecipeByMaMon(
                    maMonDangChon, UserSession.MaVaiTro);

                if (tblCongThuc.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Món này chưa có công thức. Bạn hãy sử dụng nút Tạo mới!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // Kiem tra nguyen lieu trong cong thuc co bi ngung su dung khong.
                foreach (DataRow row in tblCongThuc.Rows)
                {
                    if (!Convert.ToBoolean(row["TrangThaiSuDung"]))
                    {
                        MessageBox.Show(
                            "Công thức đang chứa nguyên liệu đã ngừng sử dụng.\n" +
                            "Bạn cần kích hoạt lại nguyên liệu trước khi sửa công thức.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Lay danh sach nguyen lieu dang su dung.
                tblNguyenLieu = recipeService.GetActiveIngredients(UserSession.MaVaiTro);

                // Tao bang moi de nhap va chinh sua.
                tblChiTietCongThuc = new DataTable();
                tblChiTietCongThuc.Columns.Add("MaNguyenLieu", typeof(string));
                tblChiTietCongThuc.Columns.Add("DinhLuong", typeof(decimal));

                // Dua du lieu cong thuc cu vao bang moi.
                foreach (DataRow row in tblCongThuc.Rows)
                {
                    DataRow dongMoi = tblChiTietCongThuc.NewRow();

                    dongMoi["MaNguyenLieu"] = row["MaNguyenLieu"];
                    dongMoi["DinhLuong"] = row["DinhLuong"];

                    tblChiTietCongThuc.Rows.Add(dongMoi);
                }

                HienThiBangNhapCongThuc();

                dangSuaCongThuc = true;
                dangTaoCongThuc = false;

                btnSuaCongThuc.Text = "Lưu sửa";
                btnTaoCongThuc.Enabled = false;

                lblMonDangChon.Text = "Món: " + txtTenMon.Text
                                      + " (" + maMonDangChon + ")";

                tabChiTietMon.SelectedTab = tpCongThuc;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải công thức để sửa: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void tabChiTietMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Chi xu ly khi nguoi dung chuyen sang tab Cong thuc.
            if (dangChuyenTabBangCode)
                return;

            if (tabChiTietMon.SelectedTab != tpCongThuc)
                return;

            // Khong tai lai du lieu neu dang tao hoac sua cong thuc.
            if (dangTaoCongThuc || dangSuaCongThuc)
                return;

            // Chua chon mon thi de bang trong.
            if (string.IsNullOrEmpty(maMonDangChon))
            {
                dataGridView1.DataSource = null;
                lblMonDangChon.Text = "Món:";
                return;
            }

            // Tu dong tai cong thuc cua mon dang chon.
            btnXemCongThuc_Click(null, EventArgs.Empty);
        }

        private void btnNhapMoiNhom_Click(object sender, EventArgs e)
        {
            // Kiem tra quyen Admin
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền thêm nhóm món!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtMaNhom.Clear();
            txtTennhom.Clear();
            chkTrangThaiHoatDong.Checked = true;

            txtMaNhom.Enabled = true;
            txtTennhom.Enabled = true;
            chkTrangThaiHoatDong.Enabled = true;

            btnNhapMoiNhom.Enabled = false;
            btnLuuNhom.Enabled = true;
            btnLuuNhom.Text = "Lưu nhóm";
            btnXoaNhom.Enabled = false;

            txtMaNhom.Focus();
        }

        private void DataGridViewDSNhommon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow dong = DataGridViewDSNhommon.Rows[e.RowIndex];

            if (dong.Cells["MaNhom"].Value == null) return;

            txtMaNhom.Text = dong.Cells["MaNhom"].Value.ToString();
            txtTennhom.Text = dong.Cells["TenNhom"].Value.ToString();
            chkTrangThaiHoatDong.Checked =
                Convert.ToBoolean(dong.Cells["TrangThaiHoatDong"].Value);

            txtMaNhom.Enabled = false;
            txtTennhom.Enabled = true;
            chkTrangThaiHoatDong.Enabled = true;

            btnLuuNhom.Enabled = true;
            btnLuuNhom.Text = "Sửa";
            btnXoaNhom.Enabled = true;
        }

        private void btnLuuNhom_Click(object sender, EventArgs e)
        {
            // Kiem tra quyen Admin
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền thêm hoặc sửa nhóm món!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lay thong tin tu cac o nhap
            string maNhom = txtMaNhom.Text.Trim();
            string tenNhom = txtTennhom.Text.Trim();
            bool trangThai = chkTrangThaiHoatDong.Checked;

            // Kiem tra dang them moi hay dang sua
            bool dangThemNhom = txtMaNhom.Enabled;

            // Kiem tra ma nhom
            if (maNhom == "")
            {
                MessageBox.Show("Bạn phải nhập mã nhóm!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNhom.Focus();
                return;
            }

            if (maNhom.Length > 20)
            {
                MessageBox.Show("Mã nhóm không được vượt quá 20 ký tự!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNhom.Focus();
                return;
            }

            // Kiem tra ten nhom
            if (tenNhom == "")
            {
                MessageBox.Show("Bạn phải nhập tên nhóm!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTennhom.Focus();
                return;
            }

            if (tenNhom.Length > 100)
            {
                MessageBox.Show("Tên nhóm không được vượt quá 100 ký tự!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTennhom.Focus();
                return;
            }

            try
            {
                // Kiem tra trung ma nhom khi them moi
                if (dangThemNhom)
                {
                    object ketQuaMa = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.NhomMon WHERE MaNhom = @MaNhom",
                        new SqlParameter("@MaNhom", SqlDbType.VarChar, 20)
                        { Value = maNhom });

                    if (Convert.ToInt32(ketQuaMa) > 0)
                    {
                        MessageBox.Show("Mã nhóm đã tồn tại! Bạn hãy nhập mã khác.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaNhom.Focus();
                        return;
                    }
                }

                // Kiem tra trung ten nhom
                object ketQuaTen = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM dbo.NhomMon
                     WHERE TenNhom = @TenNhom AND MaNhom <> @MaNhom",
                    new SqlParameter("@TenNhom", SqlDbType.NVarChar, 100)
                    { Value = tenNhom },
                    new SqlParameter("@MaNhom", SqlDbType.VarChar, 20)
                    { Value = maNhom });

                if (Convert.ToInt32(ketQuaTen) > 0)
                {
                    MessageBox.Show("Tên nhóm đã tồn tại! Bạn hãy nhập tên khác.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTennhom.Focus();
                    return;
                }

                if (dangThemNhom)
                {
                    // Them nhom mon moi
                    string sqlThem = @"
                    INSERT INTO dbo.NhomMon
                        (MaNhom, TenNhom, TrangThaiHoatDong)
                    VALUES
                        (@MaNhom, @TenNhom, @TrangThai)";

                    DatabaseHelper.ExecuteNonQuery(sqlThem,
                        new SqlParameter("@MaNhom", SqlDbType.VarChar, 20)
                        { Value = maNhom },
                        new SqlParameter("@TenNhom", SqlDbType.NVarChar, 100)
                        { Value = tenNhom },
                        new SqlParameter("@TrangThai", SqlDbType.Bit)
                        { Value = trangThai });

                    MessageBox.Show("Thêm nhóm món thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Cap nhat nhom mon
                    string sqlSua = @"
                        UPDATE dbo.NhomMon
                        SET TenNhom = @TenNhom,
                            TrangThaiHoatDong = @TrangThai
                        WHERE MaNhom = @MaNhom";

                    int soDong = DatabaseHelper.ExecuteNonQuery(sqlSua,
                        new SqlParameter("@MaNhom", SqlDbType.VarChar, 20)
                        { Value = maNhom },
                        new SqlParameter("@TenNhom", SqlDbType.NVarChar, 100)
                        { Value = tenNhom },
                        new SqlParameter("@TrangThai", SqlDbType.Bit)
                        { Value = trangThai });

                    if (soDong == 0)
                    {
                        MessageBox.Show("Không tìm thấy nhóm món cần sửa!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show("Cập nhật nhóm món thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Tai lai danh sach nhom mon sau khi luu
                LoadDanhSachNhomMon();

                // Xoa thong tin sau khi luu
                txtMaNhom.Clear();
                txtTennhom.Clear();
                chkTrangThaiHoatDong.Checked = true;

                txtMaNhom.Enabled = false;
                txtTennhom.Enabled = false;
                chkTrangThaiHoatDong.Enabled = false;

                btnNhapMoiNhom.Enabled = true;
                btnLuuNhom.Enabled = false;
                btnLuuNhom.Text = "Lưu nhóm";
                btnXoaNhom.Enabled = false;

                DataGridViewDSNhommon.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu nhóm món: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaNhom_Click(object sender, EventArgs e)
        {
            // Kiem tra quyen Admin
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền xóa nhóm món!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiem tra da chon nhom mon chua
            string maNhom = txtMaNhom.Text.Trim();

            if (string.IsNullOrEmpty(maNhom))
            {
                MessageBox.Show("Bạn hãy chọn nhóm món cần xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xac nhan truoc khi xoa
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhóm món " + maNhom + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                // Kiem tra nhom mon co dang duoc su dung hay khong
                string sqlKiemTra = @"
            SELECT COUNT(*)
            FROM dbo.Mon
            WHERE MaNhom = @MaNhom";

                int soMon = Convert.ToInt32(
                    DatabaseHelper.ExecuteScalar(
                        sqlKiemTra,
                        new SqlParameter("@MaNhom", SqlDbType.VarChar, 20)
                        {
                            Value = maNhom
                        }));

                if (soMon > 0)
                {
                    MessageBox.Show(
                        "Không thể xóa nhóm món này vì đang có " + soMon +
                        " đồ uống thuộc nhóm.\n\nBạn có thể chuyển các đồ uống sang nhóm khác trước khi xóa.",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Thuc hien xoa nhom mon
                string sqlXoa = @"
            DELETE FROM dbo.NhomMon
            WHERE MaNhom = @MaNhom";

                int ketQua = DatabaseHelper.ExecuteNonQuery(
                    sqlXoa,
                    new SqlParameter("@MaNhom", SqlDbType.VarChar, 20)
                    {
                        Value = maNhom
                    });

                if (ketQua > 0)
                {
                    MessageBox.Show("Xóa nhóm món thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Tai lai danh sach nhom mon
                    LoadDanhSachNhomMon();

                    // Xoa thong tin dang hien thi
                    txtMaNhom.Clear();
                    txtTennhom.Clear();
                    chkTrangThaiHoatDong.Checked = false;

                    txtMaNhom.Enabled = false;
                    txtTennhom.Enabled = false;
                    chkTrangThaiHoatDong.Enabled = false;

                    btnLuuNhom.Enabled = false;
                    btnXoaNhom.Enabled = false;
                    btnLuuNhom.Text = "Lưu nhóm";
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhóm món cần xóa!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa nhóm món: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
