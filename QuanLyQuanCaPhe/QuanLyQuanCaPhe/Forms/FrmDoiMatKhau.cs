using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.Forms
{
    // Form đổi mật khẩu cho chính người đang đăng nhập (dựng bằng code, không cần Designer)
    public partial class FrmDoiMatKhau : Form
    {
        private TextBox txtCu;
        private TextBox txtMoi;
        private TextBox txtNhapLai;
        private Button btnLuu;
        private Button btnHuy;
        private CheckBox chkHien;

        public FrmDoiMatKhau()
        {
            this.Text = "Đổi mật khẩu";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(340, 195);
            this.Font = new Font("Segoe UI", 9.5F);

            txtCu = TaoOMatKhau("Mật khẩu hiện tại", 10);
            txtMoi = TaoOMatKhau("Mật khẩu mới (tối thiểu 6 ký tự)", 55);
            txtNhapLai = TaoOMatKhau("Nhập lại mật khẩu mới", 100);

            btnLuu = new Button();
            btnLuu.Text = "Lưu";
            btnLuu.SetBounds(150, 155, 80, 28);
            btnLuu.Click += btnLuu_Click;
            this.Controls.Add(btnLuu);

            btnHuy = new Button();
            btnHuy.Text = "Hủy";
            btnHuy.SetBounds(245, 155, 80, 28);
            btnHuy.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnHuy);

            chkHien = new CheckBox();
            chkHien.Text = "Hiện mật khẩu";
            chkHien.AutoSize = true;
            chkHien.Location = new Point(15, 159);
            chkHien.CheckedChanged += chkHien_CheckedChanged;
            this.Controls.Add(chkHien);

            this.AcceptButton = btnLuu;
            this.CancelButton = btnHuy;
            UiTheme.ApplyButtonTheme(this);
        }

        // Tạo 1 nhãn + 1 ô nhập mật khẩu, trả về ô nhập
        private TextBox TaoOMatKhau(string nhan, int top)
        {
            Label lbl = new Label();
            lbl.Text = nhan;
            lbl.AutoSize = true;
            lbl.Location = new Point(15, top);
            this.Controls.Add(lbl);

            TextBox txt = new TextBox();
            txt.SetBounds(15, top + 22, 310, 25);
            txt.UseSystemPasswordChar = true;
            txt.MaxLength = 50;
            this.Controls.Add(txt);
            return txt;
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
