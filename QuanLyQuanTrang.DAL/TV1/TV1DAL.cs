using System;
using System.Linq;
using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.DAL.SqlHelper;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Truy cập dữ liệu của cán bộ đơn vị (quân nhân, thông số, số đo, báo cáo cấp phát). Người lập: TV1.
    public class TV1DAL
    {
        #region Method/Function
        private static KhoDuLieuSql Kho { get { return KhoDuLieuSql.Instance; } }
        // Created by TV1 - 05/12/2026: Thêm quân nhân vào đơn vị của người đăng nhập.
        public void ThemQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong)
        {
            
            Ghi("INSERT dbo.QuanNhan (MaQuanNhan, HoTen, NgaySinh, CapBac, ChucVu, MaDonVi, MaDoiTuong) VALUES (@ma, @ten, @ns, @cb, @cv, @dv, @dt)",
                P("@ma", ma), P("@ten", ten.Trim()), P("@ns", ngaySinh), P("@cb", Rong(capBac)), P("@cv", Rong(chucVu)), P("@dv", donVi), P("@dt", doiTuong));
            KhoDuLieuSql.DatLai();
        }
        // Created by TV1 - 05/12/2026: Sửa quân nhân của đơn vị.
        public void SuaQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong)
        {
            
            int n = Ghi("UPDATE dbo.QuanNhan SET HoTen = @ten, NgaySinh = @ns, CapBac = @cb, ChucVu = @cv, MaDoiTuong = @dt WHERE MaQuanNhan = @ma AND MaDonVi = @dv",
                P("@ma", ma), P("@ten", ten.Trim()), P("@ns", ngaySinh), P("@cb", Rong(capBac)), P("@cv", Rong(chucVu)), P("@dt", doiTuong), P("@dv", donVi));
            if (n == 0) throw new InvalidOperationException("[60103] Không tìm thấy quân nhân trong đơn vị.");
            KhoDuLieuSql.DatLai();
        }
        // Created by TV1 - 05/12/2026: Lưu kích cỡ đã khai báo (sp_ThongSo_Luu).
        public void LuuThongSo(string donVi, string qn, string qt, string co)
        {
            
            KiemQuanNhanTrongDonVi(donVi, qn);
            GoiSp("dbo.sp_ThongSo_Luu", P("@MaQuanNhan", qn), P("@MaQuanTrang", qt), P("@MaKichCo", co));
            KhoDuLieuSql.DatLai();
        }
        // Created by TV1 - 05/12/2026: Ghi 7 số đo may đo (sp_QuanNhan_CapNhatSoDo).
        public void LuuSoDo(string donVi, string qn, int[] so, string ghiChu)
        {
            
            KiemQuanNhanTrongDonVi(donVi, qn);
            GoiSp("dbo.sp_QuanNhan_CapNhatSoDo", P("@MaQuanNhan", qn), P("@Vong1", so[0]), P("@Vong2", so[1]), P("@Vong3", so[2]), P("@RongVai", so[3]),
                P("@ChieuDaiTay", so[4]), P("@ChieuDaiChan", so[5]), P("@ChieuDaiThanTren", so[6]), P("@GhiChuMayDo", Rong(ghiChu)));
            KhoDuLieuSql.DatLai();
        }
        // Created by TV1 - 05/12/2026: Mở (hoặc lấy lại) báo cáo của đơn vị cho đợt (sp_BaoCao_Mo).
        public BaoCao MoBaoCao(Dot d, string donVi)
        {
            
            var ma = RaInt("@MaBaoCao");
            using (var cn = new System.Data.SqlClient.SqlConnection(CauHinh.ChuoiKetNoi))
            using (var cm = new System.Data.SqlClient.SqlCommand("dbo.sp_BaoCao_Mo", cn) { CommandType = System.Data.CommandType.StoredProcedure })
            {
                cm.Parameters.Add(P("@MaDotCapPhat", d.Ma)); cm.Parameters.Add(P("@MaDonVi", donVi)); cm.Parameters.Add(ma);
                try { cn.Open(); cm.ExecuteNonQuery(); } catch (System.Data.SqlClient.SqlException ex) { throw Dich(ex); }
            }
            KhoDuLieuSql.DatLai();
            return Kho.TimBc(d.Ma, donVi);
        }
        // Created by TV1 - 05/12/2026: Thêm hoặc sửa một dòng báo cáo (sp_BaoCao_LuuDong).
        public void LuuDongBaoCao(Dot d, BaoCao b, string qn, string qt, int sl)
        {
            
            GoiSp("dbo.sp_BaoCao_LuuDong", P("@MaBaoCao", b.Ma), P("@MaQuanNhan", qn), P("@MaQuanTrang", qt), P("@SoLuong", sl));
            KhoDuLieuSql.DatLai();
        }
        // Created by TV1 - 05/12/2026: Xóa một dòng báo cáo đang lập (sp_BaoCao_XoaDong, khung ở file 11).
        public void XoaDongBaoCao(Dot d, BaoCao b, string qn, string qt)
        {
            
            GoiSp("dbo.sp_BaoCao_XoaDong", P("@MaBaoCao", b.Ma), P("@MaQuanNhan", qn), P("@MaQuanTrang", qt));
            KhoDuLieuSql.DatLai();
        }
        // Created by TV1 - 05/12/2026: Gửi báo cáo (sp_BaoCao_Gui).
        public void GuiBaoCao(Dot d, BaoCao b)
        {
            
            GoiSp("dbo.sp_BaoCao_Gui", P("@MaBaoCao", b.Ma), P("@NguoiGui", PhienLamViec.Ma));
            KhoDuLieuSql.DatLai();
        }
        private static object Rong(string s) { return String.IsNullOrWhiteSpace(s) ? null : s.Trim(); }
        private static void KiemQuanNhanTrongDonVi(string donVi, string qn)
        {
            if (!Kho.QuanNhan.Any(q => q.Ma == qn && q.DonVi == donVi)) throw new InvalidOperationException("[60103] Không tìm thấy quân nhân trong đơn vị.");
        }
        #endregion
    }
}
