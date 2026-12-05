using System;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.BLL
{
    // Mục đích: Kiểm tra dữ liệu đầu vào của Thủ kho trước khi xuống lớp DAL (chạy cả Demo lẫn Sql). Người lập: TV4.
    public partial class TV4BLL
    {
        #region Method/Function
        // Created by TV4 - 05/12/2026: Phải chọn phiếu; người thực hiện phải là người đang đăng nhập.
        partial void KiemNhanHang(PhieuNhap p, string nguoi)
        {
            if (p == null) throw new InvalidOperationException("[60401] Chưa chọn phiếu nhập.");
            if (nguoi != PhienLamViec.Ma) throw new InvalidOperationException("[60402] Người thực hiện phải là người đang đăng nhập.");
        }
        partial void KiemXuatKho(PhieuXuat p, string nguoi)
        {
            if (p == null) throw new InvalidOperationException("[60403] Chưa chọn phiếu xuất.");
            if (nguoi != PhienLamViec.Ma) throw new InvalidOperationException("[60402] Người thực hiện phải là người đang đăng nhập.");
        }
        // Created by TV4 - 05/12/2026: Lý do đóng đợt tối đa 500 ký tự.
        partial void KiemDongDotThuKho(Dot d, string lyDo, string nguoi)
        {
            if (d == null) throw new InvalidOperationException("[60404] Chưa chọn đợt.");
            if ((lyDo ?? "").Length > 500) throw new InvalidOperationException("[60405] Lý do tối đa 500 ký tự.");
            if (nguoi != PhienLamViec.Ma) throw new InvalidOperationException("[60402] Người thực hiện phải là người đang đăng nhập.");
        }
        #endregion
    }
}
