using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyQuanCaPhe.Functions;
using ClosedXML.Excel;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class UcThongKeBaoCao : UserControl
    {
        private ThongKeBaoCaoService thongKeService;

        
        public UcThongKeBaoCao()
        {
            InitializeComponent();
            UiTheme.ApplyButtonTheme(this);
            thongKeService = new ThongKeBaoCaoService();
            this.Load += UcThongKeBaoCao_Load;
        }

        private void UcThongKeBaoCao_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            try
            {
                PhanQuyenTabVaNapDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi tạo màn hình thống kê: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PhanQuyenTabVaNapDuLieu()
        {
            bool coQuyenDoanhThu = AuthorizationService.HasAnyPermission(
                Permission.ViewWholeRestaurantRevenue,
                Permission.ViewRevenueByCashierAndShift);
            bool coQuyenMonBanChay = AuthorizationService.HasPermission(Permission.ViewBestSellingItems);
            bool coQuyenHoaDon = AuthorizationService.HasPermission(Permission.LookupInvoices);
            bool coQuyenNguyenLieu = AuthorizationService.HasPermission(Permission.ViewIngredientReports);

            if (coQuyenDoanhThu)
            {
                NapBoLocDoanhThu();
                CauHinhBang(DataGridViewDoanhthucangay);
            }
            else
            {
                tabThongKeBaoCao.TabPages.Remove(tpDoanhThu);
            }

            if (coQuyenMonBanChay)
            {
                NapBoLocMonBanChay();
                CauHinhBang(DataGridViewMonbanchay);
            }
            else
            {
                tabThongKeBaoCao.TabPages.Remove(tpMonBanChay);
            }

            if (coQuyenHoaDon)
            {
                NapBoLocHoaDon();
                CauHinhBang(DataGridViewHoaDonTT);
            }
            else
            {
                tabThongKeBaoCao.TabPages.Remove(tpHoaDonTrangThai);
            }

            if (coQuyenNguyenLieu)
            {
                NapBoLocNguyenLieu();
                CauHinhBang(DataGridViewNLSaphet);
            }
            else
            {
                tabThongKeBaoCao.TabPages.Remove(tpNguyenLieuSapHet);
            }
        }

        private void CauHinhBang(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 39, 35);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void GanGiaTriThuNganMacDinh(ComboBox cbo, DataTable dtThuNgan, string maNhanVien)
        {
            if (string.IsNullOrEmpty(maNhanVien))
                return;

            for (int i = 0; i < dtThuNgan.Rows.Count; i++)
            {
                if (dtThuNgan.Rows[i]["MaNhanVien"].ToString() == maNhanVien)
                {
                    cbo.SelectedValue = maNhanVien;
                    return;
                }
            }
        }

        // 1. TAB DOANH THU CA / NGÀY
        private void NapBoLocDoanhThu()
        {
            DateTime ngayDauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTuNgayDT.Value = ngayDauThang;
            dtpDenNgayDT.Value = DateTime.Today;

            DataTable dtCa = thongKeService.LayDanhSachCa();
            DataRow rowCa = dtCa.NewRow();
            rowCa["MaCa"] = "";
            rowCa["TenCa"] = "Tất cả ca";
            dtCa.Rows.InsertAt(rowCa, 0);

            cboCaLamViecDT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCaLamViecDT.DataSource = dtCa;
            cboCaLamViecDT.DisplayMember = "TenCa";
            cboCaLamViecDT.ValueMember = "MaCa";
            cboCaLamViecDT.SelectedIndex = 0;

            DataTable dtThuNgan = thongKeService.LayDanhSachThuNgan();
            DataRow rowThuNgan = dtThuNgan.NewRow();
            rowThuNgan["MaNhanVien"] = "";
            rowThuNgan["HoTen"] = "Tất cả thu ngân";
            dtThuNgan.Rows.InsertAt(rowThuNgan, 0);

            cboThuNganDT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThuNganDT.DataSource = dtThuNgan;
            cboThuNganDT.DisplayMember = "HoTen";
            cboThuNganDT.ValueMember = "MaNhanVien";
            cboThuNganDT.SelectedIndex = 0;

            if (!AuthorizationService.HasPermission(Permission.ViewWholeRestaurantRevenue))
            {
                GanGiaTriThuNganMacDinh(cboThuNganDT, dtThuNgan, UserSession.MaNhanVien);
                cboThuNganDT.Enabled = false;
            }

            lblGiaTriTongDT.Text = "0 đ";
            lblGiaTriSoHDTT.Text = "0";
            lblGiaTriDTB.Text = "0 đ";
        }

        private void btnThongKeDT_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasAnyPermission(Permission.ViewWholeRestaurantRevenue, Permission.ViewRevenueByCashierAndShift))
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo doanh thu!");
                return;
            }
            try
            {
                DateTime tuNgay = dtpTuNgayDT.Value.Date;
                DateTime denNgay = dtpDenNgayDT.Value.Date;

                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maCa = "";
                if (cboCaLamViecDT.SelectedValue != null)
                    maCa = cboCaLamViecDT.SelectedValue.ToString();

                string maThuNgan = "";
                if (cboThuNganDT.SelectedValue != null)
                    maThuNgan = cboThuNganDT.SelectedValue.ToString();

                // Thu ngân chỉ được xem doanh thu của chính mình
                if (!AuthorizationService.HasPermission(Permission.ViewWholeRestaurantRevenue))
                {
                    if (string.IsNullOrWhiteSpace(UserSession.MaNhanVien))
                    {
                        MessageBox.Show("Không xác định được nhân viên đang đăng nhập!");
                        return;
                    }
                    maThuNgan = UserSession.MaNhanVien;
                }

                DataTable dt = thongKeService.LayDoanhThuTheoNgay(tuNgay, denNgay, maCa, maThuNgan);
                DataGridViewDoanhthucangay.DataSource = dt;

                DataGridViewDoanhthucangay.Columns["Ngay"].HeaderText = "Ngày";
                DataGridViewDoanhthucangay.Columns["TenCa"].HeaderText = "Ca làm việc";
                DataGridViewDoanhthucangay.Columns["ThuNgan"].HeaderText = "Thu ngân";
                DataGridViewDoanhthucangay.Columns["SoHoaDon"].HeaderText = "Số hóa đơn";
                DataGridViewDoanhthucangay.Columns["TongDoanhThu"].HeaderText = "Tổng doanh thu";
                DataGridViewDoanhthucangay.Columns["DoanhThuTrungBinh"].HeaderText = "Doanh thu trung bình";

                DataGridViewDoanhthucangay.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
                DataGridViewDoanhthucangay.Columns["SoHoaDon"].DefaultCellStyle.Format = "N0";
                DataGridViewDoanhthucangay.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0";
                DataGridViewDoanhthucangay.Columns["DoanhThuTrungBinh"].DefaultCellStyle.Format = "N0";

                decimal tongDoanhThu = 0;
                int tongSoHoaDon = 0;
                SortedDictionary<DateTime, decimal> doanhThuTheoNgay = new SortedDictionary<DateTime, decimal>();

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow row = dt.Rows[i];
                    DateTime ngay = Convert.ToDateTime(row["Ngay"]);
                    decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                    int soHoaDon = Convert.ToInt32(row["SoHoaDon"]);

                    tongDoanhThu += doanhThu;
                    tongSoHoaDon += soHoaDon;

                    if (doanhThuTheoNgay.ContainsKey(ngay))
                        doanhThuTheoNgay[ngay] += doanhThu;
                    else
                        doanhThuTheoNgay.Add(ngay, doanhThu);
                }

                decimal doanhThuTrungBinh = 0;
                if (tongSoHoaDon > 0)
                    doanhThuTrungBinh = tongDoanhThu / tongSoHoaDon;

                lblGiaTriTongDT.Text = tongDoanhThu.ToString("N0") + " đ";
                lblGiaTriSoHDTT.Text = tongSoHoaDon.ToString("N0");
                lblGiaTriDTB.Text = doanhThuTrungBinh.ToString("N0") + " đ";

                chartDoanhThu.Series.Clear();
                chartDoanhThu.Titles.Clear();

                ChartArea khuVuc = chartDoanhThu.ChartAreas[0];
                khuVuc.BackColor = Color.White;
                khuVuc.AxisX.Title = "Ngày";
                khuVuc.AxisX.TitleFont = new Font("Segoe UI", 9, FontStyle.Bold);
                khuVuc.AxisX.MajorGrid.Enabled = false;
                khuVuc.AxisX.IsLabelAutoFit = false;
                khuVuc.AxisX.LabelStyle.Angle = -45;
                khuVuc.AxisX.LabelStyle.Font = new Font("Segoe UI", 8);
                khuVuc.AxisX.Interval = Math.Max(1, (int)Math.Ceiling(doanhThuTheoNgay.Count / 10.0));

                khuVuc.AxisY.Title = "Doanh thu (VNĐ)";
                khuVuc.AxisY.TitleFont = new Font("Segoe UI", 9, FontStyle.Bold);
                khuVuc.AxisY.Minimum = 0;
                khuVuc.AxisY.LabelStyle.Format = "N0";
                khuVuc.AxisY.LabelStyle.Font = new Font("Segoe UI", 8);
                khuVuc.AxisY.MajorGrid.LineColor = Color.Gainsboro;
                khuVuc.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;

                if (chartDoanhThu.Legends.Count > 0)
                    chartDoanhThu.Legends[0].Enabled = false;

                Series series = chartDoanhThu.Series.Add("Doanh thu");
                series.ChartType = SeriesChartType.Column;
                series.ChartArea = khuVuc.Name;
                series.Color = Color.FromArgb(99, 58, 36);
                series.IsValueShownAsLabel = false;
                series.ToolTip = "#VALX: #VAL{N0} đ";
                series["PointWidth"] = "0.65";

                foreach (KeyValuePair<DateTime, decimal> item in doanhThuTheoNgay)
                {
                    series.Points.AddXY(item.Key.ToString("dd/MM"), item.Value);
                }

                Title tieuDe = chartDoanhThu.Titles.Add("DOANH THU THEO NGÀY");
                tieuDe.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                tieuDe.Alignment = ContentAlignment.MiddleCenter;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền truy cập",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê doanh thu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDatLaiDT_Click(object sender, EventArgs e)
        {
            DateTime dauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTuNgayDT.Value = dauThang;
            dtpDenNgayDT.Value = DateTime.Today;

            if (cboCaLamViecDT.Items.Count > 0)
                cboCaLamViecDT.SelectedIndex = 0;

            if (cboThuNganDT.Enabled && cboThuNganDT.Items.Count > 0)
                cboThuNganDT.SelectedIndex = 0;
            else if (cboThuNganDT.DataSource is DataTable)
                GanGiaTriThuNganMacDinh(cboThuNganDT, (DataTable)cboThuNganDT.DataSource, UserSession.MaNhanVien);

            DataGridViewDoanhthucangay.DataSource = null;

            lblGiaTriTongDT.Text = "0 đ";
            lblGiaTriSoHDTT.Text = "0";
            lblGiaTriDTB.Text = "0 đ";

            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();
        }

        // 2. TAB MÓN BÁN CHẠY

        private void NapBoLocMonBanChay()
        {
            DateTime ngayDauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTuNgayMBC.Value = ngayDauThang;
            dtpDenNgayMBC.Value = DateTime.Today;

            DataTable dtNhom = thongKeService.LayDanhSachNhomMon();
            DataRow rowNhom = dtNhom.NewRow();
            rowNhom["MaNhom"] = "";
            rowNhom["TenNhom"] = "Tất cả nhóm";
            dtNhom.Rows.InsertAt(rowNhom, 0);

            cboNhomMonMBC.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhomMonMBC.DataSource = dtNhom;
            cboNhomMonMBC.DisplayMember = "TenNhom";
            cboNhomMonMBC.ValueMember = "MaNhom";
            cboNhomMonMBC.SelectedIndex = 0;

            cboTopMBC.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTopMBC.Items.Clear();
            cboTopMBC.Items.Add("5");
            cboTopMBC.Items.Add("10");
            cboTopMBC.Items.Add("20");
            cboTopMBC.SelectedIndex = 0;

            lblTongLuongBan.Text = "0";
            lblSoLoaiMonBan.Text = "0";
            lblMonBanChayNhat.Text = "Chưa có dữ liệu";
        }

        private void btnThongKeMBC_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ViewBestSellingItems))
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo món bán chạy!");
                return;
            }
            try
            {
                DateTime tuNgay = dtpTuNgayMBC.Value.Date;
                DateTime denNgay = dtpDenNgayMBC.Value.Date;

                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNhom = "";
                if (cboNhomMonMBC.SelectedValue != null)
                    maNhom = cboNhomMonMBC.SelectedValue.ToString();

                int topN = Convert.ToInt32(cboTopMBC.SelectedItem);

                DataTable dt = thongKeService.LayMonBanChay(tuNgay, denNgay, maNhom, topN);
                DataGridViewMonbanchay.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    lblTongLuongBan.Text = "0";
                    lblSoLoaiMonBan.Text = "0";
                    lblMonBanChayNhat.Text = "Chưa có dữ liệu";
                    chartTopMonBanChay.Series.Clear();
                    chartTopMonBanChay.Titles.Clear();
                    return;
                }

                DataGridViewMonbanchay.Columns["MaMon"].HeaderText = "Mã đồ uống";
                DataGridViewMonbanchay.Columns["TenMon"].HeaderText = "Tên đồ uống";
                DataGridViewMonbanchay.Columns["TenNhom"].HeaderText = "Nhóm món";
                DataGridViewMonbanchay.Columns["TongSoLuongBan"].HeaderText = "Số lượng bán";
                DataGridViewMonbanchay.Columns["SoHoaDon"].HeaderText = "Số hóa đơn";
                DataGridViewMonbanchay.Columns["TongDoanhThu"].HeaderText = "Doanh thu";

                DataGridViewMonbanchay.Columns["TongSoLuongBan"].DefaultCellStyle.Format = "N0";
                DataGridViewMonbanchay.Columns["SoHoaDon"].DefaultCellStyle.Format = "N0";
                DataGridViewMonbanchay.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0";

                DataTable dtTongHop = thongKeService.LayTongHopMonBanChay(tuNgay, denNgay, maNhom);
                decimal tongSoLuong = 0;
                int soLoaiMon = 0;
                if (dtTongHop.Rows.Count > 0)
                {
                    tongSoLuong = Convert.ToDecimal(dtTongHop.Rows[0]["TongSoLuongTatCa"]);
                    soLoaiMon = Convert.ToInt32(dtTongHop.Rows[0]["SoLoaiMonDaBan"]);
                }

                lblTongLuongBan.Text = tongSoLuong.ToString("N0");
                lblSoLoaiMonBan.Text = soLoaiMon.ToString("N0");
                lblMonBanChayNhat.Text = dt.Rows[0]["TenMon"].ToString();

                chartTopMonBanChay.Series.Clear();
                chartTopMonBanChay.Titles.Clear();

                ChartArea khuVuc = chartTopMonBanChay.ChartAreas[0];
                khuVuc.BackColor = Color.White;
                khuVuc.AxisX.Title = "Đồ uống";
                khuVuc.AxisY.Title = "Số lượng bán";
                khuVuc.AxisY.Minimum = 0;
                khuVuc.AxisY.LabelStyle.Format = "N0";
                khuVuc.AxisY.MajorGrid.LineColor = Color.Gainsboro;
                khuVuc.AxisX.MajorGrid.Enabled = false;
                khuVuc.AxisX.Interval = 1;

                if (chartTopMonBanChay.Legends.Count > 0)
                    chartTopMonBanChay.Legends[0].Enabled = false;

                Series series = chartTopMonBanChay.Series.Add("Số lượng bán");
                series.ChartType = SeriesChartType.Bar;
                series.ChartArea = khuVuc.Name;
                series.Color = Color.FromArgb(99, 58, 36);
                series.IsValueShownAsLabel = true;
                series.Label = "#VAL{N0}";
                series.ToolTip = "#VALX: #VAL{N0} món";
                series["PointWidth"] = "0.6";

                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    string tenMon = dt.Rows[i]["TenMon"].ToString();
                    int soLuong = Convert.ToInt32(dt.Rows[i]["TongSoLuongBan"]);
                    series.Points.AddXY(tenMon, soLuong);
                }

                Title tieuDe = chartTopMonBanChay.Titles.Add("TOP " + topN + " ĐỒ UỐNG BÁN CHẠY");
                tieuDe.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                tieuDe.Alignment = ContentAlignment.MiddleCenter;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền truy cập",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê món bán chạy: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDatLaiMBC_Click(object sender, EventArgs e)
        {
            DateTime dauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTuNgayMBC.Value = dauThang;
            dtpDenNgayMBC.Value = DateTime.Today;

            if (cboNhomMonMBC.Items.Count > 0) cboNhomMonMBC.SelectedIndex = 0;
            if (cboTopMBC.Items.Count > 0) cboTopMBC.SelectedIndex = 0;

            DataGridViewMonbanchay.DataSource = null;

            lblTongLuongBan.Text = "0";
            lblSoLoaiMonBan.Text = "0";
            lblMonBanChayNhat.Text = "Chưa có dữ liệu";

            chartTopMonBanChay.Series.Clear();
            chartTopMonBanChay.Titles.Clear();
        }

        // 3. TAB HÓA ĐƠN THEO TRẠNG THÁI

        private void NapBoLocHoaDon()
        {
            DateTime ngayDauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTuNgayHD.Value = ngayDauThang;
            dtpDenNgayHD.Value = DateTime.Today;

            DataTable dtCa = thongKeService.LayDanhSachCa();
            DataRow rowCa = dtCa.NewRow();
            rowCa["MaCa"] = "";
            rowCa["TenCa"] = "Tất cả ca";
            dtCa.Rows.InsertAt(rowCa, 0);

            cboCaLamViecHD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCaLamViecHD.DataSource = dtCa;
            cboCaLamViecHD.DisplayMember = "TenCa";
            cboCaLamViecHD.ValueMember = "MaCa";
            cboCaLamViecHD.SelectedIndex = 0;

            DataTable dtThuNgan = thongKeService.LayDanhSachThuNgan();
            DataRow rowThuNgan = dtThuNgan.NewRow();
            rowThuNgan["MaNhanVien"] = "";
            rowThuNgan["HoTen"] = "Tất cả thu ngân";
            dtThuNgan.Rows.InsertAt(rowThuNgan, 0);

            cboThuNganHD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThuNganHD.DataSource = dtThuNgan;
            cboThuNganHD.DisplayMember = "HoTen";
            cboThuNganHD.ValueMember = "MaNhanVien";
            cboThuNganHD.SelectedIndex = 0;

            cboTrangThaiHD.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiHD.Items.Clear();
            cboTrangThaiHD.Items.Add("Tất cả trạng thái");
            cboTrangThaiHD.Items.Add("Chưa thanh toán");
            cboTrangThaiHD.Items.Add("Đã thanh toán");
            cboTrangThaiHD.Items.Add("Đã hủy");
            cboTrangThaiHD.SelectedIndex = 0;

            lblSoHoaDonDaTT.Text = "0";
            lblSoHoaDonChuaTT.Text = "0";
            lblSoHoaDonDaHuy.Text = "0";
        }

        private void btnThongKeHD_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.LookupInvoices))
            {
                MessageBox.Show("Bạn không có quyền tra cứu hóa đơn!");
                return;
            }
            try
            {
                DateTime tuNgay = dtpTuNgayHD.Value.Date;
                DateTime denNgay = dtpDenNgayHD.Value.Date;

                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string trangThai = "";
                switch (cboTrangThaiHD.SelectedIndex)
                {
                    case 1: trangThai = "CHUA_THANH_TOAN"; break;
                    case 2: trangThai = "DA_THANH_TOAN"; break;
                    case 3: trangThai = "DA_HUY"; break;
                }

                string maCa = "";
                if (cboCaLamViecHD.SelectedValue != null)
                    maCa = cboCaLamViecHD.SelectedValue.ToString();

                string maThuNgan = "";
                if (cboThuNganHD.SelectedValue != null)
                    maThuNgan = cboThuNganHD.SelectedValue.ToString();

                DataTable dt = thongKeService.LayDanhSachHoaDon(tuNgay, denNgay, trangThai, maCa, maThuNgan);
                DataGridViewHoaDonTT.DataSource = dt;

                DataGridViewHoaDonTT.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";
                DataGridViewHoaDonTT.Columns["MaPhieu"].HeaderText = "Mã phiếu";
                DataGridViewHoaDonTT.Columns["ThoiGianLap"].HeaderText = "Thời gian lập";
                DataGridViewHoaDonTT.Columns["ThoiGianThanhToan"].HeaderText = "Thời gian thanh toán";
                DataGridViewHoaDonTT.Columns["ThuNgan"].HeaderText = "Thu ngân";
                DataGridViewHoaDonTT.Columns["TenCa"].HeaderText = "Ca làm việc";
                DataGridViewHoaDonTT.Columns["TongTien"].HeaderText = "Tổng tiền";
                DataGridViewHoaDonTT.Columns["PhuongThucThanhToan"].HeaderText = "Phương thức thanh toán";
                DataGridViewHoaDonTT.Columns["TrangThai"].HeaderText = "Trạng thái";

                DataGridViewHoaDonTT.Columns["ThoiGianLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                DataGridViewHoaDonTT.Columns["ThoiGianThanhToan"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                DataGridViewHoaDonTT.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                DataTable dtThongKe = thongKeService.DemHoaDonTheoTrangThai(tuNgay, denNgay, maCa, maThuNgan);

                int daThanhToan = 0;
                int chuaThanhToan = 0;
                int daHuy = 0;

                if (dtThongKe.Rows.Count > 0)
                {
                    DataRow row = dtThongKe.Rows[0];
                    if (row["SoHoaDonDaTT"] != DBNull.Value)
                        daThanhToan = Convert.ToInt32(row["SoHoaDonDaTT"]);
                    if (row["SoHoaDonChuaTT"] != DBNull.Value)
                        chuaThanhToan = Convert.ToInt32(row["SoHoaDonChuaTT"]);
                    if (row["SoHoaDonDaHuy"] != DBNull.Value)
                        daHuy = Convert.ToInt32(row["SoHoaDonDaHuy"]);
                }

                lblSoHoaDonDaTT.Text = daThanhToan.ToString("N0");
                lblSoHoaDonChuaTT.Text = chuaThanhToan.ToString("N0");
                lblSoHoaDonDaHuy.Text = daHuy.ToString("N0");

                chartTrangThaiHoaDon.Series.Clear();
                chartTrangThaiHoaDon.Titles.Clear();

                ChartArea khuVuc = chartTrangThaiHoaDon.ChartAreas[0];
                khuVuc.BackColor = Color.White;
                khuVuc.AxisX.Title = "Trạng thái";
                khuVuc.AxisY.Title = "Số hóa đơn";
                khuVuc.AxisY.Minimum = 0;
                khuVuc.AxisY.LabelStyle.Format = "N0";
                khuVuc.AxisY.MajorGrid.LineColor = Color.Gainsboro;
                khuVuc.AxisX.MajorGrid.Enabled = false;
                khuVuc.AxisX.Interval = 1;

                if (chartTrangThaiHoaDon.Legends.Count > 0)
                    chartTrangThaiHoaDon.Legends[0].Enabled = false;

                Series series = chartTrangThaiHoaDon.Series.Add("Số hóa đơn");
                series.ChartType = SeriesChartType.Bar;
                series.ChartArea = khuVuc.Name;
                series.Color = Color.FromArgb(99, 58, 36);
                series.IsValueShownAsLabel = true;
                series.Label = "#VAL{N0}";
                series.ToolTip = "#VALX: #VAL{N0} hóa đơn";
                series["PointWidth"] = "0.55";

                series.Points.AddXY("Đã thanh toán", daThanhToan);
                series.Points.AddXY("Chưa thanh toán", chuaThanhToan);
                series.Points.AddXY("Đã hủy", daHuy);

                Title tieuDe = chartTrangThaiHoaDon.Titles.Add("SỐ LƯỢNG HÓA ĐƠN THEO TRẠNG THÁI");
                tieuDe.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                tieuDe.Alignment = ContentAlignment.MiddleCenter;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền truy cập",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDatLaiHD_Click(object sender, EventArgs e)
        {
            DateTime dauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTuNgayHD.Value = dauThang;
            dtpDenNgayHD.Value = DateTime.Today;

            if (cboTrangThaiHD.Items.Count > 0) cboTrangThaiHD.SelectedIndex = 0;
            if (cboThuNganHD.Enabled && cboThuNganHD.Items.Count > 0) cboThuNganHD.SelectedIndex = 0;
            if (cboCaLamViecHD.Items.Count > 0) cboCaLamViecHD.SelectedIndex = 0;

            DataGridViewHoaDonTT.DataSource = null;

            lblSoHoaDonDaTT.Text = "0";
            lblSoHoaDonChuaTT.Text = "0";
            lblSoHoaDonDaHuy.Text = "0";

            chartTrangThaiHoaDon.Series.Clear();
            chartTrangThaiHoaDon.Titles.Clear();
        }

        // 4. TAB NGUYÊN LIỆU SẮP HẾT

        private void NapBoLocNguyenLieu()
        {
            cboMucCanhBao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMucCanhBao.Items.Clear();
            cboMucCanhBao.Items.Add("Tất cả");
            cboMucCanhBao.Items.Add("Đủ tồn kho");
            cboMucCanhBao.Items.Add("Sắp hết");
            cboMucCanhBao.Items.Add("Hết hàng");
            cboMucCanhBao.SelectedIndex = 0;

            cboTrangThaiNL.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiNL.Items.Clear();
            cboTrangThaiNL.Items.Add("Tất cả");
            cboTrangThaiNL.Items.Add("Đang sử dụng");
            cboTrangThaiNL.Items.Add("Ngừng sử dụng");
            cboTrangThaiNL.SelectedIndex = 0;

            DataTable dtNguyenLieu = thongKeService.LayDanhSachNguyenLieu();
            DataRow rowNguyenLieu = dtNguyenLieu.NewRow();
            rowNguyenLieu["MaNguyenLieu"] = "";
            rowNguyenLieu["TenHienThi"] = "Tất cả nguyên liệu";
            dtNguyenLieu.Rows.InsertAt(rowNguyenLieu, 0);

            cboNguyenLieuBC.DataSource = dtNguyenLieu;
            cboNguyenLieuBC.DisplayMember = "TenHienThi";
            cboNguyenLieuBC.ValueMember = "MaNguyenLieu";
            cboNguyenLieuBC.DropDownStyle = ComboBoxStyle.DropDown;
            cboNguyenLieuBC.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboNguyenLieuBC.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboNguyenLieuBC.SelectedIndex = 0;

            lblTongNguyenLieu.Text = "0";
            lblSoNLCanNhap.Text = "0";
            lblSoNLHetHang.Text = "0";
        }

        private void btnLocNguyenLieuBC_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ViewIngredientReports))
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo nguyên liệu!");
                return;
            }
            try
            {
                if (cboNguyenLieuBC.SelectedIndex < 0)
                {
                    MessageBox.Show("Bạn hãy chọn nguyên liệu trong danh sách!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNguyenLieu = "";
                if (cboNguyenLieuBC.SelectedValue != null)
                    maNguyenLieu = cboNguyenLieuBC.SelectedValue.ToString();

                int mucCanhBao = cboMucCanhBao.SelectedIndex;

                int trangThaiSuDung = -1;
                switch (cboTrangThaiNL.SelectedIndex)
                {
                    case 1: trangThaiSuDung = 1; break;
                    case 2: trangThaiSuDung = 0; break;
                }

                DataTable dt = thongKeService.LayBaoCaoNguyenLieu(maNguyenLieu, mucCanhBao, trangThaiSuDung);
                DataGridViewNLSaphet.DataSource = dt;

                DataGridViewNLSaphet.Columns["MaNguyenLieu"].HeaderText = "Mã nguyên liệu";
                DataGridViewNLSaphet.Columns["TenNguyenLieu"].HeaderText = "Tên nguyên liệu";
                DataGridViewNLSaphet.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
                DataGridViewNLSaphet.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
                DataGridViewNLSaphet.Columns["MucTonToiThieu"].HeaderText = "Mức tồn tối thiểu";
                DataGridViewNLSaphet.Columns["MucCanhBao"].HeaderText = "Mức cảnh báo";
                DataGridViewNLSaphet.Columns["TrangThai"].HeaderText = "Trạng thái sử dụng";

                DataGridViewNLSaphet.Columns["SoLuongTon"].DefaultCellStyle.Format = "N3";
                DataGridViewNLSaphet.Columns["MucTonToiThieu"].DefaultCellStyle.Format = "N3";

                DataTable dtThongKe = thongKeService.DemThongKeNguyenLieu(trangThaiSuDung);
                if (dtThongKe.Rows.Count > 0)
                {
                    DataRow row = dtThongKe.Rows[0];
                    int tongNguyenLieu = 0;
                    int soNLCanNhap = 0;
                    int soNLHetHang = 0;
                    if (row["TongNguyenLieu"] != DBNull.Value)
                        tongNguyenLieu = Convert.ToInt32(row["TongNguyenLieu"]);
                    if (row["SoNLCanNhap"] != DBNull.Value)
                        soNLCanNhap = Convert.ToInt32(row["SoNLCanNhap"]);
                    if (row["SoNLHetHang"] != DBNull.Value)
                        soNLHetHang = Convert.ToInt32(row["SoNLHetHang"]);

                    lblTongNguyenLieu.Text = tongNguyenLieu.ToString("N0");
                    lblSoNLCanNhap.Text = soNLCanNhap.ToString("N0");
                    lblSoNLHetHang.Text = soNLHetHang.ToString("N0");
                }

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nguyên liệu phù hợp với điều kiện lọc!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Không có quyền truy cập",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc báo cáo nguyên liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDatLaiNL_Click(object sender, EventArgs e)
        {
            if (cboNguyenLieuBC.Items.Count > 0) cboNguyenLieuBC.SelectedIndex = 0;
            if (cboMucCanhBao.Items.Count > 0) cboMucCanhBao.SelectedIndex = 0;
            if (cboTrangThaiNL.Items.Count > 0) cboTrangThaiNL.SelectedIndex = 0;

            DataGridViewNLSaphet.DataSource = null;

            lblTongNguyenLieu.Text = "0";
            lblSoNLCanNhap.Text = "0";
            lblSoNLHetHang.Text = "0";
        }

        // 5. IN BÁO CÁO 
        private void btnInBaoCaoDT_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasAnyPermission(Permission.ViewWholeRestaurantRevenue, Permission.ViewRevenueByCashierAndShift))
            {
                MessageBox.Show("Bạn không có quyền xuất báo cáo doanh thu!");
                return;
            }
            string dieuKien = "Từ ngày: " + dtpTuNgayDT.Value.ToString("dd/MM/yyyy")
                + "   -   Đến ngày: " + dtpDenNgayDT.Value.ToString("dd/MM/yyyy")
                + "   |   Ca làm: " + cboCaLamViecDT.Text
                + "   |   Thu ngân: " + cboThuNganDT.Text;

            string tongHop = "Tổng doanh thu: " + lblGiaTriTongDT.Text
                + "   |   Hóa đơn đã TT: " + lblGiaTriSoHDTT.Text
                + "   |   Trung bình / HĐ: " + lblGiaTriDTB.Text;

            InBaoCao(DataGridViewDoanhthucangay, "BÁO CÁO DOANH THU CA / NGÀY", dieuKien, tongHop);
        }

        private void btnInBaoCaoMBC_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ViewBestSellingItems))
            {
                MessageBox.Show("Bạn không có quyền xuất báo cáo món bán chạy!");
                return;
            }
            string dieuKien = "Từ ngày: " + dtpTuNgayMBC.Value.ToString("dd/MM/yyyy")
                + "   -   Đến ngày: " + dtpDenNgayMBC.Value.ToString("dd/MM/yyyy")
                + "   |   Nhóm món: " + cboNhomMonMBC.Text
                + "   |   Top: " + cboTopMBC.Text;

            string tongHop = "Tổng SL bán: " + lblTongLuongBan.Text
                + "   |   Số loại món đã bán: " + lblSoLoaiMonBan.Text
                + "   |   Bán chạy nhất: " + lblMonBanChayNhat.Text;

            InBaoCao(DataGridViewMonbanchay, "BÁO CÁO ĐỒ UỐNG BÁN CHẠY", dieuKien, tongHop);
        }

        private void btnInBaoCaoHD_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.LookupInvoices))
            {
                MessageBox.Show("Bạn không có quyền xuất báo cáo hóa đơn!");
                return;
            }
            string dieuKien = "Từ ngày: " + dtpTuNgayHD.Value.ToString("dd/MM/yyyy")
                + "   -   Đến ngày: " + dtpDenNgayHD.Value.ToString("dd/MM/yyyy")
                + "   |   Trạng thái: " + cboTrangThaiHD.Text
                + "   |   Ca làm: " + cboCaLamViecHD.Text
                + "   |   Thu ngân: " + cboThuNganHD.Text;

            string tongHop = "Đã thanh toán: " + lblSoHoaDonDaTT.Text
                + "   |   Chưa thanh toán: " + lblSoHoaDonChuaTT.Text
                + "   |   Đã hủy: " + lblSoHoaDonDaHuy.Text;

            InBaoCao(DataGridViewHoaDonTT, "BÁO CÁO HÓA ĐƠN THEO TRẠNG THÁI", dieuKien, tongHop);
        }

        private void btnInBaoCaoNL_Click(object sender, EventArgs e)
        {
            if (!AuthorizationService.HasPermission(Permission.ViewIngredientReports))
            {
                MessageBox.Show("Bạn không có quyền xuất báo cáo nguyên liệu!");
                return;
            }
            string dieuKien = "Nguyên liệu: " + cboNguyenLieuBC.Text
               + "   |   Mức cảnh báo: " + cboMucCanhBao.Text
               + "   |   Trạng thái: " + cboTrangThaiNL.Text;

            string tongHop = "Tổng nguyên liệu: " + lblTongNguyenLieu.Text
                + "   |   Sắp hết: " + lblSoNLCanNhap.Text
                + "   |   Hết hàng: " + lblSoNLHetHang.Text;

            InBaoCao(DataGridViewNLSaphet, "BÁO CÁO TỒN KHO NGUYÊN LIỆU", dieuKien, tongHop);
        }

        private void InBaoCao(DataGridView dgv, string tieuDe, string dieuKien, string tongHop)
        {
            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu báo cáo để xuất!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                save.Title = "Xuất báo cáo ra Excel";
                save.FileName = "BaoCao_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx";

                if (save.ShowDialog() != DialogResult.OK)
                    return;

                using (XLWorkbook workbook = new XLWorkbook())
                {
                    IXLWorksheet ws = workbook.Worksheets.Add("BaoCao");

                    int soCot = 0;
                    foreach (DataGridViewColumn cot in dgv.Columns)
                        if (cot.Visible) soCot++;

                    // Tiêu đề báo cáo
                    ws.Cell(1, 1).Value = "AURA COFFEE";
                    ws.Range(1, 1, 1, soCot).Merge();
                    ws.Cell(1, 1).Style.Font.Bold = true;
                    ws.Cell(1, 1).Style.Font.FontSize = 18;
                    ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(2, 1).Value = tieuDe;
                    ws.Range(2, 1, 2, soCot).Merge();
                    ws.Cell(2, 1).Style.Font.Bold = true;
                    ws.Cell(2, 1).Style.Font.FontSize = 14;
                    ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // Thông tin báo cáo
                    ws.Cell("A4").Value = "Ngày xuất:";
                    ws.Cell("B4").Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                    ws.Cell("A5").Value = "Người lập:";
                    ws.Cell("B5").Value = UserSession.TenNhanVien;

                    ws.Cell("A6").Value = "Điều kiện lọc:";
                    ws.Cell("B6").Value = dieuKien;

                    ws.Cell("A7").Value = "Tổng hợp:";
                    ws.Cell("B7").Value = tongHop;

                    // Xuất tên cột
                    int dong = 9;
                    int cotExcel = 1;

                    foreach (DataGridViewColumn cot in dgv.Columns)
                    {
                        if (cot.Visible)
                        {
                            ws.Cell(dong, cotExcel).Value = cot.HeaderText;
                            cotExcel++;
                        }
                    }

                    var header = ws.Range(dong, 1, dong, soCot);
                    header.Style.Font.Bold = true;
                    header.Style.Fill.BackgroundColor = XLColor.LightGray;
                    header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    header.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    header.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // Xuất dữ liệu
                    dong++;

                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;

                        cotExcel = 1;

                        foreach (DataGridViewColumn cot in dgv.Columns)
                        {
                            if (!cot.Visible) continue;

                            object giaTri = row.Cells[cot.Index].FormattedValue;
                            ws.Cell(dong, cotExcel).Value = giaTri == null ? "" : giaTri.ToString();

                            cotExcel++;
                        }

                        dong++;
                    }

                    // Kẻ viền và căn chỉnh cột
                    ws.Range(9, 1, dong - 1, soCot).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(9, 1, dong - 1, soCot).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    ws.Columns().AdjustToContents();

                    workbook.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất báo cáo Excel thành công!\nĐường dẫn: " + save.FileName,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất báo cáo Excel: " + ex.Message,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}