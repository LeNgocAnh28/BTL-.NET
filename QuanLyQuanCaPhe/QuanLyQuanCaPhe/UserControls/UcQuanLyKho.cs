using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


using QuanLyQuanCaPhe.Functions;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe
{
    public partial class UcQuanLyKho : UserControl
    {
        // Mã phiếu nhập đang được chọn
        private string maPhieuNhapDangChon = "";

        // Trạng thái cho biết phiếu hiện tại có được chỉnh sửa không
        private bool phieuNhapDangMo = false;

        // Đánh dấu đã khởi tạo giao diện phiếu nhập
        private bool daKhoiTaoPhieuNhap = false;
        // Đánh dấu đã khởi tạo giao diện nguyên liệu hay chưa
        private bool daKhoiTaoNguyenLieu = false;
        // Xác định đang thêm mới hay chỉnh sửa nguyên liệu
        private bool dangThemNguyenLieu = false;
        // Đánh dấu đã khởi tạo tab Biến động kho
        private bool daKhoiTaoBienDongKho = false;
        // Mã phiếu kiểm kê đang được chọn
        private string maPhieuKiemKeDangChon = "";

        // Trạng thái phiếu kiểm kê có được chỉnh sửa không
        private bool phieuKiemKeDangMo = false;

        // Đánh dấu đã khởi tạo tab kiểm kê
        private bool daKhoiTaoKiemKe = false;

        public UcQuanLyKho()
        {
            InitializeComponent();

            // Đăng ký sự kiện khi UserControl được tải
            this.Load += UcQuanLyKho_Load;
           
        }
        private void UcQuanLyKho_Load(object sender, EventArgs e)
        {
            // Tránh khởi tạo nhiều lần
            if (daKhoiTaoNguyenLieu)
                return;

            daKhoiTaoNguyenLieu = true;

            // Khởi tạo bảng nguyên liệu
            KhoiTaoBangNguyenLieu();

            // Đăng ký sự kiện tìm kiếm và lọc
            GanSuKienNguyenLieu();

            // Lấy dữ liệu từ SQL Server
            NapDanhSachNguyenLieu();
            // Khởi tạo tab Phiếu nhập
            if (!daKhoiTaoPhieuNhap)
            {
                daKhoiTaoPhieuNhap = true;

                KhoiTaoTabPhieuNhap();
                GanSuKienPhieuNhap();
                NapDanhSachPhieuNhap();
            }
            // Khởi tạo tab Biến động kho
            if (!daKhoiTaoBienDongKho)
            {
                daKhoiTaoBienDongKho = true;

                KhoiTaoTabBienDongKho();

                GanSuKienBienDongKho();

                NapDanhSachBienDongKho();
            }
            // Khởi tạo tab Kiểm kê tồn kho
            if (!daKhoiTaoKiemKe)
            {
                daKhoiTaoKiemKe = true;

                // Kiểm tra quyền truy cập
                if (!KiemKeDAL.CoQuyenKiemKe(UserSession.MaNhanVien))
                {
                    tabKiemke.Enabled = false;

                    MessageBox.Show(
                        "Bạn không có quyền sử dụng chức năng kiểm kê!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                KhoiTaoTabKiemKe();

                GanSuKienKiemKe();

                NapDanhSachPhieuKiemKe();
            }
        }
        private void KhoiTaoBangNguyenLieu()
        {
            // Cho phép DataGridView tự tạo cột từ dữ liệu
            dataGridViewNguyenlieu.AutoGenerateColumns = true;

            // Không cho phép sửa trực tiếp trên bảng
            dataGridViewNguyenlieu.ReadOnly = true;

            // Không cho thêm hoặc xóa dòng trực tiếp
            dataGridViewNguyenlieu.AllowUserToAddRows = false;
            dataGridViewNguyenlieu.AllowUserToDeleteRows = false;

            // Ẩn cột chỉ số dòng bên trái
            dataGridViewNguyenlieu.RowHeadersVisible = false;

            // Chọn toàn bộ dòng khi nhấn vào
            dataGridViewNguyenlieu.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridViewNguyenlieu.MultiSelect = false;

            // Tự điều chỉnh độ rộng các cột
            dataGridViewNguyenlieu.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Màu nền
            dataGridViewNguyenlieu.BackgroundColor = Color.White;

            // Màu tiêu đề cột
            dataGridViewNguyenlieu.EnableHeadersVisualStyles = false;

            dataGridViewNguyenlieu.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(55, 48, 46);

            dataGridViewNguyenlieu.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dataGridViewNguyenlieu.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dataGridViewNguyenlieu.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Font chữ nội dung
            dataGridViewNguyenlieu.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            // Màu khi chọn dòng
            dataGridViewNguyenlieu.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 235, 245);

            dataGridViewNguyenlieu.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            // Màu xen kẽ các dòng
            dataGridViewNguyenlieu.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 250);
        }
        private void NapDanhSachNguyenLieu()
        {
            try
            {
                // Lấy dữ liệu từ lớp NguyenLieuDAL
                DataTable dt = NguyenLieuDAL.LayDanhSach(
                    txtTim.Text.Trim(),
                    chkChecknl.Checked
                );

                // Đưa dữ liệu vào DataGridView
                dataGridViewNguyenlieu.DataSource = dt;

                // Đặt tên hiển thị cho các cột
                dataGridViewNguyenlieu.Columns["MaNguyenLieu"].HeaderText =
                    "Mã nguyên liệu";

                dataGridViewNguyenlieu.Columns["TenNguyenLieu"].HeaderText =
                    "Tên nguyên liệu";

                dataGridViewNguyenlieu.Columns["DonViTinh"].HeaderText =
                    "Đơn vị tính";

                dataGridViewNguyenlieu.Columns["SoLuongTon"].HeaderText =
                    "Số lượng";

                dataGridViewNguyenlieu.Columns["MucTonToiThieu"].HeaderText =
                    "Mức tồn";

                dataGridViewNguyenlieu.Columns["TrangThaiSuDung"].HeaderText =
                    "Trạng thái";

                dataGridViewNguyenlieu.Columns["SapHet"].HeaderText =
                    "Sắp hết";

                // Định dạng số lượng đến 3 chữ số thập phân
                dataGridViewNguyenlieu.Columns["SoLuongTon"]
                    .DefaultCellStyle.Format = "N3";

                dataGridViewNguyenlieu.Columns["MucTonToiThieu"]
                    .DefaultCellStyle.Format = "N3";

                // Căn phải các cột số lượng
                dataGridViewNguyenlieu.Columns["SoLuongTon"]
                    .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dataGridViewNguyenlieu.Columns["MucTonToiThieu"]
                    .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                // Bỏ chọn dòng sau khi tải
                dataGridViewNguyenlieu.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách nguyên liệu!\n\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void GanSuKienNguyenLieu()
        {
            // Khi người dùng nhập nội dung tìm kiếm
            txtTim.TextChanged += TxtTim_TextChanged;

            // Khi người dùng tích hoặc bỏ tích Checkbox
            chkChecknl.CheckedChanged += ChkChecknl_CheckedChanged;
            // Khi nhấn vào một dòng trong bảng
            dataGridViewNguyenlieu.CellClick +=
                DataGridViewNguyenlieu_CellClick;
        }

        private void DataGridViewNguyenlieu_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            // Không xử lý khi nhấn vào tiêu đề cột
            if (e.RowIndex < 0)
                return;

            try
            {
                // Lấy dòng đang được chọn
                DataGridViewRow row =
                    dataGridViewNguyenlieu.Rows[e.RowIndex];

                // Chuyển về chế độ chỉnh sửa nguyên liệu có sẵn
                dangThemNguyenLieu = false;

                // 1. Hiển thị mã nguyên liệu
                txtManl.Text = Convert.ToString(
                    row.Cells["MaNguyenLieu"].Value
                );

                // 2. Hiển thị tên nguyên liệu
                txtTennl.Text = Convert.ToString(
                    row.Cells["TenNguyenLieu"].Value
                );

                // 3. Hiển thị đơn vị tính
                string donVi = Convert.ToString(
                    row.Cells["DonViTinh"].Value
                );

                // Nếu đơn vị chưa có trong ComboBox thì bổ sung
                if (!cboDonvitinh.Items.Contains(donVi))
                {
                    cboDonvitinh.Items.Add(donVi);
                }

                cboDonvitinh.SelectedItem = donVi;

                // 4. Hiển thị số lượng tồn
                nudTonbd.Value = Convert.ToDecimal(
                    row.Cells["SoLuongTon"].Value
                );

                // 5. Hiển thị mức tồn tối thiểu
                nudMuctt.Value = Convert.ToDecimal(
                    row.Cells["MucTonToiThieu"].Value
                );

                // 6. Hiển thị trạng thái sử dụng
                chkDangsudung.Checked = Convert.ToBoolean(
                    row.Cells["TrangThaiSuDung"].Value
                );

                // Không cho sửa tồn kho trực tiếp
                nudTonbd.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể hiển thị thông tin nguyên liệu.\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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
            // Xóa nội dung các ô nhập
            txtManl.Clear();
            txtTennl.Clear();

            // Đặt lại đơn vị tính
            cboDonvitinh.SelectedIndex = -1;
            cboDonvitinh.Text = "";

            // Đặt lại số lượng
            nudTonbd.Value = 0;
            nudMuctt.Value = 0;

            // Mặc định nguyên liệu đang sử dụng
            chkDangsudung.Checked = true;

            // Chuyển sang chế độ nhập mới
            dangThemNguyenLieu = false;

            // Mã nguyên liệu do chương trình quản lý
            txtManl.Enabled = false;

            // Cho phép nhập thông tin
            txtTennl.Enabled = true;
            cboDonvitinh.Enabled = true;
            nudMuctt.Enabled = true;
            nudTonbd.Enabled = true;

            // Đưa con trỏ về ô tên nguyên liệu
            txtTennl.Focus();

            // Bỏ chọn dòng trong bảng
            dataGridViewNguyenlieu.ClearSelection();
        }
        private void btnNhapmoi_Click(object sender, EventArgs e)
        {
            LamMoiThongTinNguyenLieu();
            // Chỉ khi nhấn Nhập mới thì mới chuyển sang chế độ thêm
            dangThemNguyenLieu = true;

            // Cho phép nhập tồn ban đầu
            nudTonbd.Enabled = true;
        }

        private void TaiDanhSachNguyenLieu()
        {
            try
            {
                DataTable dt = NguyenLieuDAL.LayDanhSach(
                    txtTim.Text.Trim(),
                    chkChecknl.Checked
                );

                dataGridViewNguyenlieu.DataSource = dt;

                // Không tự động chọn dòng đầu tiên
                dataGridViewNguyenlieu.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách nguyên liệu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra tên nguyên liệu
            string ten = txtTennl.Text.Trim();

            if (string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Vui lòng nhập tên nguyên liệu!");
                txtTennl.Focus();
                return;
            }

            // Kiểm tra đơn vị tính
            string donVi = cboDonvitinh.Text.Trim();

            if (string.IsNullOrWhiteSpace(donVi))
            {
                MessageBox.Show("Vui lòng chọn đơn vị tính!");
                cboDonvitinh.Focus();
                return;
            }

            try
            {
                if (dangThemNguyenLieu)
                {
                    // Tạo mã nguyên liệu tự động
                    string ma = NguyenLieuDAL.TaoMaMoi();

                    // Thêm nguyên liệu mới
                    NguyenLieuDAL.Them(
                        ma,
                        ten,
                        donVi,
                        nudTonbd.Value,
                        nudMuctt.Value,
                        chkDangsudung.Checked
                    );

                    MessageBox.Show(
                        "Thêm nguyên liệu thành công!\nMã nguyên liệu: " + ma,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    // Lấy mã nguyên liệu đang chọn
                    string ma = txtManl.Text.Trim();

                    if (string.IsNullOrWhiteSpace(ma))
                    {
                        MessageBox.Show(
                            "Vui lòng chọn nguyên liệu cần cập nhật!"
                        );
                        return;
                    }

                    // Cập nhật thông tin
                    NguyenLieuDAL.CapNhat(
                        ma,
                        ten,
                        donVi,
                        nudMuctt.Value,
                        chkDangsudung.Checked
                    );

                    MessageBox.Show(
                        "Cập nhật nguyên liệu thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }

                // Tải lại danh sách
                NapDanhSachNguyenLieu();

                // Xóa trắng thông tin sau khi lưu
                LamMoiThongTinNguyenLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi lưu nguyên liệu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtManl.Text.Trim();

            if (string.IsNullOrWhiteSpace(ma))
            {
                MessageBox.Show(
                    "Vui lòng chọn nguyên liệu cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn ngừng sử dụng nguyên liệu " + ma + "?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua == DialogResult.Yes)
            {
                try
                {
                    // Chuyển trạng thái nguyên liệu thành ngừng sử dụng
                    NguyenLieuDAL.NgungSuDung(ma);

                    MessageBox.Show(
                        "Đã ngừng sử dụng nguyên liệu thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Tải lại bảng
                    NapDanhSachNguyenLieu();

                    // Xóa thông tin bên phải
                    LamMoiThongTinNguyenLieu();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi ngừng sử dụng nguyên liệu: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void NapDanhSachPhieuNhap()
        {
            try
            {
                string trangThai = "";

                if (cboLocphieu.SelectedIndex > 0)
                {
                    trangThai = cboLocphieu.SelectedItem.ToString();
                }

                DataTable dt = PhieuNhapDAL.LayDanhSachPhieuNhap(trangThai);

                dataGridViewPhieunhap.DataSource = dt;

                dataGridViewPhieunhap.ReadOnly = true;
                dataGridViewPhieunhap.AllowUserToAddRows = false;
                dataGridViewPhieunhap.AllowUserToDeleteRows = false;
                dataGridViewPhieunhap.RowHeadersVisible = false;

                dataGridViewPhieunhap.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dataGridViewPhieunhap.MultiSelect = false;

                dataGridViewPhieunhap.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                // Đổi tên tiêu đề cột
                dataGridViewPhieunhap.Columns["MaPhieuNhap"].HeaderText =
                    "Mã phiếu";

                dataGridViewPhieunhap.Columns["NgayLap"].HeaderText =
                    "Ngày lập";

                dataGridViewPhieunhap.Columns["MaNhanVien"].HeaderText =
                    "Mã nhân viên";

                dataGridViewPhieunhap.Columns["TrangThaiPhieu"].HeaderText =
                    "Trạng thái";

                dataGridViewPhieunhap.Columns["GhiChu"].HeaderText =
                    "Ghi chú";

                dataGridViewPhieunhap.Columns["TongTien"].HeaderText =
                    "Tổng tiền";

                // Định dạng ngày
                dataGridViewPhieunhap.Columns["NgayLap"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                // Định dạng tiền
                dataGridViewPhieunhap.Columns["TongTien"]
                    .DefaultCellStyle.Format = "N0";

                dataGridViewPhieunhap.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách phiếu nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void KhoiTaoTabPhieuNhap()
        {
            // ComboBox lọc trạng thái phiếu
            cboLocphieu.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboLocphieu.Items.Clear();

            cboLocphieu.Items.Add("Tất cả");

            DataTable dtTrangThai =
                PhieuNhapDAL.LayDanhSachTrangThai();

            foreach (DataRow row in dtTrangThai.Rows)
            {
                string trangThai =
                    Convert.ToString(row["TrangThaiPhieu"]);

                if (!cboLocphieu.Items.Contains(trangThai))
                    cboLocphieu.Items.Add(trangThai);
            }

            cboLocphieu.SelectedIndex = 0;

            // ComboBox nguyên liệu
            cboNguyenlieu.DropDownStyle =
                ComboBoxStyle.DropDownList;

            DataTable dtNguyenLieu =
                PhieuNhapDAL.LayDanhSachNguyenLieu();

            cboNguyenlieu.DataSource = dtNguyenLieu;
            cboNguyenlieu.DisplayMember = "TenHienThi";
            cboNguyenlieu.ValueMember = "MaNguyenLieu";
            cboNguyenlieu.SelectedIndex = -1;

            // Thiết lập số lượng
            nudSL.Minimum = 0;
            nudSL.Maximum = 100000000;
            nudSL.DecimalPlaces = 3;
            nudSL.ThousandsSeparator = true;

            // Thiết lập đơn giá
            nudGia.Minimum = 0;
            nudGia.Maximum = 100000000;
            nudGia.DecimalPlaces = 2;
            nudGia.ThousandsSeparator = true;

            // Thiết lập bảng chi tiết
            dataGridViewNl.AutoGenerateColumns = true;
            dataGridViewNl.ReadOnly = true;
            dataGridViewNl.AllowUserToAddRows = false;
            dataGridViewNl.AllowUserToDeleteRows = false;
            dataGridViewNl.RowHeadersVisible = false;

            dataGridViewNl.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridViewNl.MultiSelect = false;

            dataGridViewNl.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void GanSuKienPhieuNhap()
        {
            cboLocphieu.SelectedIndexChanged +=
                CboLocphieu_SelectedIndexChanged;

            dataGridViewPhieunhap.CellClick +=
                DataGridViewPhieunhap_CellClick;

            btnPhieunhapmoi.Click +=
                BtnPhieunhapMoi_Click;

            btnThemdong.Click +=
                BtnThemdong_Click;

            btnXoadong.Click +=
                BtnXoadong_Click;

            txtGhichuphieu.Leave +=
                TxtGhichuphieu_Leave;
        }
        private void CboLocphieu_SelectedIndexChanged(
    object sender, EventArgs e)
        {
            NapDanhSachPhieuNhap();
        }
        
        private void TxtGhichuphieu_Leave(
    object sender, EventArgs e)
        {
            if (!phieuNhapDangMo ||
                string.IsNullOrWhiteSpace(maPhieuNhapDangChon))
                return;

            try
            {
                PhieuNhapDAL.CapNhatGhiChu(
                    maPhieuNhapDangChon,
                    txtGhichuphieu.Text.Trim()
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu ghi chú: " + ex.Message
                );
            }
        }

        private void NapChiTietPhieuNhap(string maPhieu)
        {
            try
            {
                DataTable dt =
                    PhieuNhapDAL.LayChiTietPhieuNhap(maPhieu);

                dataGridViewNl.DataSource = dt;

                dataGridViewNl.ReadOnly = true;
                dataGridViewNl.AllowUserToAddRows = false;
                dataGridViewNl.AllowUserToDeleteRows = false;
                dataGridViewNl.RowHeadersVisible = false;

                dataGridViewNl.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dataGridViewNl.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                // Đặt tên tiêu đề các cột
                dataGridViewNl.Columns["MaNguyenLieu"].HeaderText =
                    "Mã nguyên liệu";

                dataGridViewNl.Columns["TenNguyenLieu"].HeaderText =
                    "Tên nguyên liệu";

                dataGridViewNl.Columns["DonViTinh"].HeaderText =
                    "Đơn vị tính";

                dataGridViewNl.Columns["SoLuong"].HeaderText =
                    "Số lượng";

                dataGridViewNl.Columns["DonGiaNhap"].HeaderText =
                    "Đơn giá";

                dataGridViewNl.Columns["ThanhTien"].HeaderText =
                    "Thành tiền";

                dataGridViewNl.Columns["SoLuong"]
                    .DefaultCellStyle.Format = "N3";

                dataGridViewNl.Columns["DonGiaNhap"]
                    .DefaultCellStyle.Format = "N2";

                dataGridViewNl.Columns["ThanhTien"]
                    .DefaultCellStyle.Format = "N2";

                dataGridViewNl.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi hiển thị chi tiết phiếu nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void DataGridViewPhieunhap_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row =
                    dataGridViewPhieunhap.Rows[e.RowIndex];

                // Lấy mã phiếu
                maPhieuNhapDangChon = Convert.ToString(
                    row.Cells["MaPhieuNhap"].Value
                );

                // Lấy trạng thái phiếu
                string trangThai = Convert.ToString(
                    row.Cells["TrangThaiPhieu"].Value
                );

                // Chỉ phiếu NHAP mới được chỉnh sửa
                phieuNhapDangMo = trangThai == "NHAP";

                // Hiển thị ghi chú
                txtGhichuphieu.Text =
                    row.Cells["GhiChu"].Value == DBNull.Value
                    ? ""
                    : Convert.ToString(row.Cells["GhiChu"].Value);

                // Hiển thị chi tiết nguyên liệu
                NapChiTietPhieuNhap(maPhieuNhapDangChon);

                // Cho phép hoặc khóa thao tác
                txtGhichuphieu.Enabled = phieuNhapDangMo;
                cboNguyenlieu.Enabled = phieuNhapDangMo;
                nudSL.Enabled = phieuNhapDangMo;
                nudGia.Enabled = phieuNhapDangMo;

                btnThemdong.Enabled = phieuNhapDangMo;
                btnXoadong.Enabled = phieuNhapDangMo;

             
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi chọn phiếu nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnPhieunhapMoi_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                // Kiểm tra nhân viên đăng nhập
                string maNhanVien = UserSession.MaNhanVien;

                if (string.IsNullOrWhiteSpace(maNhanVien))
                {
                    MessageBox.Show(
                        "Không xác định được nhân viên đang đăng nhập."
                    );
                    return;
                }

                // Tạo phiếu nhập mới
                string maPhieu =
                    PhieuNhapDAL.TaoPhieuNhapMoi(
                        maNhanVien,
                        txtGhichuphieu.Text.Trim()
                    );

                // Lưu mã phiếu hiện tại
                maPhieuNhapDangChon = maPhieu;
                phieuNhapDangMo = true;

                // Làm mới khu vực nhập
                txtGhichuphieu.Clear();

                cboNguyenlieu.SelectedIndex = -1;
                nudSL.Value = 0;
                nudGia.Value = 0;

                // Hiển thị bảng chi tiết trống
                dataGridViewNl.DataSource = null;

                // Cho phép chỉnh sửa
                txtGhichuphieu.Enabled = true;
                cboNguyenlieu.Enabled = true;
                nudSL.Enabled = true;
                nudGia.Enabled = true;

                btnThemdong.Enabled = true;
                btnXoadong.Enabled = true;

                // Hiển thị tất cả phiếu
                if (cboLocphieu.Items.Count > 0)
                    cboLocphieu.SelectedIndex = 0;

                NapDanhSachPhieuNhap();

                MessageBox.Show(
                    "Tạo phiếu nhập thành công!\nMã phiếu: " + maPhieu,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tạo phiếu nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnThemdong_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra đã chọn phiếu nhập chưa
                if (string.IsNullOrWhiteSpace(maPhieuNhapDangChon))
                {
                    MessageBox.Show(
                        "Vui lòng tạo mới hoặc chọn một phiếu nhập!"
                    );
                    return;
                }

                // Kiểm tra trạng thái phiếu trong database
                if (!PhieuNhapDAL.KiemTraPhieuNhapDangNhap(
                    maPhieuNhapDangChon))
                {
                    phieuNhapDangMo = false;

                    MessageBox.Show(
                        "Phiếu đã được xác nhận hoặc hủy. Không thể thêm nguyên liệu."
                    );
                    return;
                }

                // Kiểm tra đã chọn nguyên liệu chưa
                if (cboNguyenlieu.SelectedIndex < 0 ||
                    cboNguyenlieu.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Vui lòng chọn nguyên liệu cần nhập!"
                    );
                    cboNguyenlieu.Focus();
                    return;
                }

                // Kiểm tra số lượng
                if (nudSL.Value <= 0)
                {
                    MessageBox.Show(
                        "Số lượng nhập phải lớn hơn 0!"
                    );
                    nudSL.Focus();
                    return;
                }

                // Kiểm tra đơn giá
                if (nudGia.Value <= 0)
                {
                    MessageBox.Show(
                        "Đơn giá nhập phải lớn hơn 0!"
                    );
                    nudGia.Focus();
                    return;
                }

                string maNguyenLieu =
                    Convert.ToString(cboNguyenlieu.SelectedValue);

                // Không cho thêm trùng nguyên liệu trong cùng phiếu
                foreach (DataGridViewRow row in dataGridViewNl.Rows)
                {
                    if (row.Cells["MaNguyenLieu"].Value != null &&
                        Convert.ToString(
                            row.Cells["MaNguyenLieu"].Value
                        ) == maNguyenLieu)
                    {
                        MessageBox.Show(
                            "Nguyên liệu này đã có trong phiếu nhập. " +
                            "Vui lòng xóa dòng cũ trước khi thêm lại."
                        );
                        return;
                    }
                }

                // Lưu chi tiết phiếu nhập
                PhieuNhapDAL.ThemChiTiet(
                    maPhieuNhapDangChon,
                    maNguyenLieu,
                    nudSL.Value,
                    nudGia.Value
                );

                MessageBox.Show(
                    "Thêm nguyên liệu vào phiếu nhập thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Tải lại chi tiết phiếu
                NapChiTietPhieuNhap(maPhieuNhapDangChon);

                // Cập nhật lại tổng tiền trên danh sách phiếu
                NapDanhSachPhieuNhap();

                // Đặt lại ô nhập
                cboNguyenlieu.SelectedIndex = -1;
                nudSL.Value = 0;
                nudGia.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm nguyên liệu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BtnXoadong_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra đã chọn phiếu chưa
                if (string.IsNullOrWhiteSpace(maPhieuNhapDangChon))
                {
                    MessageBox.Show(
                        "Vui lòng chọn phiếu nhập!"
                    );
                    return;
                }

                // Kiểm tra trạng thái phiếu
                if (!PhieuNhapDAL.KiemTraPhieuNhapDangNhap(
                    maPhieuNhapDangChon))
                {
                    MessageBox.Show(
                        "Phiếu không còn ở trạng thái nháp. Không thể xóa dòng."
                    );
                    return;
                }

                // Kiểm tra đã chọn dòng trong bảng chi tiết chưa
                if (dataGridViewNl.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Vui lòng chọn nguyên liệu cần xóa!"
                    );
                    return;
                }

                string maNguyenLieu = Convert.ToString(
                    dataGridViewNl.CurrentRow.Cells["MaNguyenLieu"].Value
                );

                DialogResult ketQua = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa nguyên liệu " +
                    maNguyenLieu + " khỏi phiếu nhập?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (ketQua == DialogResult.Yes)
                {
                    PhieuNhapDAL.XoaChiTiet(
                        maPhieuNhapDangChon,
                        maNguyenLieu
                    );

                    MessageBox.Show(
                        "Đã xóa nguyên liệu khỏi phiếu nhập!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Cập nhật bảng chi tiết
                    NapChiTietPhieuNhap(maPhieuNhapDangChon);

                    // Cập nhật tổng tiền
                    NapDanhSachPhieuNhap();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa nguyên liệu: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void NapDanhSachBienDongKho()
        {
            try
            {
                DateTime tuNgay = dtpTungay.Value.Date;
                DateTime denNgay = dtpDenngay.Value.Date;

                string loaiBienDong =
                    cboLoaibiendong.SelectedItem == null
                    ? "Tất cả"
                    : cboLoaibiendong.SelectedItem.ToString();

                // Lấy dữ liệu thông qua BienDongKhoDAL
                DataTable dt =
                    BienDongKhoDAL.LayDanhSachBienDongKho(
                        tuNgay,
                        denNgay,
                        loaiBienDong
                    );

                // Hiển thị lên DataGridView
                dataGridViewBiendongkho.DataSource = dt;

                // Định dạng các cột
                DinhDangCotBienDongKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách biến động kho:\n\n"
                    + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void BtnTracuu_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTungay.Value.Date;
            DateTime denNgay = dtpDenngay.Value.Date;

            // Kiểm tra khoảng thời gian
            if (tuNgay > denNgay)
            {
                MessageBox.Show(
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            NapDanhSachBienDongKho();

            if (dataGridViewBiendongkho.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không tìm thấy biến động kho phù hợp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        private void GanSuKienBienDongKho()
        {
            btnTracuu.Click -= BtnTracuu_Click;

            btnTracuu.Click += BtnTracuu_Click;
        }
        private void KhoiTaoTabBienDongKho()
        {
            // Định dạng ngày bắt đầu
            dtpTungay.Format = DateTimePickerFormat.Custom;
            dtpTungay.CustomFormat = "dd/MM/yyyy";

            // Định dạng ngày kết thúc
            dtpDenngay.Format = DateTimePickerFormat.Custom;
            dtpDenngay.CustomFormat = "dd/MM/yyyy";

            // Mặc định lấy 30 ngày gần nhất
            dtpTungay.Value = DateTime.Today.AddDays(-30);
            dtpDenngay.Value = DateTime.Today;

            // Khởi tạo ComboBox
            cboLoaibiendong.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboLoaibiendong.Items.Clear();

            cboLoaibiendong.Items.Add("Tất cả");
            cboLoaibiendong.Items.Add("NHAP");
            cboLoaibiendong.Items.Add("XUAT");
            cboLoaibiendong.Items.Add("DIEU_CHINH_TANG");
            cboLoaibiendong.Items.Add("DIEU_CHINH_GIAM");

            cboLoaibiendong.SelectedIndex = 0;

            // Cấu hình DataGridView
            dataGridViewBiendongkho.AutoGenerateColumns = true;
            dataGridViewBiendongkho.ReadOnly = true;

            dataGridViewBiendongkho.AllowUserToAddRows = false;
            dataGridViewBiendongkho.AllowUserToDeleteRows = false;

            dataGridViewBiendongkho.RowHeadersVisible = false;

            dataGridViewBiendongkho.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridViewBiendongkho.MultiSelect = false;

            dataGridViewBiendongkho.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            dataGridViewBiendongkho.ScrollBars = ScrollBars.Both;

            dataGridViewBiendongkho.BackgroundColor = Color.White;

            // Màu tiêu đề
            dataGridViewBiendongkho.EnableHeadersVisualStyles = false;

            dataGridViewBiendongkho.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(55, 48, 46);

            dataGridViewBiendongkho.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dataGridViewBiendongkho.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dataGridViewBiendongkho.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Màu nội dung
            dataGridViewBiendongkho.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dataGridViewBiendongkho.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 250);

            dataGridViewBiendongkho.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 120, 215);

            dataGridViewBiendongkho.DefaultCellStyle.SelectionForeColor =
                Color.White;
        }
        
        private void DinhDangCotBienDongKho()
        {
            DataGridView dgv = dataGridViewBiendongkho;

            DoiTenCotBD("ThoiGian", "Thời gian");
            DoiTenCotBD("MaBienDong", "Mã biến động");
            DoiTenCotBD("LoaiBienDong", "Loại biến động");
            DoiTenCotBD("MaNguyenLieu", "Mã nguyên liệu");
            DoiTenCotBD("TenNguyenLieu", "Tên nguyên liệu");
            DoiTenCotBD("SoLuong", "Số lượng");
            DoiTenCotBD("DonViTinh", "Đơn vị tính");
            DoiTenCotBD("MaPhieuNhap", "Mã phiếu nhập");
            DoiTenCotBD("MaMon", "Mã món");
            DoiTenCotBD("LanGoi", "Lần gọi");
            DoiTenCotBD("MaPhieu", "Mã phiếu gọi món");
            DoiTenCotBD("MaPhieuKiemKe", "Mã phiếu kiểm kê");
            DoiTenCotBD("LyDoChenhLech", "Lý do điều chỉnh");

            // Định dạng ngày giờ
            if (dgv.Columns.Contains("ThoiGian"))
            {
                dgv.Columns["ThoiGian"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            }

            // Định dạng số lượng
            if (dgv.Columns.Contains("SoLuong"))
            {
                dgv.Columns["SoLuong"]
                    .DefaultCellStyle.Format = "N3";
            }

            // Đặt độ rộng
            DatDoRongBD("ThoiGian", 145);
            DatDoRongBD("MaBienDong", 110);
            DatDoRongBD("LoaiBienDong", 145);
            DatDoRongBD("MaNguyenLieu", 110);
            DatDoRongBD("TenNguyenLieu", 160);
            DatDoRongBD("SoLuong", 90);
            DatDoRongBD("DonViTinh", 80);
            DatDoRongBD("MaPhieuNhap", 120);
            DatDoRongBD("MaMon", 90);
            DatDoRongBD("LanGoi", 70);
            DatDoRongBD("MaPhieu", 120);
            DatDoRongBD("MaPhieuKiemKe", 140);
            DatDoRongBD("LyDoChenhLech", 200);
        }

        private void DoiTenCotBD(string tenCot, string tieuDe)
        {
            if (dataGridViewBiendongkho.Columns.Contains(tenCot))
            {
                dataGridViewBiendongkho.Columns[tenCot].HeaderText =
                    tieuDe;
            }
        }

        private void DatDoRongBD(string tenCot, int doRong)
        {
            if (dataGridViewBiendongkho.Columns.Contains(tenCot))
            {
                dataGridViewBiendongkho.Columns[tenCot].Width =
                    doRong;
            }
        }
        private void KhoiTaoTabKiemKe()
        {
            // 1. ComboBox lọc phiếu kiểm kê
            cboLockiemke.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboLockiemke.Items.Clear();

            cboLockiemke.Items.Add("Tất cả");
            cboLockiemke.Items.Add("NHAP");
            cboLockiemke.Items.Add("DA_XAC_NHAN");
            cboLockiemke.Items.Add("DA_HUY");

            cboLockiemke.SelectedIndex = 0;

            // 2. ComboBox chọn nguyên liệu
            cboNguyenlieukk.DropDownStyle =
                ComboBoxStyle.DropDownList;

            DataTable dtNguyenLieu =
                KiemKeDAL.LayDanhSachNguyenLieu();

            cboNguyenlieukk.DataSource = dtNguyenLieu;
            cboNguyenlieukk.DisplayMember = "TenHienThi";
            cboNguyenlieukk.ValueMember = "MaNguyenLieu";
            cboNguyenlieukk.SelectedIndex = -1;

            // 3. Số lượng thực tế
            nudSlthucte.Minimum = 0;
            nudSlthucte.Maximum = 999999999;
            nudSlthucte.DecimalPlaces = 3;
            nudSlthucte.Increment = 1;
            nudSlthucte.ThousandsSeparator = true;

            // 4. Cấu hình bảng danh sách phiếu
            dataGridViewKiemke.AutoGenerateColumns = true;
            dataGridViewKiemke.ReadOnly = true;
            dataGridViewKiemke.AllowUserToAddRows = false;
            dataGridViewKiemke.AllowUserToDeleteRows = false;
            dataGridViewKiemke.RowHeadersVisible = false;

            dataGridViewKiemke.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridViewKiemke.MultiSelect = false;
            dataGridViewKiemke.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // 5. Cấu hình bảng chi tiết
            dataGridViewChitietkk.AutoGenerateColumns = true;
            dataGridViewChitietkk.ReadOnly = true;
            dataGridViewChitietkk.AllowUserToAddRows = false;
            dataGridViewChitietkk.AllowUserToDeleteRows = false;
            dataGridViewChitietkk.RowHeadersVisible = false;

            dataGridViewChitietkk.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridViewChitietkk.MultiSelect = false;
            dataGridViewChitietkk.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // 6. Định dạng màu bảng
            CauHinhMauBangKiemKe(dataGridViewKiemke);
            CauHinhMauBangKiemKe(dataGridViewChitietkk);

            // 7. Ban đầu chưa có phiếu được chọn
            maPhieuKiemKeDangChon = "";
            phieuKiemKeDangMo = false;

            CapNhatTrangThaiKiemKe();
        }
        private void CauHinhMauBangKiemKe(
    DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;

            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(55, 48, 46);

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgv.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 247, 250);

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(225, 235, 245);

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgv.RowTemplate.Height = 26;
            dgv.ColumnHeadersHeight = 32;
        }
        private void GanSuKienKiemKe()
        {
            cboLockiemke.SelectedIndexChanged -=
                CboLockiemke_SelectedIndexChanged;

            cboLockiemke.SelectedIndexChanged +=
                CboLockiemke_SelectedIndexChanged;

            btnPhieukiemmoi.Click -=
                btnPhieukiemmoi_Click;

            btnPhieukiemmoi.Click +=
                btnPhieukiemmoi_Click;

            btnThemcapnhat.Click -=
                BtnThemcapnhat_Click;

            btnThemcapnhat.Click +=
                BtnThemcapnhat_Click;

            btnXoadongkk.Click -=
                BtnXoadongkk_Click;

            btnXoadongkk.Click +=
                BtnXoadongkk_Click;

            dataGridViewKiemke.CellClick -=
                DataGridViewKiemke_CellClick;

            dataGridViewKiemke.CellClick +=
                DataGridViewKiemke_CellClick;

            dataGridViewChitietkk.CellClick -=
                DataGridViewChitietkk_CellClick;

            dataGridViewChitietkk.CellClick +=
                DataGridViewChitietkk_CellClick;

            txtGhichukk.Leave -=
                TxtGhichukk_Leave;

            txtGhichukk.Leave +=
                TxtGhichukk_Leave;

        }
        private void NapDanhSachPhieuKiemKe()
        {
            try
            {
                string trangThai = "";

                if (cboLockiemke.SelectedIndex > 0)
                {
                    trangThai =
                        cboLockiemke.SelectedItem.ToString();
                }

                DataTable dt =
                    KiemKeDAL.LayDanhSachPhieuKiemKe(
                        trangThai
                    );

                dataGridViewKiemke.DataSource = dt;

                dataGridViewKiemke.Columns[
                    "MaPhieuKiemKe"
                ].HeaderText = "Mã phiếu";

                dataGridViewKiemke.Columns[
                    "NgayLap"
                ].HeaderText = "Ngày lập";

                dataGridViewKiemke.Columns[
                    "TenNhanVien"
                ].HeaderText = "Nhân viên";

                dataGridViewKiemke.Columns[
                    "TrangThaiPhieu"
                ].HeaderText = "Trạng thái";

                dataGridViewKiemke.Columns[
                    "GhiChu"
                ].HeaderText = "Ghi chú";

                dataGridViewKiemke.Columns[
                    "NgayLap"
                ].DefaultCellStyle.Format =
                    "dd/MM/yyyy HH:mm";

                dataGridViewKiemke.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách phiếu kiểm kê:\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void NapChiTietKiemKe(string maPhieu)
        {
            try
            {
                DataTable dt =
                    KiemKeDAL.LayChiTietKiemKe(maPhieu);

                dataGridViewChitietkk.DataSource = dt;

                dataGridViewChitietkk.Columns[
                    "MaNguyenLieu"
                ].HeaderText = "Mã nguyên liệu";

                dataGridViewChitietkk.Columns[
                    "TenNguyenLieu"
                ].HeaderText = "Tên nguyên liệu";

                dataGridViewChitietkk.Columns[
                    "DonViTinh"
                ].HeaderText = "Đơn vị tính";

                dataGridViewChitietkk.Columns[
                    "SoLuongHeThong"
                ].HeaderText = "Tồn hệ thống";

                dataGridViewChitietkk.Columns[
                    "SoLuongThucTe"
                ].HeaderText = "Thực tế";

                dataGridViewChitietkk.Columns[
                    "ChenhLech"
                ].HeaderText = "Chênh lệch";

                dataGridViewChitietkk.Columns[
                    "LyDoChenhLech"
                ].HeaderText = "Lý do";

                dataGridViewChitietkk.Columns[
                    "SoLuongHeThong"
                ].DefaultCellStyle.Format = "N3";

                dataGridViewChitietkk.Columns[
                    "SoLuongThucTe"
                ].DefaultCellStyle.Format = "N3";

                dataGridViewChitietkk.Columns[
                    "ChenhLech"
                ].DefaultCellStyle.Format = "N3";

                dataGridViewChitietkk.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải chi tiết kiểm kê:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void CapNhatTrangThaiKiemKe()
        {
            txtGhichukk.Enabled = phieuKiemKeDangMo;
            cboNguyenlieukk.Enabled = phieuKiemKeDangMo;
            nudSlthucte.Enabled = phieuKiemKeDangMo;
            txtLydo.Enabled = phieuKiemKeDangMo;

            btnThemcapnhat.Enabled = phieuKiemKeDangMo;
            btnXoadongkk.Enabled = phieuKiemKeDangMo;

            btnXacnhankk.Enabled = phieuKiemKeDangMo;
        }
        private void DataGridViewKiemke_CellClick(
    object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row =
                    dataGridViewKiemke.Rows[e.RowIndex];

                // Lấy mã phiếu đang chọn
                maPhieuKiemKeDangChon =
                    Convert.ToString(
                        row.Cells["MaPhieuKiemKe"].Value
                    );

                // Lấy trạng thái phiếu
                string trangThai =
                    Convert.ToString(
                        row.Cells["TrangThaiPhieu"].Value
                    );

                // Chỉ phiếu NHAP được sửa
                phieuKiemKeDangMo =
                    trangThai == "NHAP";

                // Hiển thị ghi chú
                txtGhichukk.Text =
                    row.Cells["GhiChu"].Value == DBNull.Value
                    ? ""
                    : Convert.ToString(
                        row.Cells["GhiChu"].Value
                    );

                // Hiển thị chi tiết phiếu
                NapChiTietKiemKe(
                    maPhieuKiemKeDangChon
                );

                // Cập nhật giao diện
                CapNhatTrangThaiKiemKe();

                // Xóa thông tin đang nhập dở
                LamMoiChiTietKiemKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi chọn phiếu kiểm kê:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void LamMoiChiTietKiemKe()
        {
            cboNguyenlieukk.SelectedIndex = -1;

            nudSlthucte.Value = 0;

            txtLydo.Clear();

            dataGridViewChitietkk.ClearSelection();
        }
        private void CboLockiemke_SelectedIndexChanged(
    object sender,
    EventArgs e)
        {
            NapDanhSachPhieuKiemKe();

            // Xóa thông tin chi tiết đang hiển thị
            maPhieuKiemKeDangChon = "";
            phieuKiemKeDangMo = false;

            dataGridViewChitietkk.DataSource = null;

            txtGhichukk.Clear();

            LamMoiChiTietKiemKe();

            CapNhatTrangThaiKiemKe();
        }
        
        private void BtnThemcapnhat_Click(object sender, EventArgs e)
        {
            try
            {
                // Phải chọn phiếu kiểm kê trước
                if (string.IsNullOrWhiteSpace(
                    maPhieuKiemKeDangChon))
                {
                    MessageBox.Show(
                        "Vui lòng tạo mới hoặc chọn phiếu kiểm kê!"
                    );
                    return;
                }

                if (!phieuKiemKeDangMo)
                {
                    MessageBox.Show(
                        "Phiếu không còn ở trạng thái NHAP!"
                    );
                    return;
                }

                // Kiểm tra nguyên liệu
                if (cboNguyenlieukk.SelectedIndex < 0 ||
                    cboNguyenlieukk.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Vui lòng chọn nguyên liệu kiểm kê!"
                    );

                    cboNguyenlieukk.Focus();
                    return;
                }

                // Kiểm tra số lượng thực tế
                if (nudSlthucte.Value < 0)
                {
                    MessageBox.Show(
                        "Số lượng thực tế không được âm!"
                    );
                    return;
                }

                string maNguyenLieu =
                    Convert.ToString(
                        cboNguyenlieukk.SelectedValue
                    );

                string lyDo = txtLydo.Text.Trim();

                // Lưu hoặc cập nhật chi tiết kiểm kê
                KiemKeDAL.ThemHoacCapNhatChiTiet(
                    maPhieuKiemKeDangChon,
                    maNguyenLieu,
                    nudSlthucte.Value,
                    lyDo,
                    UserSession.MaNhanVien
                );

                MessageBox.Show(
                    "Đã lưu thông tin kiểm kê nguyên liệu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Tải lại bảng chi tiết
                NapChiTietKiemKe(
                    maPhieuKiemKeDangChon
                );

                // Xóa ô nhập
                LamMoiChiTietKiemKe();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm/cập nhật kiểm kê:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void DataGridViewChitietkk_CellClick(
    object sender,
    DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                if (!phieuKiemKeDangMo)
                    return;

                DataGridViewRow row =
                    dataGridViewChitietkk.Rows[e.RowIndex];

                string maNguyenLieu =
                    Convert.ToString(
                        row.Cells["MaNguyenLieu"].Value
                    );

                cboNguyenlieukk.SelectedValue =
                    maNguyenLieu;

                nudSlthucte.Value =
                    Convert.ToDecimal(
                        row.Cells["SoLuongThucTe"].Value
                    );

                txtLydo.Text =
                    row.Cells["LyDoChenhLech"].Value == DBNull.Value
                    ? ""
                    : Convert.ToString(
                        row.Cells["LyDoChenhLech"].Value
                    );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể hiển thị chi tiết nguyên liệu:\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void BtnXoadongkk_Click(
    object sender,
    EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(
                    maPhieuKiemKeDangChon))
                {
                    MessageBox.Show(
                        "Vui lòng chọn phiếu kiểm kê!"
                    );
                    return;
                }

                if (!phieuKiemKeDangMo)
                {
                    MessageBox.Show(
                        "Phiếu đã được xác nhận hoặc hủy. " +
                        "Không thể xóa dòng!"
                    );
                    return;
                }

                if (dataGridViewChitietkk.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Vui lòng chọn nguyên liệu cần xóa!"
                    );
                    return;
                }

                string maNL = Convert.ToString(
                    dataGridViewChitietkk.CurrentRow
                        .Cells["MaNguyenLieu"].Value
                );

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa nguyên liệu " +
                    maNL + " khỏi phiếu kiểm kê?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                    return;

                KiemKeDAL.XoaChiTiet(
                    maPhieuKiemKeDangChon,
                    maNL,
                    UserSession.MaNhanVien
                );

                NapChiTietKiemKe(
                    maPhieuKiemKeDangChon
                );

                LamMoiChiTietKiemKe();

                MessageBox.Show(
                    "Đã xóa nguyên liệu khỏi phiếu kiểm kê!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa dòng kiểm kê:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void TxtGhichukk_Leave(
    object sender,
    EventArgs e)
        {
            if (!phieuKiemKeDangMo ||
                string.IsNullOrWhiteSpace(
                    maPhieuKiemKeDangChon))
                return;

            try
            {
                KiemKeDAL.CapNhatGhiChu(
                    maPhieuKiemKeDangChon,
                    txtGhichukk.Text.Trim(),
                    UserSession.MaNhanVien
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu ghi chú:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void BtnXacNhanKiemKe_Click(
    object sender,
    EventArgs e)
        {
            try
            {
                // Phải chọn phiếu
                if (string.IsNullOrWhiteSpace(
                    maPhieuKiemKeDangChon))
                {
                    MessageBox.Show(
                        "Vui lòng chọn phiếu kiểm kê cần xác nhận!"
                    );
                    return;
                }

                if (!phieuKiemKeDangMo)
                {
                    MessageBox.Show(
                        "Phiếu không còn ở trạng thái NHAP!"
                    );
                    return;
                }

                // Phiếu phải có ít nhất một nguyên liệu
                if (dataGridViewChitietkk.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Phiếu kiểm kê chưa có nguyên liệu. " +
                        "Không thể xác nhận!"
                    );
                    return;
                }

                // Hỏi xác nhận
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xác nhận phiếu kiểm kê " +
                    maPhieuKiemKeDangChon + "?\n\n" +
                    "Sau khi xác nhận, số lượng tồn kho sẽ được " +
                    "cập nhật theo kết quả kiểm đếm thực tế.\n" +
                    "Phiếu sẽ không thể chỉnh sửa hoặc xác nhận lại.",
                    "Xác nhận kiểm kê",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                    return;

                // Xác nhận tại DAL
                KiemKeDAL.XacNhanPhieuKiemKe(
                    maPhieuKiemKeDangChon,
                    UserSession.MaNhanVien
                );

                // Chuyển sang trạng thái đã xác nhận
                phieuKiemKeDangMo = false;

                CapNhatTrangThaiKiemKe();

                // Lưu lại mã phiếu đang xem
                string maPhieu = maPhieuKiemKeDangChon;

                // Chuyển bộ lọc về tất cả
                cboLockiemke.SelectedIndex = 0;

                NapDanhSachPhieuKiemKe();

                NapChiTietKiemKe(maPhieu);

                MessageBox.Show(
                    "Xác nhận kiểm kê thành công!\n" +
                    "Tồn kho đã được cập nhật và lịch sử " +
                    "biến động điều chỉnh đã được ghi nhận.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xác nhận phiếu kiểm kê:\n\n" +
                    ex.Message,
                    "Lỗi xác nhận kiểm kê",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void btnPhieukiemmoi_Click(object sender, EventArgs e)
        {
            try
            {
                string maNhanVien = UserSession.MaNhanVien;

                if (string.IsNullOrWhiteSpace(maNhanVien))
                {
                    MessageBox.Show(
                        "Không xác định được nhân viên đăng nhập."
                    );
                    return;
                }

                // Chuyển bộ lọc về Tất cả trước khi tạo
                if (cboLockiemke.SelectedIndex != 0)
                {
                    cboLockiemke.SelectedIndex = 0;
                }

                // Tạo phiếu kiểm kê mới
                string maPhieu =
                    KiemKeDAL.TaoPhieuKiemKeMoi(
                        maNhanVien,
                        txtGhichukk.Text.Trim()
                    );

                maPhieuKiemKeDangChon = maPhieu;
                phieuKiemKeDangMo = true;

                NapDanhSachPhieuKiemKe();

                // Chưa có chi tiết nguyên liệu
                dataGridViewChitietkk.DataSource = null;

                CapNhatTrangThaiKiemKe();
                LamMoiChiTietKiemKe();

                MessageBox.Show(
                    "Tạo phiếu kiểm kê thành công!\n" +
                    "Mã phiếu: " + maPhieu,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tạo phiếu kiểm kê:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


    }
}
