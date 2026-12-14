using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanCaPhe.Data
{
    public static class KiemKeDAL
    {
        // ==========================================
        // KIỂM TRA QUYỀN KIỂM KÊ
        // Chỉ Admin và Quản lý kho được phép
        // ==========================================

        public static bool CoQuyenKiemKe(string maNhanVien)
        {
            if (string.IsNullOrWhiteSpace(maNhanVien))
                return false;

            string sql = @"
                SELECT COUNT(1)
                FROM dbo.TaiKhoan tk
                INNER JOIN dbo.VaiTro vt
                    ON tk.MaVaiTro = vt.MaVaiTro
                INNER JOIN dbo.NhanVien nv
                    ON tk.MaNhanVien = nv.MaNhanVien
                WHERE tk.MaNhanVien = @MaNhanVien
                    AND tk.TrangThaiTaiKhoan = 1
                    AND nv.TrangThaiLamViec = 'DANG_LAM'
                    AND vt.TenVaiTro IN
                    (N'Admin', N'Quản lý kho');
            ";

            object result = DatabaseHelper.ExecuteScalar(
                sql,
                new SqlParameter(
                    "@MaNhanVien",
                    SqlDbType.VarChar,
                    20)
                {
                    Value = maNhanVien
                }
            );

            return Convert.ToInt32(result) > 0;
        }

        // Kiểm tra quyền ngay trong transaction
        private static void KiemTraQuyen(
            SqlConnection conn,
            SqlTransaction tran,
            string maNhanVien)
        {
            if (string.IsNullOrWhiteSpace(maNhanVien))
                throw new Exception(
                    "Không xác định được nhân viên đăng nhập."
                );

            string sql = @"
                SELECT COUNT(1)
                FROM dbo.TaiKhoan tk
                INNER JOIN dbo.VaiTro vt
                    ON tk.MaVaiTro = vt.MaVaiTro
                INNER JOIN dbo.NhanVien nv
                    ON tk.MaNhanVien = nv.MaNhanVien
                WHERE tk.MaNhanVien = @MaNhanVien
                    AND tk.TrangThaiTaiKhoan = 1
                    AND nv.TrangThaiLamViec = 'DANG_LAM'
                    AND vt.TenVaiTro IN
                    (N'Admin', N'Quản lý kho');
            ";

            using (SqlCommand cmd =
                new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add(
                    "@MaNhanVien",
                    SqlDbType.VarChar,
                    20
                ).Value = maNhanVien;

                int count = Convert.ToInt32(
                    cmd.ExecuteScalar()
                );

                if (count == 0)
                {
                    throw new Exception(
                        "Bạn không có quyền thực hiện nghiệp vụ kiểm kê!"
                    );
                }
            }
        }

        // Tham số DECIMAL(18,3)
        private static SqlParameter TaoThamSoSoLuong(
            string ten,
            decimal giaTri)
        {
            SqlParameter p = new SqlParameter(
                ten,
                SqlDbType.Decimal
            );

            p.Precision = 18;
            p.Scale = 3;
            p.Value = giaTri;

            return p;
        }
        // ==========================================
        // 1. LẤY DANH SÁCH PHIẾU KIỂM KÊ
        // ==========================================

        public static DataTable LayDanhSachPhieuKiemKe(
            string trangThai)
        {
            string sql = @"
                SELECT
                    p.MaPhieuKiemKe,
                    p.NgayLap,
                    nv.HoTen AS TenNhanVien,
                    p.TrangThaiPhieu,
                    p.GhiChu
                FROM dbo.PhieuKiemKe p
                INNER JOIN dbo.NhanVien nv
                    ON p.MaNhanVien = nv.MaNhanVien
                WHERE
                    (@TrangThai = ''
                     OR p.TrangThaiPhieu = @TrangThai)
                ORDER BY p.NgayLap DESC;
            ";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter(
                    "@TrangThai",
                    SqlDbType.VarChar,
                    20)
                {
                    Value = trangThai ?? ""
                }
            );
        }

        // ==========================================
        // 2. LẤY DANH SÁCH NGUYÊN LIỆU ĐANG SỬ DỤNG
        // ==========================================

        public static DataTable LayDanhSachNguyenLieu()
        {
            string sql = @"
                SELECT
                    MaNguyenLieu,
                    TenNguyenLieu,
                    DonViTinh,
                    SoLuongTon,
                    CONCAT(
                        MaNguyenLieu,
                        ' - ',
                        TenNguyenLieu
                    ) AS TenHienThi
                FROM dbo.NguyenLieu
                WHERE TrangThaiSuDung = 1
                ORDER BY TenNguyenLieu;
            ";

            return DatabaseHelper.GetData(sql);
        }

        // ==========================================
        // 3. LẤY CHI TIẾT PHIẾU KIỂM KÊ
        // ==========================================

        public static DataTable LayChiTietKiemKe(
            string maPhieuKiemKe)
        {
            string sql = @"
                SELECT
                    ct.MaNguyenLieu,
                    nl.TenNguyenLieu,
                    nl.DonViTinh,
                    ct.SoLuongHeThong,
                    ct.SoLuongThucTe,
                    ct.ChenhLech,
                    ct.LyDoChenhLech
                FROM dbo.ChiTietKiemKe ct
                INNER JOIN dbo.NguyenLieu nl
                    ON ct.MaNguyenLieu = nl.MaNguyenLieu
                WHERE ct.MaPhieuKiemKe = @MaPhieu
                ORDER BY nl.TenNguyenLieu;
            ";

            return DatabaseHelper.GetData(
                sql,
                new SqlParameter(
                    "@MaPhieu",
                    SqlDbType.VarChar,
                    20)
                {
                    Value = maPhieuKiemKe
                }
            );
        }
        // ==========================================
        // 4. TẠO PHIẾU KIỂM KÊ MỚI
        // ==========================================

        public static string TaoPhieuKiemKeMoi(
            string maNhanVien,
            string ghiChu)
        {
            using (SqlConnection conn =
                DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (SqlTransaction tran =
                    conn.BeginTransaction())
                {
                    try
                    {
                        KiemTraQuyen(
                            conn,
                            tran,
                            maNhanVien
                        );

                        // Sinh mã phiếu kiểm kê
                        string sqlMa = @"
                            SELECT ISNULL(
                                MAX(TRY_CONVERT(
                                    INT,
                                    SUBSTRING(
                                        MaPhieuKiemKe,
                                        3,
                                        18
                                    )
                                )), 0)
                            FROM dbo.PhieuKiemKe
                                WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaPhieuKiemKe LIKE 'KK[0-9]%';
                        ";

                        int soLonNhat;

                        using (SqlCommand cmd =
                            new SqlCommand(
                                sqlMa,
                                conn,
                                tran))
                        {
                            soLonNhat = Convert.ToInt32(
                                cmd.ExecuteScalar()
                            );
                        }

                        string maPhieu =
                            "KK" +
                            (soLonNhat + 1).ToString("D3");

                        // Thêm phiếu kiểm kê
                        string sqlThem = @"
                            INSERT INTO dbo.PhieuKiemKe
                            (
                                MaPhieuKiemKe,
                                NgayLap,
                                NgayXacNhan,
                                NgayHuy,
                                TrangThaiPhieu,
                                GhiChu,
                                MaNhanVien
                            )
                            VALUES
                            (
                                @MaPhieu,
                                GETDATE(),
                                NULL,
                                NULL,
                                'NHAP',
                                @GhiChu,
                                @MaNhanVien
                            );
                        ";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                sqlThem,
                                conn,
                                tran))
                        {
                            cmd.Parameters.Add(
                                "@MaPhieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maPhieu;

                            cmd.Parameters.Add(
                                "@GhiChu",
                                SqlDbType.NVarChar,
                                255
                            ).Value =
                                string.IsNullOrWhiteSpace(ghiChu)
                                ? (object)DBNull.Value
                                : ghiChu;

                            cmd.Parameters.Add(
                                "@MaNhanVien",
                                SqlDbType.VarChar,
                                20
                            ).Value = maNhanVien;

                            cmd.ExecuteNonQuery();
                        }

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
        }
        // ==========================================
        // 5. THÊM HOẶC CẬP NHẬT CHI TIẾT KIỂM KÊ
        // ==========================================

        public static void ThemHoacCapNhatChiTiet(
            string maPhieuKiemKe,
            string maNguyenLieu,
            decimal soLuongThucTe,
            string lyDo,
            string maNhanVien)
        {
            if (soLuongThucTe < 0)
                throw new Exception(
                    "Số lượng thực tế không được âm."
                );

            using (SqlConnection conn =
                DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (SqlTransaction tran =
                    conn.BeginTransaction())
                {
                    try
                    {
                        KiemTraQuyen(
                            conn, tran, maNhanVien
                        );

                        // Kiểm tra phiếu còn ở trạng thái NHAP
                        string sqlTrangThai = @"
                            SELECT TrangThaiPhieu
                            FROM dbo.PhieuKiemKe
                                WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaPhieuKiemKe = @MaPhieu;
                        ";

                        string trangThai;

                        using (SqlCommand cmd =
                            new SqlCommand(
                                sqlTrangThai, conn, tran))
                        {
                            cmd.Parameters.Add(
                                "@MaPhieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maPhieuKiemKe;

                            object result =
                                cmd.ExecuteScalar();

                            if (result == null)
                                throw new Exception(
                                    "Không tìm thấy phiếu kiểm kê."
                                );

                            trangThai = Convert.ToString(result);
                        }

                        if (trangThai != "NHAP")
                        {
                            throw new Exception(
                                "Phiếu không còn ở trạng thái nháp. " +
                                "Không thể chỉnh sửa."
                            );
                        }

                        // Kiểm tra nguyên liệu đã có trong phiếu chưa
                        string sqlSnapshot = @"
                            SELECT SoLuongHeThong
                            FROM dbo.ChiTietKiemKe
                                WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaPhieuKiemKe = @MaPhieu
                              AND MaNguyenLieu = @MaNguyenLieu;
                        ";

                        object snapshot;

                        using (SqlCommand cmd =
                            new SqlCommand(
                                sqlSnapshot, conn, tran))
                        {
                            cmd.Parameters.Add(
                                "@MaPhieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maPhieuKiemKe;

                            cmd.Parameters.Add(
                                "@MaNguyenLieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maNguyenLieu;

                            snapshot = cmd.ExecuteScalar();
                        }

                        decimal soLuongHeThong;

                        if (snapshot != null &&
                            snapshot != DBNull.Value)
                        {
                            // Đã có nguyên liệu:
                            // giữ nguyên số lượng hệ thống
                            soLuongHeThong =
                                Convert.ToDecimal(snapshot);
                        }
                        else
                        {
                            // Nguyên liệu mới:
                            // lấy tồn kho hiện tại để làm mốc
                            string sqlTonKho = @"
                                SELECT SoLuongTon
                                FROM dbo.NguyenLieu
                                    WITH (UPDLOCK, HOLDLOCK)
                                WHERE MaNguyenLieu = @MaNL
                                  AND TrangThaiSuDung = 1;
                            ";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlTonKho, conn, tran))
                            {
                                cmd.Parameters.Add(
                                    "@MaNL",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maNguyenLieu;

                                object result =
                                    cmd.ExecuteScalar();

                                if (result == null)
                                {
                                    throw new Exception(
                                        "Nguyên liệu không tồn tại " +
                                        "hoặc đã ngừng sử dụng."
                                    );
                                }

                                soLuongHeThong =
                                    Convert.ToDecimal(result);
                            }
                        }

                        // Tính chênh lệch
                        decimal chenhLech =
                            soLuongThucTe - soLuongHeThong;

                        // Nếu chênh lệch phải có lý do
                        if (chenhLech != 0 &&
                            string.IsNullOrWhiteSpace(lyDo))
                        {
                            throw new Exception(
                                "Nguyên liệu có chênh lệch. " +
                                "Vui lòng nhập lý do."
                            );
                        }

                        bool daTonTai =
                            snapshot != null &&
                            snapshot != DBNull.Value;

                        if (daTonTai)
                        {
                            // Cập nhật dòng cũ
                            string sqlUpdate = @"
                                UPDATE dbo.ChiTietKiemKe
                                SET
                                    SoLuongThucTe = @ThucTe,
                                    ChenhLech = @ChenhLech,
                                    LyDoChenhLech = @LyDo
                                WHERE
                                    MaPhieuKiemKe = @MaPhieu
                                    AND MaNguyenLieu = @MaNL;
                            ";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlUpdate, conn, tran))
                            {
                                cmd.Parameters.Add(
                                    "@MaPhieu",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maPhieuKiemKe;

                                cmd.Parameters.Add(
                                    "@MaNL",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maNguyenLieu;

                                cmd.Parameters.Add(
                                    TaoThamSoSoLuong(
                                        "@ThucTe",
                                        soLuongThucTe
                                    )
                                );

                                cmd.Parameters.Add(
                                    TaoThamSoSoLuong(
                                        "@ChenhLech",
                                        chenhLech
                                    )
                                );

                                cmd.Parameters.Add(
                                    "@LyDo",
                                    SqlDbType.NVarChar,
                                    255
                                ).Value =
                                    string.IsNullOrWhiteSpace(lyDo)
                                    ? (object)DBNull.Value
                                    : lyDo.Trim();

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Thêm dòng mới
                            string sqlInsert = @"
                                INSERT INTO dbo.ChiTietKiemKe
                                (
                                    MaPhieuKiemKe,
                                    MaNguyenLieu,
                                    SoLuongHeThong,
                                    SoLuongThucTe,
                                    ChenhLech,
                                    LyDoChenhLech
                                )
                                VALUES
                                (
                                    @MaPhieu,
                                    @MaNL,
                                    @HeThong,
                                    @ThucTe,
                                    @ChenhLech,
                                    @LyDo
                                );
                            ";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlInsert, conn, tran))
                            {
                                cmd.Parameters.Add(
                                    "@MaPhieu",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maPhieuKiemKe;

                                cmd.Parameters.Add(
                                    "@MaNL",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maNguyenLieu;

                                cmd.Parameters.Add(
                                    TaoThamSoSoLuong(
                                        "@HeThong",
                                        soLuongHeThong
                                    )
                                );

                                cmd.Parameters.Add(
                                    TaoThamSoSoLuong(
                                        "@ThucTe",
                                        soLuongThucTe
                                    )
                                );

                                cmd.Parameters.Add(
                                    TaoThamSoSoLuong(
                                        "@ChenhLech",
                                        chenhLech
                                    )
                                );

                                cmd.Parameters.Add(
                                    "@LyDo",
                                    SqlDbType.NVarChar,
                                    255
                                ).Value =
                                    string.IsNullOrWhiteSpace(lyDo)
                                    ? (object)DBNull.Value
                                    : lyDo.Trim();

                                cmd.ExecuteNonQuery();
                            }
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
        }
        // ==========================================
        // 6. CẬP NHẬT GHI CHÚ PHIẾU
        // ==========================================

        public static void CapNhatGhiChu(
            string maPhieuKiemKe,
            string ghiChu,
            string maNhanVien)
        {
            using (SqlConnection conn =
                DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (SqlTransaction tran =
                    conn.BeginTransaction())
                {
                    try
                    {
                        KiemTraQuyen(
                            conn, tran, maNhanVien
                        );

                        string sql = @"
                            UPDATE dbo.PhieuKiemKe
                            SET GhiChu = @GhiChu
                            WHERE MaPhieuKiemKe = @MaPhieu
                              AND TrangThaiPhieu = 'NHAP';
                        ";

                        using (SqlCommand cmd =
                            new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add(
                                "@MaPhieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maPhieuKiemKe;

                            cmd.Parameters.Add(
                                "@GhiChu",
                                SqlDbType.NVarChar,
                                255
                            ).Value =
                                string.IsNullOrWhiteSpace(ghiChu)
                                ? (object)DBNull.Value
                                : ghiChu.Trim();

                            int rows = cmd.ExecuteNonQuery();

                            if (rows == 0)
                            {
                                throw new Exception(
                                    "Phiếu không còn ở trạng thái NHAP."
                                );
                            }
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
        }
        // ==========================================
        // 7. XÓA NGUYÊN LIỆU KHỎI PHIẾU
        // ==========================================

        public static void XoaChiTiet(
            string maPhieuKiemKe,
            string maNguyenLieu,
            string maNhanVien)
        {
            using (SqlConnection conn =
                DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (SqlTransaction tran =
                    conn.BeginTransaction())
                {
                    try
                    {
                        KiemTraQuyen(
                            conn, tran, maNhanVien
                        );

                        string sql = @"
                            DELETE FROM dbo.ChiTietKiemKe
                            WHERE MaPhieuKiemKe = @MaPhieu
                              AND MaNguyenLieu = @MaNL
                              AND EXISTS
                              (
                                  SELECT 1
                                  FROM dbo.PhieuKiemKe p
                                  WHERE p.MaPhieuKiemKe =
                                        @MaPhieu
                                    AND p.TrangThaiPhieu = 'NHAP'
                              );
                        ";

                        using (SqlCommand cmd =
                            new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add(
                                "@MaPhieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maPhieuKiemKe;

                            cmd.Parameters.Add(
                                "@MaNL",
                                SqlDbType.VarChar,
                                20
                            ).Value = maNguyenLieu;

                            int rows = cmd.ExecuteNonQuery();

                            if (rows == 0)
                            {
                                throw new Exception(
                                    "Không thể xóa dòng. " +
                                    "Phiếu có thể đã được xác nhận hoặc hủy."
                                );
                            }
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
        }
        // ==========================================
        // 8. XÁC NHẬN PHIẾU KIỂM KÊ
        // CẬP NHẬT TỒN KHO VÀ BIẾN ĐỘNG
        // TRONG CÙNG TRANSACTION
        // ==========================================

        public static void XacNhanPhieuKiemKe(
            string maPhieuKiemKe,
            string maNhanVien)
        {
            using (SqlConnection conn =
                DatabaseHelper.GetConnection())
            {
                conn.Open();

                using (SqlTransaction tran =
                    conn.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    try
                    {
                        KiemTraQuyen(
                            conn, tran, maNhanVien
                        );

                        // 1. Khóa và kiểm tra phiếu
                        string sqlPhieu = @"
                            SELECT TrangThaiPhieu
                            FROM dbo.PhieuKiemKe
                                WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaPhieuKiemKe = @MaPhieu;
                        ";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                sqlPhieu, conn, tran))
                        {
                            cmd.Parameters.Add(
                                "@MaPhieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maPhieuKiemKe;

                            object result = cmd.ExecuteScalar();

                            if (result == null)
                            {
                                throw new Exception(
                                    "Không tìm thấy phiếu kiểm kê."
                                );
                            }

                            if (Convert.ToString(result) != "NHAP")
                            {
                                throw new Exception(
                                    "Phiếu đã xác nhận hoặc đã hủy. " +
                                    "Không thể xác nhận lại."
                                );
                            }
                        }

                        // 2. Lấy chi tiết và khóa tồn kho
                        string sqlChiTiet = @"
                            SELECT
                                ct.MaNguyenLieu,
                                ct.SoLuongHeThong,
                                ct.SoLuongThucTe,
                                ct.LyDoChenhLech,
                                nl.SoLuongTon AS SoLuongTonHienTai

                            FROM dbo.ChiTietKiemKe ct

                            INNER JOIN dbo.NguyenLieu nl
                                WITH (UPDLOCK, HOLDLOCK)
                                ON ct.MaNguyenLieu =
                                   nl.MaNguyenLieu

                            WHERE ct.MaPhieuKiemKe = @MaPhieu

                            ORDER BY ct.MaNguyenLieu;
                        ";

                        DataTable dt = new DataTable();

                        using (SqlCommand cmd =
                            new SqlCommand(
                                sqlChiTiet, conn, tran))
                        {
                            cmd.Parameters.Add(
                                "@MaPhieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maPhieuKiemKe;

                            using (SqlDataAdapter adapter =
                                new SqlDataAdapter(cmd))
                            {
                                adapter.Fill(dt);
                            }
                        }

                        // Không được xác nhận phiếu rỗng
                        if (dt.Rows.Count == 0)
                        {
                            throw new Exception(
                                "Phiếu kiểm kê chưa có nguyên liệu."
                            );
                        }

                        // 3. Kiểm tra tồn kho và dữ liệu trước
                        foreach (DataRow row in dt.Rows)
                        {
                            decimal heThong =
                                Convert.ToDecimal(
                                    row["SoLuongHeThong"]
                                );

                            decimal thucTe =
                                Convert.ToDecimal(
                                    row["SoLuongThucTe"]
                                );

                            decimal tonHienTai =
                                Convert.ToDecimal(
                                    row["SoLuongTonHienTai"]
                                );

                            string lyDo =
                                row["LyDoChenhLech"] == DBNull.Value
                                ? ""
                                : Convert.ToString(
                                    row["LyDoChenhLech"]
                                );

                            if (thucTe < 0)
                            {
                                throw new Exception(
                                    "Số lượng thực tế không được âm."
                                );
                            }

                            // Kiểm tra tồn kho có thay đổi không
                            if (tonHienTai != heThong)
                            {
                                string maNL =
                                    Convert.ToString(
                                        row["MaNguyenLieu"]
                                    );

                                throw new Exception(
                                    "Tồn kho nguyên liệu " + maNL +
                                    " đã thay đổi trong thời gian kiểm kê.\n" +
                                    "Vui lòng đối chiếu và kiểm đếm lại."
                                );
                            }

                            decimal chenhLech =
                                thucTe - heThong;

                            if (chenhLech != 0 &&
                                string.IsNullOrWhiteSpace(lyDo))
                            {
                                throw new Exception(
                                    "Nguyên liệu " +
                                    row["MaNguyenLieu"] +
                                    " có chênh lệch nhưng chưa có lý do."
                                );
                            }
                        }

                        // 4. Lấy số thứ tự biến động mới
                        // Chỉ lấy khi thực sự có chênh lệch
                        string sqlMaBienDong = @"
                            SELECT ISNULL(
                                MAX(TRY_CONVERT(
                                    INT,
                                    SUBSTRING(MaBienDong, 4, 47)
                                )), 0)
                            FROM dbo.BienDongKho
                                WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaBienDong LIKE 'BDK[0-9]%';
                        ";

                        int soBienDongLonNhat = 0;

                        bool coChenhLech = false;

                        foreach (DataRow row in dt.Rows)
                        {
                            decimal delta =
                                Convert.ToDecimal(
                                    row["SoLuongThucTe"]
                                )
                                -
                                Convert.ToDecimal(
                                    row["SoLuongHeThong"]
                                );

                            if (delta != 0)
                            {
                                coChenhLech = true;
                                break;
                            }
                        }

                        if (coChenhLech)
                        {
                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlMaBienDong, conn, tran))
                            {
                                soBienDongLonNhat =
                                    Convert.ToInt32(
                                        cmd.ExecuteScalar()
                                    );
                            }
                        }

                        // 5. Cập nhật tồn kho và tạo biến động
                        foreach (DataRow row in dt.Rows)
                        {
                            string maNL =
                                Convert.ToString(
                                    row["MaNguyenLieu"]
                                );

                            decimal heThong =
                                Convert.ToDecimal(
                                    row["SoLuongHeThong"]
                                );

                            decimal thucTe =
                                Convert.ToDecimal(
                                    row["SoLuongThucTe"]
                                );

                            decimal chenhLech =
                                thucTe - heThong;

                            // Không có chênh lệch:
                            // không cập nhật tồn và không tạo biến động
                            if (chenhLech == 0)
                                continue;

                            // Cập nhật tồn kho bằng số lượng thực tế
                            string sqlUpdateTon = @"
                                UPDATE dbo.NguyenLieu
                                SET SoLuongTon = @ThucTe
                                WHERE MaNguyenLieu = @MaNL
                                  AND SoLuongTon = @HeThong;
                            ";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlUpdateTon, conn, tran))
                            {
                                cmd.Parameters.Add(
                                    "@MaNL",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maNL;

                                cmd.Parameters.Add(
                                    TaoThamSoSoLuong(
                                        "@ThucTe",
                                        thucTe
                                    )
                                );

                                cmd.Parameters.Add(
                                    TaoThamSoSoLuong(
                                        "@HeThong",
                                        heThong
                                    )
                                );

                                int rows =
                                    cmd.ExecuteNonQuery();

                                if (rows != 1)
                                {
                                    throw new Exception(
                                        "Không thể cập nhật tồn kho " +
                                        "nguyên liệu " + maNL +
                                        ". Vui lòng kiểm tra lại."
                                    );
                                }
                            }

                            // Xác định loại biến động
                            string loaiBienDong =
                                chenhLech > 0
                                ? "DIEU_CHINH_TANG"
                                : "DIEU_CHINH_GIAM";

                            decimal soLuongBienDong =
                                Math.Abs(chenhLech);

                            // Tạo mã biến động
                            soBienDongLonNhat++;

                            string maBienDong =
                                "BDK" +
                                soBienDongLonNhat.ToString("D5");

                            // Ghi lịch sử điều chỉnh
                            string sqlInsertBienDong = @"
                                INSERT INTO dbo.BienDongKho
                                (
                                    MaBienDong,
                                    LoaiBienDong,
                                    SoLuong,
                                    ThoiGian,
                                    MaNguyenLieu,
                                    MaPhieuKiemKe
                                )
                                VALUES
                                (
                                    @MaBienDong,
                                    @Loai,
                                    @SoLuong,
                                    GETDATE(),
                                    @MaNL,
                                    @MaPhieuKiemKe
                                );
                            ";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sqlInsertBienDong,
                                    conn,
                                    tran))
                            {
                                cmd.Parameters.Add(
                                    "@MaBienDong",
                                    SqlDbType.VarChar,
                                    50
                                ).Value = maBienDong;

                                cmd.Parameters.Add(
                                    "@Loai",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = loaiBienDong;

                                cmd.Parameters.Add(
                                    TaoThamSoSoLuong(
                                        "@SoLuong",
                                        soLuongBienDong
                                    )
                                );

                                cmd.Parameters.Add(
                                    "@MaNL",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maNL;

                                cmd.Parameters.Add(
                                    "@MaPhieuKiemKe",
                                    SqlDbType.VarChar,
                                    20
                                ).Value = maPhieuKiemKe;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 6. Cập nhật trạng thái phiếu
                        string sqlXacNhan = @"
                            UPDATE dbo.PhieuKiemKe
                            SET
                                TrangThaiPhieu = 'DA_XAC_NHAN',
                                NgayXacNhan = GETDATE()
                            WHERE
                                MaPhieuKiemKe = @MaPhieu
                                AND TrangThaiPhieu = 'NHAP';
                        ";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                sqlXacNhan, conn, tran))
                        {
                            cmd.Parameters.Add(
                                "@MaPhieu",
                                SqlDbType.VarChar,
                                20
                            ).Value = maPhieuKiemKe;

                            int rows = cmd.ExecuteNonQuery();

                            if (rows != 1)
                            {
                                throw new Exception(
                                    "Không thể xác nhận phiếu kiểm kê."
                                );
                            }
                        }

                        // 7. Hoàn tất tất cả thay đổi
                        tran.Commit();
                    }
                    catch
                    {
                        // Có lỗi thì hoàn tác toàn bộ
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}

