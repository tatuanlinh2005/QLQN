using System;
using System.Configuration;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Đọc cấu hình nguồn dữ liệu từ App.config (Demo = bộ nhớ, Sql = SQL Server).
    // Người lập: Nhóm (dùng chung).
    public static class CauHinh
    {
        #region Property
        // Created by Nhóm - 05/12/2026: true khi App.config đặt NguonDuLieu = Sql.
        public static bool DungSql { get { return String.Equals(ConfigurationManager.AppSettings["NguonDuLieu"], "Sql", StringComparison.OrdinalIgnoreCase); } }
        // Created by Nhóm - 05/12/2026: TẠM THỜI khi test SQL: DangNhapTam = true thì đăng nhập Sql chỉ cần đúng tên đăng nhập, bỏ qua mật khẩu (không cần cài BCrypt). Xóa khóa khỏi App.config hoặc đặt false để kiểm mật khẩu thật.
        public static bool DangNhapTam { get { return String.Equals(ConfigurationManager.AppSettings["DangNhapTam"], "true", StringComparison.OrdinalIgnoreCase); } }
        // Created by Nhóm - 05/12/2026: Chuỗi kết nối tên "QuanLyQuanTrang" trong App.config.
        public static string ChuoiKetNoi
        {
            get
            {
                var c = ConfigurationManager.ConnectionStrings["QuanLyQuanTrang"];
                if (c == null || String.IsNullOrWhiteSpace(c.ConnectionString)) throw new InvalidOperationException("Thiếu chuỗi kết nối 'QuanLyQuanTrang' trong App.config.");
                return c.ConnectionString;
            }
        }
        #endregion
    }
}
