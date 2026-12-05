using System;
using System.Data;
using System.Linq;
using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.DAL.SqlHelper;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Truy cập dữ liệu của Trợ lý quân nhu (đợt cấp phát, tổng hợp nhu cầu, phiếu nhập, phiếu xuất). Người lập: TV2.
    // Nhiều SP của Trợ lý còn là khung THROW 60999: gọi sớm sẽ nhận thông báo "TODO [TV2]" rõ ràng.
    public class TV2DAL
    {
        #region Method/Function
        private static DuLieuMau Kho { get { return DuLieuMau.Instance; } }
        // Created by TV2 - 05/12/2026: Lưu kế hoạch đợt. Mới: sp_Dot_Tao. Sửa kế hoạch bị từ chối: sp_Dot_Sua (khung ở file 11).
        public void LuuDot(Dot d, bool them)
        {
            if (!CauHinh.DungSql) { if (them) Kho.Dot.Add(d); return; }
            if (them)
                GoiSp("dbo.sp_Dot_Tao", P("@MaDotCapPhat", d.Ma), P("@TenDot", d.Ten), P("@MaKho", d.Kho), P("@NguoiTao", PhienLamViec.Ma), P("@HanTongHop", d.Han.Date), P("@NgayHenCapPhat", d.Hen.Date),
                    P("@LoaiDot", d.Loai), P("@MaNhaCungCap", String.IsNullOrEmpty(d.Ncc) ? null : d.Ncc), P("@DsQuanTrang", String.Join(",", d.QuanTrang)), P("@DsDonVi", String.Join(",", d.DonVi)));
            else
                GoiSp("dbo.sp_Dot_Sua", P("@MaDotCapPhat", d.Ma), P("@TenDot", d.Ten), P("@MaKho", d.Kho), P("@NguoiThucHien", PhienLamViec.Ma), P("@HanTongHop", d.Han.Date), P("@NgayHenCapPhat", d.Hen.Date),
                    P("@MaNhaCungCap", String.IsNullOrEmpty(d.Ncc) ? null : d.Ncc), P("@DsQuanTrang", String.Join(",", d.QuanTrang)), P("@DsDonVi", String.Join(",", d.DonVi)));
            DuLieuMau.DatLai();
        }
        // Created by TV2 - 05/12/2026: Lập phiếu nhập (sp_PhieuNhap_Lap, bảng tham số dbo.tt_ChiTietNhap). Trình lại: sp_PhieuNhap_Sua (file 11).
        public void LuuPhieuNhap(PhieuNhap p, bool them)
        {
            if (!CauHinh.DungSql) { if (them) Kho.PhieuNhap.Add(p); return; }
            var dt = new DataTable(); dt.Columns.Add("MaQuanTrang", typeof(string)); dt.Columns.Add("MaKichCo", typeof(string)); dt.Columns.Add("SoLuong", typeof(int));
            foreach (var g in p.Dong.GroupBy(x => x.Qt + "|" + x.Co)) { var a = g.Key.Split('|'); dt.Rows.Add(a[0], a[1], g.Sum(x => x.Sl)); }
            if (them)
                GoiSp("dbo.sp_PhieuNhap_Lap", P("@MaPhieuNhap", p.Ma), P("@MaKho", p.Kho), P("@MaNhaCungCap", p.Ncc), P("@NguoiLap", PhienLamViec.Ma), P("@LoaiNhap", p.Loai),
                    P("@MaDotCapPhat", String.IsNullOrEmpty(p.Dot) ? null : p.Dot), Bang("@ChiTiet", "dbo.tt_ChiTietNhap", dt));
            else
                GoiSp("dbo.sp_PhieuNhap_Sua", P("@MaPhieuNhap", p.Ma), P("@NguoiThucHien", PhienLamViec.Ma), Bang("@ChiTiet", "dbo.tt_ChiTietNhap", dt));
            DuLieuMau.DatLai();
        }
        // Created by TV2 - 05/12/2026: Trả báo cáo về đơn vị (sp_BaoCao_TraLai).
        public void TraLai(Dot d, BaoCao b, string lyDo)
        {
            if (!CauHinh.DungSql) { Kho.TraLai(d, b, lyDo); return; }
            GoiSp("dbo.sp_BaoCao_TraLai", P("@MaBaoCao", b.Ma), P("@LyDo", lyDo), P("@NguoiThucHien", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }
        // Created by TV2 - 05/12/2026: Chốt nhu cầu may đo (sp_Dot_ChotNhuCau, khung ở file 11).
        public void ChotMay(Dot d)
        {
            if (!CauHinh.DungSql) { Kho.ChotMay(d); return; }
            GoiSp("dbo.sp_Dot_ChotNhuCau", P("@MaDotCapPhat", d.Ma), P("@NguoiThucHien", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }
        // Created by TV2 - 05/12/2026: Xác nhận gửi danh sách may (sp_Dot_GuiDanhSachMay).
        public void GuiMay(Dot d)
        {
            if (!CauHinh.DungSql) { Kho.GuiMay(d); return; }
            GoiSp("dbo.sp_Dot_GuiDanhSachMay", P("@MaDotCapPhat", d.Ma), P("@NguoiThucHien", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }
        // Created by TV2 - 05/12/2026: Ghi nhận nhà cung cấp báo may xong (sp_Dot_GhiBaoMayXong).
        public void BaoMayXong(Dot d)
        {
            if (!CauHinh.DungSql) { Kho.BaoMayXong(d); return; }
            GoiSp("dbo.sp_Dot_GhiBaoMayXong", P("@MaDotCapPhat", d.Ma), P("@NguoiThucHien", PhienLamViec.Ma), P("@NgayBao", null));
            DuLieuMau.DatLai();
        }
        // Created by TV2 - 05/12/2026: Lập phiếu xuất từ các báo cáo đã gửi (sp_PhieuXuat_Lap).
        public void LapXuat(Dot d, string ma, bool xacNhanMayXong)
        {
            if (!CauHinh.DungSql) { Kho.LapXuat(d, ma, xacNhanMayXong); return; }
            GoiSp("dbo.sp_PhieuXuat_Lap", P("@MaPhieuXuat", ma), P("@MaDotCapPhat", d.Ma), P("@NguoiLap", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }
        // Created by TV2 - 05/12/2026: Đóng đợt (dùng chung sp_Dot_Dong của Thủ kho trong file 09).
        public void DongDot(Dot d)
        {
            if (!CauHinh.DungSql) { Kho.DongDot(d); return; }
            GoiSp("dbo.sp_Dot_Dong", P("@MaDotCapPhat", d.Ma), P("@NguoiThucHien", PhienLamViec.Ma), P("@LyDo", null));
            DuLieuMau.DatLai();
        }
        // Created by TV2 - 05/12/2026: Chức năng giả lập "V01 gửi báo cáo" chỉ có ở chế độ Demo.
        public void GuiMau(Dot d, BaoCao b)
        {
            if (CauHinh.DungSql) throw new InvalidOperationException("Chức năng giả lập V01 chỉ có ở chế độ Demo.");
            Kho.GuiMau(d, b);
        }
        // Created by TV2 - 05/12/2026: Giả lập V01 gửi báo cáo đợt DCP003 (chỉ Demo).
        public void GuiMauV01()
        {
            if (CauHinh.DungSql) throw new InvalidOperationException("Chức năng giả lập V01 chỉ có ở chế độ Demo.");
            Kho.GuiMauV01();
        }
        #endregion
    }
}
