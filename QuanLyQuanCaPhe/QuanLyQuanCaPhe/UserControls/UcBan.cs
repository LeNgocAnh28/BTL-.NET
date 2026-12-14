using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class UcBan : UserControl
    {
        private string _maBanDangChon;
        private bool _dangSuDungBanChon;
        private bool _dangTaiDuLieu;

        public event Action<string> OnChonBanGoiMon;
        public event Action<string> OnChonBanThanhToan;

        public UcBan()
        {
            InitializeComponent();
            GanSuKienNut();
        }

        private void GanSuKienNut()
        {
            btnLamMoi.Click += btnLamMoi_Click;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnNhapMoi.Click += btnNhapMoi_Click;
            btnGoiMon.Click += btnGoiMon_Click;
            btnThanhToan.Click += btnThanhToan_Click;
        }

        private void UcBan_Load(object sender, EventArgs e)
        {
            if (this.DesignMode)
                return;

            _dangTaiDuLieu = true;
            if (cboLoc.Items.Count > 0 && cboLoc.SelectedIndex < 0)
                cboLoc.SelectedIndex = 0;
            _dangTaiDuLieu = false;

            ResetForm();
            LoadSoDoBan();
        }

        // Cho phép FrmMain gọi làm mới dữ liệu khi chuyển trang
        public void RefreshData()
        {
            LoadSoDoBan();
        }

        private void ApDungPhanQuyen(bool dangChonBan, bool hoatDong, bool dangSuDung)
        {
            bool coQuyenQuanLy = AuthorizationService.HasPermission(Permission.ManageTables);
            bool coQuyenTaoSuaOrder = AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders);
            bool coQuyenXemOrder = AuthorizationService.HasPermission(Permission.LookupOrders);
            bool coQuyenThanhToan = AuthorizationService.HasPermission(Permission.PayInvoices);

            txtMaBan.ReadOnly = dangChonBan || !coQuyenQuanLy;
            txtTenBan.ReadOnly = !coQuyenQuanLy;
            chkHoatDong.Enabled = coQuyenQuanLy;

            btnThem.Enabled = !dangChonBan && coQuyenQuanLy;
            btnSua.Enabled = dangChonBan && coQuyenQuanLy;
            btnNhapMoi.Enabled = coQuyenQuanLy;

            btnGoiMon.Enabled = dangChonBan && hoatDong &&
                (dangSuDung ? (coQuyenTaoSuaOrder || coQuyenXemOrder) : coQuyenTaoSuaOrder);
            btnThanhToan.Enabled = dangChonBan && hoatDong && dangSuDung && coQuyenThanhToan;
        }

        private void ResetForm()
        {
            _maBanDangChon = null;
            _dangSuDungBanChon = false;

            txtMaBan.Clear();
            txtTenBan.Clear();
            chkHoatDong.Checked = true;
            lblTrangThai.Text = "—";
            lblPhieuDangMo.Text = "—";

            ApDungPhanQuyen(false, true, false);
        }

        private void HienThiChiTietBan(DataRow row)
        {
            _maBanDangChon = row["MaBan"].ToString();
            _dangSuDungBanChon = Convert.ToBoolean(row["TrangThaiSuDung"]);
            bool hoatDong = Convert.ToBoolean(row["TrangThaiHoatDong"]);
            string maPhieu = row["MaPhieuDangMo"] == DBNull.Value
                ? "Chưa có"
                : row["MaPhieuDangMo"].ToString();

            txtMaBan.Text = _maBanDangChon;
            txtTenBan.Text = row["TenBan"].ToString();
            chkHoatDong.Checked = hoatDong;
            lblTrangThai.Text = !hoatDong
                ? "Ngừng hoạt động"
                : (_dangSuDungBanChon ? "Đang phục vụ" : "Trống");
            lblPhieuDangMo.Text = maPhieu;

            ApDungPhanQuyen(true, hoatDong, _dangSuDungBanChon);
        }

        private void XoaCacNutBanCu()
        {
            List<Control> oldControls = new List<Control>();
            foreach (Control ctrl in flpSoDoBan.Controls)
                oldControls.Add(ctrl);

            flpSoDoBan.Controls.Clear();

            foreach (Control ctrl in oldControls)
                ctrl.Dispose();
        }

        private void LoadSoDoBan()
        {
            if (!AuthorizationService.HasPermission(Permission.ViewTableStatus))
            {
                flpSoDoBan.SuspendLayout();
                XoaCacNutBanCu();
                flpSoDoBan.ResumeLayout();
                lblChuThichTrong.Text = "Trống (0)";
                lblChuThichDangPhucVu.Text = "Đang phục vụ (0)";
                lblChuThichNgung.Text = "Ngừng HĐ (0)";
                ResetForm();
                return;
            }

            try
            {
                const string sql = @"
                    SELECT b.MaBan, b.TenBan, b.TrangThaiSuDung, b.TrangThaiHoatDong,
                           p.MaPhieu AS MaPhieuDangMo
                    FROM dbo.Ban b
                    LEFT JOIN dbo.PhieuGoiMon p
                        ON p.MaBan = b.MaBan AND p.TrangThaiPhieu = 'DANG_MO'
                    ORDER BY b.MaBan";

                DataTable dt = DatabaseHelper.GetData(sql);

                int demTrong = 0;
                int demDangPhucVu = 0;
                int demNgung = 0;
                string tuKhoa = txtTimKiem.Text.Trim().ToLower();
                string boLoc = cboLoc.SelectedItem != null ? cboLoc.SelectedItem.ToString() : "Tất cả";

                DataRow dongDangChon = null;

                flpSoDoBan.SuspendLayout();
                XoaCacNutBanCu();

                foreach (DataRow row in dt.Rows)
                {
                    string maBan = row["MaBan"].ToString();
                    string tenBan = row["TenBan"].ToString();
                    bool dangSuDung = Convert.ToBoolean(row["TrangThaiSuDung"]);
                    bool hoatDong = Convert.ToBoolean(row["TrangThaiHoatDong"]);
                    string maPhieu = row["MaPhieuDangMo"] == DBNull.Value
                        ? string.Empty
                        : row["MaPhieuDangMo"].ToString();

                    if (maBan == _maBanDangChon)
                        dongDangChon = row;

                    if (!hoatDong)
                        demNgung++;
                    else if (dangSuDung)
                        demDangPhucVu++;
                    else
                        demTrong++;

                    if (!string.IsNullOrEmpty(tuKhoa) &&
                        !maBan.ToLower().Contains(tuKhoa) &&
                        !tenBan.ToLower().Contains(tuKhoa))
                    {
                        continue;
                    }

                    if (boLoc == "Bàn trống" && (!hoatDong || dangSuDung))
                        continue;
                    if (boLoc == "Đang phục vụ" && (!hoatDong || !dangSuDung))
                        continue;
                    if (boLoc == "Ngừng hoạt động" && hoatDong)
                        continue;

                    Button btn = TaoNutBan(row, maBan, tenBan, dangSuDung, hoatDong, maPhieu);
                    flpSoDoBan.Controls.Add(btn);
                }

                flpSoDoBan.ResumeLayout();

                lblChuThichTrong.Text = string.Format("Trống ({0})", demTrong);
                lblChuThichDangPhucVu.Text = string.Format("Đang phục vụ ({0})", demDangPhucVu);
                lblChuThichNgung.Text = string.Format("Ngừng HĐ ({0})", demNgung);

                if (dongDangChon != null)
                    HienThiChiTietBan(dongDangChon);
                else if (_maBanDangChon != null)
                    ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách bàn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Button TaoNutBan(DataRow row, string maBan, string tenBan, bool dangSuDung, bool hoatDong, string maPhieu)
        {
            bool dangDuocChon = maBan == _maBanDangChon;

            Button btn = new Button();
            btn.Size = new Size(145, 95);
            btn.Margin = new Padding(8);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = dangDuocChon ? 2 : 1;
            btn.FlatAppearance.BorderColor = dangDuocChon
                ? Color.FromArgb(62, 39, 35)
                : Color.Silver;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Tag = row;

            if (!hoatDong)
            {
                btn.BackColor = Color.FromArgb(224, 224, 224);
                btn.ForeColor = Color.FromArgb(97, 97, 97);
                btn.Text = string.Format("{0}\n({1})\nNgừng HĐ", tenBan, maBan);
            }
            else if (dangSuDung)
            {
                btn.BackColor = Color.FromArgb(255, 224, 178);
                btn.ForeColor = Color.FromArgb(230, 81, 0);
                btn.Text = string.IsNullOrEmpty(maPhieu)
                    ? string.Format("{0}\n({1})\nĐang phục vụ", tenBan, maBan)
                    : string.Format("{0} ({1})\nĐang phục vụ\n{2}", tenBan, maBan, maPhieu);
            }
            else
            {
                btn.BackColor = Color.FromArgb(200, 230, 201);
                btn.ForeColor = Color.FromArgb(27, 94, 32);
                btn.Text = string.Format("{0}\n({1})\nTrống", tenBan, maBan);
            }

            btn.Click += BtnBan_Click;
            return btn;
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            DataRow row = btn != null ? btn.Tag as DataRow : null;
            if (row == null)
                return;

            HienThiChiTietBan(row);
            CapNhatVienNutDangChon();
        }

        private void CapNhatVienNutDangChon()
        {
            foreach (Control ctrl in flpSoDoBan.Controls)
            {
                Button btn = ctrl as Button;
                DataRow row = btn != null ? btn.Tag as DataRow : null;
                if (btn == null || row == null)
                    continue;

                bool dangDuocChon = row["MaBan"].ToString() == _maBanDangChon;
                btn.FlatAppearance.BorderSize = dangDuocChon ? 2 : 1;
                btn.FlatAppearance.BorderColor = dangDuocChon
                    ? Color.FromArgb(62, 39, 35)
                    : Color.Silver;
            }
        }

        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangTaiDuLieu)
                return;
            LoadSoDoBan();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LoadSoDoBan();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadSoDoBan();
        }

        private void btnNhapMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
            CapNhatVienNutDangChon();
            txtMaBan.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageTables))
            {
                MessageBox.Show("Bạn không có quyền quản lý bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maBan = txtMaBan.Text.Trim().ToUpper();
            string tenBan = txtTenBan.Text.Trim();
            bool hoatDong = chkHoatDong.Checked;

            if (string.IsNullOrEmpty(maBan) || string.IsNullOrEmpty(tenBan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã bàn và Tên bàn!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (maBan.Length > 20 || maBan.Contains(" "))
            {
                MessageBox.Show("Mã bàn tối đa 20 ký tự và không chứa khoảng trắng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaBan.Focus();
                return;
            }

            if (tenBan.Length > 100)
            {
                MessageBox.Show("Tên bàn tối đa 100 ký tự!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBan.Focus();
                return;
            }

            try
            {
                int tonTai = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM dbo.Ban WHERE MaBan = @MaBan",
                    new SqlParameter("@MaBan", maBan)));

                if (tonTai > 0)
                {
                    MessageBox.Show("Mã bàn đã tồn tại!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaBan.Focus();
                    return;
                }

                const string sql = @"
                    INSERT INTO dbo.Ban (MaBan, TenBan, TrangThaiSuDung, TrangThaiHoatDong)
                    VALUES (@MaBan, @TenBan, 0, @TrangThaiHoatDong)";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@MaBan", maBan),
                    new SqlParameter("@TenBan", tenBan),
                    new SqlParameter("@TrangThaiHoatDong", hoatDong));

                MessageBox.Show("Thêm bàn thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                _maBanDangChon = maBan;
                LoadSoDoBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm bàn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ManageTables))
            {
                MessageBox.Show("Bạn không có quyền quản lý bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(_maBanDangChon))
            {
                MessageBox.Show("Vui lòng chọn bàn cần sửa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenBan = txtTenBan.Text.Trim();
            bool hoatDong = chkHoatDong.Checked;

            if (string.IsNullOrEmpty(tenBan))
            {
                MessageBox.Show("Tên bàn không được để trống!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBan.Focus();
                return;
            }

            if (tenBan.Length > 100)
            {
                MessageBox.Show("Tên bàn tối đa 100 ký tự!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenBan.Focus();
                return;
            }

            try
            {
                object trangThaiObj = DatabaseHelper.ExecuteScalar(
                    "SELECT TrangThaiSuDung FROM dbo.Ban WHERE MaBan = @MaBan",
                    new SqlParameter("@MaBan", _maBanDangChon));

                if (trangThaiObj == null || trangThaiObj == DBNull.Value)
                {
                    MessageBox.Show("Không tìm thấy bàn cần cập nhật!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ResetForm();
                    LoadSoDoBan();
                    return;
                }

                bool dangSuDungThucTe = Convert.ToBoolean(trangThaiObj);
                if (dangSuDungThucTe && !hoatDong)
                {
                    MessageBox.Show("Bàn đang phục vụ khách, không thể chuyển sang ngừng hoạt động!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    chkHoatDong.Checked = true;
                    LoadSoDoBan();
                    return;
                }

                const string sql = @"
                    UPDATE dbo.Ban
                    SET TenBan = @TenBan, TrangThaiHoatDong = @TrangThaiHoatDong
                    WHERE MaBan = @MaBan";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@TenBan", tenBan),
                    new SqlParameter("@TrangThaiHoatDong", hoatDong),
                    new SqlParameter("@MaBan", _maBanDangChon));

                MessageBox.Show("Cập nhật bàn thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadSoDoBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật bàn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGoiMon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maBanDangChon))
            {
                MessageBox.Show("Vui lòng chọn một bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!chkHoatDong.Checked)
            {
                MessageBox.Show("Bàn đang ngừng hoạt động, không thể gọi món!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool coQuyen = _dangSuDungBanChon
                ? AuthorizationService.HasAnyPermission(Permission.CreateOrUpdateOrders, Permission.LookupOrders)
                : AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders);

            if (!coQuyen)
            {
                MessageBox.Show("Bạn không có quyền mở hoặc cập nhật phiếu gọi món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (OnChonBanGoiMon != null)
                OnChonBanGoiMon.Invoke(_maBanDangChon);
            else
                MessageBox.Show("Mở phiếu gọi món cho bàn: " + _maBanDangChon, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_maBanDangChon))
            {
                MessageBox.Show("Vui lòng chọn một bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!AuthorizationService.HasPermission(Permission.PayInvoices))
            {
                MessageBox.Show("Bạn không có quyền thanh toán hóa đơn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_dangSuDungBanChon)
            {
                MessageBox.Show("Bàn đang trống, chưa có phiếu để thanh toán!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (OnChonBanThanhToan != null)
                OnChonBanThanhToan.Invoke(_maBanDangChon);
            else
                MessageBox.Show("Chuyển sang thanh toán cho bàn: " + _maBanDangChon, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
