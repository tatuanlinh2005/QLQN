using System;
using System.Collections.Generic;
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
            if (!dongY && (String.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length > 500))
                throw new InvalidOperationException("Từ chối phải ghi lý do (tối đa 500 ký tự).");
        }

        private static void KiemNguoiDuyetKhacTao(string nguoiDuyet, string nguoiTao)
        {
            if (!String.IsNullOrEmpty(nguoiTao) && String.Equals(nguoiDuyet, nguoiTao, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Người duyệt phải khác người lập/tạo.");
        }

        partial void KiemDuyetDot(Dot d, bool dongY, string lyDo, string nguoi)
        {
            if (d == null) throw new InvalidOperationException("Chưa chọn đợt.");
            KiemNguoiDuyetKhacTao(nguoi, d.NguoiTao);
            KiemLyDo(dongY, lyDo);
        }

        partial void KiemDuyetPhieuNhap(PhieuNhap p, bool dongY, string lyDo, string nguoi)
        {
            if (p == null) throw new InvalidOperationException("Chưa chọn phiếu nhập.");
            KiemNguoiDuyetKhacTao(nguoi, p.NguoiLap);
            KiemLyDo(dongY, lyDo);
        }

        partial void KiemDuyetPhieuXuat(PhieuXuat p, bool dongY, string lyDo, string nguoi)
        {
            if (p == null) throw new InvalidOperationException("Chưa chọn phiếu xuất.");
            KiemNguoiDuyetKhacTao(nguoi, p.NguoiLap);
            KiemLyDo(dongY, lyDo);
        }

        partial void KiemThongKeCapPhat(DateTime tuNgay, DateTime denNgay, string maDonVi)
        {
            if (tuNgay.Date > denNgay.Date) throw new InvalidOperationException("Từ ngày không được sau đến ngày.");
            string dv = (maDonVi ?? "").Trim();
            if (dv != "" && !DonVi.ContainsKey(dv) && !DsDonViChiTiet.Any(x => String.Equals(x.Ma, dv, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Đơn vị lọc không tồn tại.");
        }

        partial void KiemLuuDonVi(string ma, string ten, string capDonVi, string maDonViCha, bool them)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã đơn vị bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 150) throw new InvalidOperationException("Tên đơn vị bắt buộc, tối đa 150 ký tự.");
            if (String.IsNullOrWhiteSpace(capDonVi) || capDonVi.Trim().Length > 50) throw new InvalidOperationException("Cấp đơn vị bắt buộc, tối đa 50 ký tự.");
            string maChuan = ma.Trim().ToUpperInvariant();
            string cha = String.IsNullOrWhiteSpace(maDonViCha) ? "" : maDonViCha.Trim().ToUpperInvariant();
            if (cha == maChuan) throw new InvalidOperationException("Đơn vị cha không được trùng chính đơn vị.");
            if (cha != "" && !DonVi.ContainsKey(cha) && !DsDonViChiTiet.Any(x => String.Equals(x.Ma, cha, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Đơn vị cha không tồn tại.");
            if (cha != "" && !them)
            {
                string cur = cha;
                var daQua = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                while (!String.IsNullOrEmpty(cur))
                {
                    if (String.Equals(cur, maChuan, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Cơ cấu đơn vị không được tạo chu trình.");
                    if (!daQua.Add(cur)) break;
                    var info = DsDonViChiTiet.FirstOrDefault(x => x.Ma == cur);
                    cur = info == null ? "" : info.MaDonViCha;
                }
            }
        }

        partial void KiemLuuKho(string ma, string ten, string viTri, bool them)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã kho bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 100) throw new InvalidOperationException("Tên kho bắt buộc, tối đa 100 ký tự.");
            if ((viTri ?? "").Trim().Length > 150) throw new InvalidOperationException("Vị trí kho tối đa 150 ký tự.");
        }

        partial void KiemLuuNcc(string ma, string ten, string sdt, string diaChi, bool them)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã nhà cung cấp bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 150) throw new InvalidOperationException("Tên nhà cung cấp bắt buộc, tối đa 150 ký tự.");
            if ((sdt ?? "").Trim().Length > 20) throw new InvalidOperationException("Số điện thoại tối đa 20 ký tự.");
            if ((diaChi ?? "").Trim().Length > 255) throw new InvalidOperationException("Địa chỉ tối đa 255 ký tự.");
        }

        partial void KiemLuuDoiTuong(string ma, string ten, bool them)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã đối tượng bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 100) throw new InvalidOperationException("Tên đối tượng bắt buộc, tối đa 100 ký tự.");
        }

        // Created by TV3 - 05/12/2026: Mã bắt buộc tối đa 10 ký tự, tên bắt buộc tối đa 150 ký tự.
        partial void KiemLuuDanhMuc(string loai, string ma, string ten, bool them)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 150) throw new InvalidOperationException("Tên bắt buộc, tối đa 150 ký tự.");
        }

        partial void KiemXoaDanhMuc(string loai, string ma)
        {
            if (String.IsNullOrWhiteSpace(ma)) throw new InvalidOperationException("Chưa chọn mục cần xóa.");
        }

        // Created by TV3 - 05/12/2026: Quân trang cần mã, tên, đơn vị tính và ít nhất một cỡ; KC00 không đi cùng cỡ khác.
        partial void KiemLuuQuanTrang(string ma, string ten, string chungLoai, string dvt, string[] co, bool them)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã quân trang bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 150) throw new InvalidOperationException("Tên quân trang bắt buộc, tối đa 150 ký tự.");
            if ((chungLoai ?? "").Trim().Length > 100) throw new InvalidOperationException("Chủng loại tối đa 100 ký tự.");
            if (String.IsNullOrWhiteSpace(dvt) || dvt.Trim().Length > 20) throw new InvalidOperationException("Đơn vị tính bắt buộc, tối đa 20 ký tự.");
            if (co == null || co.Length == 0) throw new InvalidOperationException("Chọn ít nhất một cỡ (KC00 nếu quân trang không chia cỡ).");
            if (co.Contains("KC00") && co.Length > 1) throw new InvalidOperationException("KC00 (không áp dụng) không đi cùng cỡ khác.");
        }

        partial void KiemXoaQuanTrang(string ma)
        {
            if (String.IsNullOrWhiteSpace(ma)) throw new InvalidOperationException("Chưa chọn quân trang cần xóa.");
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
