using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class UcQuanLyMon : UserControl
    {
        private DataTable tblMon;
        private DataTable tblNhomMon;

        private bool dangThemMon = false;
        private bool dangSuaMon = false;

        private string maMonDangChon = "";
        private string maNhomBanDau = "";
        private bool dangNapDuLieu = false;

        private RecipeService recipeService;
        private DataTable tblChiTietCongThuc;
        private DataTable tblNguyenLieu;

        private bool dangTaoCongThuc = false;
        private bool dangSuaCongThuc = false;
        private bool dangChuyenTabBangCode = false;

        public UcQuanLyMon()
        {
            InitializeComponent();
            UiTheme.ApplyButtonTheme(this);
            recipeService = new RecipeService();
            this.Load += UcQuanLyMon_Load;
        }
        // 1. KHỞI ĐỘNG & PHÂN QUYỀN

        private void UcQuanLyMon_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            try
            {
                CauHinhBang(DataGridViewDanhSach);
                CauHinhBang(DataGridViewDSNhommon);
                CauHinhBang(DataGridViewDSCongthuc);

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

        private void CauHinhBang(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private bool CoQuyenXemCongThuc()
        {
            return AuthorizationService.HasAnyPermission(
                Permission.LookupRecipes,
                Permission.ManageRecipes,
                Permission.ConfirmPreparation);
        }

        private void PhanQuyenGiaoDien()
        {
            bool laQuanLyMon = AuthorizationService.HasPermission(Permission.ManageMenuGroups);

            btnThemMon.Enabled = laQuanLyMon;
            btnSuaMon.Enabled = false;
            btnLuuMon.Enabled = false;
            btnHuyMon.Enabled = false;
            btnNgungKinhDoanh.Enabled = false;
            btnXoamon.Enabled = false;

            btnNhapMoiNhom.Enabled = laQuanLyMon;
            btnLuuNhom.Enabled = false;
            btnXoaNhom.Enabled = false;
            btnLuuNhom.Text = "Lưu nhóm";

            txtMaNhom.Enabled = false;
            txtTennhom.Enabled = false;
            chkTrangThaiHoatDong.Enabled = false;

            btnXemCongThuc.Enabled = false;
            btnTaoCongThuc.Enabled = false;
            btnSuaCongThuc.Enabled = false;
            btnHuyCongThuc.Enabled = false;

            KhoaThongTinMon();
        }
        // 2. TẢI DANH SÁCH NHÓM MÓN VÀ ĐỒ UỐNG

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

            ApDungBoLocNhom();

            dangNapDuLieu = true;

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

            DataGridViewDanhSach.Columns["MaMon"].HeaderText = "Mã món";
            DataGridViewDanhSach.Columns["TenMon"].HeaderText = "Tên món";
            DataGridViewDanhSach.Columns["TenNhom"].HeaderText = "Nhóm món";
            DataGridViewDanhSach.Columns["GiaBan"].HeaderText = "Giá bán (đ)";
            DataGridViewDanhSach.Columns["TrangThai"].HeaderText = "Trạng thái";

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

        // 3. TÌM KIẾM VÀ LỌC ĐỒ UỐNG / NHÓM MÓN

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

        private void txtTimNhom_TextChanged(object sender, EventArgs e)
        {
            ApDungBoLocNhom();
        }
        private string ChuanHoaChuoiLoc(string giaTri)
        {
            if (giaTri == null) return "";
            return giaTri.Replace("'", "''")
                         .Replace("[", "[[]")
                         .Replace("%", "[%]")
                         .Replace("*", "[*]");
        }

        private void ApDungBoLocMon()
        {
            if (tblMon == null) return;

            string dieuKien = "";
            string tuKhoa = txtTimkiem.Text.Trim();

            if (tuKhoa.Length > 0)
            {
                tuKhoa = ChuanHoaChuoiLoc(tuKhoa);
                dieuKien = "(MaMon LIKE '%" + tuKhoa + "%' OR TenMon LIKE '%" + tuKhoa + "%')";
            }

            if (cboLoctheonhom.SelectedValue != null && !(cboLoctheonhom.SelectedValue is DataRowView))
            {
                string maNhomLoc = cboLoctheonhom.SelectedValue.ToString();
                if (maNhomLoc != "ALL")
                {
                    maNhomLoc = maNhomLoc.Replace("'", "''");
                    if (dieuKien != "") dieuKien += " AND ";
                    dieuKien += "MaNhom = '" + maNhomLoc + "'";
                }
            }

            if (chkDangKD.Checked)
            {
                if (dieuKien != "") dieuKien += " AND ";
                dieuKien += "TrangThaiKinhDoanh = true";
            }

            tblMon.DefaultView.RowFilter = dieuKien;
        }

        private void ApDungBoLocNhom()
        {
            if (tblNhomMon == null) return;

            string tuKhoa = txtTimNhom.Text.Trim();
            if (tuKhoa.Length == 0)
            {
                tblNhomMon.DefaultView.RowFilter = "";
                return;
            }

            tuKhoa = ChuanHoaChuoiLoc(tuKhoa);
            tblNhomMon.DefaultView.RowFilter =
                "MaNhom LIKE '%" + tuKhoa + "%' OR TenNhom LIKE '%" + tuKhoa + "%'";
        }

        // 4. CHỌN MỘT MÓN TRÊN BẢNG
        private void DataGridViewDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dangThemMon || dangSuaMon || dangTaoCongThuc || dangSuaCongThuc)
            {
                MessageBox.Show(
                    "Bạn hãy lưu hoặc hủy thao tác đang thực hiện trước khi chọn món khác!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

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

            KhoaThongTinMon();

            bool laQuanLyMon = AuthorizationService.HasPermission(Permission.ManageMenuGroups);
            bool laQuanLyCongThuc = AuthorizationService.HasPermission(Permission.ManageRecipes);

            btnThemMon.Enabled = laQuanLyMon;
            btnSuaMon.Enabled = laQuanLyMon;
            btnLuuMon.Enabled = false;
            btnHuyMon.Enabled = false;
            btnNgungKinhDoanh.Enabled = laQuanLyMon && chkTrangThaiKinhDoanh.Checked;
            btnXoamon.Enabled = false;

            btnXemCongThuc.Enabled = CoQuyenXemCongThuc();
            btnTaoCongThuc.Enabled = laQuanLyCongThuc;
            btnSuaCongThuc.Enabled = laQuanLyCongThuc;
            btnHuyCongThuc.Enabled = false;

            lblMonDangChon.Text = "Món: " + txtTenMon.Text + " (" + maMonDangChon + ")";

            if (tabChiTietMon.SelectedTab == tpCongThuc && btnXemCongThuc.Enabled)
            {
                TaiCongThucLenBang();
            }
        }

        // 5. THÊM / SỬA / LƯU / HỦY MÓN
        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền thêm đồ uống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResetValues();

            try
            {
                txtMaMon.Text = TaoMaMonMoi();
            }
            catch
            {
                txtMaMon.Clear();
                MessageBox.Show("Không thể tạo mã món mới!");
                return;
            }

            dangThemMon = true;
            dangSuaMon = false;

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
            btnHuyMon.Enabled = true;
            btnXemCongThuc.Enabled = false;
            btnTaoCongThuc.Enabled = false;
            btnSuaCongThuc.Enabled = false;
            btnHuyCongThuc.Enabled = false;

            dangChuyenTabBangCode = true;
            tabChiTietMon.SelectedTab = tpThongTinMon;
            dangChuyenTabBangCode = false;

            txtTenMon.Focus();
        }

        // hàm tự sinh mã khi thêm món mới
        private string TaoMaMonMoi()
        {
            string sql = @"
        SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaMon, 2, 18))), 0)
        FROM dbo.Mon
        WHERE MaMon LIKE 'M[0-9]%'";

            int soLonNhat = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql));
            return "M" + (soLonNhat + 1).ToString("D3");
        }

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
            btnHuyMon.Enabled = true;
            btnXemCongThuc.Enabled = false;
            btnTaoCongThuc.Enabled = false;
            btnSuaCongThuc.Enabled = false;
            btnHuyCongThuc.Enabled = false;

            dangChuyenTabBangCode = true;
            tabChiTietMon.SelectedTab = tpThongTinMon;
            dangChuyenTabBangCode = false;

            txtTenMon.Focus();
        }
        private void btnHuyMon_Click(object sender, EventArgs e)
        {
            ResetValues();
        }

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
            string maNhom = cboNhomMon.SelectedValue.ToString();

            if (numGiaBan.Value <= 0)
            {
                MessageBox.Show("Giá bán phải lớn hơn 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numGiaBan.Focus();
                return;
            }

            try
            {
                object ketQuaNhom = DatabaseHelper.ExecuteScalar(
                    "SELECT TrangThaiHoatDong FROM dbo.NhomMon WHERE MaNhom = @MaNhom",
                    new SqlParameter("@MaNhom", maNhom));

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
                    object ketQua = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.Mon WHERE MaMon = @MaMon",
                        new SqlParameter("@MaMon", maMon));

                    if (Convert.ToInt32(ketQua) > 0)
                    {
                        MessageBox.Show("Mã món này đã tồn tại, bạn hãy nhập mã khác!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaMon.Focus();
                        return;
                    }

                    string sqlThem = @"
                        INSERT INTO dbo.Mon (MaMon, TenMon, GiaBan, TrangThaiKinhDoanh, MaNhom)
                        VALUES (@MaMon, @TenMon, @GiaBan, @TrangThai, @MaNhom)";

                    DatabaseHelper.ExecuteNonQuery(sqlThem,
                        new SqlParameter("@MaMon", maMon),
                        new SqlParameter("@TenMon", tenMon),
                        new SqlParameter("@GiaBan", numGiaBan.Value),
                        new SqlParameter("@TrangThai", chkTrangThaiKinhDoanh.Checked),
                        new SqlParameter("@MaNhom", maNhom));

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
                        new SqlParameter("@MaMon", maMon),
                        new SqlParameter("@TenMon", tenMon),
                        new SqlParameter("@GiaBan", numGiaBan.Value),
                        new SqlParameter("@TrangThai", chkTrangThaiKinhDoanh.Checked),
                        new SqlParameter("@MaNhom", maNhom));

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
        // 6. NGỪNG KINH DOANH / XÓA MÓN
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
                    string sql = "UPDATE dbo.Mon SET TrangThaiKinhDoanh = 0 WHERE MaMon = @MaMon";
                    DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@MaMon", maMonDangChon));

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

        private void btnXoamon_Click(object sender, EventArgs e)
        {
            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn chưa chọn món cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MessageBox.Show(
                "Cơ sở dữ liệu của nhóm không cho phép xóa hẳn đồ uống để bảo toàn lịch sử giao dịch.\n\n" +
                "Bạn hãy sử dụng nút 'Ngừng KD' để chuyển món sang trạng thái ngừng kinh doanh.",
                "Không thể xóa món", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 7. XEM / TẠO / SỬA / HỦY CÔNG THỨC
        private void btnXemCongThuc_Click(object sender, EventArgs e)
        {
            if (!CoQuyenXemCongThuc())
            {
                MessageBox.Show("Bạn không có quyền xem công thức!", "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn hãy chọn một món trước khi xem công thức!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TaiCongThucLenBang();
        }
        private void TaiCongThucLenBang()
        {
            try
            {
                DataTable tblCongThuc = recipeService.GetRecipeByMaMon(maMonDangChon, UserSession.MaVaiTro);

                DataGridViewDSCongthuc.DataSource = null;
                DataGridViewDSCongthuc.Columns.Clear();
                DataGridViewDSCongthuc.AutoGenerateColumns = true;
                DataGridViewDSCongthuc.DataSource = tblCongThuc;
                CauHinhBang(DataGridViewDSCongthuc);

                if (DataGridViewDSCongthuc.Columns["MaCongThuc"] != null) DataGridViewDSCongthuc.Columns["MaCongThuc"].Visible = false;
                if (DataGridViewDSCongthuc.Columns["MaMon"] != null) DataGridViewDSCongthuc.Columns["MaMon"].Visible = false;
                if (DataGridViewDSCongthuc.Columns["TenMon"] != null) DataGridViewDSCongthuc.Columns["TenMon"].Visible = false;
                if (DataGridViewDSCongthuc.Columns["MaNguyenLieu"] != null) DataGridViewDSCongthuc.Columns["MaNguyenLieu"].Visible = false;
                if (DataGridViewDSCongthuc.Columns["TrangThaiSuDung"] != null) DataGridViewDSCongthuc.Columns["TrangThaiSuDung"].Visible = false;
                if (DataGridViewDSCongthuc.Columns["SoLuongTon"] != null) DataGridViewDSCongthuc.Columns["SoLuongTon"].Visible = false;

                if (DataGridViewDSCongthuc.Columns["TenNguyenLieu"] != null)
                {
                    DataGridViewDSCongthuc.Columns["TenNguyenLieu"].HeaderText = "Nguyên liệu";
                    DataGridViewDSCongthuc.Columns["TenNguyenLieu"].FillWeight = 55;
                }
                if (DataGridViewDSCongthuc.Columns["DonViTinh"] != null)
                {
                    DataGridViewDSCongthuc.Columns["DonViTinh"].HeaderText = "ĐVT";
                    DataGridViewDSCongthuc.Columns["DonViTinh"].FillWeight = 20;
                }
                if (DataGridViewDSCongthuc.Columns["DinhLuong"] != null)
                {
                    DataGridViewDSCongthuc.Columns["DinhLuong"].HeaderText = "Định lượng";
                    DataGridViewDSCongthuc.Columns["DinhLuong"].DefaultCellStyle.Format = "0.###";
                    DataGridViewDSCongthuc.Columns["DinhLuong"].FillWeight = 25;
                }

                lblMonDangChon.Text = "Món: " + txtTenMon.Text + " (" + maMonDangChon + ")";
                dangChuyenTabBangCode = true;
                tabChiTietMon.SelectedTab = tpCongThuc;
                dangChuyenTabBangCode = false;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải công thức: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiBangNhapCongThuc()
        {
            if (!tblNguyenLieu.Columns.Contains("TenHienThi"))
                tblNguyenLieu.Columns.Add("TenHienThi", typeof(string));

            for (int i = 0; i < tblNguyenLieu.Rows.Count; i++)
            {
                DataRow row = tblNguyenLieu.Rows[i];
                row["TenHienThi"] = row["TenNguyenLieu"].ToString() + " (" + row["DonViTinh"].ToString() + ")";
            }

            DataGridViewDSCongthuc.DataSource = null;
            DataGridViewDSCongthuc.Columns.Clear();
            DataGridViewDSCongthuc.AutoGenerateColumns = false;

            DataGridViewComboBoxColumn colNguyenLieu = new DataGridViewComboBoxColumn();
            colNguyenLieu.Name = "colNguyenLieu";
            colNguyenLieu.HeaderText = "Nguyên liệu";
            colNguyenLieu.DataPropertyName = "MaNguyenLieu";
            colNguyenLieu.DataSource = tblNguyenLieu;
            colNguyenLieu.DisplayMember = "TenHienThi";
            colNguyenLieu.ValueMember = "MaNguyenLieu";
            colNguyenLieu.FillWeight = 75;
            DataGridViewDSCongthuc.Columns.Add(colNguyenLieu);

            DataGridViewTextBoxColumn colDinhLuong = new DataGridViewTextBoxColumn();
            colDinhLuong.Name = "colDinhLuong";
            colDinhLuong.HeaderText = "Định lượng";
            colDinhLuong.DataPropertyName = "DinhLuong";
            colDinhLuong.DefaultCellStyle.Format = "0.###";
            colDinhLuong.FillWeight = 25;
            DataGridViewDSCongthuc.Columns.Add(colDinhLuong);

            CauHinhBang(DataGridViewDSCongthuc);
            DataGridViewDSCongthuc.DataSource = tblChiTietCongThuc;
            DataGridViewDSCongthuc.AllowUserToAddRows = true;
            DataGridViewDSCongthuc.AllowUserToDeleteRows = true;
            DataGridViewDSCongthuc.ReadOnly = false;
        }

        private void btnTaoCongThuc_Click(object sender, EventArgs e)
        {
            if (dangTaoCongThuc)
            {
                if (!AuthorizationService.HasPermission(Permission.ManageRecipes))
                {
                    MessageBox.Show("Bạn không có quyền lưu công thức!");
                    return;
                }
                try
                {
                    DataGridViewDSCongthuc.EndEdit();
                    if (tblChiTietCongThuc != null)
                        DataGridViewDSCongthuc.BindingContext[tblChiTietCongThuc].EndCurrentEdit();

                    string maCongThuc = recipeService.SaveRecipe(
                        maMonDangChon, tblChiTietCongThuc, UserSession.MaVaiTro);

                    MessageBox.Show("Tạo công thức thành công!\nMã công thức: " + maCongThuc,
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ThoatCheDoNhapCongThuc();
                    TaiCongThucLenBang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể lưu công thức: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn hãy chọn một món trước khi tạo công thức!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!AuthorizationService.HasPermission(Permission.ManageRecipes))
            {
                MessageBox.Show("Bạn không có quyền tạo công thức!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable tblKiemTra = recipeService.GetRecipeByMaMon(maMonDangChon, UserSession.MaVaiTro);
                if (tblKiemTra.Rows.Count > 0)
                {
                    MessageBox.Show("Món này đã có công thức. Bạn hãy sử dụng nút Sửa!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                tblNguyenLieu = recipeService.GetActiveIngredients(UserSession.MaVaiTro);
                if (tblNguyenLieu.Rows.Count == 0)
                {
                    MessageBox.Show("Hiện chưa có nguyên liệu nào đang được sử dụng!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                tblChiTietCongThuc = new DataTable();
                tblChiTietCongThuc.Columns.Add("MaNguyenLieu", typeof(string));
                tblChiTietCongThuc.Columns.Add("DinhLuong", typeof(decimal));

                HienThiBangNhapCongThuc();

                dangTaoCongThuc = true;
                dangSuaCongThuc = false;

                btnTaoCongThuc.Text = "Lưu công thức";
                UiTheme.StyleButton(btnTaoCongThuc, UiTheme.Green);
                btnSuaCongThuc.Enabled = false;
                btnHuyCongThuc.Enabled = true;

                lblMonDangChon.Text = "Món: " + txtTenMon.Text + " (" + maMonDangChon + ")";
                tabChiTietMon.SelectedTab = tpCongThuc;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tạo công thức: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaCongThuc_Click(object sender, EventArgs e)
        {
            if (dangSuaCongThuc)
            {
                if (!AuthorizationService.HasPermission(Permission.ManageRecipes))
                {
                    MessageBox.Show("Bạn không có quyền cập nhật công thức!");
                    return;
                }
                try
                {
                    DataGridViewDSCongthuc.EndEdit();
                    if (tblChiTietCongThuc != null)
                        DataGridViewDSCongthuc.BindingContext[tblChiTietCongThuc].EndCurrentEdit();

                    string maCongThuc = recipeService.SaveRecipe(
                        maMonDangChon, tblChiTietCongThuc, UserSession.MaVaiTro);

                    MessageBox.Show("Cập nhật công thức thành công!\nMã công thức: " + maCongThuc,
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ThoatCheDoNhapCongThuc();
                    TaiCongThucLenBang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể cập nhật công thức: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            if (maMonDangChon == "")
            {
                MessageBox.Show("Bạn hãy chọn một món trước khi sửa công thức!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!AuthorizationService.HasPermission(Permission.ManageRecipes))
            {
                MessageBox.Show("Bạn không có quyền sửa công thức!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable tblCongThuc = recipeService.GetRecipeByMaMon(maMonDangChon, UserSession.MaVaiTro);
                if (tblCongThuc.Rows.Count == 0)
                {
                    MessageBox.Show("Món này chưa có công thức. Bạn hãy sử dụng nút Tạo mới!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                for (int i = 0; i < tblCongThuc.Rows.Count; i++)
                {
                    if (!Convert.ToBoolean(tblCongThuc.Rows[i]["TrangThaiSuDung"]))
                    {
                        MessageBox.Show(
                            "Công thức đang chứa nguyên liệu đã ngừng sử dụng.\n" +
                            "Bạn cần kích hoạt lại nguyên liệu trước khi sửa công thức.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                tblNguyenLieu = recipeService.GetActiveIngredients(UserSession.MaVaiTro);

                tblChiTietCongThuc = new DataTable();
                tblChiTietCongThuc.Columns.Add("MaNguyenLieu", typeof(string));
                tblChiTietCongThuc.Columns.Add("DinhLuong", typeof(decimal));

                for (int i = 0; i < tblCongThuc.Rows.Count; i++)
                {
                    DataRow dongMoi = tblChiTietCongThuc.NewRow();
                    dongMoi["MaNguyenLieu"] = tblCongThuc.Rows[i]["MaNguyenLieu"];
                    dongMoi["DinhLuong"] = tblCongThuc.Rows[i]["DinhLuong"];
                    tblChiTietCongThuc.Rows.Add(dongMoi);
                }

                HienThiBangNhapCongThuc();

                dangSuaCongThuc = true;
                dangTaoCongThuc = false;

                btnSuaCongThuc.Text = "Lưu sửa";
                UiTheme.StyleButton(btnSuaCongThuc, UiTheme.Green);
                btnTaoCongThuc.Enabled = false;
                btnHuyCongThuc.Enabled = true;

                lblMonDangChon.Text = "Món: " + txtTenMon.Text + " (" + maMonDangChon + ")";
                tabChiTietMon.SelectedTab = tpCongThuc;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải công thức để sửa: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyCongThuc_Click(object sender, EventArgs e)
        {
            ThoatCheDoNhapCongThuc();

            if (maMonDangChon != "" && CoQuyenXemCongThuc())
                TaiCongThucLenBang();
            else
                DataGridViewDSCongthuc.DataSource = null;
        }
        private void ThoatCheDoNhapCongThuc()
        {
            dangTaoCongThuc = false;
            dangSuaCongThuc = false;

            btnTaoCongThuc.Text = "Tạo mới";
            btnSuaCongThuc.Text = "Sửa";
            UiTheme.StyleButton(btnTaoCongThuc, UiTheme.Brown);
            UiTheme.StyleButton(btnSuaCongThuc, UiTheme.Brown);

            bool coQuyen = AuthorizationService.HasPermission(Permission.ManageRecipes) && maMonDangChon != "";
            btnTaoCongThuc.Enabled = coQuyen;
            btnSuaCongThuc.Enabled = coQuyen;
            btnHuyCongThuc.Enabled = false;
        }

        private void tabChiTietMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangChuyenTabBangCode) return;
            if (tabChiTietMon.SelectedTab != tpCongThuc) return;
            if (dangTaoCongThuc || dangSuaCongThuc) return;

            if (string.IsNullOrEmpty(maMonDangChon))
            {
                DataGridViewDSCongthuc.DataSource = null;
                lblMonDangChon.Text = "Món:";
                return;
            }

            if (CoQuyenXemCongThuc())
                TaiCongThucLenBang();
        }
        // 8. RESET & KHÓA THÔNG TIN MÓN

        private void ResetValues()
        {
            dangThemMon = false;
            dangSuaMon = false;
            dangTaoCongThuc = false;
            dangSuaCongThuc = false;
            maMonDangChon = "";
            maNhomBanDau = "";

            txtMaMon.Text = "";
            txtTenMon.Text = "";
            numGiaBan.Value = 0;
            chkTrangThaiKinhDoanh.Checked = true;

            if (cboNhomMon.Items.Count > 0)
                cboNhomMon.SelectedIndex = -1;

            KhoaThongTinMon();

            bool laQuanLyMon = AuthorizationService.HasPermission(Permission.ManageMenuGroups);
            btnThemMon.Enabled = laQuanLyMon;
            btnSuaMon.Enabled = false;
            btnLuuMon.Enabled = false;
            btnHuyMon.Enabled = false;
            btnNgungKinhDoanh.Enabled = false;
            btnXoamon.Enabled = false;

            btnXemCongThuc.Enabled = false;
            btnTaoCongThuc.Text = "Tạo mới";
            btnSuaCongThuc.Text = "Sửa";
            btnTaoCongThuc.Enabled = false;
            btnSuaCongThuc.Enabled = false;
            btnHuyCongThuc.Enabled = false;

            DataGridViewDSCongthuc.DataSource = null;
            lblMonDangChon.Text = "Món:";
            DataGridViewDanhSach.ClearSelection();
        }

        private void KhoaThongTinMon()
        {
            txtMaMon.Enabled = false;
            txtTenMon.Enabled = false;
            cboNhomMon.Enabled = false;
            numGiaBan.Enabled = false;
            chkTrangThaiKinhDoanh.Enabled = false;
            btnLuuMon.Enabled = false;
            btnHuyMon.Enabled = false;
        }

        // 9. QUẢN LÝ NHÓM MÓN
        private void btnNhapMoiNhom_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền thêm nhóm món!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                txtMaNhom.Text = TaoMaNhomMoi();
            }
            catch
            {
                MessageBox.Show("Không thể tạo mã nhóm mới!");
                return;
            }

            txtTennhom.Clear();
            chkTrangThaiHoatDong.Checked = true;

            txtMaNhom.Enabled = true;
            txtMaNhom.ReadOnly = true;

            txtTennhom.Enabled = true;
            chkTrangThaiHoatDong.Enabled = true;

            btnNhapMoiNhom.Enabled = true;
            btnLuuNhom.Enabled = true;
            btnLuuNhom.Text = "Lưu nhóm";
            btnXoaNhom.Enabled = false;

            DataGridViewDSNhommon.ClearSelection();
            txtTennhom.Focus();
        }

        // Sinh mã tự động cho nhóm món
        private string TaoMaNhomMoi()
        {
            string sql = @"
        SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaNhom, 3, 18))), 0)
        FROM dbo.NhomMon
        WHERE MaNhom LIKE 'NM[0-9]%'";

            int soLonNhat = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql));

            return "NM" + (soLonNhat + 1).ToString("D3");
        }
        private void DataGridViewDSNhommon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow dong = DataGridViewDSNhommon.Rows[e.RowIndex];
            if (dong.Cells["MaNhom"].Value == null) return;

            txtMaNhom.Text = dong.Cells["MaNhom"].Value.ToString();
            txtTennhom.Text = dong.Cells["TenNhom"].Value.ToString();
            chkTrangThaiHoatDong.Checked = Convert.ToBoolean(dong.Cells["TrangThaiHoatDong"].Value);

            bool laQuanLyMon = AuthorizationService.HasPermission(Permission.ManageMenuGroups);
            txtMaNhom.Enabled = false;
            txtTennhom.Enabled = laQuanLyMon;
            chkTrangThaiHoatDong.Enabled = laQuanLyMon;

            btnNhapMoiNhom.Enabled = laQuanLyMon;
            btnLuuNhom.Enabled = laQuanLyMon;
            btnLuuNhom.Text = "Lưu sửa";
            btnXoaNhom.Enabled = laQuanLyMon;
        }

        private void btnLuuNhom_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền thêm hoặc sửa nhóm món!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNhom = txtMaNhom.Text.Trim();
            string tenNhom = txtTennhom.Text.Trim();
            bool trangThai = chkTrangThaiHoatDong.Checked;
            bool dangThemNhom = txtMaNhom.Enabled;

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
                if (dangThemNhom)
                {
                    object ketQuaMa = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM dbo.NhomMon WHERE MaNhom = @MaNhom",
                        new SqlParameter("@MaNhom", maNhom));

                    if (Convert.ToInt32(ketQuaMa) > 0)
                    {
                        MessageBox.Show(
                        "Mã nhóm đã tồn tại.Hhãy nhấn Nhập mới nhóm để tạo mã khác!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                object ketQuaTen = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.NhomMon WHERE TenNhom = @TenNhom AND MaNhom <> @MaNhom",
                    new SqlParameter("@TenNhom", tenNhom),
                    new SqlParameter("@MaNhom", maNhom));

                if (Convert.ToInt32(ketQuaTen) > 0)
                {
                    MessageBox.Show("Tên nhóm đã tồn tại! Bạn hãy nhập tên khác.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTennhom.Focus();
                    return;
                }

                if (dangThemNhom)
                {
                    string sqlThem = @"
                        INSERT INTO dbo.NhomMon (MaNhom, TenNhom, TrangThaiHoatDong)
                        VALUES (@MaNhom, @TenNhom, @TrangThai)";

                    DatabaseHelper.ExecuteNonQuery(sqlThem,
                        new SqlParameter("@MaNhom", maNhom),
                        new SqlParameter("@TenNhom", tenNhom),
                        new SqlParameter("@TrangThai", trangThai));

                    MessageBox.Show("Thêm nhóm món thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string sqlSua = @"
                        UPDATE dbo.NhomMon
                        SET TenNhom = @TenNhom,
                            TrangThaiHoatDong = @TrangThai
                        WHERE MaNhom = @MaNhom";

                    int soDong = DatabaseHelper.ExecuteNonQuery(sqlSua,
                        new SqlParameter("@MaNhom", maNhom),
                        new SqlParameter("@TenNhom", tenNhom),
                        new SqlParameter("@TrangThai", trangThai));

                    if (soDong == 0)
                    {
                        MessageBox.Show("Không tìm thấy nhóm món cần sửa!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show("Cập nhật nhóm món thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDanhSachNhomMon();
                Load_DataGridView();

                txtMaNhom.Clear();
                txtMaNhom.ReadOnly = false;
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
            if (!AuthorizationService.HasPermission(Permission.ManageMenuGroups))
            {
                MessageBox.Show("Bạn không có quyền xóa nhóm món!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNhom = txtMaNhom.Text.Trim();
            if (string.IsNullOrEmpty(maNhom))
            {
                MessageBox.Show("Bạn hãy chọn nhóm món cần xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhóm món " + maNhom + " không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            try
            {
                int soMon = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Mon WHERE MaNhom = @MaNhom",
                    new SqlParameter("@MaNhom", maNhom)));

                if (soMon > 0)
                {
                    MessageBox.Show(
                        "Không thể xóa nhóm món này vì đang có " + soMon +
                        " đồ uống thuộc nhóm.\n\nBạn có thể chuyển các đồ uống sang nhóm khác trước khi xóa.",
                        "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int ketQua = DatabaseHelper.ExecuteNonQuery(
                    "DELETE FROM dbo.NhomMon WHERE MaNhom = @MaNhom",
                    new SqlParameter("@MaNhom", maNhom));

                if (ketQua > 0)
                {
                    MessageBox.Show("Xóa nhóm món thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadDanhSachNhomMon();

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
