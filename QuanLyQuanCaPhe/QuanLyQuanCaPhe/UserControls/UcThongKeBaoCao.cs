using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyQuanCaPhe.UserControls
{
    public partial class UcThongKeBaoCao : UserControl
    {
        // Khai bao doi tuong xu ly thong ke
        private ThongKeBaoCaoService thongKeService;

        public UcThongKeBaoCao()
        {
            InitializeComponent();

            thongKeService = new ThongKeBaoCaoService(
                DatabaseHelper.GetConnection);

            NapBoLocDoanhThu();
            CauHinhBangDoanhThu();
            NapBoLocMonBanChay();
            CauHinhBangMonBanChay();
            NapBoLocHoaDon();
            CauHinhBangHoaDon();
            NapBoLocNguyenLieu();
            CauHinhBangNguyenLieu();
        }
        private void NapBoLocDoanhThu()
        {
            // Nap danh sach ca lam viec
            DataTable dtCa = thongKeService.LayDanhSachCa();

            DataRow rowCa = dtCa.NewRow();
            rowCa["MaCa"] = "";
            rowCa["TenCa"] = "Tất cả ca";
            dtCa.Rows.InsertAt(rowCa, 0);

            cboCaLamViecDT.DataSource = dtCa;
            cboCaLamViecDT.DisplayMember = "TenCa";
            cboCaLamViecDT.ValueMember = "MaCa";
            cboCaLamViecDT.SelectedIndex = 0;

            // Nap danh sach thu ngan
            DataTable dtThuNgan = thongKeService.LayDanhSachThuNgan();

            DataRow rowThuNgan = dtThuNgan.NewRow();
            rowThuNgan["MaNhanVien"] = "";
            rowThuNgan["HoTen"] = "Tất cả thu ngân";
            dtThuNgan.Rows.InsertAt(rowThuNgan, 0);

            cboThuNganDT.DataSource = dtThuNgan;
            cboThuNganDT.DisplayMember = "HoTen";
            cboThuNganDT.ValueMember = "MaNhanVien";
            cboThuNganDT.SelectedIndex = 0;

            // Thu ngan chi duoc xem doanh thu cua minh
            if (!AuthorizationService.HasPermission(
                Permission.ViewWholeRestaurantRevenue))
            {
                cboThuNganDT.SelectedValue = UserSession.MaNhanVien;
                cboThuNganDT.Enabled = false;
            }
        }
        private void CauHinhBangDoanhThu()
        {
            DataGridViewDoanhthucangay.ReadOnly = true;
            DataGridViewDoanhthucangay.AllowUserToAddRows = false;
            DataGridViewDoanhthucangay.AllowUserToDeleteRows = false;
            DataGridViewDoanhthucangay.MultiSelect = false;
            DataGridViewDoanhthucangay.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DataGridViewDoanhthucangay.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DataGridViewDoanhthucangay.RowHeadersVisible = false;
        }

        private void btnThongKeDT_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiem tra khoang thoi gian
                DateTime tuNgay = dtpTuNgayDT.Value.Date;
                DateTime denNgay = dtpDenNgayDT.Value.Date;

                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lay ma ca va ma thu ngan dang chon
                string maCa = cboCaLamViecDT.SelectedValue == null
                    ? ""
                    : cboCaLamViecDT.SelectedValue.ToString();

                string maThuNgan = cboThuNganDT.SelectedValue == null
                    ? ""
                    : cboThuNganDT.SelectedValue.ToString();

                // Goi Service lay du lieu doanh thu
                DataTable dt = thongKeService.LayDoanhThuTheoNgay(
                    tuNgay, denNgay, maCa, maThuNgan);

                // Dua du lieu len bang
                DataGridViewDoanhthucangay.DataSource = dt;

                // Doi ten cot hien thi
                DataGridViewDoanhthucangay.Columns["Ngay"].HeaderText = "Ngày";
                DataGridViewDoanhthucangay.Columns["TenCa"].HeaderText = "Ca làm việc";
                DataGridViewDoanhthucangay.Columns["ThuNgan"].HeaderText = "Thu ngân";
                DataGridViewDoanhthucangay.Columns["SoHoaDon"].HeaderText = "Số hóa đơn";
                DataGridViewDoanhthucangay.Columns["TongDoanhThu"].HeaderText = "Tổng doanh thu";
                DataGridViewDoanhthucangay.Columns["DoanhThuTrungBinh"].HeaderText = "Doanh thu trung bình";

                // Dinh dang cac cot
                DataGridViewDoanhthucangay.Columns["Ngay"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";

                DataGridViewDoanhthucangay.Columns["SoHoaDon"]
                    .DefaultCellStyle.Format = "N0";

                DataGridViewDoanhthucangay.Columns["TongDoanhThu"]
                    .DefaultCellStyle.Format = "N0";

                DataGridViewDoanhthucangay.Columns["DoanhThuTrungBinh"]
                    .DefaultCellStyle.Format = "N0";

                // Tinh tong doanh thu va so hoa don
                decimal tongDoanhThu = 0;
                int tongSoHoaDon = 0;

                SortedDictionary<DateTime, decimal> doanhThuTheoNgay =
                    new SortedDictionary<DateTime, decimal>();

                foreach (DataRow row in dt.Rows)
                {
                    DateTime ngay = Convert.ToDateTime(row["Ngay"]);
                    decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                    int soHoaDon = Convert.ToInt32(row["SoHoaDon"]);

                    tongDoanhThu += doanhThu;
                    tongSoHoaDon += soHoaDon;

                    // Gom doanh thu theo ngay de ve bieu do
                    if (doanhThuTheoNgay.ContainsKey(ngay))
                    {
                        doanhThuTheoNgay[ngay] += doanhThu;
                    }
                    else
                    {
                        doanhThuTheoNgay.Add(ngay, doanhThu);
                    }
                }

                // Tinh doanh thu trung binh
                decimal doanhThuTrungBinh = 0;

                if (tongSoHoaDon > 0)
                {
                    doanhThuTrungBinh = tongDoanhThu / tongSoHoaDon;
                }

                // Hien thi cac the thong ke
                lblGiaTriTongDT.Text = tongDoanhThu.ToString("N0") + " đ";
                lblGiaTriSoHDTT.Text = tongSoHoaDon.ToString("N0");
                lblGiaTriDTB.Text = doanhThuTrungBinh.ToString("N0") + " đ";

                // Ve bieu do doanh thu theo ngay
                // Ve bieu do doanh thu theo ngay
                chartDoanhThu.Series.Clear();
                chartDoanhThu.Titles.Clear();

                // Cau hinh khu vuc bieu do
                ChartArea khuVuc = chartDoanhThu.ChartAreas[0];

                khuVuc.BackColor = Color.White;

                // Truc ngang
                khuVuc.AxisX.Title = "Ngày";
                khuVuc.AxisX.TitleFont =
                    new Font("Segoe UI", 9, FontStyle.Bold);

                khuVuc.AxisX.MajorGrid.Enabled = false;
                khuVuc.AxisX.IsLabelAutoFit = false;
                khuVuc.AxisX.LabelStyle.Angle = -45;
                khuVuc.AxisX.LabelStyle.Font =
                    new Font("Segoe UI", 8);

                // Chi hien thi khoang 10 moc ngay tren truc X
                int khoangCachNgay = Math.Max(
                    1,
                    (int)Math.Ceiling(doanhThuTheoNgay.Count / 10.0));

                khuVuc.AxisX.Interval = khoangCachNgay;

                // Truc doc
                khuVuc.AxisY.Title = "Doanh thu (VNĐ)";
                khuVuc.AxisY.TitleFont =
                    new Font("Segoe UI", 9, FontStyle.Bold);

                khuVuc.AxisY.Minimum = 0;
                khuVuc.AxisY.LabelStyle.Format = "N0";
                khuVuc.AxisY.LabelStyle.Font =
                    new Font("Segoe UI", 8);

                khuVuc.AxisY.MajorGrid.LineColor = Color.Gainsboro;
                khuVuc.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;

                // An chu thich vi chi co mot loai du lieu
                if (chartDoanhThu.Legends.Count > 0)
                {
                    chartDoanhThu.Legends[0].Enabled = false;
                }

                // Tao bieu do cot
                Series series = chartDoanhThu.Series.Add("Doanh thu");

                series.ChartType = SeriesChartType.Column;
                series.ChartArea = khuVuc.Name;

                // Khong hien thi gia tri tren tung cot
                series.IsValueShownAsLabel = false;

                // Hien thi gia tri khi di chuot vao cot
                series.ToolTip = "#VALX: #VAL{N0} đ";

                // Dieu chinh do rong cot
                series["PointWidth"] = "0.65";

                // Dua du lieu vao bieu do
                foreach (KeyValuePair<DateTime, decimal> item in doanhThuTheoNgay)
                {
                    series.Points.AddXY(
                        item.Key.ToString("dd/MM"),
                        item.Value);
                }

                // Tieu de bieu do
                Title tieuDe = chartDoanhThu.Titles.Add(
                    "DOANH THU THEO NGÀY");

                tieuDe.Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold);

                tieuDe.Alignment = ContentAlignment.MiddleCenter;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message,
                    "Không có quyền truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê doanh thu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        // Nap bo loc cho tab Mon ban chay
        private void NapBoLocMonBanChay()
        {
            // Mac dinh tu dau thang den hien tai
            DateTime ngayDauThang = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtpTuNgayMBC.Value = ngayDauThang;
            dtpDenNgayMBC.Value = DateTime.Today;

            // Nap danh sach nhom mon
            DataTable dtNhom = thongKeService.LayDanhSachNhomMon();

            DataRow rowNhom = dtNhom.NewRow();
            rowNhom["MaNhom"] = "";
            rowNhom["TenNhom"] = "Tất cả nhóm";
            dtNhom.Rows.InsertAt(rowNhom, 0);

            cboNhomMonMBC.DataSource = dtNhom;
            cboNhomMonMBC.DisplayMember = "TenNhom";
            cboNhomMonMBC.ValueMember = "MaNhom";
            cboNhomMonMBC.SelectedIndex = 0;

            // Khoi tao Top 5, Top 10, Top 20
            cboTopMBC.Items.Clear();

            cboTopMBC.Items.Add("5");
            cboTopMBC.Items.Add("10");
            cboTopMBC.Items.Add("20");

            cboTopMBC.SelectedIndex = 0;
        }
        private void CauHinhBangMonBanChay()
        {
            DataGridViewMonbanchay.ReadOnly = true;
            DataGridViewMonbanchay.AllowUserToAddRows = false;
            DataGridViewMonbanchay.AllowUserToDeleteRows = false;
            DataGridViewMonbanchay.MultiSelect = false;

            DataGridViewMonbanchay.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DataGridViewMonbanchay.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DataGridViewMonbanchay.RowHeadersVisible = false;
        }

        private void btnThongKeMBC_Click(object sender, EventArgs e)
        {
            try
            {
                // Lay khoang thoi gian
                DateTime tuNgay = dtpTuNgayMBC.Value.Date;
                DateTime denNgay = dtpDenNgayMBC.Value.Date;

                if (tuNgay > denNgay)
                {
                    MessageBox.Show(
                        "Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Lay ma nhom mon
                string maNhom = cboNhomMonMBC.SelectedValue == null
                    ? ""
                    : cboNhomMonMBC.SelectedValue.ToString();

                // Lay gia tri Top
                int topN = Convert.ToInt32(cboTopMBC.SelectedItem);

                // Goi Service lay du lieu
                DataTable dt = thongKeService.LayMonBanChay(
                    tuNgay,
                    denNgay,
                    maNhom,
                    topN);

                // Dua du lieu len DataGridView
                DataGridViewMonbanchay.DataSource = dt;

                // Neu khong co du lieu
                if (dt.Rows.Count == 0)
                {
                    lblTongLuongBan.Text = "0";
                    lblSoLoaiMonBan.Text = "0";
                    lblMonBanChayNhat.Text = "Chưa có dữ liệu";

                    chartTopMonBanChay.Series.Clear();
                    chartTopMonBanChay.Titles.Clear();

                    return;
                }

                // Dat ten cot hien thi
                DataGridViewMonbanchay.Columns["MaMon"].HeaderText = "Mã đồ uống";
                DataGridViewMonbanchay.Columns["TenMon"].HeaderText = "Tên đồ uống";
                DataGridViewMonbanchay.Columns["TenNhom"].HeaderText = "Nhóm món";
                DataGridViewMonbanchay.Columns["TongSoLuongBan"].HeaderText = "Số lượng bán";
                DataGridViewMonbanchay.Columns["SoHoaDon"].HeaderText = "Số hóa đơn";
                DataGridViewMonbanchay.Columns["TongDoanhThu"].HeaderText = "Doanh thu";

                // An hai cot phuc vu tinh toan tong hop
                DataGridViewMonbanchay.Columns["TongSoLuongTatCa"].Visible = false;
                DataGridViewMonbanchay.Columns["SoLoaiMonDaBan"].Visible = false;

                // Dinh dang so
                DataGridViewMonbanchay.Columns["TongSoLuongBan"]
                    .DefaultCellStyle.Format = "N0";

                DataGridViewMonbanchay.Columns["SoHoaDon"]
                    .DefaultCellStyle.Format = "N0";

                DataGridViewMonbanchay.Columns["TongDoanhThu"]
                    .DefaultCellStyle.Format = "N0";

                // Cap nhat cac the thong ke
                decimal tongSoLuong = Convert.ToDecimal(
                    dt.Rows[0]["TongSoLuongTatCa"]);

                int soLoaiMon = Convert.ToInt32(
                    dt.Rows[0]["SoLoaiMonDaBan"]);

                string tenMonBanChayNhat =
                    dt.Rows[0]["TenMon"].ToString();

                lblTongLuongBan.Text = tongSoLuong.ToString("N0");
                lblSoLoaiMonBan.Text = soLoaiMon.ToString("N0");
                lblMonBanChayNhat.Text = tenMonBanChayNhat;

                // Ve bieu do Top mon ban chay
                chartTopMonBanChay.Series.Clear();
                chartTopMonBanChay.Titles.Clear();

                ChartArea khuVuc = chartTopMonBanChay.ChartAreas[0];

                khuVuc.AxisX.Title = "Số lượng bán";
                khuVuc.AxisY.Title = "Đồ uống";

                khuVuc.AxisX.Minimum = 0;
                khuVuc.AxisX.LabelStyle.Format = "N0";
                khuVuc.AxisX.MajorGrid.LineColor = Color.Gainsboro;
                khuVuc.AxisY.MajorGrid.Enabled = false;

                khuVuc.AxisY.Interval = 1;

                // An chu thich
                if (chartTopMonBanChay.Legends.Count > 0)
                {
                    chartTopMonBanChay.Legends[0].Enabled = false;
                }

                // Tao bieu do thanh ngang
                Series series = chartTopMonBanChay.Series.Add(
                    "Số lượng bán");

                series.ChartType = SeriesChartType.Bar;
                series.ChartArea = khuVuc.Name;
                series.IsValueShownAsLabel = true;
                series.Label = "#VAL{N0}";
                series.ToolTip = "#VALX: #VAL{N0} món";
                series["PointWidth"] = "0.6";

                // Dua du lieu vao bieu do
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    string tenMon = dt.Rows[i]["TenMon"].ToString();

                    int soLuong = Convert.ToInt32(
                        dt.Rows[i]["TongSoLuongBan"]);

                    series.Points.AddXY(tenMon, soLuong);
                }

                // Tieu de bieu do
                Title tieuDe = chartTopMonBanChay.Titles.Add(
                    "TOP " + topN + " ĐỒ UỐNG BÁN CHẠY");

                tieuDe.Font = new Font(
                    "Segoe UI",
                    11,
                    FontStyle.Bold);

                tieuDe.Alignment = ContentAlignment.MiddleCenter;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Không có quyền truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thống kê món bán chạy: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        // Nap bo loc cho tab Hoa don
        private void NapBoLocHoaDon()
        {
            // Mac dinh tu dau thang den hien tai
            DateTime ngayDauThang = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            dtpTuNgayHD.Value = ngayDauThang;
            dtpDenNgayHD.Value = DateTime.Today;

            // Nap danh sach ca lam viec
            DataTable dtCa = thongKeService.LayDanhSachCa();

            DataRow rowCa = dtCa.NewRow();
            rowCa["MaCa"] = "";
            rowCa["TenCa"] = "Tất cả ca";
            dtCa.Rows.InsertAt(rowCa, 0);

            cboCaLamViecHD.DataSource = dtCa;
            cboCaLamViecHD.DisplayMember = "TenCa";
            cboCaLamViecHD.ValueMember = "MaCa";
            cboCaLamViecHD.SelectedIndex = 0;

            // Nap danh sach thu ngan
            DataTable dtThuNgan = thongKeService.LayDanhSachThuNgan();

            DataRow rowThuNgan = dtThuNgan.NewRow();
            rowThuNgan["MaNhanVien"] = "";
            rowThuNgan["HoTen"] = "Tất cả thu ngân";
            dtThuNgan.Rows.InsertAt(rowThuNgan, 0);

            cboThuNganHD.DataSource = dtThuNgan;
            cboThuNganHD.DisplayMember = "HoTen";
            cboThuNganHD.ValueMember = "MaNhanVien";
            cboThuNganHD.SelectedIndex = 0;

            // Nap cac trang thai hoa don
            cboTrangThaiHD.Items.Clear();

            cboTrangThaiHD.Items.Add("Tất cả trạng thái");
            cboTrangThaiHD.Items.Add("Chưa thanh toán");
            cboTrangThaiHD.Items.Add("Đã thanh toán");
            cboTrangThaiHD.Items.Add("Đã hủy");

            cboTrangThaiHD.SelectedIndex = 0;
        }
        private void CauHinhBangHoaDon()
        {
            DataGridViewHoaDonTT.ReadOnly = true;
            DataGridViewHoaDonTT.AllowUserToAddRows = false;
            DataGridViewHoaDonTT.AllowUserToDeleteRows = false;
            DataGridViewHoaDonTT.MultiSelect = false;

            DataGridViewHoaDonTT.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DataGridViewHoaDonTT.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DataGridViewHoaDonTT.RowHeadersVisible = false;
        }

        private void btnThongKeHD_Click(object sender, EventArgs e)
        {
            try
            {
                // Lay khoang thoi gian
                DateTime tuNgay = dtpTuNgayHD.Value.Date;
                DateTime denNgay = dtpDenNgayHD.Value.Date;

                if (tuNgay > denNgay)
                {
                    MessageBox.Show(
                        "Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Lay trang thai hoa don
                string trangThai = "";

                switch (cboTrangThaiHD.SelectedIndex)
                {
                    case 1:
                        trangThai = "CHUA_THANH_TOAN";
                        break;

                    case 2:
                        trangThai = "DA_THANH_TOAN";
                        break;

                    case 3:
                        trangThai = "DA_HUY";
                        break;
                }

                // Lay ma ca
                string maCa = cboCaLamViecHD.SelectedValue == null
                    ? ""
                    : cboCaLamViecHD.SelectedValue.ToString();

                // Lay ma thu ngan
                string maThuNgan = cboThuNganHD.SelectedValue == null
                    ? ""
                    : cboThuNganHD.SelectedValue.ToString();

                // Lay danh sach hoa don theo bo loc
                DataTable dt = thongKeService.LayDanhSachHoaDon(
                    tuNgay,
                    denNgay,
                    trangThai,
                    maCa,
                    maThuNgan);

                // Hien thi danh sach len bang
                DataGridViewHoaDonTT.DataSource = dt;

                // Dat ten cac cot
                DataGridViewHoaDonTT.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";
                DataGridViewHoaDonTT.Columns["MaPhieu"].HeaderText = "Mã phiếu";
                DataGridViewHoaDonTT.Columns["ThoiGianLap"].HeaderText = "Thời gian lập";
                DataGridViewHoaDonTT.Columns["ThoiGianThanhToan"].HeaderText = "Thời gian thanh toán";
                DataGridViewHoaDonTT.Columns["ThuNgan"].HeaderText = "Thu ngân";
                DataGridViewHoaDonTT.Columns["TenCa"].HeaderText = "Ca làm việc";
                DataGridViewHoaDonTT.Columns["TongTien"].HeaderText = "Tổng tiền";
                DataGridViewHoaDonTT.Columns["PhuongThucThanhToan"].HeaderText = "Phương thức thanh toán";
                DataGridViewHoaDonTT.Columns["TrangThai"].HeaderText = "Trạng thái";

                // Dinh dang thoi gian
                DataGridViewHoaDonTT.Columns["ThoiGianLap"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                DataGridViewHoaDonTT.Columns["ThoiGianThanhToan"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                // Dinh dang tien
                DataGridViewHoaDonTT.Columns["TongTien"]
                    .DefaultCellStyle.Format = "N0";

                // Lay so luong hoa don theo tung trang thai
                DataTable dtThongKe = thongKeService.DemHoaDonTheoTrangThai(
                    tuNgay,
                    denNgay,
                    maCa,
                    maThuNgan);

                int daThanhToan = 0;
                int chuaThanhToan = 0;
                int daHuy = 0;

                if (dtThongKe.Rows.Count > 0)
                {
                    DataRow row = dtThongKe.Rows[0];

                    daThanhToan = Convert.ToInt32(
                        row["SoHoaDonDaTT"] == DBNull.Value
                        ? 0 : row["SoHoaDonDaTT"]);

                    chuaThanhToan = Convert.ToInt32(
                        row["SoHoaDonChuaTT"] == DBNull.Value
                        ? 0 : row["SoHoaDonChuaTT"]);

                    daHuy = Convert.ToInt32(
                        row["SoHoaDonDaHuy"] == DBNull.Value
                        ? 0 : row["SoHoaDonDaHuy"]);
                }

                // Hien thi ba the thong ke
                lblSoHoaDonDaTT.Text = daThanhToan.ToString("N0");
                lblSoHoaDonChuaTT.Text = chuaThanhToan.ToString("N0");
                lblSoHoaDonDaHuy.Text = daHuy.ToString("N0");

                // Ve bieu do tron
                // Ve bieu do thanh ngang theo trang thai hoa don
                chartTrangThaiHoaDon.Series.Clear();
                chartTrangThaiHoaDon.Titles.Clear();

                // Cau hinh khu vuc bieu do
                ChartArea khuVuc = chartTrangThaiHoaDon.ChartAreas[0];

                khuVuc.AxisX.Title = "Số hóa đơn";
                khuVuc.AxisY.Title = "Trạng thái";

                khuVuc.AxisX.Minimum = 0;
                khuVuc.AxisX.LabelStyle.Format = "N0";
                khuVuc.AxisX.MajorGrid.LineColor = Color.Gainsboro;
                khuVuc.AxisY.MajorGrid.Enabled = false;
                khuVuc.AxisY.Interval = 1;

                // An chu thich
                if (chartTrangThaiHoaDon.Legends.Count > 0)
                {
                    chartTrangThaiHoaDon.Legends[0].Enabled = false;
                }

                // Tao bieu do thanh ngang
                Series series = chartTrangThaiHoaDon.Series.Add("Số hóa đơn");

                series.ChartType = SeriesChartType.Bar;
                series.ChartArea = khuVuc.Name;
                series.IsValueShownAsLabel = true;
                series.Label = "#VALY{N0}";
                series.ToolTip = "#VALX: #VALY hóa đơn";
                series["PointWidth"] = "0.55";

                // Dua du lieu vao bieu do
                series.Points.AddXY("Đã thanh toán", daThanhToan);
                series.Points.AddXY("Chưa thanh toán", chuaThanhToan);
                series.Points.AddXY("Đã hủy", daHuy);

                // Tieu de bieu do
                Title tieuDe = chartTrangThaiHoaDon.Titles.Add(
                    "SỐ LƯỢNG HÓA ĐƠN THEO TRẠNG THÁI");

                tieuDe.Font = new Font(
                    "Segoe UI", 11, FontStyle.Bold);

                tieuDe.Alignment = ContentAlignment.MiddleCenter;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Không có quyền truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thống kê hóa đơn: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void NapBoLocNguyenLieu()
        {
            // Khoi tao muc canh bao
            cboMucCanhBao.Items.Clear();

            cboMucCanhBao.Items.Add("Tất cả");
            cboMucCanhBao.Items.Add("Đủ tồn kho");
            cboMucCanhBao.Items.Add("Sắp hết");
            cboMucCanhBao.Items.Add("Hết hàng");

            cboMucCanhBao.SelectedIndex = 0;

            // Khoi tao trang thai su dung
            cboTrangThaiNL.Items.Clear();

            cboTrangThaiNL.Items.Add("Tất cả");
            cboTrangThaiNL.Items.Add("Đang sử dụng");
            cboTrangThaiNL.Items.Add("Ngừng sử dụng");

            cboTrangThaiNL.SelectedIndex = 0;

            // Xoa tu khoa tim kiem
            // Nap danh sach nguyen lieu vao ComboBox
            DataTable dtNguyenLieu =
                thongKeService.LayDanhSachNguyenLieu();

            // Them lua chon tat ca nguyen lieu
            DataRow rowNguyenLieu = dtNguyenLieu.NewRow();

            rowNguyenLieu["MaNguyenLieu"] = "";
            rowNguyenLieu["TenHienThi"] = "Tất cả nguyên liệu";

            dtNguyenLieu.Rows.InsertAt(rowNguyenLieu, 0);

            // Gan du lieu vao ComboBox
            cboNguyenLieuBC.DataSource = dtNguyenLieu;

            cboNguyenLieuBC.DisplayMember = "TenHienThi";
            cboNguyenLieuBC.ValueMember = "MaNguyenLieu";

            // Bat goi y tim kiem
            cboNguyenLieuBC.DropDownStyle = ComboBoxStyle.DropDown;
            cboNguyenLieuBC.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboNguyenLieuBC.AutoCompleteSource = AutoCompleteSource.ListItems;

            cboNguyenLieuBC.SelectedIndex = 0;

            // Khoi tao gia tri cac the thong ke
            lblTieuDeTongNL.Text = "0";
            lblSoNLCanNhap.Text = "0";
            lblSoNLHetHang.Text = "0";
        }
        private void CauHinhBangNguyenLieu()
        {
            DataGridViewNLSaphet.ReadOnly = true;
            DataGridViewNLSaphet.AllowUserToAddRows = false;
            DataGridViewNLSaphet.AllowUserToDeleteRows = false;
            DataGridViewNLSaphet.MultiSelect = false;

            DataGridViewNLSaphet.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DataGridViewNLSaphet.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            DataGridViewNLSaphet.RowHeadersVisible = false;
        }

        private void btnLocNguyenLieuBC_Click(object sender, EventArgs e)
        {
            try
            {
                // Lay ma nguyen lieu dang chon
                if (cboNguyenLieuBC.SelectedIndex < 0)
                {
                    MessageBox.Show(
                        "Bạn hãy chọn nguyên liệu trong danh sách!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string maNguyenLieu = cboNguyenLieuBC.SelectedValue == null
                    ? ""
                    : cboNguyenLieuBC.SelectedValue.ToString();

                // Lay muc canh bao
                int mucCanhBao = cboMucCanhBao.SelectedIndex;

                // Lay trang thai su dung
                int trangThaiSuDung = -1;

                switch (cboTrangThaiNL.SelectedIndex)
                {
                    case 1:
                        trangThaiSuDung = 1;
                        break;

                    case 2:
                        trangThaiSuDung = 0;
                        break;
                }

                // Goi Service lay danh sach nguyen lieu
                DataTable dt = thongKeService.LayBaoCaoNguyenLieu(
                maNguyenLieu,
                mucCanhBao,
                trangThaiSuDung);

                // Hien thi du lieu len bang
                DataGridViewNLSaphet.DataSource = dt;

                // Dat ten cot hien thi
                DataGridViewNLSaphet.Columns["MaNguyenLieu"].HeaderText =
                    "Mã nguyên liệu";

                DataGridViewNLSaphet.Columns["TenNguyenLieu"].HeaderText =
                    "Tên nguyên liệu";

                DataGridViewNLSaphet.Columns["DonViTinh"].HeaderText =
                    "Đơn vị tính";

                DataGridViewNLSaphet.Columns["SoLuongTon"].HeaderText =
                    "Số lượng tồn";

                DataGridViewNLSaphet.Columns["MucTonToiThieu"].HeaderText =
                    "Mức tồn tối thiểu";

                DataGridViewNLSaphet.Columns["MucCanhBao"].HeaderText =
                    "Mức cảnh báo";

                DataGridViewNLSaphet.Columns["TrangThai"].HeaderText =
                    "Trạng thái sử dụng";

                // Dinh dang so luong ton
                DataGridViewNLSaphet.Columns["SoLuongTon"]
                    .DefaultCellStyle.Format = "N3";

                DataGridViewNLSaphet.Columns["MucTonToiThieu"]
                    .DefaultCellStyle.Format = "N3";

                // Goi Service lay thong ke tong hop
                DataTable dtThongKe =
                    thongKeService.DemThongKeNguyenLieu(trangThaiSuDung);

                if (dtThongKe.Rows.Count > 0)
                {
                    DataRow row = dtThongKe.Rows[0];

                    int tongNguyenLieu = Convert.ToInt32(
                        row["TongNguyenLieu"] == DBNull.Value
                        ? 0 : row["TongNguyenLieu"]);

                    int soNLCanNhap = Convert.ToInt32(
                        row["SoNLCanNhap"] == DBNull.Value
                        ? 0 : row["SoNLCanNhap"]);

                    int soNLHetHang = Convert.ToInt32(
                        row["SoNLHetHang"] == DBNull.Value
                        ? 0 : row["SoNLHetHang"]);

                    // Hien thi ba the thong ke
                    lblTieuDeTongNL.Text = tongNguyenLieu.ToString("N0");
                    lblSoNLCanNhap.Text = soNLCanNhap.ToString("N0");
                    lblSoNLHetHang.Text = soNLHetHang.ToString("N0");
                }

                // Thong bao neu khong tim thay nguyen lieu
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy nguyên liệu phù hợp với điều kiện lọc!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Không có quyền truy cập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi lọc báo cáo nguyên liệu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDatLaiDT_Click(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;
            DateTime dauThang = new DateTime(
                homNay.Year, homNay.Month, 1);

            // Dat lai ngay
            dtpTuNgayDT.Value = dauThang;
            dtpDenNgayDT.Value = homNay;

            // Dat lai ca lam viec
            cboCaLamViecDT.SelectedIndex = 0;

            // Dat lai thu ngan
            if (cboThuNganDT.Enabled)
            {
                cboThuNganDT.SelectedIndex = 0;
            }
            else
            {
                cboThuNganDT.SelectedValue = UserSession.MaNhanVien;
            }

            // Xoa bang du lieu
            DataGridViewDoanhthucangay.DataSource = null;

            // Dat lai cac the thong ke
            lblGiaTriTongDT.Text = "0 đ";
            lblGiaTriSoHDTT.Text = "0";
            lblGiaTriDTB.Text = "0 đ";

            // Xoa bieu do
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();
        }

        private void btnDatLaiMBC_Click(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;
            DateTime dauThang = new DateTime(
                homNay.Year, homNay.Month, 1);

            // Dat lai ngay
            dtpTuNgayMBC.Value = dauThang;
            dtpDenNgayMBC.Value = homNay;

            // Dat lai nhom mon va Top
            cboNhomMonMBC.SelectedIndex = 0;
            cboTopMBC.SelectedIndex = 0;

            // Xoa bang du lieu
            DataGridViewMonbanchay.DataSource = null;

            // Dat lai cac the thong ke
            lblTongLuongBan.Text = "0";
            lblSoLoaiMonBan.Text = "0";
            lblMonBanChayNhat.Text = "Chưa có dữ liệu";

            // Xoa bieu do
            chartTopMonBanChay.Series.Clear();
            chartTopMonBanChay.Titles.Clear();
        }

        private void btnDatLaiHD_Click(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;
            DateTime dauThang = new DateTime(
                homNay.Year, homNay.Month, 1);

            // Dat lai ngay
            dtpTuNgayHD.Value = dauThang;
            dtpDenNgayHD.Value = homNay;

            // Dat lai trang thai
            cboTrangThaiHD.SelectedIndex = 0;

            // Dat lai thu ngan
            if (cboThuNganHD.Enabled)
            {
                cboThuNganHD.SelectedIndex = 0;
            }
            else
            {
                cboThuNganHD.SelectedValue = UserSession.MaNhanVien;
            }

            // Dat lai ca lam viec
            cboCaLamViecHD.SelectedIndex = 0;

            // Xoa bang du lieu
            DataGridViewHoaDonTT.DataSource = null;

            // Dat lai cac the thong ke
            lblSoHoaDonDaTT.Text = "0";
            lblSoHoaDonChuaTT.Text = "0";
            lblSoHoaDonDaHuy.Text = "0";

            // Xoa bieu do
            chartTrangThaiHoaDon.Series.Clear();
            chartTrangThaiHoaDon.Titles.Clear();
        }

        private void btnDatLaiNL_Click(object sender, EventArgs e)
        {
            // Dat lai ComboBox nguyen lieu
            cboNguyenLieuBC.SelectedIndex = 0;

            // Dat lai muc canh bao
            cboMucCanhBao.SelectedIndex = 0;

            // Dat lai trang thai su dung
            cboTrangThaiNL.SelectedIndex = 0;

            // Xoa bang du lieu
            DataGridViewNLSaphet.DataSource = null;

            // Dat lai cac the thong ke
            lblTongNguyenLieu.Text = "0";
            lblSoNLCanNhap.Text = "0";
            lblSoNLHetHang.Text = "0";
        }
    }
}
