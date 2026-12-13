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

        // Trạng thái Sidebar
        private bool sidebarThuGon = false;

        // Chiều rộng Sidebar
        private int sidebarMoRong = 150;
        private int sidebarThuNho = 55;

        // Lưu tên các nút menu ban đầu
        private Dictionary<Button, string> tenMenu = new Dictionary<Button, string>();
        public FrmMain()
        {
            InitializeComponent();

            // Lưu tên các nút menu
            LuuTenMenu();

            // Đăng ký sự kiện
            btnThuGon.Click += btnThuGon_Click;

            btnBanHang.Click += btnBanHang_Click;
            btnThucDon.Click += btnThucDon_Click;
            btnNhanSu.Click += btnNhanSu_Click;
            btnCaLamViec.Click += btnCaLamViec_Click;
            btnQuanLyKho.Click += btnQuanLyKho_Click;
            btnThongKe.Click += btnThongKe_Click;

            btnDangXuat.Click += btnDangXuat_Click;

            // Khi Form được mở
            this.Load += FrmMain_Load;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Hiển thị tên nhân viên đăng nhập
            lblTenNhanVien.Text = UserSession.TenNhanVien;

            // Áp dụng phân quyền menu
            ApDungQuyenMenu();

            // Hiển thị màn hình đầu tiên mà người dùng được phép truy cập
            HienThiTrangDau();
        }
        private void LuuTenMenu()
        {
            tenMenu[btnBanHang] = btnBanHang.Text;
            tenMenu[btnThucDon] = btnThucDon.Text;
            tenMenu[btnNhanSu] = btnNhanSu.Text;
            tenMenu[btnCaLamViec] = btnCaLamViec.Text;
            tenMenu[btnQuanLyKho] = btnQuanLyKho.Text;
            tenMenu[btnThongKe] = btnThongKe.Text;
            tenMenu[btnDangXuat] = btnDangXuat.Text;
        }

        private void btnThuGon_Click(object sender, EventArgs e)
        {
            sidebarThuGon = !sidebarThuGon;

            if (sidebarThuGon)
            {
                pnlSidebar.Width = sidebarThuNho;

                btnBanHang.Text = "☕";
                btnThucDon.Text = "☕";
                btnNhanSu.Text = "♙";
                btnCaLamViec.Text = "◷";
                btnQuanLyKho.Text = "▣";
                btnThongKe.Text = "▥";
                btnDangXuat.Text = "↪";
            }
            else
            {
                pnlSidebar.Width = sidebarMoRong;
                btnBanHang.Text = tenMenu[btnBanHang];
                btnThucDon.Text = tenMenu[btnThucDon];
                btnNhanSu.Text = tenMenu[btnNhanSu];
                btnCaLamViec.Text = tenMenu[btnCaLamViec];
                btnQuanLyKho.Text = tenMenu[btnQuanLyKho];
                btnThongKe.Text = tenMenu[btnThongKe];
                btnDangXuat.Text = tenMenu[btnDangXuat];
            }
        }
        private void ChonMenu(Button btn)
        {
            // Màu mặc định của menu
            Color mauMacDinh = Color.FromArgb(99, 58, 36);

            // Màu khi được chọn
            Color mauDuocChon = Color.FromArgb(112, 74, 59);

            // Trả nút cũ về màu mặc định
            if (menuDangChon != null)
            {
                menuDangChon.BackColor = mauMacDinh;
                menuDangChon.ForeColor = Color.WhiteSmoke;
            }

            // Đổi màu nút mới
            btn.BackColor = mauDuocChon;
            btn.ForeColor = Color.White;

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
