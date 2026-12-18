using System;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.Forms
{
    // Form đổi mật khẩu cho chính người đang đăng nhập.
    // Giao diện nằm trong FrmDoiMatKhau.Designer.cs (xem/kéo thả được trong Design view).
    public partial class FrmDoiMatKhau : Form
    {
        public FrmDoiMatKhau()
        {
            InitializeComponent();
        }

        // Bật/tắt hiển thị ký tự cho cả 3 ô mật khẩu
        private void chkHien_CheckedChanged(object sender, EventArgs e)
        {
            bool an = !chkHien.Checked;
            txtCu.UseSystemPasswordChar = an;
            txtMoi.UseSystemPasswordChar = an;
            txtNhapLai.UseSystemPasswordChar = an;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMoi.Text != txtNhapLai.Text)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNhapLai.Focus();
                return;
            }

            try
            {
                AccountService.ChangeOwnPassword(txtCu.Text, txtMoi.Text);
                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
