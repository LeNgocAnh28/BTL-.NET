using QuanLyQuanCaPhe.Data;
using QuanLyQuanCaPhe.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.Forms
{
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();
            // Mặc định ẩn mật khẩu
            txtMatKhau.UseSystemPasswordChar = true;

            // Nhấn Enter để đăng nhập
            this.AcceptButton = btnDangNhap;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            // Kiểm tra tên đăng nhập
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }
            // Kiểm tra mật khẩu
            if (string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            try
            {
                // Truy vấn thông tin tài khoản, nhân viên và vai trò
                string sql = @"SELECT TOP 1
                        tk.MaTaiKhoan, tk.TenDangNhap,
                        tk.MatKhau, tk.TrangThaiTaiKhoan,
                        tk.MaNhanVien, nv.HoTen AS TenNhanVien,
                        nv.TrangThaiLamViec, tk.MaVaiTro, vt.TenVaiTro
                    FROM dbo.TaiKhoan tk
                    INNER JOIN dbo.NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                    INNER JOIN dbo.VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro
                    WHERE tk.TenDangNhap = @TenDangNhap";

                DataTable dt = DatabaseHelper.GetData(sql, new SqlParameter("@TenDangNhap", tenDangNhap));

                // Không tìm thấy tài khoản
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                DataRow row = dt.Rows[0];


                // Lấy mật khẩu đã băm trong CSDL
                string matKhauDaBam =
                    Convert.ToString(row["MatKhau"]);

                // Xác minh mật khẩu bằng BCrypt
                bool matKhauHopLe =
                    PasswordHelper.VerifyPassword(
                        matKhau,
                        matKhauDaBam
                    );

                // Nếu mật khẩu không chính xác
                if (!matKhauHopLe)
                {
                    MessageBox.Show(
                        "Tên đăng nhập hoặc mật khẩu không chính xác",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                // Kiểm tra trạng thái tài khoản
                bool trangThaiTaiKhoan = Convert.ToBoolean(row["TrangThaiTaiKhoan"]);

                if (!trangThaiTaiKhoan)
                {
                    MessageBox.Show("Tài khoản đã bị khóa hoặc ngừng hoạt động", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra trạng thái nhân viên
                string trangThaiNhanVien = Convert.ToString(row["TrangThaiLamViec"]);

                if (trangThaiNhanVien != "DANG_LAM")
                {
                    MessageBox.Show("Nhân viên hiện không còn làm việc hoặc đang tạm nghỉ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    return;
                }

                // Lấy thông tin vai trò
                string maVaiTro = Convert.ToString(row["MaVaiTro"]);
                string tenVaiTro = Convert.ToString(row["TenVaiTro"]);

                // Kiểm tra vai trò hợp lệ
                if (maVaiTro != "VT01" && maVaiTro != "VT02" &&
                    maVaiTro != "VT03" && maVaiTro != "VT04")
                {
                    MessageBox.Show("Vai trò tài khoản không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lưu thông tin người đăng nhập
                UserSession.MaNhanVien = Convert.ToString(row["MaNhanVien"]);
                UserSession.TenNhanVien = Convert.ToString(row["TenNhanVien"]);
                UserSession.TenTaiKhoan = Convert.ToString(row["TenDangNhap"]);
                UserSession.MaVaiTro = maVaiTro;
                UserSession.TenVaiTro = tenVaiTro;
                // Thông báo đăng nhập thành công
                MessageBox.Show("Đăng nhập thành công!\n" + "Nhân viên: " + UserSession.TenNhanVien + "\nVai trò: " + UserSession.TenVaiTro, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Hide();
                using (FrmMain FrmMain = new FrmMain())
                {
                    FrmMain.ShowDialog();
                }

                // Khi FrmMain đóng, quay lại màn hình đăng nhập
                UserSession.Clear();

                txtTenDangNhap.Clear();
                txtMatKhau.Clear();

                this.Show();
                this.Activate();

                txtTenDangNhap.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
            txtMatKhau.Focus();
        }
    }
}
