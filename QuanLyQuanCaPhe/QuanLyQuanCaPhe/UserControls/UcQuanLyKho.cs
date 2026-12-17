using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe
{
    public partial class UcQuanLyKho : UserControl
    {
        private string maPhieuNhapDangChon = "";
        private bool phieuNhapDangMo = false;

        private string maPhieuKiemKeDangChon = "";
        private bool phieuKiemKeDangMo = false;

        private bool dangThemNguyenLieu = false;
        private bool dangTaiDuLieu = false;

        public UcQuanLyKho()
        {
            InitializeComponent();
            UiTheme.ApplyButtonTheme(this);
        }

        private void UcQuanLyKho_Load(object sender, EventArgs e)
        {
            if (this.DesignMode == true)
                return;

            // Cấu hình chung đồng bộ cho cả 6 bảng DataGridView
            CauHinhBang(dataGridViewNguyenlieu);
            CauHinhBang(dataGridViewPhieunhap);
            CauHinhBang(dataGridViewNl);
            CauHinhBang(dataGridViewKiemke);
            CauHinhBang(dataGridViewChitietkk);
            CauHinhBang(dataGridViewBiendongkho);

            // Riêng bảng Biến động kho nhiều cột nên để cuộn ngang cho rõ
            dataGridViewBiendongkho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridViewBiendongkho.ScrollBars = ScrollBars.Both;

            // Khởi tạo từng tab và áp dụng phân quyền
            KhoiTaoTabNguyenLieu();
            KhoiTaoTabPhieuNhap();
            KhoiTaoTabKiemKe();
            KhoiTaoTabBienDongKho();

            ApDungPhanQuyen();
        }

        // Cấu hình chung cho DataGridView (giống mẫu UcBan / UcPhieuGoiMon / UcThanhToan)
        private void CauHinhBang(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = true;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private DataTable TaoBangLoc(string[] dsMa, string[] dsTen)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Ma", typeof(string));
            dt.Columns.Add("Ten", typeof(string));
            for (int i = 0; i < dsMa.Length; i++)
            {
                dt.Rows.Add(dsMa[i], dsTen[i]);
            }
            return dt;
        }

        private void ApDungPhanQuyen()
        {
            bool quyenNL = AuthorizationService.HasPermission(Permission.ManageIngredients);
            btnNhapmoi.Enabled = quyenNL;
            btnLuu.Enabled = quyenNL;
            btnXoa.Enabled = quyenNL;

            bool quyenNhap = AuthorizationService.HasPermission(Permission.ManageUnconfirmedReceipts);
            btnPhieunhapmoi.Enabled = quyenNhap;
            if (quyenNhap == false)
                CapNhatTrangThaiPhieuNhap();

            bool quyenKiemKe = AuthorizationService.HasPermission(Permission.ManageStocktaking);
            tabKiemke.Enabled = quyenKiemKe;
            btnPhieukiemmoi.Enabled = quyenKiemKe;
        }

        // Kiểm tra quyền trước khi thực hiện thao tác
        private bool KiemTraQuyenKho(Permission permission, string thongBao)
        {
            if (AuthorizationService.HasPermission(permission))
                return true;
            MessageBox.Show(thongBao, "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        // ============================================================
        // TAB 1: NGUYÊN LIỆU & TỒN KHO
        // ============================================================

        private void KhoiTaoTabNguyenLieu()
        {
            LamMoiThongTinNguyenLieu();
            NapDanhSachNguyenLieu();
        }

        private void NapDanhSachNguyenLieu()
        {
            try
            {
                DataTable dt = NguyenLieuDAL.LayDanhSach(txtTim.Text.Trim(), chkChecknl.Checked);
                dataGridViewNguyenlieu.DataSource = dt;

                if (dataGridViewNguyenlieu.Columns.Contains("MaNguyenLieu"))
                    dataGridViewNguyenlieu.Columns["MaNguyenLieu"].HeaderText = "Mã NL";
                if (dataGridViewNguyenlieu.Columns.Contains("TenNguyenLieu"))
                    dataGridViewNguyenlieu.Columns["TenNguyenLieu"].HeaderText = "Tên nguyên liệu";
                if (dataGridViewNguyenlieu.Columns.Contains("DonViTinh"))
                    dataGridViewNguyenlieu.Columns["DonViTinh"].HeaderText = "Đơn vị";
                if (dataGridViewNguyenlieu.Columns.Contains("SoLuongTon"))
                {
                    dataGridViewNguyenlieu.Columns["SoLuongTon"].HeaderText = "Tồn kho";
                    dataGridViewNguyenlieu.Columns["SoLuongTon"].DefaultCellStyle.Format = "N3";
                    dataGridViewNguyenlieu.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dataGridViewNguyenlieu.Columns.Contains("MucTonToiThieu"))
                {
                    dataGridViewNguyenlieu.Columns["MucTonToiThieu"].HeaderText = "Mức tối thiểu";
                    dataGridViewNguyenlieu.Columns["MucTonToiThieu"].DefaultCellStyle.Format = "N3";
                    dataGridViewNguyenlieu.Columns["MucTonToiThieu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dataGridViewNguyenlieu.Columns.Contains("TrangThaiSuDung"))
                    dataGridViewNguyenlieu.Columns["TrangThaiSuDung"].HeaderText = "Đang dùng";
                if (dataGridViewNguyenlieu.Columns.Contains("SapHet"))
                    dataGridViewNguyenlieu.Columns["SapHet"].HeaderText = "Sắp hết";

                dataGridViewNguyenlieu.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách nguyên liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridViewNguyenlieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dataGridViewNguyenlieu.Rows[e.RowIndex];
                dangThemNguyenLieu = false;

                txtManl.Text = Convert.ToString(row.Cells["MaNguyenLieu"].Value);
                txtTennl.Text = Convert.ToString(row.Cells["TenNguyenLieu"].Value);

                string donVi = Convert.ToString(row.Cells["DonViTinh"].Value);
                if (!cboDonvitinh.Items.Contains(donVi))
                    cboDonvitinh.Items.Add(donVi);
                cboDonvitinh.SelectedItem = donVi;

                nudTonbd.Value = Convert.ToDecimal(row.Cells["SoLuongTon"].Value);
                nudMuctt.Value = Convert.ToDecimal(row.Cells["MucTonToiThieu"].Value);
                chkDangsudung.Checked = Convert.ToBoolean(row.Cells["TrangThaiSuDung"].Value);

                // Không cho sửa trực tiếp tồn kho của nguyên liệu đang có
                nudTonbd.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể hiển thị thông tin nguyên liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtTim_TextChanged(object sender, EventArgs e)
        {
            NapDanhSachNguyenLieu();
        }

        private void ChkChecknl_CheckedChanged(object sender, EventArgs e)
        {
            NapDanhSachNguyenLieu();
        }

        private void LamMoiThongTinNguyenLieu()
        {
            try
            {
                txtManl.Text = NguyenLieuDAL.TaoMaMoi();
            }
            catch
            {
                txtManl.Clear();
            }
            txtTennl.Clear();
            cboDonvitinh.SelectedIndex = -1;
            cboDonvitinh.Text = "";
            nudTonbd.Value = 0;
            nudMuctt.Value = 0;
            chkDangsudung.Checked = true;

            dangThemNguyenLieu = true;
            nudTonbd.Enabled = true;
            dataGridViewNguyenlieu.ClearSelection();
        }

        private void btnNhapmoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageIngredients, "Bạn không có quyền thêm nguyên liệu!"))
            {
                return;
            }
            LamMoiThongTinNguyenLieu();
            txtTennl.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (AuthorizationService.HasPermission(Permission.ManageIngredients) == false)
            {
                MessageBox.Show("Bạn không có quyền quản lý nguyên liệu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ten = txtTennl.Text.Trim();
            if (string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Vui lòng nhập tên nguyên liệu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTennl.Focus();
                return;
            }

            string donVi = cboDonvitinh.Text.Trim();
            if (string.IsNullOrWhiteSpace(donVi))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập đơn vị tính!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDonvitinh.Focus();
                return;
            }

            try
            {
                if (dangThemNguyenLieu == true)
                {
                    string ma = NguyenLieuDAL.TaoMaMoi();
                    NguyenLieuDAL.Them(ma, ten, donVi, nudTonbd.Value, nudMuctt.Value, chkDangsudung.Checked);

                    MessageBox.Show("Thêm nguyên liệu thành công! Mã nguyên liệu: " + ma,
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string ma = txtManl.Text.Trim();
                    if (string.IsNullOrWhiteSpace(ma))
                    {
                        MessageBox.Show("Vui lòng chọn nguyên liệu cần cập nhật!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    NguyenLieuDAL.CapNhat(ma, ten, donVi, nudMuctt.Value, chkDangsudung.Checked);

                    MessageBox.Show("Cập nhật nguyên liệu thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                NapDanhSachNguyenLieu();
                NapLaiComboNguyenLieu();
                LamMoiThongTinNguyenLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu nguyên liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (AuthorizationService.HasPermission(Permission.ManageIngredients) == false)
            {
                MessageBox.Show("Bạn không có quyền ngừng sử dụng nguyên liệu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ma = txtManl.Text.Trim();
            if (string.IsNullOrWhiteSpace(ma))
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần ngừng sử dụng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn ngừng sử dụng nguyên liệu " + ma + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                try
                {
                    NguyenLieuDAL.NgungSuDung(ma);

                    MessageBox.Show("Đã ngừng sử dụng nguyên liệu thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    NapDanhSachNguyenLieu();
                    NapLaiComboNguyenLieu();
                    LamMoiThongTinNguyenLieu();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi ngừng sử dụng nguyên liệu: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Làm mới ComboBox nguyên liệu bên tab Phiếu nhập và Kiểm kê khi danh mục thay đổi
        private void NapLaiComboNguyenLieu()
        {
            DataTable dtNhap = PhieuNhapDAL.LayDanhSachNguyenLieu();
            cboNguyenlieu.DataSource = dtNhap;
            cboNguyenlieu.DisplayMember = "TenHienThi";
            cboNguyenlieu.ValueMember = "MaNguyenLieu";
            cboNguyenlieu.SelectedIndex = -1;

            DataTable dtKK = KiemKeDAL.LayDanhSachNguyenLieu();
            cboNguyenlieukk.DataSource = dtKK;
            cboNguyenlieukk.DisplayMember = "TenHienThi";
            cboNguyenlieukk.ValueMember = "MaNguyenLieu";
            cboNguyenlieukk.SelectedIndex = -1;
        }

        // ============================================================
        // TAB 2: PHIẾU NHẬP NGUYÊN LIỆU
        // ============================================================

        private void KhoiTaoTabPhieuNhap()
        {
            dangTaiDuLieu = true;
            cboLocphieu.DisplayMember = "Ten";
            cboLocphieu.ValueMember = "Ma";
            cboLocphieu.DataSource = TaoBangLoc(
                new string[] { "", "NHAP", "DA_XAC_NHAN", "DA_HUY" },
                new string[] { "Tất cả trạng thái", "Nháp", "Đã xác nhận", "Đã hủy" });
            cboLocphieu.SelectedIndex = 0;
            dangTaiDuLieu = false;

            DataTable dtNguyenLieu = PhieuNhapDAL.LayDanhSachNguyenLieu();
            cboNguyenlieu.DataSource = dtNguyenLieu;
            cboNguyenlieu.DisplayMember = "TenHienThi";
            cboNguyenlieu.ValueMember = "MaNguyenLieu";
            cboNguyenlieu.SelectedIndex = -1;

            nudSL.Minimum = 0;
            nudSL.Maximum = 100000000;
            nudSL.DecimalPlaces = 3;
            nudSL.ThousandsSeparator = true;

            nudGia.Minimum = 0;
            nudGia.Maximum = 100000000;
            nudGia.DecimalPlaces = 2;
            nudGia.ThousandsSeparator = true;

            maPhieuNhapDangChon = "";
            phieuNhapDangMo = false;
            CapNhatTrangThaiPhieuNhap();
            NapDanhSachPhieuNhap();
        }

        private void CapNhatTrangThaiPhieuNhap()
        {
            bool quyenNhap = AuthorizationService.HasPermission(Permission.ManageUnconfirmedReceipts);
            bool duocSua = (phieuNhapDangMo == true && quyenNhap == true);

            txtGhichuphieu.Enabled = duocSua;
            cboNguyenlieu.Enabled = duocSua;
            nudSL.Enabled = duocSua;
            nudGia.Enabled = duocSua;

            btnThemdong.Enabled = duocSua;
            btnXoadong.Enabled = duocSua;
            btnXacnhannhap.Enabled = duocSua;
            btnHuyphieunhap.Enabled = duocSua;
        }

        private void NapDanhSachPhieuNhap()
        {
            try
            {
                string trangThai = "";
                if (cboLocphieu.SelectedValue != null && !(cboLocphieu.SelectedValue is DataRowView))
                    trangThai = cboLocphieu.SelectedValue.ToString();

                DataTable dt = PhieuNhapDAL.LayDanhSachPhieuNhap(trangThai);
                dataGridViewPhieunhap.DataSource = dt;

                if (dataGridViewPhieunhap.Columns.Contains("MaPhieuNhap"))
                    dataGridViewPhieunhap.Columns["MaPhieuNhap"].HeaderText = "Mã phiếu";
                if (dataGridViewPhieunhap.Columns.Contains("NgayLap"))
                {
                    dataGridViewPhieunhap.Columns["NgayLap"].HeaderText = "Ngày lập";
                    dataGridViewPhieunhap.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dataGridViewPhieunhap.Columns.Contains("MaNhanVien"))
                    dataGridViewPhieunhap.Columns["MaNhanVien"].HeaderText = "Mã NV";
                if (dataGridViewPhieunhap.Columns.Contains("TrangThaiPhieu"))
                    dataGridViewPhieunhap.Columns["TrangThaiPhieu"].HeaderText = "Trạng thái";
                if (dataGridViewPhieunhap.Columns.Contains("GhiChu"))
                    dataGridViewPhieunhap.Columns["GhiChu"].HeaderText = "Ghi chú";
                if (dataGridViewPhieunhap.Columns.Contains("TongTien"))
                {
                    dataGridViewPhieunhap.Columns["TongTien"].HeaderText = "Tổng tiền";
                    dataGridViewPhieunhap.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                    dataGridViewPhieunhap.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                dataGridViewPhieunhap.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NapChiTietPhieuNhap(string maPhieu)
        {
            try
            {
                DataTable dt = PhieuNhapDAL.LayChiTietPhieuNhap(maPhieu);
                dataGridViewNl.DataSource = dt;

                if (dataGridViewNl.Columns.Contains("MaNguyenLieu"))
                    dataGridViewNl.Columns["MaNguyenLieu"].HeaderText = "Mã NL";
                if (dataGridViewNl.Columns.Contains("TenNguyenLieu"))
                    dataGridViewNl.Columns["TenNguyenLieu"].HeaderText = "Tên nguyên liệu";
                if (dataGridViewNl.Columns.Contains("DonViTinh"))
                    dataGridViewNl.Columns["DonViTinh"].HeaderText = "Đơn vị";
                if (dataGridViewNl.Columns.Contains("SoLuong"))
                {
                    dataGridViewNl.Columns["SoLuong"].HeaderText = "Số lượng";
                    dataGridViewNl.Columns["SoLuong"].DefaultCellStyle.Format = "N3";
                    dataGridViewNl.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dataGridViewNl.Columns.Contains("DonGiaNhap"))
                {
                    dataGridViewNl.Columns["DonGiaNhap"].HeaderText = "Đơn giá";
                    dataGridViewNl.Columns["DonGiaNhap"].DefaultCellStyle.Format = "N0";
                    dataGridViewNl.Columns["DonGiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dataGridViewNl.Columns.Contains("ThanhTien"))
                {
                    dataGridViewNl.Columns["ThanhTien"].HeaderText = "Thành tiền";
                    dataGridViewNl.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                    dataGridViewNl.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                dataGridViewNl.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị chi tiết phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CboLocphieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiDuLieu == true)
                return;

            maPhieuNhapDangChon = "";
            phieuNhapDangMo = false;
            txtGhichuphieu.Clear();
            dataGridViewNl.DataSource = null;
            CapNhatTrangThaiPhieuNhap();
            NapDanhSachPhieuNhap();
        }

        private void TxtGhichuphieu_Leave(object sender, EventArgs e)
        {
            if (phieuNhapDangMo == false || string.IsNullOrWhiteSpace(maPhieuNhapDangChon))
                return;
            if (!KiemTraQuyenKho(Permission.ManageUnconfirmedReceipts, "Bạn không có quyền cập nhật phiếu nhập!"))
            {
                return;
            }
            try
            {
                PhieuNhapDAL.CapNhatGhiChu(maPhieuNhapDangChon, txtGhichuphieu.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu ghi chú: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridViewPhieunhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dataGridViewPhieunhap.Rows[e.RowIndex];
                maPhieuNhapDangChon = Convert.ToString(row.Cells["MaPhieuNhap"].Value);
                string trangThai = Convert.ToString(row.Cells["TrangThaiPhieu"].Value);
                phieuNhapDangMo = (trangThai == "NHAP");

                if (row.Cells["GhiChu"].Value == DBNull.Value)
                    txtGhichuphieu.Text = "";
                else
                    txtGhichuphieu.Text = Convert.ToString(row.Cells["GhiChu"].Value);

                NapChiTietPhieuNhap(maPhieuNhapDangChon);
                CapNhatTrangThaiPhieuNhap();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chọn phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPhieunhapMoi_Click(object sender, EventArgs e)
        {
            if (AuthorizationService.HasPermission(Permission.ManageUnconfirmedReceipts) == false)
            {
                MessageBox.Show("Bạn không có quyền tạo phiếu nhập kho!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(UserSession.MaNhanVien))
                {
                    MessageBox.Show("Không xác định được nhân viên đang đăng nhập!");
                    return;
                }

                string maPhieu = PhieuNhapDAL.TaoPhieuNhapMoi(UserSession.MaNhanVien, "");
                maPhieuNhapDangChon = maPhieu;
                phieuNhapDangMo = true;

                txtGhichuphieu.Clear();
                cboNguyenlieu.SelectedIndex = -1;
                nudSL.Value = 0;
                nudGia.Value = 0;
                dataGridViewNl.DataSource = null;

                CapNhatTrangThaiPhieuNhap();

                dangTaiDuLieu = true;
                if (cboLocphieu.Items.Count > 0)
                    cboLocphieu.SelectedIndex = 0;
                dangTaiDuLieu = false;

                NapDanhSachPhieuNhap();

                MessageBox.Show("Tạo phiếu nhập mới thành công!\nMã phiếu: " + maPhieu,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThemdong_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageUnconfirmedReceipts, "Bạn không có quyền thêm nguyên liệu vào phiếu nhập!"))
            {
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(maPhieuNhapDangChon))
                {
                    MessageBox.Show("Vui lòng tạo mới hoặc chọn một phiếu nhập!");
                    return;
                }

                if (!PhieuNhapDAL.KiemTraPhieuNhapDangNhap(maPhieuNhapDangChon))
                {
                    phieuNhapDangMo = false;
                    CapNhatTrangThaiPhieuNhap();
                    MessageBox.Show("Phiếu đã được xác nhận hoặc hủy. Không thể thêm nguyên liệu.");
                    return;
                }

                if (cboNguyenlieu.SelectedIndex < 0 || cboNguyenlieu.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nguyên liệu cần nhập!");
                    cboNguyenlieu.Focus();
                    return;
                }

                if (nudSL.Value <= 0)
                {
                    MessageBox.Show("Số lượng nhập phải lớn hơn 0!");
                    nudSL.Focus();
                    return;
                }

                if (nudGia.Value <= 0)
                {
                    MessageBox.Show("Đơn giá nhập phải lớn hơn 0!");
                    nudGia.Focus();
                    return;
                }

                string maNguyenLieu = Convert.ToString(cboNguyenlieu.SelectedValue);

                for (int i = 0; i < dataGridViewNl.Rows.Count; i++)
                {
                    object val = dataGridViewNl.Rows[i].Cells["MaNguyenLieu"].Value;
                    if (val != null && Convert.ToString(val) == maNguyenLieu)
                    {
                        MessageBox.Show("Nguyên liệu này đã có trong phiếu nhập. Vui lòng xóa dòng cũ trước khi thêm lại.");
                        return;
                    }
                }

                PhieuNhapDAL.ThemChiTiet(maPhieuNhapDangChon, maNguyenLieu, nudSL.Value, nudGia.Value);

                NapChiTietPhieuNhap(maPhieuNhapDangChon);
                NapDanhSachPhieuNhap();

                cboNguyenlieu.SelectedIndex = -1;
                nudSL.Value = 0;
                nudGia.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm nguyên liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoadong_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageUnconfirmedReceipts, "Bạn không có quyền xóa chi tiết phiếu nhập!"))
            {
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(maPhieuNhapDangChon))
                {
                    MessageBox.Show("Vui lòng chọn phiếu nhập!");
                    return;
                }

                if (!PhieuNhapDAL.KiemTraPhieuNhapDangNhap(maPhieuNhapDangChon))
                {
                    phieuNhapDangMo = false;
                    CapNhatTrangThaiPhieuNhap();
                    MessageBox.Show("Phiếu không còn ở trạng thái nháp. Không thể xóa dòng.");
                    return;
                }

                if (dataGridViewNl.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn nguyên liệu cần xóa!");
                    return;
                }

                string maNguyenLieu = Convert.ToString(dataGridViewNl.CurrentRow.Cells["MaNguyenLieu"].Value);

                DialogResult ketQua = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa nguyên liệu " + maNguyenLieu + " khỏi phiếu nhập?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (ketQua == DialogResult.Yes)
                {
                    PhieuNhapDAL.XoaChiTiet(maPhieuNhapDangChon, maNguyenLieu);

                    NapChiTietPhieuNhap(maPhieuNhapDangChon);
                    NapDanhSachPhieuNhap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa nguyên liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXacnhannhap_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageUnconfirmedReceipts, "Bạn không có quyền xác nhận phiếu nhập!"))
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(maPhieuNhapDangChon) || phieuNhapDangMo == false)
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập đang ở trạng thái NHAP!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridViewNl.Rows.Count == 0)
            {
                MessageBox.Show("Phiếu nhập chưa có nguyên liệu nào, không thể xác nhận!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Xác nhận nhập kho cho phiếu " + maPhieuNhapDangChon + "?\n" +
                "Sau khi xác nhận, số lượng tồn kho sẽ được cộng thêm và không thể chỉnh sửa phiếu này nữa.",
                "Xác nhận nhập kho", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (hoi != DialogResult.Yes)
                return;

            try
            {
                PhieuNhapDAL.XacNhanPhieuNhap(maPhieuNhapDangChon);

                phieuNhapDangMo = false;
                CapNhatTrangThaiPhieuNhap();

                NapDanhSachPhieuNhap();
                NapDanhSachNguyenLieu();
                NapDanhSachBienDongKho();

                MessageBox.Show("Xác nhận nhập kho thành công! Tồn kho đã được cập nhật.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xác nhận phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHuyphieunhap_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageUnconfirmedReceipts, "Bạn không có quyền hủy phiếu nhập!"))
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(maPhieuNhapDangChon) || phieuNhapDangMo == false)
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập đang ở trạng thái NHAP!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy phiếu nhập " + maPhieuNhapDangChon + " không?",
                "Xác nhận hủy phiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (hoi != DialogResult.Yes)
                return;

            try
            {
                PhieuNhapDAL.HuyPhieuNhap(maPhieuNhapDangChon);

                phieuNhapDangMo = false;
                CapNhatTrangThaiPhieuNhap();
                NapDanhSachPhieuNhap();

                MessageBox.Show("Đã hủy phiếu nhập " + maPhieuNhapDangChon + "!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể hủy phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // TAB 3: KIỂM KÊ TỒN KHO
        // ============================================================

        private void KhoiTaoTabKiemKe()
        {
            dangTaiDuLieu = true;
            cboLockiemke.DisplayMember = "Ten";
            cboLockiemke.ValueMember = "Ma";
            cboLockiemke.DataSource = TaoBangLoc(
                new string[] { "", "NHAP", "DA_XAC_NHAN", "DA_HUY" },
                new string[] { "Tất cả trạng thái", "Nháp", "Đã xác nhận", "Đã hủy" });
            cboLockiemke.SelectedIndex = 0;
            dangTaiDuLieu = false;

            DataTable dtNguyenLieu = KiemKeDAL.LayDanhSachNguyenLieu();
            cboNguyenlieukk.DataSource = dtNguyenLieu;
            cboNguyenlieukk.DisplayMember = "TenHienThi";
            cboNguyenlieukk.ValueMember = "MaNguyenLieu";
            cboNguyenlieukk.SelectedIndex = -1;

            nudSlthucte.Minimum = 0;
            nudSlthucte.Maximum = 999999999;
            nudSlthucte.DecimalPlaces = 3;
            nudSlthucte.Increment = 1;
            nudSlthucte.ThousandsSeparator = true;

            maPhieuKiemKeDangChon = "";
            phieuKiemKeDangMo = false;
            CapNhatTrangThaiKiemKe();

            if (AuthorizationService.HasPermission(Permission.ManageStocktaking))
                NapDanhSachPhieuKiemKe();
        }

        private void NapDanhSachPhieuKiemKe()
        {
            try
            {
                string trangThai = "";
                if (cboLockiemke.SelectedValue != null && !(cboLockiemke.SelectedValue is DataRowView))
                    trangThai = cboLockiemke.SelectedValue.ToString();

                DataTable dt = KiemKeDAL.LayDanhSachPhieuKiemKe(trangThai);
                dataGridViewKiemke.DataSource = dt;

                if (dataGridViewKiemke.Columns.Contains("MaPhieuKiemKe"))
                    dataGridViewKiemke.Columns["MaPhieuKiemKe"].HeaderText = "Mã phiếu";
                if (dataGridViewKiemke.Columns.Contains("NgayLap"))
                {
                    dataGridViewKiemke.Columns["NgayLap"].HeaderText = "Ngày lập";
                    dataGridViewKiemke.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dataGridViewKiemke.Columns.Contains("TenNhanVien"))
                    dataGridViewKiemke.Columns["TenNhanVien"].HeaderText = "Nhân viên";
                if (dataGridViewKiemke.Columns.Contains("TrangThaiPhieu"))
                    dataGridViewKiemke.Columns["TrangThaiPhieu"].HeaderText = "Trạng thái";
                if (dataGridViewKiemke.Columns.Contains("GhiChu"))
                    dataGridViewKiemke.Columns["GhiChu"].HeaderText = "Ghi chú";

                dataGridViewKiemke.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phiếu kiểm kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NapChiTietKiemKe(string maPhieu)
        {
            try
            {
                DataTable dt = KiemKeDAL.LayChiTietKiemKe(maPhieu);
                dataGridViewChitietkk.DataSource = dt;

                if (dataGridViewChitietkk.Columns.Contains("MaNguyenLieu"))
                    dataGridViewChitietkk.Columns["MaNguyenLieu"].HeaderText = "Mã NL";
                if (dataGridViewChitietkk.Columns.Contains("TenNguyenLieu"))
                    dataGridViewChitietkk.Columns["TenNguyenLieu"].HeaderText = "Tên nguyên liệu";
                if (dataGridViewChitietkk.Columns.Contains("DonViTinh"))
                    dataGridViewChitietkk.Columns["DonViTinh"].HeaderText = "Đơn vị";
                if (dataGridViewChitietkk.Columns.Contains("SoLuongHeThong"))
                {
                    dataGridViewChitietkk.Columns["SoLuongHeThong"].HeaderText = "Hệ thống";
                    dataGridViewChitietkk.Columns["SoLuongHeThong"].DefaultCellStyle.Format = "N3";
                }
                if (dataGridViewChitietkk.Columns.Contains("SoLuongThucTe"))
                {
                    dataGridViewChitietkk.Columns["SoLuongThucTe"].HeaderText = "Thực tế";
                    dataGridViewChitietkk.Columns["SoLuongThucTe"].DefaultCellStyle.Format = "N3";
                }
                if (dataGridViewChitietkk.Columns.Contains("ChenhLech"))
                {
                    dataGridViewChitietkk.Columns["ChenhLech"].HeaderText = "Chênh lệch";
                    dataGridViewChitietkk.Columns["ChenhLech"].DefaultCellStyle.Format = "N3";
                }
                if (dataGridViewChitietkk.Columns.Contains("LyDoChenhLech"))
                    dataGridViewChitietkk.Columns["LyDoChenhLech"].HeaderText = "Lý do";

                dataGridViewChitietkk.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết kiểm kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatTrangThaiKiemKe()
        {
            bool quyen = AuthorizationService.HasPermission(Permission.ManageStocktaking);
            bool duocSua = (phieuKiemKeDangMo == true && quyen == true);

            txtGhichukk.Enabled = duocSua;
            cboNguyenlieukk.Enabled = duocSua;
            nudSlthucte.Enabled = duocSua;
            txtLydo.Enabled = duocSua;

            btnThemcapnhat.Enabled = duocSua;
            btnXoadongkk.Enabled = duocSua;
            btnXacnhankk.Enabled = duocSua;
            btnHuykk.Enabled = duocSua;
        }

        private void LamMoiChiTietKiemKe()
        {
            cboNguyenlieukk.SelectedIndex = -1;
            nudSlthucte.Value = 0;
            txtLydo.Clear();
            dataGridViewChitietkk.ClearSelection();
        }

        private void DataGridViewKiemke_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dataGridViewKiemke.Rows[e.RowIndex];
                maPhieuKiemKeDangChon = Convert.ToString(row.Cells["MaPhieuKiemKe"].Value);
                string trangThai = Convert.ToString(row.Cells["TrangThaiPhieu"].Value);
                phieuKiemKeDangMo = (trangThai == "NHAP");

                if (row.Cells["GhiChu"].Value == DBNull.Value)
                    txtGhichukk.Text = "";
                else
                    txtGhichukk.Text = Convert.ToString(row.Cells["GhiChu"].Value);

                NapChiTietKiemKe(maPhieuKiemKeDangChon);
                CapNhatTrangThaiKiemKe();
                LamMoiChiTietKiemKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chọn phiếu kiểm kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CboLockiemke_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiDuLieu == true)
                return;

            NapDanhSachPhieuKiemKe();
            maPhieuKiemKeDangChon = "";
            phieuKiemKeDangMo = false;
            dataGridViewChitietkk.DataSource = null;
            txtGhichukk.Clear();
            LamMoiChiTietKiemKe();
            CapNhatTrangThaiKiemKe();
        }

        private void btnPhieukiemmoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageStocktaking, "Bạn không có quyền thực hiện nghiệp vụ kiểm kê!"))
            {
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(UserSession.MaNhanVien))
                {
                    MessageBox.Show("Không xác định được nhân viên đăng nhập.");
                    return;
                }

                dangTaiDuLieu = true;
                if (cboLockiemke.SelectedIndex != 0)
                    cboLockiemke.SelectedIndex = 0;
                dangTaiDuLieu = false;

                string maPhieu = KiemKeDAL.TaoPhieuKiemKeMoi(UserSession.MaNhanVien, "");
                maPhieuKiemKeDangChon = maPhieu;
                phieuKiemKeDangMo = true;

                txtGhichukk.Clear();
                NapDanhSachPhieuKiemKe();
                dataGridViewChitietkk.DataSource = null;
                CapNhatTrangThaiKiemKe();
                LamMoiChiTietKiemKe();

                MessageBox.Show("Tạo phiếu kiểm kê thành công!\nMã phiếu: " + maPhieu,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo phiếu kiểm kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThemcapnhat_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageStocktaking, "Bạn không có quyền thực hiện nghiệp vụ kiểm kê!"))
            {
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(maPhieuKiemKeDangChon))
                {
                    MessageBox.Show("Vui lòng tạo mới hoặc chọn phiếu kiểm kê!");
                    return;
                }

                if (phieuKiemKeDangMo == false)
                {
                    MessageBox.Show("Phiếu không còn ở trạng thái NHAP!");
                    return;
                }

                if (cboNguyenlieukk.SelectedIndex < 0 || cboNguyenlieukk.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nguyên liệu kiểm kê!");
                    cboNguyenlieukk.Focus();
                    return;
                }

                if (nudSlthucte.Value < 0)
                {
                    MessageBox.Show("Số lượng thực tế không được âm!");
                    return;
                }

                string maNguyenLieu = Convert.ToString(cboNguyenlieukk.SelectedValue);
                string lyDo = txtLydo.Text.Trim();

                KiemKeDAL.ThemHoacCapNhatChiTiet(
                    maPhieuKiemKeDangChon, maNguyenLieu, nudSlthucte.Value, lyDo, UserSession.MaNhanVien);

                MessageBox.Show("Đã lưu thông tin kiểm kê nguyên liệu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                NapChiTietKiemKe(maPhieuKiemKeDangChon);
                LamMoiChiTietKiemKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm/cập nhật kiểm kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridViewChitietkk_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || phieuKiemKeDangMo == false)
                return;

            try
            {
                DataGridViewRow row = dataGridViewChitietkk.Rows[e.RowIndex];
                cboNguyenlieukk.SelectedValue = Convert.ToString(row.Cells["MaNguyenLieu"].Value);
                nudSlthucte.Value = Convert.ToDecimal(row.Cells["SoLuongThucTe"].Value);

                if (row.Cells["LyDoChenhLech"].Value == DBNull.Value)
                    txtLydo.Text = "";
                else
                    txtLydo.Text = Convert.ToString(row.Cells["LyDoChenhLech"].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể hiển thị chi tiết nguyên liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoadongkk_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageStocktaking, "Bạn không có quyền thực hiện nghiệp vụ kiểm kê!"))
            {
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(maPhieuKiemKeDangChon))
                {
                    MessageBox.Show("Vui lòng chọn phiếu kiểm kê!");
                    return;
                }

                if (phieuKiemKeDangMo == false)
                {
                    MessageBox.Show("Phiếu đã được xác nhận hoặc hủy. Không thể xóa dòng!");
                    return;
                }

                if (dataGridViewChitietkk.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn nguyên liệu cần xóa!");
                    return;
                }

                string maNL = Convert.ToString(dataGridViewChitietkk.CurrentRow.Cells["MaNguyenLieu"].Value);

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa nguyên liệu " + maNL + " khỏi phiếu kiểm kê?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                KiemKeDAL.XoaChiTiet(maPhieuKiemKeDangChon, maNL, UserSession.MaNhanVien);
                NapChiTietKiemKe(maPhieuKiemKeDangChon);
                LamMoiChiTietKiemKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa dòng kiểm kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtGhichukk_Leave(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageStocktaking, "Bạn không có quyền thực hiện nghiệp vụ kiểm kê!"))
            {
                return;
            }
            if (phieuKiemKeDangMo == false || string.IsNullOrWhiteSpace(maPhieuKiemKeDangChon))
                return;
            try
            {
                KiemKeDAL.CapNhatGhiChu(maPhieuKiemKeDangChon, txtGhichukk.Text.Trim(), UserSession.MaNhanVien);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu ghi chú: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXacNhanKiemKe_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageStocktaking, "Bạn không có quyền thực hiện nghiệp vụ kiểm kê!"))
            {
                return;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(maPhieuKiemKeDangChon))
                {
                    MessageBox.Show("Vui lòng chọn phiếu kiểm kê cần xác nhận!");
                    return;
                }

                if (phieuKiemKeDangMo == false)
                {
                    MessageBox.Show("Phiếu không còn ở trạng thái NHAP!");
                    return;
                }

                if (dataGridViewChitietkk.Rows.Count == 0)
                {
                    MessageBox.Show("Phiếu kiểm kê chưa có nguyên liệu. Không thể xác nhận!");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xác nhận phiếu kiểm kê " + maPhieuKiemKeDangChon + "?\n" +
                    "Sau khi xác nhận, số lượng tồn kho sẽ được cập nhật theo kết quả kiểm đếm thực tế.",
                    "Xác nhận kiểm kê", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                KiemKeDAL.XacNhanPhieuKiemKe(maPhieuKiemKeDangChon, UserSession.MaNhanVien);

                phieuKiemKeDangMo = false;
                CapNhatTrangThaiKiemKe();

                string maPhieu = maPhieuKiemKeDangChon;
                dangTaiDuLieu = true;
                cboLockiemke.SelectedIndex = 0;
                dangTaiDuLieu = false;

                NapDanhSachPhieuKiemKe();
                NapChiTietKiemKe(maPhieu);
                NapDanhSachNguyenLieu();
                NapDanhSachBienDongKho();

                MessageBox.Show("Xác nhận kiểm kê thành công!\nTồn kho và lịch sử biến động đã được cập nhật.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xác nhận phiếu kiểm kê:\n" + ex.Message,
                    "Lỗi xác nhận kiểm kê", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHuykk_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyenKho(Permission.ManageStocktaking, "Bạn không có quyền thực hiện nghiệp vụ kiểm kê!"))
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(maPhieuKiemKeDangChon) || phieuKiemKeDangMo == false)
            {
                MessageBox.Show("Vui lòng chọn một phiếu kiểm kê đang ở trạng thái NHAP!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy phiếu kiểm kê " + maPhieuKiemKeDangChon + " không?",
                "Xác nhận hủy phiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (hoi != DialogResult.Yes)
                return;

            try
            {
                KiemKeDAL.HuyPhieuKiemKe(maPhieuKiemKeDangChon, UserSession.MaNhanVien);

                phieuKiemKeDangMo = false;
                CapNhatTrangThaiKiemKe();
                NapDanhSachPhieuKiemKe();

                MessageBox.Show("Đã hủy phiếu kiểm kê " + maPhieuKiemKeDangChon + "!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể hủy phiếu kiểm kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================
        // TAB 4: BIẾN ĐỘNG KHO
        // ============================================================

        private void KhoiTaoTabBienDongKho()
        {
            dangTaiDuLieu = true;
            dtpTungay.Value = DateTime.Today.AddDays(-30);
            dtpDenngay.Value = DateTime.Today;

            cboLoaibiendong.DisplayMember = "Ten";
            cboLoaibiendong.ValueMember = "Ma";
            cboLoaibiendong.DataSource = TaoBangLoc(
                new string[] { "", "NHAP", "XUAT", "DIEU_CHINH_TANG", "DIEU_CHINH_GIAM" },
                new string[] { "Tất cả", "Nhập kho", "Xuất chế biến", "Điều chỉnh tăng", "Điều chỉnh giảm" });
            cboLoaibiendong.SelectedIndex = 0;
            dangTaiDuLieu = false;

            NapDanhSachBienDongKho();
        }

        private void NapDanhSachBienDongKho()
        {
            if (!AuthorizationService.HasPermission(Permission.ViewStockMovements))
            {
                dataGridViewBiendongkho.DataSource = null;
                return;
            }
            try
            {
                DateTime tuNgay = dtpTungay.Value.Date;
                DateTime denNgay = dtpDenngay.Value.Date;

                string loaiBienDong = "";
                if (cboLoaibiendong.SelectedValue != null && !(cboLoaibiendong.SelectedValue is DataRowView))
                    loaiBienDong = cboLoaibiendong.SelectedValue.ToString();

                DataTable dt = BienDongKhoDAL.LayDanhSachBienDongKho(tuNgay, denNgay, loaiBienDong);
                dataGridViewBiendongkho.DataSource = dt;

                DinhDangCotBienDongKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách biến động kho: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLamMoiBD_Click(object sender, EventArgs e)
        {
            KhoiTaoTabBienDongKho();
        }

        private void BtnTracuu_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ViewStockMovements))
            {
                MessageBox.Show("Bạn không có quyền xem biến động kho!");
                return;
            }
            if (dtpTungay.Value.Date > dtpDenngay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NapDanhSachBienDongKho();

            if (dataGridViewBiendongkho.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy biến động kho phù hợp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DinhDangCotBienDongKho()
        {
            DoiTenCotBD("ThoiGian", "Thời gian");
            DoiTenCotBD("MaBienDong", "Mã biến động");
            DoiTenCotBD("LoaiBienDong", "Loại biến động");
            DoiTenCotBD("MaNguyenLieu", "Mã NL");
            DoiTenCotBD("TenNguyenLieu", "Tên nguyên liệu");
            DoiTenCotBD("SoLuong", "Số lượng");
            DoiTenCotBD("DonViTinh", "Đơn vị");
            DoiTenCotBD("MaPhieuNhap", "Mã phiếu nhập");
            DoiTenCotBD("MaMon", "Mã món");
            DoiTenCotBD("LanGoi", "Lần gọi");
            DoiTenCotBD("MaPhieu", "Mã phiếu gọi món");
            DoiTenCotBD("MaPhieuKiemKe", "Mã phiếu kiểm kê");
            DoiTenCotBD("LyDoChenhLech", "Lý do điều chỉnh");

            if (dataGridViewBiendongkho.Columns.Contains("ThoiGian"))
                dataGridViewBiendongkho.Columns["ThoiGian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";

            if (dataGridViewBiendongkho.Columns.Contains("SoLuong"))
            {
                dataGridViewBiendongkho.Columns["SoLuong"].DefaultCellStyle.Format = "N3";
                dataGridViewBiendongkho.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            DatDoRongBD("ThoiGian", 140);
            DatDoRongBD("MaBienDong", 105);
            DatDoRongBD("LoaiBienDong", 140);
            DatDoRongBD("MaNguyenLieu", 90);
            DatDoRongBD("TenNguyenLieu", 150);
            DatDoRongBD("SoLuong", 85);
            DatDoRongBD("DonViTinh", 75);
            DatDoRongBD("MaPhieuNhap", 115);
            DatDoRongBD("MaMon", 85);
            DatDoRongBD("LanGoi", 70);
            DatDoRongBD("MaPhieu", 115);
            DatDoRongBD("MaPhieuKiemKe", 130);
            DatDoRongBD("LyDoChenhLech", 190);
        }

        private void DoiTenCotBD(string tenCot, string tieuDe)
        {
            if (dataGridViewBiendongkho.Columns.Contains(tenCot))
                dataGridViewBiendongkho.Columns[tenCot].HeaderText = tieuDe;
        }

        private void DatDoRongBD(string tenCot, int doRong)
        {
            if (dataGridViewBiendongkho.Columns.Contains(tenCot))
                dataGridViewBiendongkho.Columns[tenCot].Width = doRong;
        }
    }
}
