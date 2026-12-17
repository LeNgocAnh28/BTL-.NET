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
            this.Load += FrmMain_Load;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            picLogo.Image = Properties.Resources.Minimalist_Coffee_Cup_Icon;
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.BackColor = Color.Transparent;
            picLogo.Visible = true;
            lblTenNhanVien.Text = UserSession.TenNhanVien;
            lblVaiTro.Text = UserSession.TenVaiTro;

            ApDungQuyenMenu();

            HienThiTrangDau();
        }

        private void ChonMenu(Button btn)
        {
            Color mauMacDinh = Color.FromArgb(99, 58, 36);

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
        // Kiểm tra quyền truy cập từng màn hình
        private bool CoQuyenMoManHinh(string tenUC)
        {
            switch (tenUC)
            {
                case "BanHang":
                    return AuthorizationService.HasAnyPermission(
                        Permission.ViewTableStatus,
                        Permission.CreateOrUpdateOrders,
                        Permission.LookupOrders,
                        Permission.PayInvoices
                    );

                case "ThucDon":
                    return AuthorizationService.HasAnyPermission(
                        Permission.ManageMenuGroups,
                        Permission.ManageRecipes
                    );

                case "NhanSu":
                    return AuthorizationService.HasAnyPermission(
                        Permission.ManageEmployees,
                        Permission.ManageAccounts
                    );

                case "CaLamViec":
                    return AuthorizationService.HasAnyPermission(
                        Permission.ManageShiftTypes,
                        Permission.ViewShiftTypes,
                        Permission.ViewShiftSessions,
                        Permission.OpenCloseShift
                    );

                case "QuanLyKho":
                    return AuthorizationService.HasAnyPermission(
                        Permission.ManageIngredients,
                        Permission.ManageUnconfirmedReceipts,
                        Permission.ViewProducts,
                        Permission.ViewStockMovements,
                        Permission.ViewIngredientReports,
                        Permission.ViewInventoryWasteReports,
                        Permission.ManageStocktaking,
                        Permission.ViewStocktakingHistory
                    );

                case "ThongKe":
                    return AuthorizationService.HasAnyPermission(
                        Permission.ViewRevenueByCashierAndShift,
                        Permission.ViewWholeRestaurantRevenue,
                        Permission.ViewBestSellingItems,
                        Permission.ViewIngredientReports,
                        Permission.ViewInventoryWasteReports,
                        Permission.ViewStocktakingHistory
                    );

                default:
                    return false;
            }
        }
        private void HienThiNoiDung(string tenUC)
        {
            // Mỗi lần đổi màn hình, kiểm tra tài khoản hợp lệ 
            string lyDo;
            if (AccountService.RefreshSession(out lyDo) == false)
            {
                MessageBox.Show(lyDo, "Phiên đăng nhập không còn hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close(); 
                return;
            }

            // Kiểm tra quyền truy cập màn hình
            if (!CoQuyenMoManHinh(tenUC))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Thông báo phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            } 

            // Nhân sự và Ca làm việc tạo mới để dữ liệu và quyền không bị cũ
            if ((tenUC == "NhanSu" || tenUC == "CaLamViec") && danhSachUC.ContainsKey(tenUC))
            {
                UserControl cu = danhSachUC[tenUC];
                pnlNoidung.Controls.Remove(cu);
                cu.Dispose();
                danhSachUC.Remove(tenUC);
            }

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

        public void MoPhieuGoiMon(string maBan, string tenBan, string maPhieu)
        {
            string lyDo;
            if (!AccountService.RefreshSession(out lyDo))
            {
                MessageBox.Show(lyDo, "Phiên đăng nhập không còn hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            // Thu ngân được xem phiếu, phục vụ được xem và cập nhật phiếu
            if (!AuthorizationService.HasAnyPermission(Permission.LookupOrders, Permission.CreateOrUpdateOrders))
            {
                MessageBox.Show("Bạn không có quyền truy cập phiếu gọi món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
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

        public void MoThanhToan(string maBan, string tenBan, string maPhieu)
        {
            string lyDo;
            if (!AccountService.RefreshSession(out lyDo))
            {
                MessageBox.Show(lyDo, "Phiên đăng nhập không còn hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            AuthorizationService.RequirePermission(Permission.PayInvoices);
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

        // Nút Đổi mật khẩu 
        private void TaoNutDoiMatKhau()
        {
            // Tạo khung chứa nút
            Panel pnlDoiMatKhau = new Panel();
            pnlDoiMatKhau.Name = "pnlDoiMatKhau";
            pnlDoiMatKhau.Dock = DockStyle.Bottom;
            pnlDoiMatKhau.Height = 60;
            pnlDoiMatKhau.Padding = new Padding(12, 10, 12, 12);
            pnlDoiMatKhau.BackColor = Color.Transparent;

            // Tạo nút Đổi mật khẩu
            Button btn = new Button();
            btn.Name = "btnDoiMatKhau";
            btn.Text = "Đổi mật khẩu";
            btn.Dock = DockStyle.Fill;

            btn.BackColor = Color.FromArgb(46, 125, 80);
            btn.ForeColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(31, 95, 60);
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(56, 145, 93);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(35, 105, 66);

            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.TextAlign = ContentAlignment.MiddleCenter;
            btn.TabStop = false;
            btn.UseVisualStyleBackColor = false;

            btn.Click += btnDoiMatKhau_Click;

            pnlDoiMatKhau.Controls.Add(btn);

            // Đưa nút lên phía trên khu vực Đăng xuất
            pnlSidebar.Controls.Add(pnlDoiMatKhau);
            pnlSidebar.Controls.SetChildIndex(pnlDoiMatKhau, 0);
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
            btnBanHang.Visible = CoQuyenMoManHinh("BanHang");
            btnThucDon.Visible = CoQuyenMoManHinh("ThucDon");
            btnNhanSu.Visible = CoQuyenMoManHinh("NhanSu");
            btnCaLamViec.Visible = CoQuyenMoManHinh("CaLamViec");
            btnQuanLyKho.Visible = CoQuyenMoManHinh("QuanLyKho");
            btnThongKe.Visible = CoQuyenMoManHinh("ThongKe");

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
