using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanCaPhe.Data
{
    public static class BienDongKhoDAL
    {
        // ==========================================
        // 1. LẤY DANH SÁCH BIẾN ĐỘNG KHO
        // ==========================================
        public static DataTable LayDanhSachBienDongKho(
            DateTime tuNgay,
            DateTime denNgay,
            string loaiBienDong)
        {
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

                    ctk.LyDoChenhLech

                FROM dbo.BienDongKho bd

                INNER JOIN dbo.NguyenLieu nl
                    ON bd.MaNguyenLieu = nl.MaNguyenLieu

                LEFT JOIN dbo.ChiTietKiemKe ctk
                    ON bd.MaPhieuKiemKe = ctk.MaPhieuKiemKe
                    AND bd.MaNguyenLieu = ctk.MaNguyenLieu

                WHERE
                    bd.ThoiGian >= @TuNgay

                    AND bd.ThoiGian < @DenNgay

                    AND
                    (
                        @LoaiBienDong IS NULL
                        OR bd.LoaiBienDong = @LoaiBienDong
                    )

                ORDER BY
                    bd.ThoiGian DESC,
                    bd.MaBienDong DESC;
            ";

            return DatabaseHelper.GetData(
                sql,

                new SqlParameter(
                    "@TuNgay",
                    SqlDbType.DateTime)
                {
                    Value = tuNgay.Date
                },

                new SqlParameter(
                    "@DenNgay",
                    SqlDbType.DateTime)
                {
                    Value = denNgay.Date.AddDays(1)
                },

                new SqlParameter(
                    "@LoaiBienDong",
                    SqlDbType.VarChar,
                    20)
                {
                    Value = string.IsNullOrWhiteSpace(loaiBienDong)
                        || loaiBienDong == "Tất cả"
                        ? (object)DBNull.Value
                        : loaiBienDong
                }
            );
        }
    }
}
