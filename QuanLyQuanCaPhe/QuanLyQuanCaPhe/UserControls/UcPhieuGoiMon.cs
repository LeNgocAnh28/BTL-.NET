using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class UcPhieuGoiMon : UserControl
    {
        private string _maBan = "";
        private string _tenBan = "";
        private string _maPhieu = "";
        private bool _dangTaiNhom = false;

        public UcPhieuGoiMon()
        {
            InitializeComponent();
            UiTheme.ApplyButtonTheme(this);
        }

        private void UcPhieuGoiMon_Load(object sender, EventArgs e)
        {
            if (this.DesignMode == true)
                return;

            CauHinhBang(dgvThucDon);
            CauHinhBang(dgvChiTietMon);

            LoadNhomMon();
            LoadThucDon();
            LoadThongTinPhieu();
            LoadChiTietPhieu();
            CapNhatTrangThaiNut();
        }

        // Hàm được UcBan / FrmMain gọi khi mở phiếu gọi món cho 1 bàn
        public void TaiPhieuTheoBan(string maBan, string tenBan, string maPhieu)
        {
            if (maBan == null)
                _maBan = "";
            else
                _maBan = maBan;

            if (tenBan == null)
                _tenBan = "";
            else
                _tenBan = tenBan;

            if (maPhieu == null)
                _maPhieu = "";
            else
                _maPhieu = maPhieu;

            txtSoLuong.Text = "1";
            txtSuaSL.Text = "1";
            txtGhiChu.Text = "";

            if (dgvThucDon.Columns.Count == 0)
            {
                CauHinhBang(dgvThucDon);
                CauHinhBang(dgvChiTietMon);
                LoadNhomMon();
                LoadThucDon();
            }

            LoadThongTinPhieu();
            LoadChiTietPhieu();
            CapNhatTrangThaiNut();
        }

        // Cấu hình chung cho DataGridView (khóa sửa, chọn cả dòng, bỏ dòng trống cuối)
        private void CauHinhBang(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.RowTemplate.Height = 28;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        // Đổ danh sách nhóm món vào ComboBox lọc
        private void LoadNhomMon()
        {
            try
            {
                _dangTaiNhom = true;
                DataTable dt = OrderService.LayNhomMon();

                DataRow dongTatCa = dt.NewRow();
                dongTatCa["MaNhom"] = "";
                dongTatCa["TenNhom"] = "-- Tất cả nhóm --";
                dt.Rows.InsertAt(dongTatCa, 0);

                cboNhomMon.DataSource = dt;
                cboNhomMon.DisplayMember = "TenNhom";
                cboNhomMon.ValueMember = "MaNhom";
                cboNhomMon.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải nhóm món: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangTaiNhom = false;
            }
        }

        // Tải danh sách món đang kinh doanh lên bảng thực đơn bên trái
        private void LoadThucDon()
        {
            try
            {
                string maNhom = "";
                if (cboNhomMon.SelectedValue != null && !(cboNhomMon.SelectedValue is DataRowView))
                    maNhom = cboNhomMon.SelectedValue.ToString();

                string tuKhoa = "";
                if (txtTimMon.ForeColor != Color.Gray)
                    tuKhoa = txtTimMon.Text.Trim();

                DataTable dt = OrderService.LayThucDon(maNhom, tuKhoa);
                dgvThucDon.DataSource = dt;

                if (dgvThucDon.Columns.Contains("MaNhom"))
                    dgvThucDon.Columns["MaNhom"].Visible = false;
                if (dgvThucDon.Columns.Contains("TenNhom"))
                    dgvThucDon.Columns["TenNhom"].Visible = false;

                if (dgvThucDon.Columns.Contains("MaMon"))
                {
                    dgvThucDon.Columns["MaMon"].HeaderText = "Mã";
                    dgvThucDon.Columns["MaMon"].FillWeight = 28;
                }
                if (dgvThucDon.Columns.Contains("TenMon"))
                {
                    dgvThucDon.Columns["TenMon"].HeaderText = "Tên món";
                    dgvThucDon.Columns["TenMon"].FillWeight = 70;
                }
                if (dgvThucDon.Columns.Contains("GiaBan"))
                {
                    dgvThucDon.Columns["GiaBan"].HeaderText = "Giá bán";
                    dgvThucDon.Columns["GiaBan"].FillWeight = 36;
                    dgvThucDon.Columns["GiaBan"].DefaultCellStyle.Format = "#,##0";
                    dgvThucDon.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thực đơn: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hiển thị thông tin đầu phiếu (mã phiếu, bàn, nhân viên lập, giờ lập)
        private void LoadThongTinPhieu()
        {
            if (_maBan == "")
            {
                lblMaPhieu.Text = "Mã phiếu: —";
                lblBan.Text = "Bàn: —";
                lblNhanVienLap.Text = "NV lập: —";
                lblThoiGianLap.Text = "Giờ lập: —";
                return;
            }

            if (_maPhieu == "")
            {
                lblMaPhieu.Text = "Mã phiếu: (Tạo khi thêm món)";
                lblBan.Text = "Bàn: " + _tenBan + " (" + _maBan + ")";
                lblNhanVienLap.Text = "NV lập: " + UserSession.TenNhanVien;
                lblThoiGianLap.Text = "Giờ lập: Chưa lập";
                return;
            }

            try
            {
                DataRow row = OrderService.LayThongTinPhieu(_maPhieu);
                if (row == null)
                {
                    lblMaPhieu.Text = "Mã phiếu: " + _maPhieu;
                    lblBan.Text = "Bàn: " + _tenBan;
                    return;
                }

                lblMaPhieu.Text = "Mã phiếu: " + row["MaPhieu"].ToString();
                lblBan.Text = "Bàn: " + row["TenBan"].ToString() + " (" + row["MaBan"].ToString() + ")";
                lblNhanVienLap.Text = "NV lập: " + row["TenNhanVien"].ToString();
                lblThoiGianLap.Text = "Giờ lập: " + Convert.ToDateTime(row["ThoiGianLap"]).ToString("dd/MM/yyyy HH:mm");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin phiếu: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tải danh sách chi tiết món đã gọi của phiếu hiện tại
        private void LoadChiTietPhieu()
        {
            if (_maPhieu == "")
            {
                dgvChiTietMon.DataSource = null;
                lblTongTien.Text = "Phiếu chưa có món nào";
                return;
            }

            try
            {
                DataTable dt = OrderService.LayChiTietPhieu(_maPhieu);

                decimal tongDaCheBien = 0;
                decimal tongChoCheBien = 0;

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string tt = dt.Rows[i]["TrangThaiCheBien"].ToString();
                    decimal thanhTien = Convert.ToDecimal(dt.Rows[i]["ThanhTien"]);

                    if (tt == "DA_CHE_BIEN")
                        tongDaCheBien += thanhTien;
                    else if (tt == "CHO_CHE_BIEN")
                        tongChoCheBien += thanhTien;
                }

                dgvChiTietMon.DataSource = dt;

                if (dgvChiTietMon.Columns.Contains("MaMon"))
                    dgvChiTietMon.Columns["MaMon"].Visible = false;
                if (dgvChiTietMon.Columns.Contains("TrangThaiCheBien"))
                    dgvChiTietMon.Columns["TrangThaiCheBien"].Visible = false;

                if (dgvChiTietMon.Columns.Contains("TenMon"))
                {
                    dgvChiTietMon.Columns["TenMon"].HeaderText = "Tên món";
                    dgvChiTietMon.Columns["TenMon"].FillWeight = 75;
                }
                if (dgvChiTietMon.Columns.Contains("LanGoi"))
                {
                    dgvChiTietMon.Columns["LanGoi"].HeaderText = "Lần";
                    dgvChiTietMon.Columns["LanGoi"].FillWeight = 22;
                }
                if (dgvChiTietMon.Columns.Contains("SoLuong"))
                {
                    dgvChiTietMon.Columns["SoLuong"].HeaderText = "SL";
                    dgvChiTietMon.Columns["SoLuong"].FillWeight = 22;
                }
                if (dgvChiTietMon.Columns.Contains("DonGia"))
                {
                    dgvChiTietMon.Columns["DonGia"].HeaderText = "Đơn giá";
                    dgvChiTietMon.Columns["DonGia"].FillWeight = 36;
                    dgvChiTietMon.Columns["DonGia"].DefaultCellStyle.Format = "#,##0";
                    dgvChiTietMon.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvChiTietMon.Columns.Contains("ThanhTien"))
                {
                    dgvChiTietMon.Columns["ThanhTien"].HeaderText = "Thành tiền";
                    dgvChiTietMon.Columns["ThanhTien"].FillWeight = 40;
                    dgvChiTietMon.Columns["ThanhTien"].DefaultCellStyle.Format = "#,##0";
                    dgvChiTietMon.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvChiTietMon.Columns.Contains("TrangThaiText"))
                {
                    dgvChiTietMon.Columns["TrangThaiText"].HeaderText = "Trạng thái";
                    dgvChiTietMon.Columns["TrangThaiText"].FillWeight = 52;
                }
                if (dgvChiTietMon.Columns.Contains("GhiChu"))
                {
                    dgvChiTietMon.Columns["GhiChu"].HeaderText = "Ghi chú";
                    dgvChiTietMon.Columns["GhiChu"].FillWeight = 45;
                }

                if (tongChoCheBien > 0)
                    lblTongTien.Text = "Đã chế biến: " + tongDaCheBien.ToString("#,##0") + " đ  |  Chờ chế biến: " + tongChoCheBien.ToString("#,##0") + " đ";
                else
                    lblTongTien.Text = "Tổng tiền đã chế biến: " + tongDaCheBien.ToString("#,##0") + " đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết phiếu gọi món: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bật / tắt các nút theo quyền và trạng thái phiếu
        private void CapNhatTrangThaiNut()
        {
            bool coPhieu = (_maPhieu != "");

            btnThemMon.Enabled = (_maBan != "" && AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders));
            btnXacNhanCheBien.Enabled = (coPhieu && AuthorizationService.HasPermission(Permission.ConfirmPreparation));
            btnSuaSoLuong.Enabled = (coPhieu && AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders));
            btnHuyMon.Enabled = (coPhieu && CoQuyenHuyMonDangChon());
            btnHuyPhieu.Enabled = (coPhieu && CoQuyenHuyPhieu());
            btnThanhToan.Enabled = (coPhieu && AuthorizationService.HasPermission(Permission.PayInvoices));
        }

        // Kiểm tra quyền hủy một món theo trạng thái chế biến
        private bool CoQuyenHuyMonDangChon()
        {
            if (dgvChiTietMon.CurrentRow == null)
                return false;
            string trangThai = Convert.ToString(dgvChiTietMon.CurrentRow.Cells["TrangThaiCheBien"].Value);
            if (trangThai == "CHO_CHE_BIEN")
            {
                return AuthorizationService.HasPermission(Permission.CancelUnpreparedItems);
            }
            if (trangThai == "DA_CHE_BIEN")
            {
                return AuthorizationService.HasPermission(Permission.CancelPreparedItems);
            }
            return false;
        }

        // Kiểm tra quyền hủy toàn bộ phiếu
        private bool CoQuyenHuyPhieu()
        {
            if (dgvChiTietMon.DataSource == null)
                return false;
            DataTable dt = dgvChiTietMon.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0)
                return false;
            bool coMonDaCheBien = false;
            foreach (DataRow row in dt.Rows)
            {
                string trangThai = Convert.ToString(row["TrangThaiCheBien"]);
                if (trangThai == "DA_CHE_BIEN")
                {
                    coMonDaCheBien = true;
                    break;
                }
            }
            if (coMonDaCheBien)
            {
                return AuthorizationService.HasPermission(Permission.CancelOrdersWithPreparedItems);
            }
            return AuthorizationService.HasPermission(Permission.CancelUnpreparedItems);
        }

        // Chỉ cho phép nhập số nguyên dương trong ô số lượng
        private void ChiNhapSo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == (char)Keys.Back)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void cboNhomMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangTaiNhom == true)
                return;

            LoadThucDon();
        }

        private void txtTimMon_TextChanged(object sender, EventArgs e)
        {
            if (txtTimMon.ForeColor == Color.Gray)
                return;
            LoadThucDon();
        }

        private void txtTimMon_Enter(object sender, EventArgs e)
        {
            if (txtTimMon.ForeColor == Color.Gray)
            {
                txtTimMon.Text = "";
                txtTimMon.ForeColor = Color.Black;
            }
        }

        private void txtTimMon_Leave(object sender, EventArgs e)
        {
            if (txtTimMon.Text.Trim() == "")
            {
                txtTimMon.ForeColor = Color.Gray;
                txtTimMon.Text = "Tìm mã/tên món...";
            }
        }

        // Thêm món được chọn từ thực đơn vào phiếu
        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders))
            {
                MessageBox.Show("Bạn không có quyền thêm món vào phiếu!", "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_maBan == "")
            {
                MessageBox.Show("Chưa xác định bàn đang gọi món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvThucDon.CurrentRow == null)
            {
                MessageBox.Show("Bạn hãy chọn 1 món trong thực đơn bên trái!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong;
            if (!int.TryParse(txtSoLuong.Text.Trim(), out soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            string maMon = dgvThucDon.CurrentRow.Cells["MaMon"].Value.ToString();
            string ghiChu = txtGhiChu.Text.Trim();

            try
            {
                _maPhieu = OrderService.AddOrderItem(
                    _maPhieu, _maBan, UserSession.MaNhanVien, maMon, soLuong, ghiChu);

                txtSoLuong.Text = "1";
                txtGhiChu.Text = "";

                LoadThongTinPhieu();
                LoadChiTietPhieu();
                CapNhatTrangThaiNut();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thêm được món: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Khi bấm vào 1 dòng bên bảng chi tiết thì hiện số lượng hiện tại sang ô txtSuaSL
        private void dgvChiTietMon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvChiTietMon.CurrentRow == null)
                return;

            txtSuaSL.Text = dgvChiTietMon.CurrentRow.Cells["SoLuong"].Value.ToString();
            CapNhatTrangThaiNut();
        }

        // Xác nhận chế biến 1 dòng món đang chọn
        private void btnXacNhanCheBien_Click(object sender, EventArgs e)
        {
            if (_maPhieu == "" || dgvChiTietMon.CurrentRow == null)
            {
                MessageBox.Show("Bạn hãy chọn 1 dòng món cần xác nhận chế biến!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMon = dgvChiTietMon.CurrentRow.Cells["MaMon"].Value.ToString();
            string tenMon = dgvChiTietMon.CurrentRow.Cells["TenMon"].Value.ToString();
            int lanGoi = Convert.ToInt32(dgvChiTietMon.CurrentRow.Cells["LanGoi"].Value);

            try
            {
                if (!AuthorizationService.HasPermission(Permission.ConfirmPreparation))
                {
                    MessageBox.Show("Bạn không có quyền xác nhận chế biến!");
                    return;
                }
                OrderService.ConfirmPreparation(_maPhieu, maMon, lanGoi);

                MessageBox.Show("Đã xác nhận chế biến '" + tenMon + "' (Lần " + lanGoi + ") và trừ kho nguyên liệu!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadChiTietPhieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xác nhận chế biến: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Sửa số lượng của dòng món đang chọn (chỉ khi đang Chờ chế biến)
        private void btnSuaSoLuong_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders))
            {
                MessageBox.Show("Bạn không có quyền sửa số lượng món!");
                return;
            }
            if (_maPhieu == "" || dgvChiTietMon.CurrentRow == null)
            {
                MessageBox.Show("Bạn hãy chọn 1 dòng món cần sửa số lượng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuongMoi;
            if (!int.TryParse(txtSuaSL.Text.Trim(), out soLuongMoi) || soLuongMoi <= 0)
            {
                MessageBox.Show("Số lượng mới phải là số nguyên lớn hơn 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSuaSL.Focus();
                return;
            }

            string maMon = dgvChiTietMon.CurrentRow.Cells["MaMon"].Value.ToString();
            int lanGoi = Convert.ToInt32(dgvChiTietMon.CurrentRow.Cells["LanGoi"].Value);

            try
            {
                OrderService.UpdateOrderItemQuantity(_maPhieu, maMon, lanGoi, soLuongMoi);
                LoadChiTietPhieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không sửa được số lượng: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Hủy 1 dòng món đang chọn
        private void btnHuyMon_Click(object sender, EventArgs e)
        {
            if (_maPhieu == "" || dgvChiTietMon.CurrentRow == null)
            {
                MessageBox.Show("Bạn hãy chọn 1 dòng món cần hủy!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMon = dgvChiTietMon.CurrentRow.Cells["MaMon"].Value.ToString();
            string tenMon = dgvChiTietMon.CurrentRow.Cells["TenMon"].Value.ToString();
            int lanGoi = Convert.ToInt32(dgvChiTietMon.CurrentRow.Cells["LanGoi"].Value);

            if (!CoQuyenHuyMonDangChon())
            {
                MessageBox.Show("Bạn không có quyền hủy món ở trạng thái hiện tại!", "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string lyDo = NhapLyDoHuy("Nhập lý do hủy món '" + tenMon + "' (Lần " + lanGoi + "):");
            if (lyDo == "")
                return;

            try
            {
                CancellationService.CancelOrderItem(_maPhieu, maMon, lanGoi, UserSession.MaNhanVien, lyDo);

                MessageBox.Show("Đã hủy món và lưu vào lịch sử hủy món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadChiTietPhieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể hủy món: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Hủy toàn bộ phiếu gọi món hiện tại
        private void btnHuyPhieu_Click(object sender, EventArgs e)
        {
            if (_maPhieu == "")
                return;
            if (!CoQuyenHuyPhieu())
            {
                MessageBox.Show("Bạn không có quyền hủy phiếu này vì phiếu có món đã chế biến!", "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy toàn bộ phiếu " + _maPhieu + " và trả bàn về Trống không?",
                "Xác nhận hủy phiếu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (hoi != DialogResult.Yes)
                return;

            string lyDo = NhapLyDoHuy("Nhập lý do hủy toàn bộ phiếu " + _maPhieu + ":");
            if (lyDo == "")
                return;

            try
            {
                CancellationService.CancelOrder(_maPhieu, UserSession.MaNhanVien, lyDo);

                MessageBox.Show("Đã hủy toàn bộ phiếu " + _maPhieu + " và trả bàn về Trống!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                QuayVeSoDoBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể hủy phiếu: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.PayInvoices))
            {
                MessageBox.Show("Bạn không có quyền thanh toán hóa đơn!", "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_maPhieu == "")
            {
                MessageBox.Show("Bàn chưa có phiếu gọi món để thanh toán!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra còn món chờ chế biến không và phải có ít nhất 1 món đã chế biến
            bool coMonDaCheBien = false;

            if (dgvChiTietMon.DataSource != null)
            {
                DataTable dt = (DataTable)dgvChiTietMon.DataSource;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string tt = dt.Rows[i]["TrangThaiCheBien"].ToString();
                    if (tt == "CHO_CHE_BIEN")
                    {
                        MessageBox.Show("Phiếu vẫn còn món 'Chờ chế biến'. Bạn cần xác nhận chế biến hoặc hủy món chờ trước khi thanh toán!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (tt == "DA_CHE_BIEN")
                    {
                        coMonDaCheBien = true;
                    }
                }
            }

            if (!coMonDaCheBien)
            {
                MessageBox.Show("Phiếu chưa có món nào 'Đã chế biến' để thanh toán! Vui lòng thêm món hoặc hủy toàn bộ phiếu.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FrmMain frm = this.FindForm() as FrmMain;
            if (frm != null)
            {
                frm.MoThanhToan(_maBan, _tenBan, _maPhieu);
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            QuayVeSoDoBan();
        }

        private void QuayVeSoDoBan()
        {
            FrmMain frm = this.FindForm() as FrmMain;
            if (frm != null)
                frm.QuayLaiBan();
        }

        // Hộp thoại nhỏ để nhập lý do hủy bắt buộc
        private string NhapLyDoHuy(string tieuDe)
        {
            Form hopThoai = new Form();
            hopThoai.Text = "Lý do hủy";
            hopThoai.Size = new Size(380, 170);
            hopThoai.StartPosition = FormStartPosition.CenterParent;
            hopThoai.FormBorderStyle = FormBorderStyle.FixedDialog;
            hopThoai.MaximizeBox = false;
            hopThoai.MinimizeBox = false;

            Label lbl = new Label();
            lbl.Text = tieuDe;
            lbl.Location = new Point(15, 14);
            lbl.Size = new Size(335, 32);

            TextBox txt = new TextBox();
            txt.Location = new Point(15, 50);
            txt.Size = new Size(335, 25);

            Button btnOK = new Button();
            btnOK.Text = "Xác nhận";
            btnOK.Location = new Point(185, 88);
            btnOK.Size = new Size(80, 30);
            btnOK.DialogResult = DialogResult.OK;

            Button btnHuy = new Button();
            btnHuy.Text = "Đóng";
            btnHuy.Location = new Point(270, 88);
            btnHuy.Size = new Size(80, 30);
            btnHuy.DialogResult = DialogResult.Cancel;

            hopThoai.Controls.Add(lbl);
            hopThoai.Controls.Add(txt);
            hopThoai.Controls.Add(btnOK);
            hopThoai.Controls.Add(btnHuy);
            hopThoai.AcceptButton = btnOK;
            hopThoai.CancelButton = btnHuy;

            if (hopThoai.ShowDialog(this) == DialogResult.OK)
            {
                string lyDo = txt.Text.Trim();
                if (lyDo == "")
                {
                    MessageBox.Show("Bạn phải nhập lý do hủy!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return "";
                }
                return lyDo;
            }

            return "";
        }
    }
}
