using System;

namespace QuanLyQuanTrang.DTO
{
    // Mục đích: Hằng số trạng thái dùng chung cho mọi lớp (khớp giá trị cột TrangThai trong CSDL).
    public static class Hang
    {
        public const string DA_GUI = "Đã gửi", DA_GOP = "Đã gộp vào phiếu", DANG_LAP = "Đang lập", CHO_DUYET = "Chờ duyệt", DA_DUYET = "Đã duyệt", TU_CHOI = "Từ chối", DANG_MO = "Đang mở", DANG_MAY = "Đang may", DA_LAP_PHIEU = "Đã lập phiếu", DA_DONG = "Đã đóng", DA_NHAP = "Đã nhập kho", DA_XUAT = "Đã xuất kho";
        public static readonly DateTime NGAY_GOC = new DateTime(2026, 12, 4);
        // Báo cáo hợp lệ để tổng hợp: đã gửi hoặc đã gộp vào phiếu.
        public static bool HopLe(BaoCao b) { return b != null && (b.TrangThai == DA_GUI || b.TrangThai == DA_GOP); }
    }
}
