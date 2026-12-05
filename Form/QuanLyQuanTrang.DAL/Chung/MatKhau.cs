using System;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Kiểm tra mật khẩu so với MatKhauHash (BCrypt) của bảng NguoiDung. Người lập: TV4.
    // Dùng phản xạ để project biên dịch được khi chưa cài NuGet; chạy chế độ Sql cần cài gói BCrypt.Net-Next cho project GUI.
    public static class MatKhau
    {
        // Created by TV4 - 05/12/2026: Trả true nếu mật khẩu khớp hash.
        public static bool Kiem(string hash, string matKhau)
        {
            if (String.IsNullOrEmpty(hash)) return false;
            var kieu = Type.GetType("BCrypt.Net.BCrypt, BCrypt.Net-Next");
            if (kieu == null) throw new InvalidOperationException("Chưa cài gói NuGet BCrypt.Net-Next cho project GUI (cần để kiểm tra mật khẩu ở chế độ Sql).");
            var ham = kieu.GetMethod("Verify", new[] { typeof(string), typeof(string) });
            return (bool)ham.Invoke(null, new object[] { matKhau, hash });
        }
    }
}
