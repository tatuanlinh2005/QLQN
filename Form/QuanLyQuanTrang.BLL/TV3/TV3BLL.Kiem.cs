using System;
using System.Linq;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.BLL
{
    // Mục đích: Kiểm tra dữ liệu đầu vào của Trưởng ban và Quản trị trước khi xuống lớp DAL (chạy cả Demo lẫn Sql). Người lập: TV3.
    public partial class TV3BLL
    {
        #region Method/Function
        // Created by TV3 - 05/12/2026: Từ chối phải ghi lý do (tối đa 500 ký tự).
        private static void KiemLyDo(bool dongY, string lyDo)
        {
            if (!dongY && (String.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length > 500)) throw new InvalidOperationException("Từ chối phải ghi lý do (tối đa 500 ký tự).");
        }
        partial void KiemDuyetDot(Dot d, bool dongY, string lyDo, string nguoi) { if (d == null) throw new InvalidOperationException("Chưa chọn đợt."); KiemLyDo(dongY, lyDo); }
        partial void KiemDuyetPhieuNhap(PhieuNhap p, bool dongY, string lyDo, string nguoi) { if (p == null) throw new InvalidOperationException("Chưa chọn phiếu nhập."); KiemLyDo(dongY, lyDo); }
        partial void KiemDuyetPhieuXuat(PhieuXuat p, bool dongY, string lyDo, string nguoi) { if (p == null) throw new InvalidOperationException("Chưa chọn phiếu xuất."); KiemLyDo(dongY, lyDo); }
        // Created by TV3 - 05/12/2026: Mã bắt buộc tối đa 10 ký tự, tên bắt buộc tối đa 150 ký tự.
        partial void KiemLuuDanhMuc(string loai, string ma, string ten, bool them)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 150) throw new InvalidOperationException("Tên bắt buộc, tối đa 150 ký tự.");
        }
        // Created by TV3 - 05/12/2026: Quân trang cần mã, tên, đơn vị tính và ít nhất một cỡ; KC00 không đi cùng cỡ khác.
        partial void KiemLuuQuanTrang(string ma, string ten, string dvt, string[] co, bool them)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã quân trang bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || String.IsNullOrWhiteSpace(dvt)) throw new InvalidOperationException("Nhập tên và đơn vị tính.");
            if (co == null || co.Length == 0) throw new InvalidOperationException("Chọn ít nhất một cỡ (KC00 nếu quân trang không chia cỡ).");
            if (co.Contains("KC00") && co.Length > 1) throw new InvalidOperationException("KC00 (không áp dụng) không đi cùng cỡ khác.");
        }
        // Created by TV3 - 05/12/2026: Hai phiên bản tiêu chuẩn cùng quân trang và đối tượng không được chồng ngày.
        partial void KiemThemTieuChuan(string qt, string doiTuong, int soLuong, int nienHan, DateTime tu, DateTime? den)
        {
            if (!QuanTrang.Any(q => q.Ma == qt) || !DsDoiTuong.ContainsKey(doiTuong ?? "")) throw new InvalidOperationException("Chọn quân trang và đối tượng.");
            if (soLuong <= 0 || nienHan <= 0) throw new InvalidOperationException("Số lượng định mức và niên hạn phải lớn hơn 0.");
            if (den.HasValue && den.Value.Date < tu.Date) throw new InvalidOperationException("Đến ngày không được trước từ ngày.");
            foreach (var t in DsTieuChuan.Where(x => x.Qt == qt && x.DoiTuong == doiTuong))
                if (tu.Date <= (t.Den ?? DateTime.MaxValue).Date && t.Tu.Date <= (den ?? DateTime.MaxValue).Date)
                    throw new InvalidOperationException("Chồng ngày với phiên bản " + t.Ma + " (" + t.Tu.ToString("dd/MM/yyyy") + " – " + (t.Den.HasValue ? t.Den.Value.ToString("dd/MM/yyyy") : "chưa kết thúc") + "). Hãy kết thúc phiên bản cũ trước.");
        }
        // Created by TV3 - 05/12/2026: Ngày kết thúc không được trước ngày bắt đầu; phiên bản đã kết thúc thì không kết thúc lại.
        partial void KiemKetThucTieuChuan(string ma, DateTime den)
        {
            var t = DsTieuChuan.FirstOrDefault(x => x.Ma == ma);
            if (t == null) throw new InvalidOperationException("Chưa chọn phiên bản.");
            if (t.Den.HasValue) throw new InvalidOperationException("Phiên bản này đã có ngày kết thúc.");
            if (den.Date < t.Tu.Date) throw new InvalidOperationException("Ngày kết thúc không được trước ngày bắt đầu.");
        }
        #endregion
    }
}
