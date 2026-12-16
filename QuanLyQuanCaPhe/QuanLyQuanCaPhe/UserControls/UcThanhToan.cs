using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;
using QuanLyQuanCaPhe.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class UcThanhToan : UserControl
    {
        private string _maBan = "";
        private string _tenBan = "";
        private string _maPhieu = "";
        private string _maHoaDon = "";
        private decimal _tongTienThanhToan = 0;
        private bool _coMonChoCheBien = false;
        private bool _daThanhToan = false;
        private bool _daKhoiTao = false;
        private bool _dangTaiBan = false;

        public UcThanhToan()
        {
            InitializeComponent();
        }

        private void UcThanhToan_Load(object sender, EventArgs e)
        {
            if (this.DesignMode == true)
                return;

            KhoiTaoGiaoDien();
            LoadDanhSachBanDangMo();
            LoadDanhSachHoaDon();
        }

        // Khởi tạo bảng và các ComboBox lọc (chỉ chạy 1 lần)
        private void KhoiTaoGiaoDien()
        {
            if (_daKhoiTao == true)
                return;

            CauHinhBang(dgvChiTietMon);
            CauHinhBang(dvgHoaDon);
            CauHinhBang(dvgChiTietHoaDon);

            // Nạp ComboBox lọc phương thức ở tab Tra cứu hóa đơn
            DataTable dtPT = new DataTable();
            dtPT.Columns.Add("Ma", typeof(string));
            dtPT.Columns.Add("Ten", typeof(string));
            dtPT.Rows.Add("", "Tất cả");
            dtPT.Rows.Add("TIEN_MAT", "Tiền mặt");
            dtPT.Rows.Add("CHUYEN_KHOAN", "Chuyển khoản");
            dtPT.Rows.Add("THE", "Thẻ");

            cboPhuongThucHD.DataSource = dtPT;
            cboPhuongThucHD.DisplayMember = "Ten";
            cboPhuongThucHD.ValueMember = "Ma";
            cboPhuongThucHD.SelectedIndex = 0;

            // Nạp ComboBox lọc trạng thái hóa đơn
            DataTable dtTT = new DataTable();
            dtTT.Columns.Add("Ma", typeof(string));
            dtTT.Columns.Add("Ten", typeof(string));
            dtTT.Rows.Add("", "Tất cả");
            dtTT.Rows.Add("DA_THANH_TOAN", "Đã thanh toán");
            dtTT.Rows.Add("CHUA_THANH_TOAN", "Chưa thanh toán");
            dtTT.Rows.Add("DA_HUY", "Đã hủy");

            cboTrangThaiHD.DataSource = dtTT;
            cboTrangThaiHD.DisplayMember = "Ten";
            cboTrangThaiHD.ValueMember = "Ma";
            cboTrangThaiHD.SelectedIndex = 0;

            dtbTuNgay.Value = DateTime.Today.AddDays(-90);
            dtbDenNgay.Value = DateTime.Today;

            _daKhoiTao = true;
        }

        // Cấu hình chung cho DataGridView (giống UcBan và UcPhieuGoiMon)
        private void CauHinhBang(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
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

        // Hàm được FrmMain gọi khi bấm Thanh toán từ UcBan hoặc UcPhieuGoiMon
        public void TaiHoaDonTheoPhieu(string maBan, string tenBan, string maPhieu)
        {
            KhoiTaoGiaoDien();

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

            _maHoaDon = "";
            _tongTienThanhToan = 0;
            _coMonChoCheBien = false;
            _daThanhToan = false;

            rdoTienMat.Checked = true;

            tabThanhToan.SelectedTab = tabLapThanhToan;

            LoadDanhSachBanDangMo();
            LoadThongTinPhieu();
            LoadChiTietThanhToan();
            CapNhatTrangThaiNut();
            LoadDanhSachHoaDon();
        }

        // Đổ danh sách bàn đang có phiếu mở vào ComboBox chọn nhanh
        private void LoadDanhSachBanDangMo()
        {
            try
            {
                _dangTaiBan = true;
                DataTable dt = InvoiceService.LayDanhSachPhieuDangMo();
                cboBanPhieu.DataSource = dt;
                cboBanPhieu.DisplayMember = "HienThi";
                cboBanPhieu.ValueMember = "MaPhieu";

                if (_maPhieu != "")
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (dt.Rows[i]["MaPhieu"].ToString() == _maPhieu)
                        {
                            cboBanPhieu.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách bàn đang mở: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangTaiBan = false;
            }
        }

        private void cboBanPhieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangTaiBan == true || cboBanPhieu.SelectedItem == null)
                return;

            DataRowView drv = cboBanPhieu.SelectedItem as DataRowView;
            if (drv == null)
                return;

            _maBan = drv["MaBan"].ToString();
            _tenBan = drv["TenBan"].ToString();
            _maPhieu = drv["MaPhieu"].ToString();
            _maHoaDon = "";
            _daThanhToan = false;

            LoadThongTinPhieu();
            LoadChiTietThanhToan();
            CapNhatTrangThaiNut();
        }

        private void LoadThongTinPhieu()
        {
            // Hiển thị phiên ca đang mở và tên thu ngân
            ShiftInfo ca = ShiftService.GetCurrentShift();
            if (ca == null)
            {
                lblPhienCa.Text = "Chưa mở ca làm việc!";
                lblPhienCa.ForeColor = Color.Firebrick;
            }
            else
            {
                lblPhienCa.Text = ca.MaPhienCa + " (" + ca.TenCa + ")";
                lblPhienCa.ForeColor = Color.FromArgb(46, 125, 50);
            }

            lblThuNgan.Text = UserSession.TenNhanVien;

            if (_maPhieu == "")
            {
                lblMaHoaDon.Text = "—";
                lblBan.Text = "—";
                lblThoiGianLap.Text = "—";
                lblTrangThai.Text = "Chưa chọn phiếu";
                lblTrangThai.ForeColor = Color.DimGray;
                return;
            }

            try
            {
                DataRow row = InvoiceService.LayThongTinThanhToan(_maPhieu);
                if (row == null)
                {
                    lblMaHoaDon.Text = "—";
                    lblBan.Text = _tenBan + " - " + _maPhieu;
                    lblThoiGianLap.Text = "—";
                    lblTrangThai.Text = "Không tìm thấy phiếu";
                    lblTrangThai.ForeColor = Color.Firebrick;
                    return;
                }

                _maBan = row["MaBan"].ToString();
                _tenBan = row["TenBan"].ToString();

                lblBan.Text = _tenBan + " (" + _maPhieu + ")";
                lblThoiGianLap.Text = Convert.ToDateTime(row["ThoiGianLap"]).ToString("dd/MM/yyyy HH:mm");

                string ttPhieu = row["TrangThaiPhieu"].ToString();
                if (row["MaHoaDon"] != DBNull.Value)
                    _maHoaDon = row["MaHoaDon"].ToString();

                if (_maHoaDon != "")
                    lblMaHoaDon.Text = _maHoaDon;
                else
                    lblMaHoaDon.Text = "(Tạo khi thanh toán)";

                if (ttPhieu == "DA_THANH_TOAN")
                {
                    _daThanhToan = true;
                    lblTrangThai.Text = "Đã thanh toán";
                    lblTrangThai.ForeColor = Color.FromArgb(46, 125, 50);
                }
                else if (ttPhieu == "DA_HUY")
                {
                    lblTrangThai.Text = "Đã hủy";
                    lblTrangThai.ForeColor = Color.Firebrick;
                }
                else
                {
                    lblTrangThai.Text = "Chờ thanh toán";
                    lblTrangThai.ForeColor = Color.DarkOrange;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin hóa đơn: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChiTietThanhToan()
        {
            _tongTienThanhToan = 0;
            _coMonChoCheBien = false;

            if (_maPhieu == "")
            {
                dgvChiTietMon.DataSource = null;
                lblTongTien.Text = "TỔNG TIỀN: 0 đ";
                return;
            }

            try
            {
                DataTable dt = InvoiceService.LayChiTietThanhToan(_maPhieu);

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string tt = dt.Rows[i]["TrangThaiCheBien"].ToString();
                    decimal thanhTien = Convert.ToDecimal(dt.Rows[i]["ThanhTien"]);

                    if (tt == "DA_CHE_BIEN")
                        _tongTienThanhToan += thanhTien;
                    else if (tt == "CHO_CHE_BIEN")
                        _coMonChoCheBien = true;
                }

                dgvChiTietMon.DataSource = dt;

                if (dgvChiTietMon.Columns.Contains("MaMon"))
                    dgvChiTietMon.Columns["MaMon"].Visible = false;
                if (dgvChiTietMon.Columns.Contains("TrangThaiCheBien"))
                    dgvChiTietMon.Columns["TrangThaiCheBien"].Visible = false;

                if (dgvChiTietMon.Columns.Contains("TenMon"))
                {
                    dgvChiTietMon.Columns["TenMon"].HeaderText = "Tên món";
                    dgvChiTietMon.Columns["TenMon"].FillWeight = 82;
                }
                if (dgvChiTietMon.Columns.Contains("LanGoi"))
                {
                    dgvChiTietMon.Columns["LanGoi"].HeaderText = "Lần";
                    dgvChiTietMon.Columns["LanGoi"].FillWeight = 24;
                }
                if (dgvChiTietMon.Columns.Contains("SoLuong"))
                {
                    dgvChiTietMon.Columns["SoLuong"].HeaderText = "SL";
                    dgvChiTietMon.Columns["SoLuong"].FillWeight = 24;
                }
                if (dgvChiTietMon.Columns.Contains("DonGia"))
                {
                    dgvChiTietMon.Columns["DonGia"].HeaderText = "Đơn giá";
                    dgvChiTietMon.Columns["DonGia"].FillWeight = 38;
                    dgvChiTietMon.Columns["DonGia"].DefaultCellStyle.Format = "#,##0";
                    dgvChiTietMon.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvChiTietMon.Columns.Contains("ThanhTien"))
                {
                    dgvChiTietMon.Columns["ThanhTien"].HeaderText = "Thành tiền";
                    dgvChiTietMon.Columns["ThanhTien"].FillWeight = 42;
                    dgvChiTietMon.Columns["ThanhTien"].DefaultCellStyle.Format = "#,##0";
                    dgvChiTietMon.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvChiTietMon.Columns.Contains("TrangThaiText"))
                {
                    dgvChiTietMon.Columns["TrangThaiText"].HeaderText = "Trạng thái";
                    dgvChiTietMon.Columns["TrangThaiText"].FillWeight = 50;
                }

                lblTongTien.Text = "TỔNG TIỀN: " + _tongTienThanhToan.ToString("#,##0") + " đ";

                if (_coMonChoCheBien == true && _daThanhToan == false)
                {
                    lblTrangThai.Text = "Còn món chờ chế biến";
                    lblTrangThai.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết món thanh toán: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatTrangThaiNut()
        {
            bool coQuyenThanhToan = AuthorizationService.HasPermission(Permission.PayInvoices);

            if (_maPhieu != "" && _daThanhToan == false && _coMonChoCheBien == false && _tongTienThanhToan > 0 && coQuyenThanhToan == true)
                btnXacNhanThanhToan.Enabled = true;
            else
                btnXacNhanThanhToan.Enabled = false;

            if (_maPhieu != "" && (_daThanhToan == true || _tongTienThanhToan > 0))
                btnInHoaDon.Enabled = true;
            else
                btnInHoaDon.Enabled = false;

            btnMoLaiPhieu.Enabled = (_maPhieu != "" && _daThanhToan == false);

            rdoTienMat.Enabled = (_daThanhToan == false);
            rdoChuyenKhoan.Enabled = (_daThanhToan == false);
            rdoThe.Enabled = (_daThanhToan == false);
        }

        private string LayMaPhuongThucDangChon()
        {
            if (rdoChuyenKhoan.Checked == true)
                return "CHUYEN_KHOAN";
            if (rdoThe.Checked == true)
                return "THE";
            return "TIEN_MAT";
        }

        private string LayTenPhuongThucDangChon()
        {
            if (rdoChuyenKhoan.Checked == true)
                return "Chuyển khoản";
            if (rdoThe.Checked == true)
                return "Thẻ";
            return "Tiền mặt";
        }

        private void btnMoLaiPhieu_Click(object sender, EventArgs e)
        {
            if (_maPhieu == "")
                return;

            FrmMain frm = this.FindForm() as FrmMain;
            if (frm != null)
                frm.MoPhieuGoiMon(_maBan, _tenBan, _maPhieu);
        }

        private void btnXacNhanThanhToan_Click(object sender, EventArgs e)
        {
            if (_maPhieu == "")
            {
                MessageBox.Show("Chưa chọn phiếu gọi món để thanh toán!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_coMonChoCheBien == true)
            {
                MessageBox.Show("Phiếu vẫn còn món 'Chờ chế biến'. Hãy bấm 'Mở lại phiếu gọi món' để xác nhận chế biến hoặc hủy món trước!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string phuongThuc = LayMaPhuongThucDangChon();
            string tenPhuongThuc = LayTenPhuongThucDangChon();

            DialogResult hoi = MessageBox.Show(
                "Xác nhận thanh toán phiếu " + _maPhieu + " (" + _tenBan + ") với tổng tiền "
                + _tongTienThanhToan.ToString("#,##0") + " đ bằng " + tenPhuongThuc + "?",
                "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (hoi != DialogResult.Yes)
                return;

            try
            {
                string maHoaDon = InvoiceService.XacNhanThanhToan(_maPhieu, phuongThuc, UserSession.MaNhanVien);

                _maHoaDon = maHoaDon;
                _daThanhToan = true;
                lblMaHoaDon.Text = maHoaDon;
                lblTrangThai.Text = "Đã thanh toán";
                lblTrangThai.ForeColor = Color.FromArgb(46, 125, 50);

                CapNhatTrangThaiNut();
                LoadDanhSachBanDangMo();
                LoadDanhSachHoaDon();

                MessageBox.Show("Thanh toán thành công! Mã hóa đơn: " + maHoaDon + ".\nBàn đã được chuyển về Trống.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thanh toán: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Xem trước / In hóa đơn bằng PrintDocument và PrintPreviewDialog
        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            if (_maPhieu == "" || dgvChiTietMon.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu hóa đơn để in!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument doc = new PrintDocument();
            doc.PrintPage += Doc_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = doc;
            preview.Width = 700;
            preview.Height = 600;
            preview.ShowDialog();
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTieuDe = new Font("Segoe UI", 16F, FontStyle.Bold);
            Font fontDam = new Font("Segoe UI", 10F, FontStyle.Bold);
            Font fontThuong = new Font("Segoe UI", 10F, FontStyle.Regular);
            Brush co = Brushes.Black;

            int x = 60;
            int y = 50;

            g.DrawString("AURA COFFEE", fontTieuDe, co, x + 150, y);
            y += 32;

            if (_daThanhToan == true)
                g.DrawString("HÓA ĐƠN THANH TOÁN", fontDam, co, x + 145, y);
            else
                g.DrawString("PHIẾU TẠM TÍNH", fontDam, co, x + 165, y);
            y += 30;

            if (_maHoaDon != "")
            {
                g.DrawString("Mã hóa đơn: " + _maHoaDon, fontThuong, co, x, y);
                y += 22;
            }

            g.DrawString("Mã phiếu: " + _maPhieu + "    -    Bàn: " + _tenBan, fontThuong, co, x, y);
            y += 22;
            g.DrawString("Thu ngân: " + UserSession.TenNhanVien, fontThuong, co, x, y);
            y += 22;
            g.DrawString("Thời gian in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fontThuong, co, x, y);
            y += 22;
            g.DrawString("Phương thức: " + LayTenPhuongThucDangChon(), fontThuong, co, x, y);
            y += 26;

            g.DrawLine(Pens.Black, x, y, x + 500, y);
            y += 8;

            g.DrawString("Tên món", fontDam, co, x, y);
            g.DrawString("SL", fontDam, co, x + 280, y);
            g.DrawString("Đơn giá", fontDam, co, x + 335, y);
            g.DrawString("Thành tiền", fontDam, co, x + 425, y);
            y += 24;

            g.DrawLine(Pens.Black, x, y, x + 500, y);
            y += 8;

            DataTable dt = dgvChiTietMon.DataSource as DataTable;
            if (dt != null)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["TrangThaiCheBien"].ToString() != "DA_CHE_BIEN")
                        continue;

                    string tenMon = dt.Rows[i]["TenMon"].ToString();
                    int sl = Convert.ToInt32(dt.Rows[i]["SoLuong"]);
                    decimal donGia = Convert.ToDecimal(dt.Rows[i]["DonGia"]);
                    decimal thanhTien = Convert.ToDecimal(dt.Rows[i]["ThanhTien"]);

                    g.DrawString(tenMon, fontThuong, co, x, y);
                    g.DrawString(sl.ToString(), fontThuong, co, x + 285, y);
                    g.DrawString(donGia.ToString("#,##0"), fontThuong, co, x + 335, y);
                    g.DrawString(thanhTien.ToString("#,##0"), fontThuong, co, x + 425, y);
                    y += 22;
                }
            }

            y += 6;
            g.DrawLine(Pens.Black, x, y, x + 500, y);
            y += 12;

            g.DrawString("TỔNG CỘNG: " + _tongTienThanhToan.ToString("#,##0") + " đ", fontDam, co, x + 260, y);
            y += 36;
            g.DrawString("Cảm ơn quý khách và hẹn gặp lại!", fontThuong, co, x + 130, y);
        }

        // Tải danh sách hóa đơn ở tab Tra cứu hóa đơn
        private void LoadDanhSachHoaDon()
        {
            if (AuthorizationService.HasPermission(Permission.LookupInvoices) == false)
            {
                dvgHoaDon.DataSource = null;
                dvgChiTietHoaDon.DataSource = null;
                return;
            }

            if (dtbTuNgay.Value.Date > dtbDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maHD = txtMaHoaDonTim.Text.Trim();
                string phuongThuc = "";
                if (cboPhuongThucHD.SelectedValue != null && !(cboPhuongThucHD.SelectedValue is DataRowView))
                    phuongThuc = cboPhuongThucHD.SelectedValue.ToString();

                string trangThai = "";
                if (cboTrangThaiHD.SelectedValue != null && !(cboTrangThaiHD.SelectedValue is DataRowView))
                    trangThai = cboTrangThaiHD.SelectedValue.ToString();

                DataTable dt = InvoiceService.TimKiemHoaDon(
                    maHD, dtbTuNgay.Value, dtbDenNgay.Value, phuongThuc, trangThai);

                dvgHoaDon.DataSource = dt;

                if (dvgHoaDon.Columns.Contains("MaHoaDon"))
                    dvgHoaDon.Columns["MaHoaDon"].HeaderText = "Mã HD";
                if (dvgHoaDon.Columns.Contains("MaPhieu"))
                    dvgHoaDon.Columns["MaPhieu"].HeaderText = "Mã phiếu";
                if (dvgHoaDon.Columns.Contains("TenBan"))
                    dvgHoaDon.Columns["TenBan"].HeaderText = "Bàn";
                if (dvgHoaDon.Columns.Contains("ThoiGianLap"))
                    dvgHoaDon.Columns["ThoiGianLap"].Visible = false;
                if (dvgHoaDon.Columns.Contains("ThoiGianThanhToan"))
                {
                    dvgHoaDon.Columns["ThoiGianThanhToan"].HeaderText = "Giờ thanh toán";
                    dvgHoaDon.Columns["ThoiGianThanhToan"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dvgHoaDon.Columns.Contains("TongTien"))
                {
                    dvgHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
                    dvgHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "#,##0";
                    dvgHoaDon.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dvgHoaDon.Columns.Contains("PhuongThucText"))
                    dvgHoaDon.Columns["PhuongThucText"].HeaderText = "Phương thức";
                if (dvgHoaDon.Columns.Contains("TrangThaiText"))
                    dvgHoaDon.Columns["TrangThaiText"].HeaderText = "Trạng thái";
                if (dvgHoaDon.Columns.Contains("ThuNgan"))
                    dvgHoaDon.Columns["ThuNgan"].Visible = false;

                if (dt.Rows.Count > 0)
                    HienThiChiTietHoaDon(dt.Rows[0]["MaPhieu"].ToString());
                else
                    dvgChiTietHoaDon.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm hóa đơn: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiChiTietHoaDon(string maPhieu)
        {
            try
            {
                DataTable dt = InvoiceService.LayChiTietHoaDon(maPhieu);
                dvgChiTietHoaDon.DataSource = dt;

                if (dvgChiTietHoaDon.Columns.Contains("TenMon"))
                {
                    dvgChiTietHoaDon.Columns["TenMon"].HeaderText = "Tên món";
                    dvgChiTietHoaDon.Columns["TenMon"].FillWeight = 80;
                }
                if (dvgChiTietHoaDon.Columns.Contains("LanGoi"))
                {
                    dvgChiTietHoaDon.Columns["LanGoi"].HeaderText = "Lần";
                    dvgChiTietHoaDon.Columns["LanGoi"].FillWeight = 25;
                }
                if (dvgChiTietHoaDon.Columns.Contains("SoLuong"))
                {
                    dvgChiTietHoaDon.Columns["SoLuong"].HeaderText = "SL";
                    dvgChiTietHoaDon.Columns["SoLuong"].FillWeight = 25;
                }
                if (dvgChiTietHoaDon.Columns.Contains("DonGia"))
                {
                    dvgChiTietHoaDon.Columns["DonGia"].HeaderText = "Đơn giá";
                    dvgChiTietHoaDon.Columns["DonGia"].FillWeight = 40;
                    dvgChiTietHoaDon.Columns["DonGia"].DefaultCellStyle.Format = "#,##0";
                    dvgChiTietHoaDon.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dvgChiTietHoaDon.Columns.Contains("ThanhTien"))
                {
                    dvgChiTietHoaDon.Columns["ThanhTien"].HeaderText = "Thành tiền";
                    dvgChiTietHoaDon.Columns["ThanhTien"].FillWeight = 44;
                    dvgChiTietHoaDon.Columns["ThanhTien"].DefaultCellStyle.Format = "#,##0";
                    dvgChiTietHoaDon.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dvgChiTietHoaDon.Columns.Contains("TrangThaiText"))
                {
                    dvgChiTietHoaDon.Columns["TrangThaiText"].HeaderText = "Trạng thái";
                    dvgChiTietHoaDon.Columns["TrangThaiText"].FillWeight = 50;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiemHD_Click(object sender, EventArgs e)
        {
            LoadDanhSachHoaDon();
        }

        private void btnLamMoiHD_Click(object sender, EventArgs e)
        {
            txtMaHoaDonTim.Text = "";
            if (cboPhuongThucHD.Items.Count > 0)
                cboPhuongThucHD.SelectedIndex = 0;
            if (cboTrangThaiHD.Items.Count > 0)
                cboTrangThaiHD.SelectedIndex = 0;
            dtbTuNgay.Value = DateTime.Today.AddDays(-90);
            dtbDenNgay.Value = DateTime.Today;

            LoadDanhSachHoaDon();
        }

        private void dvgHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dvgHoaDon.CurrentRow == null)
                return;

            object maPhieuObj = dvgHoaDon.CurrentRow.Cells["MaPhieu"].Value;
            if (maPhieuObj != null)
                HienThiChiTietHoaDon(maPhieuObj.ToString());
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            FrmMain frm = this.FindForm() as FrmMain;
            if (frm != null)
                frm.QuayLaiBan();
        }
    }
}
