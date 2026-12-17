using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Functions;

namespace QuanLyQuanCaPhe.Data
{
    public static class KiemKeDAL
    {
        // Kiểm tra quyền kiểm kê qua AuthorizationService chung của nhóm
        public static bool CoQuyenKiemKe(string maNhanVien)
        {
            return AuthorizationService.HasPermission(Permission.ManageStocktaking);
        }

        private static string KiemTraQuyen(string maNhanVien)
        {
            AccountService.RequireValidSession();
            AuthorizationService.RequirePermission(Permission.ManageStocktaking);
            string maNVHienTai = UserSession.MaNhanVien;
            if (string.IsNullOrWhiteSpace(maNVHienTai))
            {
                throw new UnauthorizedAccessException("Không xác định được nhân viên đang đăng nhập.");
            }
            if (!string.IsNullOrWhiteSpace(maNhanVien) && !string.Equals(maNhanVien, maNVHienTai, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException("Mã nhân viên không khớp với tài khoản đang đăng nhập.");
            }
            return maNVHienTai;
        }

        private static SqlParameter TaoThamSoSoLuong(string ten, decimal giaTri)
        {
            SqlParameter p = new SqlParameter(ten, SqlDbType.Decimal);
            p.Precision = 18;
            p.Scale = 3;
            p.Value = giaTri;
            return p;
        }

        // Lấy danh sách phiếu kiểm kê
        public static DataTable LayDanhSachPhieuKiemKe(string trangThai)
        {
            KiemTraQuyen(UserSession.MaNhanVien);
            if (trangThai == null || trangThai == "Tất cả")
                trangThai = "";

            string sql = @"
                SELECT p.MaPhieuKiemKe, p.NgayLap, nv.HoTen AS TenNhanVien, p.TrangThaiPhieu, p.GhiChu
                FROM dbo.PhieuKiemKe p
                INNER JOIN dbo.NhanVien nv ON p.MaNhanVien = nv.MaNhanVien
                WHERE (@TrangThai = '' OR p.TrangThaiPhieu = @TrangThai)
                ORDER BY p.NgayLap DESC";

            return DatabaseHelper.GetData(sql, new SqlParameter("@TrangThai", trangThai));
        }

        // Lấy danh sách nguyên liệu đang sử dụng
        public static DataTable LayDanhSachNguyenLieu()
        {
            KiemTraQuyen(UserSession.MaNhanVien);
            string sql = @"
                SELECT MaNguyenLieu, TenNguyenLieu, DonViTinh, SoLuongTon,
                       (MaNguyenLieu + N' - ' + TenNguyenLieu) AS TenHienThi
                FROM dbo.NguyenLieu
                WHERE TrangThaiSuDung = 1
                ORDER BY TenNguyenLieu";

            return DatabaseHelper.GetData(sql);
        }

        // Lấy chi tiết một phiếu kiểm kê
        public static DataTable LayChiTietKiemKe(string maPhieuKiemKe)
        {
            KiemTraQuyen(UserSession.MaNhanVien);
            string sql = @"
                SELECT ct.MaNguyenLieu,
                       nl.TenNguyenLieu,
                       nl.DonViTinh,
                       ct.SoLuongHeThong,
                       ct.SoLuongThucTe,
                       ct.ChenhLech,
                       ct.LyDoChenhLech
                FROM dbo.ChiTietKiemKe ct
                INNER JOIN dbo.NguyenLieu nl ON ct.MaNguyenLieu = nl.MaNguyenLieu
                WHERE ct.MaPhieuKiemKe = @MaPhieu
                ORDER BY nl.TenNguyenLieu";

            return DatabaseHelper.GetData(sql, new SqlParameter("@MaPhieu", maPhieuKiemKe));
        }

        // Tạo phiếu kiểm kê mới ở trạng thái NHAP
        public static string TaoPhieuKiemKeMoi(string maNhanVien, string ghiChu)
        {
            maNhanVien = KiemTraQuyen(maNhanVien);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlMa = @"
                        SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaPhieuKiemKe, 3, 18))), 0)
                        FROM dbo.PhieuKiemKe WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaPhieuKiemKe LIKE 'KK[0-9]%'";

                    SqlCommand cmdMa = new SqlCommand(sqlMa, conn, tran);
                    int soLonNhat = Convert.ToInt32(cmdMa.ExecuteScalar());
                    string maPhieu = "KK" + (soLonNhat + 1).ToString("D3");

                    string sqlThem = @"
                        INSERT INTO dbo.PhieuKiemKe
                            (MaPhieuKiemKe, NgayLap, NgayXacNhan, NgayHuy, TrangThaiPhieu, GhiChu, MaNhanVien)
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

        // Thêm hoặc cập nhật chi tiết kiểm kê cho một nguyên liệu
        public static void ThemHoacCapNhatChiTiet(
            string maPhieuKiemKe, string maNguyenLieu, decimal soLuongThucTe, string lyDo, string maNhanVien)
        {
            maNhanVien = KiemTraQuyen(maNhanVien);

            if (soLuongThucTe < 0)
                throw new Exception("Số lượng thực tế không được âm.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdTT = new SqlCommand(
                        "SELECT TrangThaiPhieu FROM dbo.PhieuKiemKe WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieuKiemKe = @MaPhieu",
                        conn, tran);
                    cmdTT.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuKiemKe;
                    object kqTT = cmdTT.ExecuteScalar();

                    if (kqTT == null)
                        throw new Exception("Không tìm thấy phiếu kiểm kê.");
                    if (kqTT.ToString() != "NHAP")
                        throw new Exception("Phiếu không còn ở trạng thái nháp. Không thể chỉnh sửa.");

                    // Kiểm tra nguyên liệu đã có trong phiếu chưa
                    SqlCommand cmdSnap = new SqlCommand(
                        "SELECT SoLuongHeThong FROM dbo.ChiTietKiemKe WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieuKiemKe = @MaPhieu AND MaNguyenLieu = @MaNL",
                        conn, tran);
                    cmdSnap.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuKiemKe;
                    cmdSnap.Parameters.Add("@MaNL", SqlDbType.VarChar, 20).Value = maNguyenLieu;
                    object snapshot = cmdSnap.ExecuteScalar();

                    bool daTonTai = (snapshot != null && snapshot != DBNull.Value);
                    decimal soLuongHeThong;

                    if (daTonTai == true)
                    {
                        soLuongHeThong = Convert.ToDecimal(snapshot);
                    }
                    else
                    {
                        SqlCommand cmdTon = new SqlCommand(
                            "SELECT SoLuongTon FROM dbo.NguyenLieu WITH (UPDLOCK, HOLDLOCK) WHERE MaNguyenLieu = @MaNL AND TrangThaiSuDung = 1",
                            conn, tran);
                        cmdTon.Parameters.Add("@MaNL", SqlDbType.VarChar, 20).Value = maNguyenLieu;
                        object kqTon = cmdTon.ExecuteScalar();

                        if (kqTon == null)
                            throw new Exception("Nguyên liệu không tồn tại hoặc đã ngừng sử dụng.");

                        soLuongHeThong = Convert.ToDecimal(kqTon);
                    }

                    decimal chenhLech = soLuongThucTe - soLuongHeThong;
                    if (chenhLech != 0 && string.IsNullOrWhiteSpace(lyDo))
                        throw new Exception("Nguyên liệu có chênh lệch. Vui lòng nhập lý do.");

                    SqlParameter pLyDo = new SqlParameter("@LyDo", SqlDbType.NVarChar, 255);
                    if (string.IsNullOrWhiteSpace(lyDo))
                        pLyDo.Value = DBNull.Value;
                    else
                        pLyDo.Value = lyDo.Trim();

                    if (daTonTai == true)
                    {
                        SqlCommand cmdUpdate = new SqlCommand(
                            @"UPDATE dbo.ChiTietKiemKe
                              SET SoLuongThucTe = @ThucTe, ChenhLech = @ChenhLech, LyDoChenhLech = @LyDo
                              WHERE MaPhieuKiemKe = @MaPhieu AND MaNguyenLieu = @MaNL",
                            conn, tran);
                        cmdUpdate.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuKiemKe;
                        cmdUpdate.Parameters.Add("@MaNL", SqlDbType.VarChar, 20).Value = maNguyenLieu;
                        cmdUpdate.Parameters.Add(TaoThamSoSoLuong("@ThucTe", soLuongThucTe));
                        cmdUpdate.Parameters.Add(TaoThamSoSoLuong("@ChenhLech", chenhLech));
                        cmdUpdate.Parameters.Add(pLyDo);
                        cmdUpdate.ExecuteNonQuery();
                    }
                    else
                    {
                        SqlCommand cmdInsert = new SqlCommand(
                            @"INSERT INTO dbo.ChiTietKiemKe
                                  (MaPhieuKiemKe, MaNguyenLieu, SoLuongHeThong, SoLuongThucTe, ChenhLech, LyDoChenhLech)
                              VALUES
                                  (@MaPhieu, @MaNL, @HeThong, @ThucTe, @ChenhLech, @LyDo)",
                            conn, tran);
                        cmdInsert.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuKiemKe;
                        cmdInsert.Parameters.Add("@MaNL", SqlDbType.VarChar, 20).Value = maNguyenLieu;
                        cmdInsert.Parameters.Add(TaoThamSoSoLuong("@HeThong", soLuongHeThong));
                        cmdInsert.Parameters.Add(TaoThamSoSoLuong("@ThucTe", soLuongThucTe));
                        cmdInsert.Parameters.Add(TaoThamSoSoLuong("@ChenhLech", chenhLech));
                        cmdInsert.Parameters.Add(pLyDo);
                        cmdInsert.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        // Cập nhật ghi chú phiếu kiểm kê
        public static void CapNhatGhiChu(string maPhieuKiemKe, string ghiChu, string maNhanVien)
        {
            maNhanVien = KiemTraQuyen(maNhanVien);

            string sql = @"
                UPDATE dbo.PhieuKiemKe
                SET GhiChu = @GhiChu
                WHERE MaPhieuKiemKe = @MaPhieu AND TrangThaiPhieu = 'NHAP'";

            SqlParameter pGhiChu = new SqlParameter("@GhiChu", SqlDbType.NVarChar, 255);
            if (string.IsNullOrWhiteSpace(ghiChu))
                pGhiChu.Value = DBNull.Value;
            else
                pGhiChu.Value = ghiChu.Trim();

            int rows = DatabaseHelper.ExecuteNonQuery(sql, pGhiChu, new SqlParameter("@MaPhieu", maPhieuKiemKe));
            if (rows == 0)
                throw new Exception("Phiếu không còn ở trạng thái NHAP.");
        }

        // Xóa một dòng nguyên liệu khỏi phiếu kiểm kê
        public static void XoaChiTiet(string maPhieuKiemKe, string maNguyenLieu, string maNhanVien)
        {
            maNhanVien = KiemTraQuyen(maNhanVien);

            string sql = @"
                DELETE FROM dbo.ChiTietKiemKe
                WHERE MaPhieuKiemKe = @MaPhieu
                  AND MaNguyenLieu = @MaNL
                  AND EXISTS (SELECT 1 FROM dbo.PhieuKiemKe p WHERE p.MaPhieuKiemKe = @MaPhieu AND p.TrangThaiPhieu = 'NHAP')";

            int rows = DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaPhieu", maPhieuKiemKe),
                new SqlParameter("@MaNL", maNguyenLieu));

            if (rows == 0)
                throw new Exception("Không thể xóa dòng. Phiếu có thể đã được xác nhận hoặc hủy.");
        }

        // Hủy phiếu kiểm kê nháp
        public static void HuyPhieuKiemKe(string maPhieuKiemKe, string maNhanVien)
        {
            maNhanVien = KiemTraQuyen(maNhanVien);

            string sql = @"
                UPDATE dbo.PhieuKiemKe
                SET TrangThaiPhieu = 'DA_HUY',
                    NgayHuy = CASE WHEN GETDATE() < NgayLap THEN NgayLap ELSE GETDATE() END,
                    NgayXacNhan = NULL
                WHERE MaPhieuKiemKe = @MaPhieu AND TrangThaiPhieu = 'NHAP'";

            int rows = DatabaseHelper.ExecuteNonQuery(sql, new SqlParameter("@MaPhieu", maPhieuKiemKe));
            if (rows == 0)
                throw new Exception("Không thể hủy phiếu kiểm kê (phiếu có thể đã xác nhận hoặc đã hủy).");
        }

        // Xác nhận phiếu kiểm kê: cập nhật tồn kho và ghi BienDongKho (đủ các cột theo ràng buộc CK_BDK_Nguon)
        public static void XacNhanPhieuKiemKe(string maPhieuKiemKe, string maNhanVien)
        {
            maNhanVien = KiemTraQuyen(maNhanVien);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    SqlCommand cmdPhieu = new SqlCommand(
                        "SELECT TrangThaiPhieu FROM dbo.PhieuKiemKe WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieuKiemKe = @MaPhieu",
                        conn, tran);
                    cmdPhieu.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuKiemKe;
                    object kqPhieu = cmdPhieu.ExecuteScalar();

                    if (kqPhieu == null)
                        throw new Exception("Không tìm thấy phiếu kiểm kê.");
                    if (kqPhieu.ToString() != "NHAP")
                        throw new Exception("Phiếu đã xác nhận hoặc đã hủy. Không thể xác nhận lại.");

                    // Lấy chi tiết và khóa tồn kho
                    string sqlChiTiet = @"
                        SELECT ct.MaNguyenLieu, ct.SoLuongHeThong, ct.SoLuongThucTe, ct.LyDoChenhLech,
                               nl.SoLuongTon AS SoLuongTonHienTai
                        FROM dbo.ChiTietKiemKe ct
                        INNER JOIN dbo.NguyenLieu nl WITH (UPDLOCK, HOLDLOCK)
                            ON ct.MaNguyenLieu = nl.MaNguyenLieu
                        WHERE ct.MaPhieuKiemKe = @MaPhieu
                        ORDER BY ct.MaNguyenLieu";

                    SqlCommand cmdCT = new SqlCommand(sqlChiTiet, conn, tran);
                    cmdCT.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuKiemKe;

                    DataTable dt = new DataTable();
                    using (SqlDataReader rd = cmdCT.ExecuteReader())
                    {
                        dt.Load(rd);
                    }

                    if (dt.Rows.Count == 0)
                        throw new Exception("Phiếu kiểm kê chưa có nguyên liệu.");

                    // Kiểm tra hợp lệ trước khi cập nhật
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow row = dt.Rows[i];
                        string maNL = row["MaNguyenLieu"].ToString();
                        decimal heThong = Convert.ToDecimal(row["SoLuongHeThong"]);
                        decimal thucTe = Convert.ToDecimal(row["SoLuongThucTe"]);
                        decimal tonHienTai = Convert.ToDecimal(row["SoLuongTonHienTai"]);
                        string lyDo = "";
                        if (row["LyDoChenhLech"] != DBNull.Value)
                            lyDo = row["LyDoChenhLech"].ToString();

                        if (thucTe < 0)
                            throw new Exception("Số lượng thực tế không được âm.");

                        if (tonHienTai != heThong)
                        {
                            throw new Exception("Tồn kho nguyên liệu " + maNL +
                                " đã thay đổi trong thời gian kiểm kê.\nVui lòng đối chiếu và kiểm đếm lại.");
                        }

                        if (thucTe != heThong && string.IsNullOrWhiteSpace(lyDo))
                            throw new Exception("Nguyên liệu " + maNL + " có chênh lệch nhưng chưa có lý do.");
                    }

                    // Lấy số biến động kho lớn nhất hiện tại
                    SqlCommand cmdMaxBD = new SqlCommand(
                        @"SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaBienDong, 4, 47))), 0)
                          FROM dbo.BienDongKho WITH (UPDLOCK, HOLDLOCK)
                          WHERE MaBienDong LIKE 'BDK[0-9]%'",
                        conn, tran);
                    int soBienDongLonNhat = Convert.ToInt32(cmdMaxBD.ExecuteScalar());

                    // Cập nhật tồn kho và ghi lịch sử điều chỉnh cho các dòng có chênh lệch
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow row = dt.Rows[i];
                        string maNL = row["MaNguyenLieu"].ToString();
                        decimal heThong = Convert.ToDecimal(row["SoLuongHeThong"]);
                        decimal thucTe = Convert.ToDecimal(row["SoLuongThucTe"]);
                        decimal chenhLech = thucTe - heThong;

                        if (chenhLech == 0)
                            continue;

                        string lyDo = row["LyDoChenhLech"].ToString().Trim();

                        SqlCommand cmdUpdateTon = new SqlCommand(
                            "UPDATE dbo.NguyenLieu SET SoLuongTon = @ThucTe WHERE MaNguyenLieu = @MaNL AND SoLuongTon = @HeThong",
                            conn, tran);
                        cmdUpdateTon.Parameters.Add("@MaNL", SqlDbType.VarChar, 20).Value = maNL;
                        cmdUpdateTon.Parameters.Add(TaoThamSoSoLuong("@ThucTe", thucTe));
                        cmdUpdateTon.Parameters.Add(TaoThamSoSoLuong("@HeThong", heThong));
                        int rows = cmdUpdateTon.ExecuteNonQuery();
                        if (rows != 1)
                            throw new Exception("Không thể cập nhật tồn kho nguyên liệu " + maNL + ". Vui lòng kiểm tra lại.");

                        string loaiBienDong;
                        if (chenhLech > 0)
                            loaiBienDong = "DIEU_CHINH_TANG";
                        else
                            loaiBienDong = "DIEU_CHINH_GIAM";

                        decimal soLuongBienDong = Math.Abs(chenhLech);
                        soBienDongLonNhat++;
                        string maBienDong = "BDK" + soBienDongLonNhat.ToString("D5");

                        // Ghi đủ MaNhanVienDieuChinh, LyDoDieuChinh, SoLuongThucTe theo ràng buộc CK_BDK_Nguon
                        SqlCommand cmdInsertBD = new SqlCommand(
                            @"INSERT INTO dbo.BienDongKho
                                  (MaBienDong, LoaiBienDong, SoLuong, ThoiGian, MaNguyenLieu, MaPhieuKiemKe,
                                   MaNhanVienDieuChinh, LyDoDieuChinh, SoLuongThucTe)
                              VALUES
                                  (@MaBienDong, @Loai, @SoLuong, GETDATE(), @MaNL, @MaPhieuKiemKe,
                                   @MaNhanVien, @LyDo, @SoLuongThucTe)",
                            conn, tran);
                        cmdInsertBD.Parameters.Add("@MaBienDong", SqlDbType.VarChar, 50).Value = maBienDong;
                        cmdInsertBD.Parameters.Add("@Loai", SqlDbType.VarChar, 20).Value = loaiBienDong;
                        cmdInsertBD.Parameters.Add(TaoThamSoSoLuong("@SoLuong", soLuongBienDong));
                        cmdInsertBD.Parameters.Add("@MaNL", SqlDbType.VarChar, 20).Value = maNL;
                        cmdInsertBD.Parameters.Add("@MaPhieuKiemKe", SqlDbType.VarChar, 20).Value = maPhieuKiemKe;
                        cmdInsertBD.Parameters.Add("@MaNhanVien", SqlDbType.VarChar, 20).Value = maNhanVien;
                        cmdInsertBD.Parameters.Add("@LyDo", SqlDbType.NVarChar, 255).Value = lyDo;
                        cmdInsertBD.Parameters.Add(TaoThamSoSoLuong("@SoLuongThucTe", thucTe));
                        cmdInsertBD.ExecuteNonQuery();
                    }

                    // Đổi trạng thái phiếu kiểm kê sang DA_XAC_NHAN
                    SqlCommand cmdXacNhan = new SqlCommand(
                        @"UPDATE dbo.PhieuKiemKe
                          SET TrangThaiPhieu = 'DA_XAC_NHAN',
                              NgayXacNhan = CASE WHEN GETDATE() < NgayLap THEN NgayLap ELSE GETDATE() END,
                              NgayHuy = NULL
                          WHERE MaPhieuKiemKe = @MaPhieu AND TrangThaiPhieu = 'NHAP'",
                        conn, tran);
                    cmdXacNhan.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 20).Value = maPhieuKiemKe;
                    if (cmdXacNhan.ExecuteNonQuery() != 1)
                        throw new Exception("Không thể xác nhận phiếu kiểm kê.");

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}
