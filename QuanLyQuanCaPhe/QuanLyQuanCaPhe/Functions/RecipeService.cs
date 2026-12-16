using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyQuanCaPhe.Data;

namespace QuanLyQuanCaPhe.Functions
{
    public class RecipeService
    {
        // Đọc công thức của 1 món để hiển thị lên giao diện
        public DataTable GetRecipeByMaMon(string maMon, string maVaiTro)
        {
            if (string.IsNullOrWhiteSpace(maMon))
                throw new Exception("Mã món không được để trống.");

            KiemTraQuyenXemCongThuc(maVaiTro);

            string sql = @"
                SELECT
                    ct.MaCongThuc,
                    ct.MaMon,
                    m.TenMon,
                    ctc.MaNguyenLieu,
                    nl.TenNguyenLieu,
                    nl.DonViTinh,
                    ctc.DinhLuong,
                    nl.TrangThaiSuDung,
                    nl.SoLuongTon
                FROM dbo.CongThuc ct
                INNER JOIN dbo.Mon m ON m.MaMon = ct.MaMon
                INNER JOIN dbo.ChiTietCongThuc ctc ON ctc.MaCongThuc = ct.MaCongThuc
                INNER JOIN dbo.NguyenLieu nl ON nl.MaNguyenLieu = ctc.MaNguyenLieu
                WHERE ct.MaMon = @MaMon
                ORDER BY ctc.MaNguyenLieu";

            return DatabaseHelper.GetData(sql, new SqlParameter("@MaMon", maMon.Trim()));
        }

        // Lấy danh sách nguyên liệu cần dùng khi xác nhận chế biến (dùng chung connection & transaction với OrderService)
        public DataTable GetRecipeForProcessing(
            string maMon,
            int soLuongMon,
            string maVaiTro,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (string.IsNullOrWhiteSpace(maMon))
                throw new Exception("Mã món không được để trống.");

            if (soLuongMon <= 0)
                throw new Exception("Số lượng món phải lớn hơn 0.");

            KiemTraQuyenXemCongThuc(maVaiTro);

            string sql = @"
                SELECT
                    ct.MaCongThuc,
                    ct.MaMon,
                    ctc.MaNguyenLieu,
                    nl.TenNguyenLieu,
                    nl.DonViTinh,
                    ctc.DinhLuong AS DinhLuongMotDonVi,
                    CAST(ctc.DinhLuong * @SoLuongMon AS DECIMAL(18,3)) AS SoLuongCanDung,
                    nl.SoLuongTon,
                    nl.TrangThaiSuDung
                FROM dbo.CongThuc ct
                INNER JOIN dbo.ChiTietCongThuc ctc ON ctc.MaCongThuc = ct.MaCongThuc
                INNER JOIN dbo.NguyenLieu nl ON nl.MaNguyenLieu = ctc.MaNguyenLieu
                WHERE ct.MaMon = @MaMon
                ORDER BY ctc.MaNguyenLieu";

            SqlCommand cmd = new SqlCommand(sql, connection, transaction);
            cmd.Parameters.AddWithValue("@MaMon", maMon.Trim());
            cmd.Parameters.AddWithValue("@SoLuongMon", soLuongMon);

            DataTable dt = new DataTable("NguyenLieuCanDung");
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                dt.Load(rd);
            }
            return dt;
        }

        // Lấy danh sách nguyên liệu đang sử dụng để chọn khi tạo/sửa công thức
        public DataTable GetActiveIngredients(string maVaiTro)
        {
            KiemTraQuyenSuaCongThuc(maVaiTro);

            string sql = @"
                SELECT MaNguyenLieu, TenNguyenLieu, DonViTinh, SoLuongTon, MucTonToiThieu
                FROM dbo.NguyenLieu
                WHERE TrangThaiSuDung = 1
                ORDER BY TenNguyenLieu";

            return DatabaseHelper.GetData(sql);
        }

        // Tạo mới hoặc cập nhật công thức cho 1 món
        public string SaveRecipe(string maMon, DataTable chiTietCongThuc, string maVaiTro)
        {
            KiemTraQuyenSuaCongThuc(maVaiTro);

            if (string.IsNullOrWhiteSpace(maMon))
                throw new Exception("Mã món không được để trống.");

            maMon = maMon.Trim();

            if (chiTietCongThuc == null || !chiTietCongThuc.Columns.Contains("MaNguyenLieu") || !chiTietCongThuc.Columns.Contains("DinhLuong"))
                throw new Exception("Bảng công thức phải có cột MaNguyenLieu và DinhLuong.");

            // Kiểm tra từng dòng nguyên liệu bằng vòng lặp đơn giản
            List<string> dsMaNL = new List<string>();
            List<decimal> dsDinhLuong = new List<decimal>();

            for (int i = 0; i < chiTietCongThuc.Rows.Count; i++)
            {
                DataRow row = chiTietCongThuc.Rows[i];
                if (row.RowState == DataRowState.Deleted)
                    continue;

                string maNL = "";
                if (row["MaNguyenLieu"] != null)
                    maNL = row["MaNguyenLieu"].ToString().Trim();
                if (maNL == "")
                    throw new Exception("Mỗi dòng công thức phải chọn nguyên liệu.");

                if (dsMaNL.Contains(maNL))
                    throw new Exception("Nguyên liệu " + maNL + " bị chọn trùng trong cùng công thức.");

                decimal dinhLuong;
                if (row["DinhLuong"] == DBNull.Value || !decimal.TryParse(row["DinhLuong"].ToString(), out dinhLuong))
                    throw new Exception("Định lượng của nguyên liệu " + maNL + " không hợp lệ.");

                if (dinhLuong <= 0)
                    throw new Exception("Định lượng nguyên liệu phải lớn hơn 0.");

                dsMaNL.Add(maNL);
                dsDinhLuong.Add(dinhLuong);
            }

            if (dsMaNL.Count == 0)
                throw new Exception("Một công thức phải có ít nhất 1 nguyên liệu hợp lệ.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // Kiểm tra món có tồn tại không
                    SqlCommand cmdCheckMon = new SqlCommand("SELECT COUNT(*) FROM dbo.Mon WHERE MaMon = @MaMon", conn, trans);
                    cmdCheckMon.Parameters.AddWithValue("@MaMon", maMon);
                    if (Convert.ToInt32(cmdCheckMon.ExecuteScalar()) == 0)
                        throw new Exception("Mã món không tồn tại.");

                    // Tìm xem món đã có mã công thức chưa
                    SqlCommand cmdFindCT = new SqlCommand("SELECT MaCongThuc FROM dbo.CongThuc WHERE MaMon = @MaMon", conn, trans);
                    cmdFindCT.Parameters.AddWithValue("@MaMon", maMon);
                    object kqCT = cmdFindCT.ExecuteScalar();

                    string maCongThuc = "";
                    if (kqCT == null || kqCT == DBNull.Value)
                    {
                        maCongThuc = TaoMaCongThucMoi(conn, trans);
                        SqlCommand cmdInsertCT = new SqlCommand(
                            "INSERT INTO dbo.CongThuc (MaCongThuc, MaMon) VALUES (@MaCongThuc, @MaMon)",
                            conn, trans);
                        cmdInsertCT.Parameters.AddWithValue("@MaCongThuc", maCongThuc);
                        cmdInsertCT.Parameters.AddWithValue("@MaMon", maMon);
                        cmdInsertCT.ExecuteNonQuery();
                    }
                    else
                    {
                        maCongThuc = kqCT.ToString();
                        SqlCommand cmdDeleteOld = new SqlCommand(
                            "DELETE FROM dbo.ChiTietCongThuc WHERE MaCongThuc = @MaCongThuc",
                            conn, trans);
                        cmdDeleteOld.Parameters.AddWithValue("@MaCongThuc", maCongThuc);
                        cmdDeleteOld.ExecuteNonQuery();
                    }

                    // Thêm từng dòng chi tiết công thức mới
                    for (int i = 0; i < dsMaNL.Count; i++)
                    {
                        string maNL = dsMaNL[i];
                        decimal dinhLuong = dsDinhLuong[i];

                        SqlCommand cmdCheckNL = new SqlCommand(
                            "SELECT TrangThaiSuDung FROM dbo.NguyenLieu WHERE MaNguyenLieu = @MaNL",
                            conn, trans);
                        cmdCheckNL.Parameters.AddWithValue("@MaNL", maNL);
                        object ttNL = cmdCheckNL.ExecuteScalar();

                        if (ttNL == null || ttNL == DBNull.Value)
                            throw new Exception("Nguyên liệu " + maNL + " không tồn tại.");
                        if (!Convert.ToBoolean(ttNL))
                            throw new Exception("Nguyên liệu " + maNL + " đã ngừng sử dụng.");

                        SqlCommand cmdInsertDetail = new SqlCommand(
                            "INSERT INTO dbo.ChiTietCongThuc (MaCongThuc, MaNguyenLieu, DinhLuong) VALUES (@MaCongThuc, @MaNL, @DinhLuong)",
                            conn, trans);
                        cmdInsertDetail.Parameters.AddWithValue("@MaCongThuc", maCongThuc);
                        cmdInsertDetail.Parameters.AddWithValue("@MaNL", maNL);
                        cmdInsertDetail.Parameters.AddWithValue("@DinhLuong", dinhLuong);
                        cmdInsertDetail.ExecuteNonQuery();
                    }

                    trans.Commit();
                    return maCongThuc;
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }

        private string TaoMaCongThucMoi(SqlConnection conn, SqlTransaction trans)
        {
            string sql = "SELECT MaCongThuc FROM dbo.CongThuc WHERE MaCongThuc LIKE 'CT%'";
            SqlCommand cmd = new SqlCommand(sql, conn, trans);
            DataTable dt = new DataTable();
            using (SqlDataReader rd = cmd.ExecuteReader())
            {
                dt.Load(rd);
            }

            int max = 0;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string ma = dt.Rows[i]["MaCongThuc"].ToString();
                if (ma.Length > 2)
                {
                    int so;
                    if (int.TryParse(ma.Substring(2), out so) && so > max)
                        max = so;
                }
            }

            int soMoi = max + 1;
            return "CT" + soMoi.ToString("D3");
        }

        private void KiemTraQuyenXemCongThuc(string maVaiTro)
        {
            if (AuthorizationService.HasAnyPermission(
                Permission.LookupRecipes,
                Permission.ManageRecipes,
                Permission.ConfirmPreparation))
            {
                return;
            }

            string role = "";
            if (maVaiTro != null)
                role = maVaiTro.Trim().ToUpper();
            if (role != "VT01" && role != "VT03" && role != "VT04")
                throw new UnauthorizedAccessException("Vai trò hiện tại không có quyền tra cứu công thức.");
        }

        private void KiemTraQuyenSuaCongThuc(string maVaiTro)
        {
            if (AuthorizationService.HasPermission(Permission.ManageRecipes))
                return;

            string role = "";
            if (maVaiTro != null)
                role = maVaiTro.Trim().ToUpper();
            if (role != "VT01")
                throw new UnauthorizedAccessException("Chỉ Admin mới được tạo hoặc cập nhật công thức.");
        }
    }
}
