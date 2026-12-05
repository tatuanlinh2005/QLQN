using System;
using System.Linq;
using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.DAL.SqlHelper;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Truy cập dữ liệu của Trưởng ban (duyệt) và Quản trị (danh mục, quân trang, tiêu chuẩn). Người lập: TV3.
    public class TV3DAL
    {
        #region Method/Function
        private static DuLieuMau Kho { get { return DuLieuMau.Instance; } }
        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối đợt (sp_Dot_Duyet).
        public void DuyetDot(Dot d, bool dongY, string lyDo, string nguoi)
        {
            if (!CauHinh.DungSql) { Kho.DuyetDot(d, dongY, lyDo, nguoi); return; }
            GoiSp("dbo.sp_Dot_Duyet", P("@MaDotCapPhat", d.Ma), P("@NguoiDuyet", nguoi), P("@DongY", dongY), P("@LyDo", String.IsNullOrWhiteSpace(lyDo) ? null : lyDo.Trim()));
            DuLieuMau.DatLai();
        }
        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối phiếu nhập (sp_PhieuNhap_Duyet).
        public void DuyetPhieuNhap(PhieuNhap p, bool dongY, string lyDo, string nguoi)
        {
            if (!CauHinh.DungSql) { Kho.DuyetPhieuNhap(p, dongY, lyDo, nguoi); return; }
            GoiSp("dbo.sp_PhieuNhap_Duyet", P("@MaPhieuNhap", p.Ma), P("@NguoiDuyet", nguoi), P("@DongY", dongY), P("@LyDo", String.IsNullOrWhiteSpace(lyDo) ? null : lyDo.Trim()));
            DuLieuMau.DatLai();
        }
        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối phiếu xuất (sp_PhieuXuat_Duyet).
        public void DuyetPhieuXuat(PhieuXuat p, bool dongY, string lyDo, string nguoi)
        {
            if (!CauHinh.DungSql) { Kho.DuyetPhieuXuat(p, dongY, lyDo, nguoi); return; }
            GoiSp("dbo.sp_PhieuXuat_Duyet", P("@MaPhieuXuat", p.Ma), P("@NguoiDuyet", nguoi), P("@DongY", dongY), P("@LyDo", String.IsNullOrWhiteSpace(lyDo) ? null : lyDo.Trim()));
            DuLieuMau.DatLai();
        }

        // Bảng danh mục đơn giản: loại -> (bảng, cột mã, cột tên).
        private static string[] Bang_(string loai)
        {
            switch (loai)
            {
                case "DonVi": return new[] { "dbo.DonVi", "MaDonVi", "TenDonVi" };
                case "Kho": return new[] { "dbo.KhoHang", "MaKho", "TenKho" };
                case "Ncc": return new[] { "dbo.NhaCungCap", "MaNhaCungCap", "TenNhaCungCap" };
                case "DoiTuong": return new[] { "dbo.DM_DoiTuong", "MaDoiTuong", "TenDoiTuong" };
                default: throw new InvalidOperationException("Loại danh mục không hợp lệ.");
            }
        }
        // Created by TV3 - 05/12/2026: Thêm hoặc sửa một mục danh mục (mã, tên).
        public void LuuDanhMuc(string loai, string ma, string ten, bool them)
        {
            if (!CauHinh.DungSql) { Kho.LuuDanhMuc(loai, ma, ten, them); return; }
            var b = Bang_(loai); ma = ma.Trim().ToUpperInvariant();
            if (them)
            {
                if (loai == "DonVi") throw new InvalidOperationException("TODO [TV3]: bảng DonVi bắt buộc CapDonVi (và MaDonViCha); form cần thêm hai ô này trước khi thêm đơn vị.");
                Ghi("INSERT " + b[0] + " (" + b[1] + ", " + b[2] + ") VALUES (@ma, @ten)", P("@ma", ma), P("@ten", ten.Trim()));
            }
            else if (Ghi("UPDATE " + b[0] + " SET " + b[2] + " = @ten WHERE " + b[1] + " = @ma", P("@ma", ma), P("@ten", ten.Trim())) == 0)
                throw new InvalidOperationException("Không tìm thấy mục cần sửa.");
            DuLieuMau.DatLai();
        }
        // Created by TV3 - 05/12/2026: Xóa mục danh mục; đang được dùng thì CSDL báo lỗi 547.
        public void XoaDanhMuc(string loai, string ma)
        {
            if (!CauHinh.DungSql) { Kho.XoaDanhMuc(loai, ma); return; }
            var b = Bang_(loai);
            try { if (Ghi("DELETE " + b[0] + " WHERE " + b[1] + " = @ma", P("@ma", ma)) == 0) throw new InvalidOperationException("Không tìm thấy mục cần xóa."); }
            catch (InvalidOperationException ex) when (ex.InnerException is System.Data.SqlClient.SqlException && ((System.Data.SqlClient.SqlException)ex.InnerException).Number == 547)
            { throw new InvalidOperationException("Không xóa được " + ma + ": đã được sử dụng ở dữ liệu khác (vi phạm khóa ngoại, lỗi 547)."); }
            DuLieuMau.DatLai();
        }
        // Created by TV3 - 05/12/2026: Thêm hoặc sửa quân trang cùng các cỡ (DM_QuanTrang + QuanTrang_KichCo) trong một giao dịch.
        public void LuuQuanTrang(string ma, string ten, string dvt, string[] co, bool them)
        {
            if (!CauHinh.DungSql) { Kho.LuuQuanTrang(ma, ten, dvt, co, them); return; }
            ma = ma.Trim().ToUpperInvariant(); bool coKichCo = !(co.Length == 1 && co[0] == "KC00");
            GiaoDich((cn, tx) =>
            {
                if (them) GhiTrong(cn, tx, "INSERT dbo.DM_QuanTrang (MaQuanTrang, TenQuanTrang, DonViTinh, CoKichCo) VALUES (@ma, @ten, @dvt, @kc)", P("@ma", ma), P("@ten", ten.Trim()), P("@dvt", dvt.Trim()), P("@kc", coKichCo));
                else if (GhiTrong(cn, tx, "UPDATE dbo.DM_QuanTrang SET TenQuanTrang = @ten, DonViTinh = @dvt, CoKichCo = @kc WHERE MaQuanTrang = @ma", P("@ma", ma), P("@ten", ten.Trim()), P("@dvt", dvt.Trim()), P("@kc", coKichCo)) == 0)
                    throw new InvalidOperationException("Không tìm thấy quân trang.");
                // Bỏ cỡ không còn chọn (lỗi 547 nếu đã dùng), thêm cỡ mới.
                var ds = String.Join(",", co.Select((c, i) => "@c" + i));
                var ps = co.Select((c, i) => P("@c" + i, c)).Concat(new[] { P("@ma", ma) }).ToArray();
                GhiTrong(cn, tx, "DELETE dbo.QuanTrang_KichCo WHERE MaQuanTrang = @ma AND MaKichCo NOT IN (" + ds + ")", ps);
                foreach (var c in co)
                    GhiTrong(cn, tx, "IF NOT EXISTS (SELECT 1 FROM dbo.QuanTrang_KichCo WHERE MaQuanTrang = @ma AND MaKichCo = @c) INSERT dbo.QuanTrang_KichCo (MaQuanTrang, MaKichCo) VALUES (@ma, @c)", P("@ma", ma), P("@c", c));
            });
            DuLieuMau.DatLai();
        }
        // Created by TV3 - 05/12/2026: Xóa quân trang và các cỡ của nó; đã được dùng thì lỗi 547.
        public void XoaQuanTrang(string ma)
        {
            if (!CauHinh.DungSql) { Kho.XoaQuanTrang(ma); return; }
            GiaoDich((cn, tx) =>
            {
                GhiTrong(cn, tx, "DELETE dbo.QuanTrang_KichCo WHERE MaQuanTrang = @ma", P("@ma", ma));
                if (GhiTrong(cn, tx, "DELETE dbo.DM_QuanTrang WHERE MaQuanTrang = @ma", P("@ma", ma)) == 0) throw new InvalidOperationException("Không tìm thấy quân trang.");
            });
            DuLieuMau.DatLai();
        }
        // Created by TV3 - 05/12/2026: Thêm phiên bản tiêu chuẩn (mã sinh như bản Demo: TC + quân trang + đối tượng + chữ cái).
        public void ThemTieuChuan(string qt, string doiTuong, int soLuong, int nienHan, DateTime tu, DateTime? den)
        {
            if (!CauHinh.DungSql) { Kho.ThemTieuChuan(qt, doiTuong, soLuong, nienHan, tu, den); return; }
            string ma = "TC" + qt.Substring(2) + doiTuong.Substring(2) + (char)('A' + Kho.DsTieuChuan.Count(x => x.Qt == qt && x.DoiTuong == doiTuong));
            Ghi("INSERT dbo.TieuChuanCapPhat (MaTieuChuan, MaQuanTrang, MaDoiTuong, SoLuongDinhMuc, NienHan, TuNgay, DenNgay) VALUES (@ma, @qt, @dt, @sl, @nh, @tu, @den)",
                P("@ma", ma), P("@qt", qt), P("@dt", doiTuong), P("@sl", soLuong), P("@nh", nienHan), P("@tu", tu.Date), P("@den", den.HasValue ? (object)den.Value.Date : null));
            DuLieuMau.DatLai();
        }
        // Created by TV3 - 05/12/2026: Kết thúc phiên bản tiêu chuẩn đang không có ngày kết thúc.
        public void KetThucTieuChuan(string ma, DateTime den)
        {
            if (!CauHinh.DungSql) { Kho.KetThucTieuChuan(ma, den); return; }
            if (Ghi("UPDATE dbo.TieuChuanCapPhat SET DenNgay = @den WHERE MaTieuChuan = @ma AND DenNgay IS NULL", P("@ma", ma), P("@den", den.Date)) == 0)
                throw new InvalidOperationException("Phiên bản không tồn tại hoặc đã có ngày kết thúc.");
            DuLieuMau.DatLai();
        }
        // Created by TV3 - 05/12/2026: Demo: khôi phục dữ liệu mẫu. Sql: nạp lại từ CSDL.
        public void LamMoi() { DuLieuMau.DatLai(); }
        #endregion
    }
}
