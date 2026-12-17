using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.Data
{
    public static class PhieuNhapDAL
    {
        private static void KiemTraQuyenNhap()
        {
            AccountService.RequireValidSession();
            AuthorizationService.RequirePermission(Permission.ManageUnconfirmedReceipts);
        }
        // Lấy danh sách phiếu nhập (có thể lọc theo trạng thái)
        public static DataTable LayDanhSachPhieuNhap(string trangThai)
        {
            KiemTraQuyenNhap();
            if (trangThai == null || trangThai == "Tất cả")
                trangThai = "";

            string sql = @"
                SELECT
                    p.MaPhieuNhap,
                    p.NgayLap,
                    p.MaNhanVien,
                    p.TrangThaiPhieu,
                    p.GhiChu,
                    ISNULL(SUM(ct.SoLuong * ct.DonGiaNhap), 0) AS TongTien
                FROM dbo.PhieuNhap p
                LEFT JOIN dbo.ChiTietPhieuNhap ct ON p.MaPhieuNhap = ct.MaPhieuNhap
                WHERE (@TrangThai = '' OR p.TrangThaiPhieu = @TrangThai)
                GROUP BY p.MaPhieuNhap, p.NgayLap, p.MaNhanVien, p.TrangThaiPhieu, p.GhiChu
                ORDER BY p.NgayLap DESC";

            return DatabaseHelper.GetData(sql, new SqlParameter("@TrangThai", trangThai));
        }

        // Lấy danh sách nguyên liệu đang sử dụng
        public static DataTable LayDanhSachNguyenLieu()
        {
            KiemTraQuyenNhap();
            string sql = @"
                SELECT MaNguyenLieu, TenNguyenLieu, DonViTinh,
                       (MaNguyenLieu + N' - ' + TenNguyenLieu) AS TenHienThi
                FROM dbo.NguyenLieu
                WHERE TrangThaiSuDung = 1
                ORDER BY TenNguyenLieu";

            return DatabaseHelper.GetData(sql);
        }

        // Tạo phiếu nhập mới ở trạng thái NHAP
        public static string TaoPhieuNhapMoi(string maNhanVien, string ghiChu)
        {
            KiemTraQuyenNhap();
            if (AuthorizationService.HasPermission(Permission.ManageUnconfirmedReceipts) == false)
                throw new Exception("Bạn không có quyền lập phiếu nhập kho.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlMa = @"
                        SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaPhieuNhap, 3, 18))), 0)
                        FROM dbo.PhieuNhap WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaPhieuNhap LIKE 'PN[0-9]%'";

                    SqlCommand cmdMa = new SqlCommand(sqlMa, conn, tran);
                    int soLonNhat = Convert.ToInt32(cmdMa.ExecuteScalar());
                    string maPhieu = "PN" + (soLonNhat + 1).ToString("D3");

                    string sqlThem = @"
                        INSERT INTO dbo.PhieuNhap
                            (MaPhieuNhap, NgayLap, NgayHuy, NgayXacNhan, TrangThaiPhieu, GhiChu, MaNhanVien)
                        VALUES
                            (@MaPhieu, GETDATE(), NULL, NULL, 'NHAP', @GhiChu, @MaNhanVien)";

                    SqlCommand cmd = new SqlCommand(sqlThem, conn, tran);
                    cmd.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieu;
                    if (string.IsNullOrWhiteSpace(ghiChu))
                        cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 255).Value = DBNull.Value;
                    else
                        cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 255).Value = ghiChu.Trim();
                    cmd.Parameters.Add("@MaNhanVien", SqlDbType.VarChar, 20).Value = maNhanVien;
                    cmd.ExecuteNonQuery();

                    tran.Commit();
                    return maPhieu;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        // Lấy chi tiết một phiếu nhập
        public static DataTable LayChiTietPhieuNhap(string maPhieuNhap)
        {
            KiemTraQuyenNhap();
            string sql = @"
                SELECT ct.MaNguyenLieu,
                       nl.TenNguyenLieu,
                       nl.DonViTinh,
                       ct.SoLuong,
                       ct.DonGiaNhap,
                       (ct.SoLuong * ct.DonGiaNhap) AS ThanhTien
                FROM dbo.ChiTietPhieuNhap ct
                INNER JOIN dbo.NguyenLieu nl ON ct.MaNguyenLieu = nl.MaNguyenLieu
                WHERE ct.MaPhieuNhap = @MaPhieu
                ORDER BY nl.TenNguyenLieu";

            return DatabaseHelper.GetData(sql, new SqlParameter("@MaPhieu", maPhieuNhap));
        }

        // Thêm nguyên liệu vào chi tiết phiếu nhập (chỉ khi đang NHAP)
        public static void ThemChiTiet(string maPhieuNhap, string maNguyenLieu, decimal soLuong, decimal donGia)
        {
            KiemTraQuyenNhap();
            if (AuthorizationService.HasPermission(Permission.ManageUnconfirmedReceipts) == false)
                throw new Exception("Bạn không có quyền sửa phiếu nhập kho.");

            if (soLuong <= 0)
                throw new Exception("Số lượng nhập phải lớn hơn 0.");

            if (donGia < 0)
                throw new Exception("Đơn giá không được âm.");

            string sql = @"
                INSERT INTO dbo.ChiTietPhieuNhap (MaPhieuNhap, MaNguyenLieu, SoLuong, DonGiaNhap)
                VALUES (@MaPhieu, @MaNguyenLieu, @SoLuong, @DonGia)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuNhap;
                cmd.Parameters.Add("@MaNguyenLieu", SqlDbType.VarChar, 20).Value = maNguyenLieu;

                SqlParameter pSoLuong = cmd.Parameters.Add("@SoLuong", SqlDbType.Decimal);
                pSoLuong.Precision = 18;
                pSoLuong.Scale = 3;
                pSoLuong.Value = soLuong;

                SqlParameter pDonGia = cmd.Parameters.Add("@DonGia", SqlDbType.Decimal);
                pDonGia.Precision = 18;
                pDonGia.Scale = 2;
                pDonGia.Value = donGia;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Xóa một nguyên liệu khỏi phiếu nhập
        public static void XoaChiTiet(string maPhieuNhap, string maNguyenLieu)
        {
            KiemTraQuyenNhap();
            if (AuthorizationService.HasPermission(Permission.ManageUnconfirmedReceipts) == false)
                throw new Exception("Bạn không có quyền sửa phiếu nhập kho.");

            string sql = @"
                DELETE FROM dbo.ChiTietPhieuNhap
                WHERE MaPhieuNhap = @MaPhieu AND MaNguyenLieu = @MaNguyenLieu";

            int rows = DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaPhieu", maPhieuNhap),
                new SqlParameter("@MaNguyenLieu", maNguyenLieu));

            if (rows == 0)
                throw new Exception("Không tìm thấy nguyên liệu trong phiếu nhập.");
        }

        // Cập nhật ghi chú phiếu nhập (chỉ khi đang NHAP)
        public static void CapNhatGhiChu(string maPhieuNhap, string ghiChu)
        {
            KiemTraQuyenNhap();
            string sql = @"
                UPDATE dbo.PhieuNhap
                SET GhiChu = @GhiChu
                WHERE MaPhieuNhap = @MaPhieu AND TrangThaiPhieu = 'NHAP'";

            SqlParameter pGhiChu = new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255);
            if (string.IsNullOrWhiteSpace(ghiChu))
                pGhiChu.Value = DBNull.Value;
            else
                pGhiChu.Value = ghiChu.Trim();

            int rows = DatabaseHelper.ExecuteNonQuery(sql, pGhiChu, new SqlParameter("@MaPhieu", maPhieuNhap));
            if (rows == 0)
                throw new Exception("Không thể cập nhật ghi chú. Phiếu có thể đã được xác nhận hoặc hủy.");
        }

        public static bool KiemTraPhieuNhapDangNhap(string maPhieuNhap)
        {
            KiemTraQuyenNhap();
            string sql = "SELECT COUNT(1) FROM dbo.PhieuNhap WHERE MaPhieuNhap = @MaPhieu AND TrangThaiPhieu = 'NHAP'";
            object result = DatabaseHelper.ExecuteScalar(sql, new SqlParameter("@MaPhieu", maPhieuNhap));
            return Convert.ToInt32(result) > 0;
        }

        // Xác nhận nhập kho: cộng tồn kho NguyenLieu, ghi BienDongKho ('NHAP') và đổi trạng thái DA_XAC_NHAN
        public static void XacNhanPhieuNhap(string maPhieuNhap)
        {
            KiemTraQuyenNhap();
            if (AuthorizationService.HasPermission(Permission.ManageUnconfirmedReceipts) == false)
                throw new Exception("Bạn không có quyền xác nhận phiếu nhập kho.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdCheck = new SqlCommand(
                        "SELECT TrangThaiPhieu FROM dbo.PhieuNhap WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieuNhap = @MaPhieu",
                        conn, tran);
                    cmdCheck.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuNhap;
                    object tt = cmdCheck.ExecuteScalar();

                    if (tt == null)
                        throw new Exception("Không tìm thấy phiếu nhập.");
                    if (tt.ToString() != "NHAP")
                        throw new Exception("Phiếu nhập đã được xác nhận hoặc đã hủy.");

                    // Lấy chi tiết nguyên liệu trong phiếu nhập
                    SqlCommand cmdCT = new SqlCommand(
                        "SELECT MaNguyenLieu, SoLuong FROM dbo.ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieu",
                        conn, tran);
                    cmdCT.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuNhap;

                    DataTable dtCT = new DataTable();
                    using (SqlDataReader rd = cmdCT.ExecuteReader())
                    {
                        dtCT.Load(rd);
                    }

                    if (dtCT.Rows.Count == 0)
                        throw new Exception("Phiếu nhập chưa có nguyên liệu nào, không thể xác nhận!");

                    // Lấy số biến động kho lớn nhất hiện tại
                    SqlCommand cmdMaxBD = new SqlCommand(
                        @"SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaBienDong, 4, 47))), 0)
                          FROM dbo.BienDongKho WITH (UPDLOCK, HOLDLOCK)
                          WHERE MaBienDong LIKE 'BDK[0-9]%'",
                        conn, tran);
                    int soBD = Convert.ToInt32(cmdMaxBD.ExecuteScalar());

                    for (int i = 0; i < dtCT.Rows.Count; i++)
                    {
                        string maNL = dtCT.Rows[i]["MaNguyenLieu"].ToString();
                        decimal soLuong = Convert.ToDecimal(dtCT.Rows[i]["SoLuong"]);

                        // Cộng tồn kho nguyên liệu
                        SqlCommand cmdCong = new SqlCommand(
                            "UPDATE dbo.NguyenLieu SET SoLuongTon = SoLuongTon + @SoLuong WHERE MaNguyenLieu = @MaNL",
                            conn, tran);
                        SqlParameter pSL1 = cmdCong.Parameters.Add("@SoLuong", SqlDbType.Decimal);
                        pSL1.Precision = 18;
                        pSL1.Scale = 3;
                        pSL1.Value = soLuong;
                        cmdCong.Parameters.Add("@MaNL", SqlDbType.VarChar, 20).Value = maNL;
                        cmdCong.ExecuteNonQuery();

                        // Ghi lịch sử biến động kho loại NHAP
                        soBD++;
                        string maBienDong = "BDK" + soBD.ToString("D5");

                        SqlCommand cmdBD = new SqlCommand(
                            @"INSERT INTO dbo.BienDongKho
                                  (MaBienDong, LoaiBienDong, SoLuong, ThoiGian, MaNguyenLieu, MaPhieuNhap)
                              VALUES
                                  (@MaBD, 'NHAP', @SoLuong, GETDATE(), @MaNL, @MaPhieuNhap)",
                            conn, tran);
                        cmdBD.Parameters.Add("@MaBD", SqlDbType.VarChar, 50).Value = maBienDong;
                        SqlParameter pSL2 = cmdBD.Parameters.Add("@SoLuong", SqlDbType.Decimal);
                        pSL2.Precision = 18;
                        pSL2.Scale = 3;
                        pSL2.Value = soLuong;
                        cmdBD.Parameters.Add("@MaNL", SqlDbType.VarChar, 20).Value = maNL;
                        cmdBD.Parameters.Add("@MaPhieuNhap", SqlDbType.VarChar, 20).Value = maPhieuNhap;
                        cmdBD.ExecuteNonQuery();
                    }

                    // Đổi trạng thái phiếu nhập sang DA_XAC_NHAN
                    SqlCommand cmdUp = new SqlCommand(
                        @"UPDATE dbo.PhieuNhap
                          SET TrangThaiPhieu = 'DA_XAC_NHAN',
                              NgayXacNhan = CASE WHEN GETDATE() < NgayLap THEN NgayLap ELSE GETDATE() END,
                              NgayHuy = NULL
                          WHERE MaPhieuNhap = @MaPhieu AND TrangThaiPhieu = 'NHAP'",
                        conn, tran);
                    cmdUp.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuNhap;
                    cmdUp.ExecuteNonQuery();

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        // Hủy phiếu nhập đang ở trạng thái NHAP
        public static void HuyPhieuNhap(string maPhieuNhap)
        {
            KiemTraQuyenNhap();
            if (AuthorizationService.HasPermission(Permission.ManageUnconfirmedReceipts) == false)
                throw new Exception("Bạn không có quyền hủy phiếu nhập kho.");

            string sql = @"
                UPDATE dbo.PhieuNhap
                SET TrangThaiPhieu = 'DA_HUY',
                    NgayHuy = CASE WHEN GETDATE() < NgayLap THEN NgayLap ELSE GETDATE() END,
                    NgayXacNhan = NULL
                WHERE MaPhieuNhap = @MaPhieu AND TrangThaiPhieu = 'NHAP'";

            int rows = DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@MaPhieu", maPhieuNhap));
            if (rows == 0)
                throw new Exception("Không thể hủy phiếu nhập (phiếu có thể đã xác nhận hoặc đã hủy).");
        }
    }
}
