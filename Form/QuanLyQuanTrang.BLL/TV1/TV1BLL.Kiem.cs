using System;
using System.Linq;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.BLL
{
    // Mục đích: Kiểm tra dữ liệu đầu vào của cán bộ đơn vị trước khi xuống lớp DAL (chạy cả Demo lẫn Sql). Người lập: TV1.
    public partial class TV1BLL
    {
        #region Method/Function
        // Created by TV1 - 05/12/2026: Kiểm tra thông tin quân nhân khi thêm hoặc sửa.
        private void KiemQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong)
        {
            if (String.IsNullOrWhiteSpace(donVi)) throw new InvalidOperationException("[60101] Chưa xác định đơn vị.");
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("[60102] Mã quân nhân bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 100) throw new InvalidOperationException("[60104] Họ tên bắt buộc, tối đa 100 ký tự.");
            if ((capBac ?? "").Length > 50 || (chucVu ?? "").Length > 100) throw new InvalidOperationException("[60105] Cấp bậc tối đa 50 ký tự, chức vụ tối đa 100 ký tự.");
            if (ngaySinh.HasValue && ngaySinh.Value.Date > Ngay.Date) throw new InvalidOperationException("[60106] Ngày sinh không được sau ngày hiện tại.");
            if (!DsDoiTuong.ContainsKey(doiTuong ?? "")) throw new InvalidOperationException("[60107] Chọn đối tượng hợp lệ.");
        }
        partial void KiemThemQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong) { KiemQuanNhan(donVi, ma, ten, ngaySinh, capBac, chucVu, doiTuong); }
        partial void KiemSuaQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong) { KiemQuanNhan(donVi, ma, ten, ngaySinh, capBac, chucVu, doiTuong); }
        // Created by TV1 - 05/12/2026: 7 số đo phải lớn hơn 0 và không quá 300 cm; ghi chú tối đa 200 ký tự.
        partial void KiemLuuSoDo(string donVi, string qn, int[] so, string ghiChu)
        {
            if (so == null || so.Length != 7 || so.Any(v => v <= 0 || v > 300)) throw new InvalidOperationException("Cả 7 số đo phải lớn hơn 0 và không vượt 300 cm.");
            if ((ghiChu ?? "").Length > 200) throw new InvalidOperationException("Ghi chú tối đa 200 ký tự.");
        }
        // Created by TV1 - 05/12/2026: Số lượng báo cáo phải lớn hơn 0.
        partial void KiemLuuDongBaoCao(Dot d, BaoCao b, string qn, string qt, int sl)
        {
            if (d == null || b == null) throw new InvalidOperationException("Chưa chọn đợt hoặc báo cáo.");
            if (sl <= 0) throw new InvalidOperationException("Số lượng phải lớn hơn 0.");
        }
        #endregion
    }
}
