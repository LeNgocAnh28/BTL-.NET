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

namespace QuanLyQuanCaPhe
{
    public partial class UcQuanLyKho : UserControl
    {
        // Đánh dấu đã khởi tạo giao diện nguyên liệu hay chưa
        private bool daKhoiTaoNguyenLieu = false;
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
        }
        private void TxtTim_TextChanged(object sender, EventArgs e)
        {
            NapDanhSachNguyenLieu();
        }

        private void ChkChecknl_CheckedChanged(object sender, EventArgs e)
        {
            NapDanhSachNguyenLieu();
        }


    }
}
