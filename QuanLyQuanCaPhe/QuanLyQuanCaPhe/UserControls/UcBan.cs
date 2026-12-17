using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class UcBan : UserControl
    {
        private DataTable tblBan;
        private string maBanDangChon = "";
        private string tenBanDangChon = "";
        private string maPhieuDangChon = "";
        private bool dangSuDungBanChon = false;
        private bool dangTaiDuLieu = false;

        public UcBan()
        {
            InitializeComponent();
            UiTheme.ApplyButtonTheme(this);
        }

        private void UcBan_Load(object sender, EventArgs e)
        {
            if (this.DesignMode == true)
                return;

            dangTaiDuLieu = true;
            if (cboLoc.Items.Count > 0)
                cboLoc.SelectedIndex = 0;
            dangTaiDuLieu = false;

            ResetValues();
            LoadSoDoBan();
        }

        // Hàm để FrmMain gọi làm mới sơ đồ bàn khi quay lại từ Phiếu gọi món
        public void TaiLaiDuLieu()
        {
            LoadSoDoBan();
        }

        // Xóa trắng ô nhập và đặt lại trạng thái ban đầu
        private void ResetValues()
        {
            maBanDangChon = "";
            tenBanDangChon = "";
            maPhieuDangChon = "";
            dangSuDungBanChon = false;

            label2.Text = "THÔNG TIN BÀN";
            txtMaBan.Text = TaoMaBanMoi();
            txtTenBan.Text = "";

            dgvPhieuTam.DataSource = null;
            lblTongTamTinh.Text = "Chưa có phiếu đang mở";
            btnGoiMon.Text = "Gọi món / Xử lý";

            PhanQuyenNut(false, false);
        }
        // Tự động sinh mã bàn mới dạng B001, B002, ... B016
        private string TaoMaBanMoi()
        {
            try
            {
                string sql = "SELECT MaBan FROM dbo.Ban WHERE MaBan LIKE 'B%'";
                DataTable dt = DatabaseHelper.GetData(sql);

                int max = 0;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string ma = dt.Rows[i]["MaBan"].ToString().Trim();
                    if (ma.Length > 1)
                    {
                        int so;
                        if (int.TryParse(ma.Substring(1), out so) && so > max)
                            max = so;
                    }
                }

                return "B" + (max + 1).ToString("D3");
            }
            catch
            {
                return "B001";
            }
        }
        // Bật / tắt nút theo quyền của người đang đăng nhập
        private void PhanQuyenNut(bool dangChonBan, bool dangSuDung)
        {
            bool coQuyenQuanLy = AuthorizationService.HasPermission(Permission.ManageTables);
            bool coQuyenGoiMon = AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders);
            bool coQuyenXemPhieu = AuthorizationService.HasPermission(Permission.LookupOrders);
            bool coQuyenThanhToan = AuthorizationService.HasPermission(Permission.PayInvoices);

            // Quyền quản lý danh mục bàn (Admin)
            if (coQuyenQuanLy == true)
            {
                txtTenBan.ReadOnly = false;
                btnNhapMoi.Enabled = true;

                if (dangChonBan == true)
                {
                    txtMaBan.ReadOnly = true; 
                    btnThem.Enabled = false;
                    btnSua.Enabled = true;

                    if (dangSuDung == true)
                        btnXoa.Enabled = false;
                    else
                        btnXoa.Enabled = true;
                }
                else
                {
                    txtMaBan.ReadOnly = true; 
                    btnThem.Enabled = true;
                    btnSua.Enabled = false;
                    btnXoa.Enabled = false;
                }
            }
            else
            {
                txtMaBan.ReadOnly = true;
                txtTenBan.ReadOnly = true;
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnNhapMoi.Enabled = false;
            }

            // Nút Gọi món: bật khi đã chọn bàn
            btnGoiMon.Enabled = false;
            if (dangChonBan == true)
            {
                if (dangSuDung == true)
                {
                    if (coQuyenGoiMon == true || coQuyenXemPhieu == true)
                        btnGoiMon.Enabled = true;
                }
                else
                {
                    if (coQuyenGoiMon == true)
                        btnGoiMon.Enabled = true;
                }
            }

            // Nút Thanh toán: chỉ bật khi bàn đang sử dụng và người dùng có quyền thanh toán
            if (dangChonBan == true && dangSuDung == true && coQuyenThanhToan == true)
                btnThanhToan.Enabled = true;
            else
                btnThanhToan.Enabled = false;
        }

        // Lấy danh sách bàn từ SQL Server và vẽ các nút bàn lên FlowLayoutPanel
        private void LoadSoDoBan()
        {
            if (AuthorizationService.HasPermission(Permission.ViewTableStatus) == false)
            {
                flpSoDoBan.Controls.Clear();
                ResetValues();
                return;
            }

            try
            {
                string sql = @"SELECT b.MaBan, b.TenBan, b.TrangThaiSuDung,
                                      p.MaPhieu AS MaPhieuDangMo
                               FROM dbo.Ban b
                               LEFT JOIN dbo.PhieuGoiMon p
                                   ON p.MaBan = b.MaBan AND p.TrangThaiPhieu = 'DANG_MO'
                               ORDER BY b.MaBan";

                tblBan = DatabaseHelper.GetData(sql);
                flpSoDoBan.Controls.Clear();

                string tuKhoa = "";
                if (txtTimKiem.ForeColor != Color.Gray)
                    tuKhoa = txtTimKiem.Text.Trim().ToLower();

                string boLoc = "Tất cả";
                if (cboLoc.SelectedItem != null)
                    boLoc = cboLoc.SelectedItem.ToString();

                int tongBan = tblBan.Rows.Count;
                int soBanTrong = 0;
                int soBanDangPhucVu = 0;

                DataRow dongDangChon = null;

                for (int i = 0; i < tblBan.Rows.Count; i++)
                {
                    DataRow row = tblBan.Rows[i];
                    string maBan = row["MaBan"].ToString();
                    string tenBan = row["TenBan"].ToString();
                    bool dangSuDung = Convert.ToBoolean(row["TrangThaiSuDung"]);
                    string maPhieu = "";
                    if (row["MaPhieuDangMo"] != DBNull.Value)
                        maPhieu = row["MaPhieuDangMo"].ToString();

                    // Đếm số bàn trống và đang phục vụ trước khi lọc tìm kiếm / trạng thái
                    if (dangSuDung == true)
                        soBanDangPhucVu++;
                    else
                        soBanTrong++;

                    if (maBan == maBanDangChon)
                        dongDangChon = row;

                    // Lọc theo ô tìm kiếm
                    if (tuKhoa != "")
                    {
                        if (!maBan.ToLower().Contains(tuKhoa) && !tenBan.ToLower().Contains(tuKhoa))
                            continue;
                    }

                    // Lọc theo ComboBox
                    if (boLoc == "Bàn trống" && dangSuDung == true)
                        continue;
                    if (boLoc == "Đang sử dụng" && dangSuDung == false)
                        continue;

                    // Tạo nút cho từng bàn
                    Button btn = new Button();
                    btn.Size = new Size(145, 95);
                    btn.Margin = new Padding(8);
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.Tag = row;

                    if (maBan == maBanDangChon)
                    {
                        btn.FlatAppearance.BorderSize = 2;
                        btn.FlatAppearance.BorderColor = Color.FromArgb(62, 39, 35);
                    }
                    else
                    {
                        btn.FlatAppearance.BorderSize = 1;
                        btn.FlatAppearance.BorderColor = Color.Silver;
                    }

                    if (dangSuDung == true)
                    {
                        btn.BackColor = Color.FromArgb(255, 224, 178);
                        btn.ForeColor = Color.FromArgb(230, 81, 0);
                        if (maPhieu == "")
                            btn.Text = tenBan + "\n(" + maBan + ")\nĐang sử dụng";
                        else
                            btn.Text = tenBan + " (" + maBan + ")\nĐang sử dụng\n" + maPhieu;
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(200, 230, 201);
                        btn.ForeColor = Color.FromArgb(27, 94, 32);
                        btn.Text = tenBan + "\n(" + maBan + ")\nTrống";
                    }

                    btn.Click += BtnBan_Click;
                    flpSoDoBan.Controls.Add(btn);
                }

                // Cập nhật thống kê số bàn lên thanh trên cùng (chỉ hiển thị, không bấm)
                lblTongBan.Text = "Tổng: " + tongBan;
                lblBanTrong.Text = "Trống: " + soBanTrong;
                lblBanDangPhucVu.Text = "Đang phục vụ: " + soBanDangPhucVu;

                if (dongDangChon != null)
                    HienThiThongTinBan(dongDangChon);
                else if (maBanDangChon != "")
                    ResetValues();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách bàn: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hiển thị thông tin bàn lên bảng bên phải
        private void HienThiThongTinBan(DataRow row)
        {
            maBanDangChon = row["MaBan"].ToString();
            tenBanDangChon = row["TenBan"].ToString();
            dangSuDungBanChon = Convert.ToBoolean(row["TrangThaiSuDung"]);

            txtMaBan.Text = maBanDangChon;
            txtTenBan.Text = tenBanDangChon;

            string maPhieu = "";
            if (row["MaPhieuDangMo"] != DBNull.Value)
                maPhieu = row["MaPhieuDangMo"].ToString();
            maPhieuDangChon = maPhieu;

            if (maPhieu != "")
                label2.Text = tenBanDangChon.ToUpper() + " (" + maBanDangChon + ") - " + maPhieu;
            else if (dangSuDungBanChon == true)
                label2.Text = tenBanDangChon.ToUpper() + " (" + maBanDangChon + ") - Đang sử dụng";
            else
                label2.Text = tenBanDangChon.ToUpper() + " (" + maBanDangChon + ") - Trống";

            if (dangSuDungBanChon == true)
                btnGoiMon.Text = "Gọi món / Xử lý";
            else
                btnGoiMon.Text = "Mở phiếu gọi món";

            LoadTomTatPhieu(maPhieu);
            PhanQuyenNut(true, dangSuDungBanChon);
        }

        // Đổ nhanh danh sách món của phiếu đang mở lên tab "Phiếu đang mở"
        private void LoadTomTatPhieu(string maPhieu)
        {
            if (maPhieu == "")
            {
                dgvPhieuTam.DataSource = null;
                lblTongTamTinh.Text = "Bàn chưa có phiếu đang mở";
                return;
            }

            try
            {
                string sql = @"SELECT m.TenMon, ct.SoLuong, ct.DonGia,
                                      CASE ct.TrangThaiCheBien
                                          WHEN 'DA_CHE_BIEN' THEN N'Đã chế biến'
                                          WHEN 'CHO_CHE_BIEN' THEN N'Chờ chế biến'
                                          WHEN 'HUY_TRUOC_CHE_BIEN' THEN N'Hủy trước CB'
                                          ELSE N'Hủy sau CB'
                                      END AS TrangThaiText,
                                      ct.TrangThaiCheBien
                               FROM dbo.ChiTietMon ct
                               INNER JOIN dbo.Mon m ON ct.MaMon = m.MaMon
                               WHERE ct.MaPhieu = @MaPhieu
                               ORDER BY ct.LanGoi, m.TenMon";

                DataTable dt = DatabaseHelper.GetData(sql, new SqlParameter("@MaPhieu", maPhieu));

                decimal tongDaCheBien = 0;
                decimal tongChoCheBien = 0;

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string tt = dt.Rows[i]["TrangThaiCheBien"].ToString();
                    int sl = Convert.ToInt32(dt.Rows[i]["SoLuong"]);
                    decimal donGia = Convert.ToDecimal(dt.Rows[i]["DonGia"]);

                    if (tt == "DA_CHE_BIEN")
                        tongDaCheBien += sl * donGia;
                    else if (tt == "CHO_CHE_BIEN")
                        tongChoCheBien += sl * donGia;
                }

                dgvPhieuTam.DataSource = dt;

                if (dgvPhieuTam.Columns.Contains("DonGia"))
                    dgvPhieuTam.Columns["DonGia"].Visible = false;
                if (dgvPhieuTam.Columns.Contains("TrangThaiCheBien"))
                    dgvPhieuTam.Columns["TrangThaiCheBien"].Visible = false;

                if (dgvPhieuTam.Columns.Contains("TenMon"))
                    dgvPhieuTam.Columns["TenMon"].HeaderText = "Tên món";
                if (dgvPhieuTam.Columns.Contains("SoLuong"))
                {
                    dgvPhieuTam.Columns["SoLuong"].HeaderText = "SL";
                    dgvPhieuTam.Columns["SoLuong"].FillWeight = 32;
                }
                if (dgvPhieuTam.Columns.Contains("TrangThaiText"))
                {
                    dgvPhieuTam.Columns["TrangThaiText"].HeaderText = "Trạng thái";
                    dgvPhieuTam.Columns["TrangThaiText"].FillWeight = 78;
                }

                if (tongChoCheBien > 0)
                    lblTongTamTinh.Text = "Đã CB: " + tongDaCheBien.ToString("#,##0") + " đ | Chờ: " + tongChoCheBien.ToString("#,##0") + " đ";
                else
                    lblTongTamTinh.Text = "Tổng tạm tính: " + tongDaCheBien.ToString("#,##0") + " đ";
            }
            catch (Exception ex)
            {
                dgvPhieuTam.DataSource = null;
                lblTongTamTinh.Text = "Không tải được chi tiết phiếu";
                MessageBox.Show("Lỗi tải tóm tắt phiếu gọi món: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khi người dùng bấm chọn 1 bàn trên sơ đồ
        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            DataRow row = (DataRow)btn.Tag;
            if (row == null)
                return;

            HienThiThongTinBan(row);
            LoadSoDoBan();
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiDuLieu == true)
                return;
            LoadSoDoBan();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (txtTimKiem.ForeColor == Color.Gray)
                return;
            LoadSoDoBan();
        }

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.ForeColor == Color.Gray)
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (txtTimKiem.Text.Trim() == "")
            {
                txtTimKiem.ForeColor = Color.Gray;
                txtTimKiem.Text = "Tìm mã, tên bàn...";
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangTaiDuLieu = true;
            if (cboLoc.Items.Count > 0)
                cboLoc.SelectedIndex = 0;
            dangTaiDuLieu = false;

            txtTimKiem.ForeColor = Color.Gray;
            txtTimKiem.Text = "Tìm mã, tên bàn...";

            LoadSoDoBan();
        }

        private void btnNhapMoi_Click(object sender, EventArgs e)
        {
            ResetValues();
            LoadSoDoBan();
            txtTenBan.Focus();
        }

        // Thêm bàn mới vào CSDL
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (AuthorizationService.HasPermission(Permission.ManageTables) == false)
            {
                MessageBox.Show("Bạn không có quyền quản lý bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtMaBan.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập mã bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaBan.Focus();
                return;
            }

            if (txtTenBan.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBan.Focus();
                return;
            }

            string maBan = txtMaBan.Text.Trim().ToUpper();
            string tenBan = txtTenBan.Text.Trim();

            if (maBan.Length > 20 || maBan.Contains(" "))
            {
                MessageBox.Show("Mã bàn tối đa 20 ký tự và không chứa dấu cách!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaBan.Focus();
                return;
            }

            try
            {
                // Kiểm tra trùng khóa chính MaBan
                string sqlKiemTra = "SELECT COUNT(*) FROM dbo.Ban WHERE MaBan = @MaBan";
                int tonTai = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    sqlKiemTra,
                    new SqlParameter("@MaBan", maBan)));

                if (tonTai > 0)
                {
                    MessageBox.Show("Mã bàn này đã có, bạn phải nhập mã khác!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaBan.Text = "";
                    txtMaBan.Focus();
                    return;
                }

                string sqlThem = @"INSERT INTO dbo.Ban (MaBan, TenBan, TrangThaiSuDung)
                                   VALUES (@MaBan, @TenBan, 0)";

                DatabaseHelper.ExecuteNonQuery(sqlThem,
                    new SqlParameter("@MaBan", maBan),
                    new SqlParameter("@TenBan", tenBan));

                MessageBox.Show("Thêm bàn thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                maBanDangChon = maBan;
                LoadSoDoBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm bàn: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Lưu sửa thông tin bàn
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (AuthorizationService.HasPermission(Permission.ManageTables) == false)
            {
                MessageBox.Show("Bạn không có quyền quản lý bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (maBanDangChon == "")
            {
                MessageBox.Show("Bạn chưa chọn bàn nào!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (txtTenBan.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập tên bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBan.Focus();
                return;
            }

            string tenBan = txtTenBan.Text.Trim();

            try
            {
                int tonTai = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Ban WHERE MaBan = @MaBan",
                    new SqlParameter("@MaBan", maBanDangChon)));

                if (tonTai == 0)
                {
                    MessageBox.Show("Không tìm thấy bàn này trong CSDL!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ResetValues();
                    LoadSoDoBan();
                    return;
                }

                string sqlSua = @"UPDATE dbo.Ban
                                  SET TenBan = @TenBan
                                  WHERE MaBan = @MaBan";

                DatabaseHelper.ExecuteNonQuery(sqlSua,
                    new SqlParameter("@TenBan", tenBan),
                    new SqlParameter("@MaBan", maBanDangChon));

                MessageBox.Show("Cập nhật bàn thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadSoDoBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật bàn: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa bàn (chỉ cho xóa bàn trống và chưa từng có phiếu gọi món)
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (AuthorizationService.HasPermission(Permission.ManageTables) == false)
            {
                MessageBox.Show("Bạn không có quyền quản lý bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (maBanDangChon == "")
            {
                MessageBox.Show("Bạn chưa chọn bàn nào!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                object ketQua = DatabaseHelper.ExecuteScalar(
                    "SELECT TrangThaiSuDung FROM dbo.Ban WHERE MaBan = @MaBan",
                    new SqlParameter("@MaBan", maBanDangChon));

                if (ketQua == null || ketQua == DBNull.Value)
                {
                    MessageBox.Show("Không tìm thấy bàn này trong CSDL!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ResetValues();
                    LoadSoDoBan();
                    return;
                }

                bool dangSuDungThucTe = Convert.ToBoolean(ketQua);
                if (dangSuDungThucTe == true)
                {
                    MessageBox.Show("Bàn đang có khách sử dụng, không thể xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadSoDoBan();
                    return;
                }

                int soPhieu = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.PhieuGoiMon WHERE MaBan = @MaBan",
                    new SqlParameter("@MaBan", maBanDangChon)));

                if (soPhieu > 0)
                {
                    MessageBox.Show("Bàn này đã phát sinh dữ liệu phiếu gọi món, không thể xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult hoi = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa bàn '" + txtTenBan.Text.Trim() + "' (" + maBanDangChon + ") không?",
                    "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hoi == DialogResult.Yes)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "DELETE FROM dbo.Ban WHERE MaBan = @MaBan",
                        new SqlParameter("@MaBan", maBanDangChon));

                    MessageBox.Show("Xóa bàn thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ResetValues();
                    LoadSoDoBan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa bàn: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGoiMon_Click(object sender, EventArgs e)
        {
            if (maBanDangChon == "")
            {
                MessageBox.Show("Bạn chưa chọn bàn nào!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FrmMain frm = this.FindForm() as FrmMain;
            if (frm != null)
            {
                frm.MoPhieuGoiMon(maBanDangChon, tenBanDangChon, maPhieuDangChon);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (maBanDangChon == "")
            {
                MessageBox.Show("Bạn chưa chọn bàn nào!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dangSuDungBanChon == false || maPhieuDangChon == "")
            {
                MessageBox.Show("Bàn đang trống, chưa có phiếu để thanh toán!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FrmMain frm = this.FindForm() as FrmMain;
            if (frm != null)
            {
                frm.MoThanhToan(maBanDangChon, tenBanDangChon, maPhieuDangChon);
            }
        }
    }
}
