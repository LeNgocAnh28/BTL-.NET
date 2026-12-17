using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.Functions
{
    // Giao diện dùng chung (màu, font, kiểu lưới, nút...) để các form đồng bộ với nhau.
    // Màu lấy theo giao diện hiện tại của hệ thống (nâu cà phê).
    internal static class UiTheme
    {
        public static readonly Color DarkBrown = Color.FromArgb(62, 39, 35);     // tiêu đề lưới
        public static readonly Color Brown = Color.FromArgb(93, 64, 55);         // nút chính
        public static readonly Color RowSelected = Color.FromArgb(235, 221, 210);// dòng đang chọn
        public static readonly Color Green = Color.FromArgb(46, 125, 50);        // lưu / mở
        public static readonly Color Red = Color.FromArgb(198, 40, 40);          // đóng / xóa / khóa
        public static readonly Color Grey = Color.FromArgb(117, 117, 117);       // nhập mới
        public static readonly Color TextDark = Color.FromArgb(51, 33, 28);
        public static readonly Color TextMuted = Color.FromArgb(120, 110, 105);
        public static readonly Color PageBack = Color.FromArgb(250, 248, 246);
        public static readonly Color GridLine = Color.FromArgb(232, 226, 221);

        public static readonly Font BaseFont = new Font("Segoe UI", 10F);
        public static readonly Font BoldFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font PanelTitleFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font StatusFont = new Font("Segoe UI", 12F, FontStyle.Bold);

        // Chiều rộng panel "THÔNG TIN ..." bên phải và vị trí cột nhập liệu
        public const int InfoPanelWidth = 470;
        private const int InputLeft = 157;
        private const int PanelPadding = 20;

        // ---------- Lưới dữ liệu ----------
        public static void StyleGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.Font = BaseFont;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = GridLine;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 44;
            grid.RowTemplate.Height = 40;

            DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = DarkBrown;
            header.ForeColor = Color.White;
            header.Font = HeaderFont;
            header.SelectionBackColor = DarkBrown; // không bị xanh khi bấm vào tiêu đề
            header.SelectionForeColor = Color.White;
            header.Alignment = DataGridViewContentAlignment.MiddleLeft;
            header.Padding = new Padding(8, 0, 0, 0);

            DataGridViewCellStyle cell = grid.DefaultCellStyle;
            cell.BackColor = Color.White;
            cell.ForeColor = TextDark;
            cell.SelectionBackColor = RowSelected;
            cell.SelectionForeColor = TextDark;
            cell.Padding = new Padding(8, 0, 0, 0);
        }

        // ---------- Điều khiển cơ bản ----------
        public static Button CreateButton(string text, Color color, int width)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(width, 38);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = BoldFont;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Tag = color;
            btn.EnabledChanged += BtnTheme_EnabledChanged;
            return btn;
        }

        private static void BtnTheme_EnabledChanged(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Enabled && btn.Tag is Color)
            {
                btn.BackColor = (Color)btn.Tag;
                btn.Cursor = Cursors.Hand;
            }
            else
            {
                btn.BackColor = Color.FromArgb(190, 184, 180);
                btn.Cursor = Cursors.Default;
            }
        }

        public static Label CreateLabel(string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Font = BaseFont;
            lbl.ForeColor = TextDark;
            lbl.BackColor = Color.Transparent;
            return lbl;
        }

        public static TextBox CreateTextBox()
        {
            TextBox txt = new TextBox();
            txt.Font = BaseFont;
            txt.BorderStyle = BorderStyle.FixedSingle;
            return txt;
        }

        public static ComboBox CreateCombo()
        {
            ComboBox cbo = new ComboBox();
            cbo.Font = BaseFont;
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo.FlatStyle = FlatStyle.Flat;
            cbo.BackColor = Color.White;
            return cbo;
        }

        // Panel trắng "THÔNG TIN ..." bên phải lưới
        public static Panel CreateInfoPanel(string title)
        {
            Panel panel = new Panel();
            panel.BackColor = Color.White;
            panel.Size = new Size(InfoPanelWidth, 600); // phải đặt rộng trước khi thêm control để Anchor đúng
            panel.Dock = DockStyle.Fill;

            Label lbl = new Label();
            lbl.Text = title.ToUpperInvariant();
            lbl.AutoSize = true;
            lbl.Font = PanelTitleFont;
            lbl.ForeColor = TextDark;
            lbl.Location = new Point(PanelPadding, 20);
            panel.Controls.Add(lbl);
            return panel;
        }

        // Thêm một dòng "Nhãn: [ô nhập]" vào panel thông tin
        public static void AddFormRow(Control panel, string labelText, Control input, int y)
        {
            Label lbl = CreateLabel(labelText);
            lbl.Location = new Point(PanelPadding, y + 6);
            panel.Controls.Add(lbl);

            input.Location = new Point(InputLeft, y);
            input.Width = InfoPanelWidth - InputLeft - PanelPadding;
            input.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel.Controls.Add(input);
        }

        // ---------- Thông báo ----------
        public static void Info(IWin32Window owner, string message)
        {
            MessageBox.Show(owner, message, "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warn(IWin32Window owner, string message)
        {
            MessageBox.Show(owner, message, "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirm(IWin32Window owner, string message)
        {
            return MessageBox.Show(owner, message, "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void ShowException(IWin32Window owner, Exception ex)
        {
            if (ex is BusinessException)
                Warn(owner, ex.Message);
            else
                MessageBox.Show(owner, "Đã xảy ra lỗi hệ thống:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Áp dụng màu cho các nút trong Form hoặc UserControl

        public static void ApplyButtonTheme(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                Button btn = control as Button;

                if (btn != null && (btn.Tag == null || btn.Tag is Color))
                {
                    string ten = (btn.Name + " " + btn.Text).ToLower();
                    Color mau;

                    // Nút xóa, hủy, ngừng kinh doanh, đóng ca
                    if (ten.Contains("xoa") || ten.Contains("xóa") ||
                        ten.Contains("huy") || ten.Contains("hủy") ||
                        ten.Contains("ngung") || ten.Contains("ngừng") ||
                        ten.Contains("dongca") || ten.Contains("dangxuat") ||
                        ten.Contains("thoat") || ten.Contains("thoát"))
                    {
                        mau = Red;
                    }
                    // Nút làm mới, nhập mới, đặt lại, quay lại
                    else if (ten.Contains("lammoi") || ten.Contains("làm mới") ||
                             ten.Contains("nhapmoi") || ten.Contains("nhập mới") ||
                             ten.Contains("datlai") || ten.Contains("đặt lại") ||
                             ten.Contains("quaylai") || ten.Contains("quay lại"))
                    {
                        mau = Grey;
                    }
                    // Nút in báo cáo, xuất Excel
                    else if (ten.Contains("inbaocao") ||
                             ten.Contains("xuatexcel") ||
                             ten.Contains("in báo cáo"))
                    {
                        mau = Green;
                    }
                    // Nút lưu, thêm, tạo mới, xác nhận, thanh toán, mở ca
                    else if (ten.Contains("luu") || ten.Contains("lưu") ||
                             ten.Contains("them") || ten.Contains("thêm") ||
                             ten.Contains("tao") || ten.Contains("tạo") ||
                             ten.Contains("xacnhan") || ten.Contains("xác nhận") ||
                             ten.Contains("thanhtoan") || ten.Contains("thanh toán") ||
                             ten.Contains("moca"))
                    {
                        mau = Green;
                    }
                    // Các nút sửa, thống kê, tìm kiếm, tra cứu, xem chi tiết
                    else
                    {
                        mau = Brown;
                    }

                    StyleButton(btn, mau);
                }

                if (control.HasChildren)
                    ApplyButtonTheme(control);
            }
        }


        // Định dạng chung cho nút
        public static void StyleButton(Button btn, Color mau)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(mau);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(mau);
            btn.BackColor = mau;
            btn.ForeColor = Color.White;
            btn.Font = BoldFont;
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Tag = mau;

            btn.EnabledChanged -= BtnTheme_EnabledChanged;
            btn.EnabledChanged += BtnTheme_EnabledChanged;
            BtnTheme_EnabledChanged(btn, EventArgs.Empty);
        }

    }
}
