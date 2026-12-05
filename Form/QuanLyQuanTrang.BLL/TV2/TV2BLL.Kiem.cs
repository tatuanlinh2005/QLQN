using System;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.BLL
{
    // Mục đích: Kiểm tra dữ liệu đầu vào của Trợ lý quân nhu trước khi xuống lớp DAL. Người lập: TV2.
    public partial class TV2BLL
    {
        #region Method/Function
        // Created by TV2 - 05/12/2026: Kế hoạch đợt phải đủ mã, tên, phạm vi và ngày hợp lệ.
        partial void KiemLuuDot(Dot d, bool them)
        {
            if (d == null || String.IsNullOrWhiteSpace(d.Ma) || d.Ma.Length > 15 || String.IsNullOrWhiteSpace(d.Ten) || d.Ten.Length > 150) throw new InvalidOperationException("Mã đợt (tối đa 15) và tên đợt (tối đa 150) là bắt buộc.");
            if (d.QuanTrang.Count == 0 || d.DonVi.Count == 0) throw new InvalidOperationException("Chọn ít nhất một quân trang và một đơn vị.");
            if (d.Hen.Date < d.Han.Date) throw new InvalidOperationException("Ngày hẹn cấp phát không được trước hạn tổng hợp.");
        }
        // Created by TV2 - 05/12/2026: Phiếu nhập phải có chi tiết và mã hợp lệ.
        partial void KiemLuuPhieuNhap(PhieuNhap p, bool them)
        {
            if (p == null || String.IsNullOrWhiteSpace(p.Ma) || p.Ma.Length > 15) throw new InvalidOperationException("Mã phiếu nhập bắt buộc, tối đa 15 ký tự.");
            if (p.Dong.Count == 0) throw new InvalidOperationException("Phiếu phải có chi tiết.");
        }
        // Created by TV2 - 05/12/2026: Lý do trả báo cáo bắt buộc, tối đa 500 ký tự.
        partial void KiemTraLai(Dot d, BaoCao b, string lyDo)
        {
            if (String.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length > 500) throw new InvalidOperationException("Phải nhập lý do trả báo cáo (tối đa 500 ký tự).");
        }
        #endregion
    }
}
