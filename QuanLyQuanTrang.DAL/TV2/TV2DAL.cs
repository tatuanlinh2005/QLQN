using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.DAL.SqlHelper;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Truy cập dữ liệu của Trợ lý quân nhu (đợt cấp phát, tổng hợp nhu cầu, phiếu nhập, phiếu xuất). Người lập: TV2.
    public class TV2DAL
    {
        #region Method/Function
        private static KhoDuLieuSql Kho { get { return KhoDuLieuSql.Instance; } }
        // Form 01: đọc trực tiếp SQL, không lấy danh sách đợt cũ từ bộ nhớ.
        public List<Dot> DocDanhSachDot()
        {
            
            return GoiSp("dbo.sp_TV2_Dot_DanhSach", P("@NguoiThucHien", PhienLamViec.Ma)).Rows.Cast<DataRow>()
                .Select(r => new Dot
                {
                    Ma = S(r,"MaDotCapPhat"), Ten = S(r,"TenDot"), Kho = S(r,"MaKho"), Ncc = S(r,"MaNhaCungCap"),
                    TrangThai = S(r,"TrangThai"), NguoiTao = S(r,"NguoiTao"), NguoiDuyet = S(r,"NguoiDuyetKeHoach"), LyDo = S(r,"LyDo"),
                    Han = Convert.ToDateTime(r["HanTongHop"]), Hen = Convert.ToDateTime(r["NgayHenCapPhat"]),
                    Chot = D(r,"NgayChotNhuCau"), GuiMay = D(r,"NgayGuiDanhSachMay"), BaoXong = D(r,"NgayBaoMayXong"),
                    QuanTrang = Tach(S(r,"DsQuanTrang")), DonVi = Tach(S(r,"DsDonVi")),
                    SoBaoCaoDaGui = Convert.ToInt32(r["SoDaGui"]), DuocDong = Convert.ToBoolean(r["CoTheDong"])
                }).ToList();
        }
        private static string S(DataRow r,string c) { return r.IsNull(c) ? "" : Convert.ToString(r[c]); }
        private static DateTime? D(DataRow r,string c) { return r.IsNull(c) ? (DateTime?)null : Convert.ToDateTime(r[c]); }
        private static List<string> Tach(string s) { return s.Split(new[]{','}, StringSplitOptions.RemoveEmptyEntries).ToList(); }
        public Dictionary<string,string> DonViLapDot()
        {
            
            return GoiSp("dbo.sp_TV2_DonViLapDot", P("@NguoiThucHien",PhienLamViec.Ma)).Rows.Cast<DataRow>().ToDictionary(r=>S(r,"MaDonVi"),r=>S(r,"TenDonVi"));
        }
        // Đồng bộ kho dùng chung cho danh mục và các form chưa được chuyển sang đọc trực tiếp.
        public void LamMoiDuLieuDot() { KhoDuLieuSql.DatLai(); }
        private static void SauKhiGhi()
        {
            try { KhoDuLieuSql.DatLai(); }
            catch (Exception ex) { throw new InvalidOperationException("SQL đã ghi thành công nhưng chưa tải lại được. Hãy tải lại trước khi thao tác tiếp: " + ex.Message, ex); }
        }
        public void LuuDot(Dot d, bool them)
        {
            
            if (them)
                GoiSp("dbo.sp_Dot_Tao", P("@MaDotCapPhat", d.Ma), P("@TenDot", d.Ten), P("@MaKho", d.Kho), P("@NguoiTao", PhienLamViec.Ma), P("@HanTongHop", d.Han.Date), P("@NgayHenCapPhat", d.Hen.Date),
                    P("@LoaiDot", d.Loai), P("@MaNhaCungCap", String.IsNullOrEmpty(d.Ncc) ? null : d.Ncc), P("@DsQuanTrang", String.Join(",", d.QuanTrang)), P("@DsDonVi", String.Join(",", d.DonVi)));
            else
                GoiSp("dbo.sp_Dot_Sua", P("@MaDotCapPhat", d.Ma), P("@TenDot", d.Ten), P("@MaKho", d.Kho), P("@NguoiThucHien", PhienLamViec.Ma), P("@HanTongHop", d.Han.Date), P("@NgayHenCapPhat", d.Hen.Date),
                    P("@MaNhaCungCap", String.IsNullOrEmpty(d.Ncc) ? null : d.Ncc), P("@DsQuanTrang", String.Join(",", d.QuanTrang)), P("@DsDonVi", String.Join(",", d.DonVi)));
            // Form làm mới sau khi ghi thành công, tách lỗi đọc khỏi lỗi ghi.
        }
        // Created by TV2 - 05/12/2026: Lập phiếu nhập (sp_PhieuNhap_Lap, bảng tham số dbo.tt_ChiTietNhap). Trình lại: sp_PhieuNhap_Sua (file 11).
        public void LuuPhieuNhap(PhieuNhap p, bool them)
        {
            
            var dt = new DataTable(); dt.Columns.Add("MaQuanTrang", typeof(string)); dt.Columns.Add("MaKichCo", typeof(string)); dt.Columns.Add("SoLuong", typeof(int));
            foreach (var g in p.Dong.GroupBy(x => x.Qt + "|" + x.Co)) { var a = g.Key.Split('|'); dt.Rows.Add(a[0], a[1], g.Sum(x => x.Sl)); }
            if (them)
                GoiSp("dbo.sp_PhieuNhap_Lap", P("@MaPhieuNhap", p.Ma), P("@MaKho", p.Kho), P("@MaNhaCungCap", p.Ncc), P("@NguoiLap", PhienLamViec.Ma), P("@LoaiNhap", p.Loai),
                    P("@MaDotCapPhat", String.IsNullOrEmpty(p.Dot) ? null : p.Dot), Bang("@ChiTiet", "dbo.tt_ChiTietNhap", dt));
            else
                GoiSp("dbo.sp_PhieuNhap_Sua", P("@MaPhieuNhap", p.Ma), P("@NguoiThucHien", PhienLamViec.Ma), P("@MaKho", p.Kho), P("@MaNhaCungCap", p.Ncc), Bang("@ChiTiet", "dbo.tt_ChiTietNhap", dt));
            SauKhiGhi();
        }
        // Created by TV2 - 05/12/2026: Trả báo cáo về đơn vị (sp_BaoCao_TraLai).
        public void TraLai(Dot d, BaoCao b, string lyDo)
        {
            
            GoiSp("dbo.sp_BaoCao_TraLai", P("@MaBaoCao", b.Ma), P("@LyDo", lyDo), P("@NguoiThucHien", PhienLamViec.Ma));
            SauKhiGhi();
        }
        // Created by TV2 - 05/12/2026: Chốt nhu cầu may đo (sp_Dot_ChotNhuCau, khung ở file 11).
        public void ChotMay(Dot d)
        {
            
            GoiSp("dbo.sp_Dot_ChotNhuCau", P("@MaDotCapPhat", d.Ma), P("@NguoiThucHien", PhienLamViec.Ma));
            SauKhiGhi();
        }
        // Created by TV2 - 05/12/2026: Xác nhận gửi danh sách may (sp_Dot_GuiDanhSachMay).
        public void GuiMay(Dot d)
        {
            
            GoiSp("dbo.sp_Dot_GuiDanhSachMay", P("@MaDotCapPhat", d.Ma), P("@NguoiThucHien", PhienLamViec.Ma));
            SauKhiGhi();
        }
        // Created by TV2 - 05/12/2026: Ghi nhận nhà cung cấp báo may xong (sp_Dot_GhiBaoMayXong).
        public void BaoMayXong(Dot d)
        {
            
            GoiSp("dbo.sp_Dot_GhiBaoMayXong", P("@MaDotCapPhat", d.Ma), P("@NguoiThucHien", PhienLamViec.Ma), P("@NgayBao", null));
            SauKhiGhi();
        }
        // Created by TV2 - 05/12/2026: Lập phiếu xuất từ các báo cáo đã gửi (sp_PhieuXuat_Lap).
        public void LapXuat(Dot d, string ma, bool xacNhanMayXong)
        {
            
            GoiSp("dbo.sp_PhieuXuat_Lap", P("@MaPhieuXuat", ma), P("@MaDotCapPhat", d.Ma), P("@NguoiLap", PhienLamViec.Ma));
            SauKhiGhi();
        }
        // Đóng đợt của TLQN; không thay đổi SP của TV4.
        public void DongDot(Dot d, string lyDo)
        {
            
            GoiSp("dbo.sp_TV2_Dot_Dong", P("@MaDotCapPhat",d.Ma), P("@NguoiThucHien",PhienLamViec.Ma), P("@LyDo",lyDo));
        }

        public void TrinhLaiXuat(string ma)
        {
            GoiSp("dbo.sp_PhieuXuat_TrinhLai", P("@MaPhieuXuat", ma), P("@NguoiThucHien", PhienLamViec.Ma));
            SauKhiGhi();
        }
        public List<object[]> DocQuyenHuong(string qn,DateTime ngay)
        {
            return GoiSp("dbo.sp_TV2_QuyenHuong",P("@MaQuanNhan",qn),P("@Ngay",ngay.Date),P("@NguoiThucHien",PhienLamViec.Ma)).Rows.Cast<DataRow>().Select(r=>r.ItemArray).ToList();
        }
        public List<LichSu> DocLichSu()
        {
            return GoiSp("dbo.sp_TV2_LichSu",P("@NguoiThucHien",PhienLamViec.Ma)).Rows.Cast<DataRow>().Select(r=>new LichSu {
                Phieu=new PhieuXuat{Ma=S(r,"MaPhieuXuat")},
                Dong=new PhanBo{Qn=S(r,"MaQuanNhan"),Qt=S(r,"MaQuanTrang"),DonVi=S(r,"MaDonViNhan"),Co=S(r,"MaKichCo"),Sl=Convert.ToInt32(r["SoLuong"]),TrangThaiSuDung=S(r,"TrangThaiSuDung"),MaTieuChuan=S(r,"MaTieuChuan"),NgayNhan=D(r,"NgayNhan"),HetHanDaCap=D(r,"HanSuDung")},
                Nhan=Convert.ToDateTime(r["NgayNhan"]),HetHan=Convert.ToDateTime(r["HanSuDung"])
            }).ToList();
        }
        #endregion
    }
}
