using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyQuanCaPhe.Functions;
using QuanLyQuanCaPhe.UserControls;

namespace QuanLyQuanCaPhe.Forms
{
    public partial class FrmMain : Form
    {
        // Lưu UserControl đã tạo
        private Dictionary<string, UserControl> danhSachUC = new Dictionary<string, UserControl>();

        // Lưu nút menu đang được chọn
        private Button menuDangChon = null;

        public FrmMain()
        {
            InitializeComponent();
            TaoNutDoiMatKhau();

            // Khi Form được mở
            this.Load += FrmMain_Load;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            picLogo.Image = Properties.Resources.Minimalist_Coffee_Cup_Icon;
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;
            picLogo.Visible = true;
            // Hiển thị tên và vai trò nhân viên đăng nhập
            lblTenNhanVien.Text = UserSession.TenNhanVien;
            lblVaiTro.Text = UserSession.TenVaiTro;

            // Áp dụng phân quyền menu
            ApDungQuyenMenu();

            // Hiển thị màn hình đầu tiên mà người dùng được phép truy cập
            HienThiTrangDau();
        }

        private void ChonMenu(Button btn)
        {
            // Màu mặc định của menu
            Color mauMacDinh = Color.FromArgb(99, 58, 36);

            // Màu khi được chọn
            Color mauDuocChon = Color.FromArgb(62, 39, 35);

            // Trả nút cũ về màu mặc định
            if (menuDangChon != null)
            {
                menuDangChon.BackColor = mauMacDinh;
                menuDangChon.ForeColor = Color.FromArgb(240, 229, 223);
            }

            // Đổi màu nút mới
            btn.BackColor = mauDuocChon;
            btn.ForeColor = Color.White;

            // Đưa thanh đánh dấu sang bên trái nút đang chọn
            pnlThanhChon.Top = btn.Top;
            pnlThanhChon.Height = btn.Height;
            pnlThanhChon.Visible = true;
            pnlThanhChon.BringToFront();

            menuDangChon = btn;
        }
        private UserControl TaoUserControl(string tenUC)
        {
            switch (tenUC)
            {
                case "BanHang":
                    return new UcBan();

                case "ThucDon":
                    return new UcQuanLyMon();

                case "NhanSu":
                    return new NhanVien();

                case "CaLamViec":
                    return new QuanLyCa();

                case "QuanLyKho":
                    return new UcQuanLyKho();

                case "ThongKe":
                    return new UcThongKeBaoCao();

                default:
                    return null;
            }
        }
        private void HienThiNoiDung(string tenUC)
        {
            // Mỗi lần đổi màn hình, kiểm tra tài khoản còn hợp lệ không (bị khóa, đổi vai trò...)
            string lyDo;
            if (AccountService.RefreshSession(out lyDo) == false)
            {
                MessageBox.Show(lyDo, "Phiên đăng nhập không còn hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); // quay về màn hình đăng nhập
                return;
            }

            // Màn hình Nhân sự và Ca làm việc luôn tạo mới để dữ liệu và quyền không bị cũ
            if ((tenUC == "NhanSu" || tenUC == "CaLamViec") && danhSachUC.ContainsKey(tenUC))
            {
                UserControl cu = danhSachUC[tenUC];
                pnlNoidung.Controls.Remove(cu);
                cu.Dispose();
                danhSachUC.Remove(tenUC);
            }

            // Kiểm tra UserControl đã được tạo chưa
            if (!danhSachUC.ContainsKey(tenUC))
            {
                UserControl uc = TaoUserControl(tenUC);

                if (uc == null)
                    return;

                danhSachUC.Add(tenUC, uc);
            }

            // Lấy UserControl tương ứng
            UserControl ucHienTai = danhSachUC[tenUC];

            // Ẩn nội dung đang hiển thị
            foreach (Control control in pnlNoidung.Controls)
            {
                control.Visible = false;
            }

            // Nếu chưa được thêm vào Panel thì thêm vào
            if (!pnlNoidung.Controls.Contains(ucHienTai))
            {
                pnlNoidung.Controls.Add(ucHienTai);
            }

            // Căn chỉnh UserControl
            ucHienTai.Dock = DockStyle.Fill;

            // Hiển thị nội dung
            ucHienTai.Visible = true;
            ucHienTai.BringToFront();

            if (tenUC == "BanHang" && ucHienTai is UcBan)
                ((UcBan)ucHienTai).TaiLaiDuLieu();
        }

        // Mở màn hình Phiếu gọi món cho 1 bàn cụ thể (được gọi từ UcBan)
        public void MoPhieuGoiMon(string maBan, string tenBan, string maPhieu)
        {
            if (!danhSachUC.ContainsKey("PhieuGoiMon"))
                danhSachUC.Add("PhieuGoiMon", new UcPhieuGoiMon());

            UcPhieuGoiMon ucPhieu = (UcPhieuGoiMon)danhSachUC["PhieuGoiMon"];
            ucPhieu.TaiPhieuTheoBan(maBan, tenBan, maPhieu);

            foreach (Control control in pnlNoidung.Controls)
                control.Visible = false;

            if (!pnlNoidung.Controls.Contains(ucPhieu))
                pnlNoidung.Controls.Add(ucPhieu);

            ucPhieu.Dock = DockStyle.Fill;
            ucPhieu.Visible = true;
            ucPhieu.BringToFront();
        }

        // Quay lại sơ đồ bàn từ màn hình Phiếu gọi món
        public void QuayLaiBan()
        {
            ChonMenu(btnBanHang);
            HienThiNoiDung("BanHang");
        }

        // Mở màn hình Thanh toán cho 1 phiếu gọi món (được gọi từ UcBan hoặc UcPhieuGoiMon)
        public void MoThanhToan(string maBan, string tenBan, string maPhieu)
        {
            if (!danhSachUC.ContainsKey("ThanhToan"))
                danhSachUC.Add("ThanhToan", new UcThanhToan());

            UcThanhToan ucThanhToan = (UcThanhToan)danhSachUC["ThanhToan"];
            ucThanhToan.TaiHoaDonTheoPhieu(maBan, tenBan, maPhieu);

            foreach (Control control in pnlNoidung.Controls)
                control.Visible = false;

            if (!pnlNoidung.Controls.Contains(ucThanhToan))
                pnlNoidung.Controls.Add(ucThanhToan);

            ucThanhToan.Dock = DockStyle.Fill;
            ucThanhToan.Visible = true;
            ucThanhToan.BringToFront();
        }
        private void btnBanHang_Click(object sender, EventArgs e)
        {
            ChonMenu(btnBanHang);
            HienThiNoiDung("BanHang");
        }

        private void btnThucDon_Click(object sender, EventArgs e)
        {
            ChonMenu(btnThucDon);
            HienThiNoiDung("ThucDon");
        }

        private void btnNhanSu_Click(object sender, EventArgs e)
        {
            ChonMenu(btnNhanSu);
            HienThiNoiDung("NhanSu");
        }

        private void btnCaLamViec_Click(object sender, EventArgs e)
        {
            ChonMenu(btnCaLamViec);
            HienThiNoiDung("CaLamViec");
        }

        private void btnQuanLyKho_Click(object sender, EventArgs e)
        {
            ChonMenu(btnQuanLyKho);
            HienThiNoiDung("QuanLyKho");
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            ChonMenu(btnThongKe);
            HienThiNoiDung("ThongKe");
        }

        // Nút Đổi mật khẩu (dựng bằng code, cùng kiểu với các nút menu, nằm phía trên nút Đăng xuất)
        private void TaoNutDoiMatKhau()
        {
            Button btn = new Button();
            btn.Name = "btnDoiMatKhau";
            btn.Text = "Đổi mật khẩu";
            btn.Dock = DockStyle.Bottom;
            btn.Height = 44;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = btnThongKe.FlatAppearance.MouseDownBackColor;
            btn.FlatAppearance.MouseOverBackColor = btnThongKe.FlatAppearance.MouseOverBackColor;
            btn.BackColor = btnThongKe.BackColor;
            btn.ForeColor = btnThongKe.ForeColor;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.Padding = new Padding(18, 0, 10, 0);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.TabStop = false;
            btn.UseVisualStyleBackColor = false;
            btn.Click += btnDoiMatKhau_Click;

            pnlSidebar.Controls.Add(btn);
            pnlSidebar.Controls.SetChildIndex(btn, 0); // nằm sát phía trên khu vực Đăng xuất
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (FrmDoiMatKhau f = new FrmDoiMatKhau())
            {
                f.ShowDialog(this);
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                UserSession.Clear();
                this.Close();
            }
        }
        private void ApDungQuyenMenu()
        {
            btnBanHang.Visible = AuthorizationService.HasAnyPermission(
                    Permission.ViewTableStatus,
                    Permission.CreateOrUpdateOrders,
                    Permission.PayInvoices,
                    Permission.LookupOrders
                );

            btnThucDon.Visible = AuthorizationService.HasAnyPermission(
                    Permission.ManageMenuGroups,
                    Permission.ManageRecipes,
                    Permission.LookupRecipes
                );

            btnNhanSu.Visible = AuthorizationService.HasAnyPermission(
                    Permission.ManageEmployees,
                    Permission.ManageAccounts
                );

            btnCaLamViec.Visible = AuthorizationService.HasAnyPermission(
                    Permission.ManageShiftTypes,
                    Permission.ViewShiftSessions,
                    Permission.OpenCloseShift
                );

            btnQuanLyKho.Visible = AuthorizationService.HasAnyPermission(
                    Permission.ManageIngredients,
                    Permission.ManageUnconfirmedReceipts,
                    Permission.LookupRecipes,
                    Permission.ViewIngredientReports,
                    Permission.ViewInventoryWasteReports,
                    Permission.ManageStocktaking,
                    Permission.ViewStocktakingHistory
                );

            btnThongKe.Visible = AuthorizationService.HasAnyPermission(
                    Permission.ViewRevenueByCashierAndShift,
                    Permission.ViewWholeRestaurantRevenue,
                    Permission.ViewBestSellingItems,
                    Permission.ViewIngredientReports,
                    Permission.ViewInventoryWasteReports
                );

            pnlSidebar.PerformLayout();
        }
        private void HienThiTrangDau()
        {
            if (btnBanHang.Visible)
                btnBanHang.PerformClick();

            else if (btnThucDon.Visible)
                btnThucDon.PerformClick();

            else if (btnNhanSu.Visible)
                btnNhanSu.PerformClick();

            else if (btnCaLamViec.Visible)
                btnCaLamViec.PerformClick();

            else if (btnQuanLyKho.Visible)
                btnQuanLyKho.PerformClick();

            else if (btnThongKe.Visible)
                btnThongKe.PerformClick();

            else
                pnlNoidung.Controls.Clear();
        }
    }
}
