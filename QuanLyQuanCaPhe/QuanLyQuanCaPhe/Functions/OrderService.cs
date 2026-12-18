using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Functions
{
    // Lớp xử lý nghiệp vụ phiếu gọi món (do Ắn phụ trách)
    public static class OrderService
    {
        // Lấy danh sách nhóm món đang hoạt động để đổ vào ComboBox
        public static DataTable LayNhomMon()
        {
            AccountService.RequireValidSession();
            AuthorizationService.RequirePermission(Permission.ViewMenu);
            string sql = @"SELECT MaNhom, TenNhom
                           FROM dbo.NhomMon
                           WHERE TrangThaiHoatDong = 1
                           ORDER BY TenNhom";
            return DatabaseHelper.GetData(sql);
        }

        // Lấy danh sách món đang kinh doanh (có thể lọc theo nhóm và tên món)
        public static DataTable LayThucDon(string maNhom, string tuKhoa)
        {
            AccountService.RequireValidSession();
            AuthorizationService.RequirePermission(Permission.ViewMenu);
            if (maNhom == null)
                maNhom = "";

            if (tuKhoa == null)
                tuKhoa = "";
            else
                tuKhoa = tuKhoa.Trim();

            string sql = @"SELECT m.MaMon, m.TenMon, m.GiaBan, m.MaNhom, nm.TenNhom
                           FROM dbo.Mon m
                           INNER JOIN dbo.NhomMon nm ON m.MaNhom = nm.MaNhom
                           WHERE m.TrangThaiKinhDoanh = 1
                             AND nm.TrangThaiHoatDong = 1
                             AND (@MaNhom = '' OR m.MaNhom = @MaNhom)
                             AND (@TuKhoa = N'' OR m.TenMon LIKE N'%' + @TuKhoa + N'%' OR m.MaMon LIKE '%' + @TuKhoa + '%')
                           ORDER BY m.TenMon";

            return DatabaseHelper.GetData(sql,
                new SqlParameter("@MaNhom", maNhom),
                new SqlParameter("@TuKhoa", tuKhoa));
        }

        // Lấy thông tin đầu phiếu của phiếu gọi món
        public static DataRow LayThongTinPhieu(string maPhieu)
        {
            AccountService.RequireValidSession();
            AuthorizationService.RequirePermission(Permission.LookupOrders);
            string sql = @"SELECT p.MaPhieu, p.ThoiGianLap, p.TrangThaiPhieu, p.MaBan, b.TenBan,
                                  p.MaNhanVien, nv.HoTen AS TenNhanVien
                           FROM dbo.PhieuGoiMon p
                           INNER JOIN dbo.Ban b ON p.MaBan = b.MaBan
                           INNER JOIN dbo.NhanVien nv ON p.MaNhanVien = nv.MaNhanVien
                           WHERE p.MaPhieu = @MaPhieu";

            DataTable dt = DatabaseHelper.GetData(sql, new SqlParameter("@MaPhieu", maPhieu));
            if (dt.Rows.Count == 0)
                return null;

            return dt.Rows[0];
        }

        // Lấy danh sách các dòng món đã gọi trong 1 phiếu
        public static DataTable LayChiTietPhieu(string maPhieu)
        {
            AccountService.RequireValidSession();
            AuthorizationService.RequirePermission(Permission.LookupOrders);
            string sql = @"SELECT ct.MaMon,
                                  m.TenMon,
                                  ct.LanGoi,
                                  ct.SoLuong,
                                  ct.DonGia,
                                  (ct.SoLuong * ct.DonGia) AS ThanhTien,
                                  CASE ct.TrangThaiCheBien
                                      WHEN 'CHO_CHE_BIEN' THEN N'Chờ chế biến'
                                      WHEN 'DA_CHE_BIEN' THEN N'Đã chế biến'
                                      WHEN 'HUY_TRUOC_CHE_BIEN' THEN N'Hủy trước CB'
                                      ELSE N'Hủy sau CB'
                                  END AS TrangThaiText,
                                  ct.TrangThaiCheBien,
                                  ISNULL(ct.GhiChu, N'') AS GhiChu
                           FROM dbo.ChiTietMon ct
                           INNER JOIN dbo.Mon m ON ct.MaMon = m.MaMon
                           WHERE ct.MaPhieu = @MaPhieu
                           ORDER BY ct.LanGoi, m.TenMon";

            return DatabaseHelper.GetData(sql, new SqlParameter("@MaPhieu", maPhieu));
        }

        // Sinh mã phiếu mới nối tiếp dạng PG031, PG032...
        private static string TaoMaPhieuMoi(SqlConnection conn, SqlTransaction trans)
        {
            string sql = "SELECT MaPhieu FROM dbo.PhieuGoiMon WITH (HOLDLOCK) WHERE MaPhieu LIKE 'PG%'";
            SqlCommand cmd = new SqlCommand(sql, conn, trans);
            DataTable dt = new DataTable();
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                dt.Load(rd);
            }

            int max = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ma = dt.Rows[i]["MaPhieu"].ToString();
                if (ma.Length > 2)
                {
                    int so;
                    if (int.TryParse(ma.Substring(2), out so) && so > max)
                        max = so;
                }
            }

            int soMoi = max + 1;
            return "PG" + soMoi.ToString("D3");
        }

        // Tạo phiếu gọi món mới cho bàn trống và đánh dấu bàn đang sử dụng
        public static string CreateOrder(string maBan, string maNhanVien)
        {
            if (AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders) == false)
                throw new Exception("Bạn không có quyền lập phiếu gọi món.");
            AccountService.RequireValidSession();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    string maPhieu = TaoPhieuMoiTrongGiaoDich(maBan, maNhanVien, conn, trans);
                    trans.Commit();
                    return maPhieu;
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        private static string TaoPhieuMoiTrongGiaoDich(string maBan, string maNhanVien, SqlConnection conn, SqlTransaction trans)
        {
            // Kiểm tra xem bàn đã có phiếu đang mở chưa
            SqlCommand cmdCheck = new SqlCommand(
                "SELECT MaPhieu FROM dbo.PhieuGoiMon WHERE MaBan = @MaBan AND TrangThaiPhieu = 'DANG_MO'",
                conn, trans);
            cmdCheck.Parameters.AddWithValue("@MaBan", maBan);
            object daCo = cmdCheck.ExecuteScalar();
            if (daCo != null && daCo != DBNull.Value)
                return daCo.ToString();

            string maPhieuMoi = TaoMaPhieuMoi(conn, trans);

            SqlCommand cmdThem = new SqlCommand(
                @"INSERT INTO dbo.PhieuGoiMon (MaPhieu, ThoiGianLap, TrangThaiPhieu, MaBan, MaNhanVien)
                  VALUES (@MaPhieu, GETDATE(), 'DANG_MO', @MaBan, @MaNhanVien)",
                conn, trans);
            cmdThem.Parameters.AddWithValue("@MaPhieu", maPhieuMoi);
            cmdThem.Parameters.AddWithValue("@MaBan", maBan);
            cmdThem.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
            cmdThem.ExecuteNonQuery();

            SqlCommand cmdBan = new SqlCommand(
                "UPDATE dbo.Ban SET TrangThaiSuDung = 1 WHERE MaBan = @MaBan",
                conn, trans);
            cmdBan.Parameters.AddWithValue("@MaBan", maBan);
            cmdBan.ExecuteNonQuery();

            return maPhieuMoi;
        }

        // Thêm món vào phiếu (nếu bàn chưa có phiếu thì tự tạo phiếu mới). Trả về MaPhieu đang dùng.
        public static string AddOrderItem(string maPhieu, string maBan, string maNhanVien, string maMon, int soLuong, string ghiChu)
        {
            if (AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders) == false)
                throw new Exception("Bạn không có quyền gọi món.");
            AccountService.RequireValidSession();
            if (soLuong <= 0)
                throw new Exception("Số lượng món phải lớn hơn 0.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    string maPhieuThucTe = maPhieu;
                    if (string.IsNullOrEmpty(maPhieuThucTe))
                    {
                        maPhieuThucTe = TaoPhieuMoiTrongGiaoDich(maBan, maNhanVien, conn, trans);
                    }
                    else
                    {
                        SqlCommand cmdTrangThai = new SqlCommand(
                            "SELECT TrangThaiPhieu FROM dbo.PhieuGoiMon WHERE MaPhieu = @MaPhieu",
                            conn, trans);
                        cmdTrangThai.Parameters.AddWithValue("@MaPhieu", maPhieuThucTe);
                        object tt = cmdTrangThai.ExecuteScalar();
                        if (tt == null || tt.ToString() != "DANG_MO")
                            throw new Exception("Phiếu gọi món đã đóng hoặc đã hủy, không thể thêm món.");
                    }

                    // Lấy giá bán hiện tại của món
                    SqlCommand cmdGia = new SqlCommand(
                        "SELECT GiaBan, TrangThaiKinhDoanh FROM dbo.Mon WHERE MaMon = @MaMon",
                        conn, trans);
                    cmdGia.Parameters.AddWithValue("@MaMon", maMon);
                    DataTable dtMon = new DataTable();
                    using (SqlDataReader rd = cmdGia.ExecuteReader())
                    {
                        dtMon.Load(rd);
                    }

                    if (dtMon.Rows.Count == 0)
                        throw new Exception("Không tìm thấy món này trong thực đơn.");
                    if (Convert.ToBoolean(dtMon.Rows[0]["TrangThaiKinhDoanh"]) == false)
                        throw new Exception("Món này hiện đã ngừng kinh doanh.");

                    decimal donGia = Convert.ToDecimal(dtMon.Rows[0]["GiaBan"]);

                    // Tìm lần gọi tiếp theo của món này trong phiếu
                    SqlCommand cmdLan = new SqlCommand(
                        "SELECT ISNULL(MAX(LanGoi), 0) + 1 FROM dbo.ChiTietMon WHERE MaPhieu = @MaPhieu AND MaMon = @MaMon",
                        conn, trans);
                    cmdLan.Parameters.AddWithValue("@MaPhieu", maPhieuThucTe);
                    cmdLan.Parameters.AddWithValue("@MaMon", maMon);
                    int lanGoi = Convert.ToInt32(cmdLan.ExecuteScalar());

                    SqlCommand cmdInsert = new SqlCommand(
                        @"INSERT INTO dbo.ChiTietMon (MaPhieu, MaMon, LanGoi, SoLuong, DonGia, TrangThaiCheBien, ThoiGianXacNhan, GhiChu)
                          VALUES (@MaPhieu, @MaMon, @LanGoi, @SoLuong, @DonGia, 'CHO_CHE_BIEN', NULL, @GhiChu)",
                        conn, trans);
                    cmdInsert.Parameters.AddWithValue("@MaPhieu", maPhieuThucTe);
                    cmdInsert.Parameters.AddWithValue("@MaMon", maMon);
                    cmdInsert.Parameters.AddWithValue("@LanGoi", lanGoi);
                    cmdInsert.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdInsert.Parameters.AddWithValue("@DonGia", donGia);
                    if (string.IsNullOrWhiteSpace(ghiChu))
                        cmdInsert.Parameters.AddWithValue("@GhiChu", DBNull.Value);
                    else
                        cmdInsert.Parameters.AddWithValue("@GhiChu", ghiChu.Trim());

                    cmdInsert.ExecuteNonQuery();
                    trans.Commit();
                    return maPhieuThucTe;
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        // Sửa số lượng của 1 dòng món đang ở trạng thái CHO_CHE_BIEN
        public static void UpdateOrderItemQuantity(string maPhieu, string maMon, int lanGoi, int soLuongMoi)
        {
            if (AuthorizationService.HasPermission(Permission.CreateOrUpdateOrders) == false)
                throw new Exception("Bạn không có quyền sửa số lượng món.");
            AccountService.RequireValidSession();
            if (soLuongMoi <= 0)
                throw new Exception("Số lượng mới phải lớn hơn 0.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    SqlCommand cmdCheck = new SqlCommand(
                        "SELECT TrangThaiCheBien FROM dbo.ChiTietMon WHERE MaPhieu = @MaPhieu AND MaMon = @MaMon AND LanGoi = @LanGoi",
                        conn, trans);
                    cmdCheck.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdCheck.Parameters.AddWithValue("@MaMon", maMon);
                    cmdCheck.Parameters.AddWithValue("@LanGoi", lanGoi);
                    object kq = cmdCheck.ExecuteScalar();

                    if (kq == null)
                        throw new Exception("Không tìm thấy dòng món cần sửa.");

                    if (kq.ToString() != "CHO_CHE_BIEN")
                        throw new Exception("Chỉ sửa được số lượng của món đang ở trạng thái 'Chờ chế biến'.");

                    SqlCommand cmdUpdate = new SqlCommand(
                        "UPDATE dbo.ChiTietMon SET SoLuong = @SoLuong WHERE MaPhieu = @MaPhieu AND MaMon = @MaMon AND LanGoi = @LanGoi",
                        conn, trans);
                    cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuongMoi);
                    cmdUpdate.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdUpdate.Parameters.AddWithValue("@MaMon", maMon);
                    cmdUpdate.Parameters.AddWithValue("@LanGoi", lanGoi);
                    cmdUpdate.ExecuteNonQuery();

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        // Tìm số thứ tự lớn nhất cho mã biến động kho (BDK00001, BDK00002...)
        private static int LaySoBienDongLonNhat(SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT MaBienDong FROM dbo.BienDongKho WITH (HOLDLOCK) WHERE MaBienDong LIKE 'BDK%'",
                conn, trans);
            DataTable dt = new DataTable();
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                dt.Load(rd);
            }

            int max = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ma = dt.Rows[i]["MaBienDong"].ToString();
                if (ma.Length > 3)
                {
                    int so;
                    if (int.TryParse(ma.Substring(3), out so) && so > max)
                        max = so;
                }
            }
            return max;
        }

        // Xác nhận chế biến 1 dòng món: kiểm tra công thức, trừ kho, ghi BienDongKho trong cùng 1 transaction
        public static void ConfirmPreparation(string maPhieu, string maMon, int lanGoi)
        {
            if (AuthorizationService.HasPermission(Permission.ConfirmPreparation) == false)
                throw new Exception("Bạn không có quyền xác nhận chế biến.");
            AccountService.RequireValidSession();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // [ĐÃ SỬA 1] Join thêm PhieuGoiMon để kiểm tra phiếu vẫn đang mở (DANG_MO)
                    SqlCommand cmdGet = new SqlCommand(
                        @"SELECT ct.SoLuong, ct.TrangThaiCheBien, m.TenMon, p.TrangThaiPhieu
                          FROM dbo.ChiTietMon ct
                          INNER JOIN dbo.Mon m ON ct.MaMon = m.MaMon
                          INNER JOIN dbo.PhieuGoiMon p ON ct.MaPhieu = p.MaPhieu
                          WHERE ct.MaPhieu = @MaPhieu AND ct.MaMon = @MaMon AND ct.LanGoi = @LanGoi",
                        conn, trans);
                    cmdGet.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdGet.Parameters.AddWithValue("@MaMon", maMon);
                    cmdGet.Parameters.AddWithValue("@LanGoi", lanGoi);

                    DataTable dtDong = new DataTable();
                    using (SqlDataReader rd = cmdGet.ExecuteReader())
                    {
                        dtDong.Load(rd);
                    }

                    if (dtDong.Rows.Count == 0)
                        throw new Exception("Không tìm thấy dòng món cần xác nhận chế biến.");

                    string trangThaiPhieu = dtDong.Rows[0]["TrangThaiPhieu"].ToString();
                    if (trangThaiPhieu != "DANG_MO")
                        throw new Exception("Phiếu gọi món không còn ở trạng thái 'Đang mở'.");

                    string trangThai = dtDong.Rows[0]["TrangThaiCheBien"].ToString();
                    if (trangThai != "CHO_CHE_BIEN")
                        throw new Exception("Món này không còn ở trạng thái 'Chờ chế biến'.");

                    int soLuongMon = Convert.ToInt32(dtDong.Rows[0]["SoLuong"]);
                    string tenMon = dtDong.Rows[0]["TenMon"].ToString();

                    // Gọi RecipeService của Chi để lấy danh sách nguyên liệu cần dùng theo công thức
                    RecipeService recipeService = new RecipeService();
                    DataTable dtNguyenLieuCan = recipeService.GetRecipeForProcessing(
                        maMon, soLuongMon, UserSession.MaVaiTro, conn, trans);

                    if (dtNguyenLieuCan.Rows.Count == 0)
                        throw new Exception("Món '" + tenMon + "' chưa có công thức nên không thể xác nhận chế biến.");

                    // Kiểm tra từng nguyên liệu xem còn đủ tồn kho không
                    for (int i = 0; i < dtNguyenLieuCan.Rows.Count; i++)
                    {
                        DataRow nl = dtNguyenLieuCan.Rows[i];
                        bool dangSuDung = Convert.ToBoolean(nl["TrangThaiSuDung"]);
                        string tenNL = nl["TenNguyenLieu"].ToString();
                        string donVi = nl["DonViTinh"].ToString();
                        decimal canDung = Convert.ToDecimal(nl["SoLuongCanDung"]);
                        decimal tonKho = Convert.ToDecimal(nl["SoLuongTon"]);

                        if (dangSuDung == false)
                            throw new Exception("Nguyên liệu '" + tenNL + "' đã ngừng sử dụng.");

                        if (tonKho < canDung)
                            throw new Exception("Không đủ nguyên liệu '" + tenNL + "' (cần " +
                                canDung.ToString("0.###") + " " + donVi + ", hiện còn " +
                                tonKho.ToString("0.###") + " " + donVi + ").");
                    }

                    // Đủ kho -> Trừ tồn kho từng nguyên liệu và ghi lịch sử BienDongKho (XUAT)
                    int soBienDong = LaySoBienDongLonNhat(conn, trans);

                    for (int i = 0; i < dtNguyenLieuCan.Rows.Count; i++)
                    {
                        DataRow nl = dtNguyenLieuCan.Rows[i];
                        string maNL = nl["MaNguyenLieu"].ToString();
                        decimal canDung = Convert.ToDecimal(nl["SoLuongCanDung"]);

                        SqlCommand cmdTruKho = new SqlCommand(
                            @"UPDATE dbo.NguyenLieu
                              SET SoLuongTon = SoLuongTon - @CanDung
                              WHERE MaNguyenLieu = @MaNL AND SoLuongTon >= @CanDung",
                            conn, trans);
                        cmdTruKho.Parameters.AddWithValue("@CanDung", canDung);
                        cmdTruKho.Parameters.AddWithValue("@MaNL", maNL);
                        int dongAnhHuong = cmdTruKho.ExecuteNonQuery();
                        if (dongAnhHuong == 0)
                            throw new Exception("Tồn kho nguyên liệu thay đổi vừa đủ không kịp trừ.");

                        soBienDong++;
                        string maBDK = "BDK" + soBienDong.ToString("D5");

                        SqlCommand cmdGhiBDK = new SqlCommand(
                            @"INSERT INTO dbo.BienDongKho (MaBienDong, LoaiBienDong, SoLuong, ThoiGian, MaNguyenLieu, MaPhieu, MaMon, LanGoi)
                              VALUES (@MaBienDong, 'XUAT', @SoLuong, GETDATE(), @MaNguyenLieu, @MaPhieu, @MaMon, @LanGoi)",
                            conn, trans);
                        cmdGhiBDK.Parameters.AddWithValue("@MaBienDong", maBDK);
                        cmdGhiBDK.Parameters.AddWithValue("@SoLuong", canDung);
                        cmdGhiBDK.Parameters.AddWithValue("@MaNguyenLieu", maNL);
                        cmdGhiBDK.Parameters.AddWithValue("@MaPhieu", maPhieu);
                        cmdGhiBDK.Parameters.AddWithValue("@MaMon", maMon);
                        cmdGhiBDK.Parameters.AddWithValue("@LanGoi", lanGoi);
                        cmdGhiBDK.ExecuteNonQuery();
                    }

                    // [ĐÃ SỬA 2] Chỉ cập nhật khi món vẫn đang ở CHO_CHE_BIEN để chặn trừ kho 2 lần nếu bấm đồng thời
                    SqlCommand cmdCapNhat = new SqlCommand(
                        @"UPDATE dbo.ChiTietMon
                          SET TrangThaiCheBien = 'DA_CHE_BIEN', ThoiGianXacNhan = GETDATE()
                          WHERE MaPhieu = @MaPhieu
                            AND MaMon = @MaMon
                            AND LanGoi = @LanGoi
                            AND TrangThaiCheBien = 'CHO_CHE_BIEN'",
                        conn, trans);
                    cmdCapNhat.Parameters.AddWithValue("@MaPhieu", maPhieu);
                    cmdCapNhat.Parameters.AddWithValue("@MaMon", maMon);
                    cmdCapNhat.Parameters.AddWithValue("@LanGoi", lanGoi);

                    int affected = cmdCapNhat.ExecuteNonQuery();
                    if (affected == 0)
                        throw new Exception("Món này đã được xác nhận chế biến hoặc đã thay đổi trạng thái trước đó.");

                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }
    }
}