using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.Data
{
    public static class BienDongKhoDAL
    {
        // Lấy danh sách biến động kho theo khoảng ngày và loại biến động
        public static DataTable LayDanhSachBienDongKho(DateTime tuNgay, DateTime denNgay, string loaiBienDong)
        {
            AccountService.RequireValidSession();
            AuthorizationService.RequirePermission(Permission.ViewStockMovements);
            if (loaiBienDong == null || loaiBienDong == "Tất cả")
                loaiBienDong = "";

            string sql = @"
                SELECT
                    bd.ThoiGian,
                    bd.MaBienDong,
                    bd.LoaiBienDong,
                    bd.MaNguyenLieu,
                    nl.TenNguyenLieu,
                    bd.SoLuong,
                    nl.DonViTinh,
                    bd.MaPhieuNhap,
                    bd.MaMon,
                    bd.LanGoi,
                    bd.MaPhieu,
                    bd.MaPhieuKiemKe,
                    ISNULL(bd.LyDoDieuChinh, ctk.LyDoChenhLech) AS LyDoChenhLech
                FROM dbo.BienDongKho bd
                INNER JOIN dbo.NguyenLieu nl ON bd.MaNguyenLieu = nl.MaNguyenLieu
                LEFT JOIN dbo.ChiTietKiemKe ctk
                    ON bd.MaPhieuKiemKe = ctk.MaPhieuKiemKe
                    AND bd.MaNguyenLieu = ctk.MaNguyenLieu
                WHERE bd.ThoiGian >= @TuNgay
                  AND bd.ThoiGian < @DenNgay
                  AND (@LoaiBienDong = '' OR bd.LoaiBienDong = @LoaiBienDong)
                ORDER BY bd.ThoiGian DESC, bd.MaBienDong DESC";

            return DatabaseHelper.GetData(sql,
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1)),
                new SqlParameter("@LoaiBienDong", loaiBienDong));
        }
    }
}
