using System;
using System.Linq;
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
            if (d == null || String.IsNullOrWhiteSpace(d.Ma) || d.Ma.Length > 15 || String.IsNullOrWhiteSpace(d.Ten) || d.Ten.Length > 150)
                throw new InvalidOperationException("Mã đợt (tối đa 15) và tên đợt (tối đa 150) là bắt buộc.");
            if (d.QuanTrang == null || d.DonVi == null || d.QuanTrang.Count == 0 || d.DonVi.Count == 0)
                throw new InvalidOperationException("Chọn ít nhất một quân trang và một đơn vị.");
            if (d.QuanTrang.Concat(d.DonVi).Any(x=>String.IsNullOrWhiteSpace(x)||x.Length>10||x.Contains(",")) ||
                d.QuanTrang.Distinct(StringComparer.OrdinalIgnoreCase).Count()!=d.QuanTrang.Count || d.DonVi.Distinct(StringComparer.OrdinalIgnoreCase).Count()!=d.DonVi.Count)
                throw new InvalidOperationException("Phạm vi chứa mã trùng hoặc không hợp lệ.");
            if (d.Han.Date < Ngay.Date || d.Hen.Date < d.Han.Date) throw new InvalidOperationException("Hạn và ngày hẹn không hợp lệ.");
            if (String.IsNullOrWhiteSpace(d.Kho) || !Kho.ContainsKey(d.Kho) || (d.Loai=="May đo" && !Ncc.ContainsKey(d.Ncc)))
                throw new InvalidOperationException("Kho hoặc nhà cung cấp không hợp lệ.");
            if (d.QuanTrang.Any(ma=>!QuanTrang.Any(q=>q.Ma==ma&&q.HoatDong&&(d.Loai!="May đo"||q.Co.Contains("KC_MD")))))
                throw new InvalidOperationException("Quân trang không hợp lệ với loại đợt.");
            var dv=dal.DonViLapDot();
            if (d.DonVi.Any(ma=>!dv.ContainsKey(ma))) throw new InvalidOperationException("Đơn vị chưa đủ điều kiện tham gia.");
            var cu=dal.DocDanhSachDot().FirstOrDefault(x=>String.Equals(x.Ma,d.Ma,StringComparison.OrdinalIgnoreCase));
            if (them && cu!=null) throw new InvalidOperationException("Mã đợt đã tồn tại.");
            if (!them && (cu==null||cu.TrangThai!=Hang.TU_CHOI||cu.Loai!=d.Loai))
                throw new InvalidOperationException("Chỉ sửa đợt bị từ chối, không đổi loại đợt.");
        }
        partial void KiemDongDot(Dot d, string lyDo)
        {
            if (d==null || String.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length>500) throw new InvalidOperationException("Nhập lý do đóng đợt (tối đa 500 ký tự).");
            var cu=dal.DocDanhSachDot().FirstOrDefault(x=>x.Ma==d.Ma);
            if(cu==null || !cu.DuocDong) throw new InvalidOperationException("Đợt chưa đủ điều kiện đóng. Hãy tải lại dữ liệu.");
        }
        // Created by TV2 - 05/12/2026: Phiếu nhập phải có chi tiết và mã hợp lệ.
        partial void KiemLuuPhieuNhap(PhieuNhap p, bool them)
        {
            if (p == null || String.IsNullOrWhiteSpace(p.Ma) || p.Ma.Length > 15) throw new InvalidOperationException("Mã phiếu nhập bắt buộc, tối đa 15 ký tự.");
            if (p.Dong == null || p.Dong.Count == 0) throw new InvalidOperationException("Phiếu phải có chi tiết.");
            if(String.IsNullOrEmpty(p.Kho)||!Kho.ContainsKey(p.Kho)||String.IsNullOrEmpty(p.Ncc)||!Ncc.ContainsKey(p.Ncc)) throw new InvalidOperationException("Kho hoặc NCC không hợp lệ.");
            if(p.Dong.Any(x=>x.Sl<=0||!QuanTrang.Any(q=>q.Ma==x.Qt&&q.HoatDong&&q.Co.Contains(x.Co))||(p.Loai=="May đo"?x.Co!="KC_MD":x.Co=="KC_MD"))) throw new InvalidOperationException("Chi tiết nhập không hợp lệ.");
            if(!them && !PhieuNhap.Any(x=>x.Ma==p.Ma&&x.TrangThai==Hang.TU_CHOI&&x.Dot==p.Dot)) throw new InvalidOperationException("Chỉ trình lại phiếu nhập bị từ chối cùng mã và đợt.");
        }
        // Created by TV2 - 05/12/2026: Lý do trả báo cáo bắt buộc, tối đa 500 ký tự.
        partial void KiemTraLai(Dot d, BaoCao b, string lyDo)
        {
            if (!CoTheTraLai(d,b)) throw new InvalidOperationException("Không đủ điều kiện trả báo cáo.");
            if (String.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length > 500) throw new InvalidOperationException("Phải nhập lý do trả báo cáo (tối đa 500 ký tự).");
        }
        partial void KiemChotMay(Dot d)
        {
            if(d==null||d.Loai!="May đo") throw new InvalidOperationException("Chọn đợt may đo.");
            var loi=KiemTraChot(d); if(loi!="") throw new InvalidOperationException(loi);
        }
        partial void KiemGuiMay(Dot d)
        {
            if(d==null||d.Loai!="May đo"||d.TrangThai!=Hang.DANG_MAY||!d.Chot.HasValue||d.GuiMay.HasValue) throw new InvalidOperationException("Đợt chưa chốt hoặc đã gửi NCC.");
        }
        partial void KiemBaoMayXong(Dot d)
        {
            var loi=KiemTraBaoMayXong(d); if(loi!="") throw new InvalidOperationException(loi);
        }
        partial void KiemLapXuat(Dot d,string ma,bool xacNhanMayXong)
        {
            if(String.IsNullOrWhiteSpace(ma)||ma.Length>15) throw new InvalidOperationException("Mã phiếu xuất bắt buộc, tối đa 15 ký tự.");
            var loi=KiemTraLapXuat(d); if(loi!="") throw new InvalidOperationException(loi);
            if(d.Loai=="May đo"&&!xacNhanMayXong) throw new InvalidOperationException("Chưa xác nhận căn cứ may đo.");
        }
        #endregion
    }
}
