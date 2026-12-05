using System;
using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.DAL.SqlHelper;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Truy cập dữ liệu của Thủ kho (đăng nhập, nhận hàng, xuất kho, đóng đợt). Người lập: TV4.
    // Ba SP ghi đã viết đầy đủ trong 09_Thu_tuc_ThuKho.sql; sp_DangNhap_Lay trong 08.
    public class TV4DAL
    {
        #region Method/Function
        private static DuLieuMau Kho { get { return DuLieuMau.Instance; } }
        // Created by TV4 - 05/12/2026: Đăng nhập. Sql: lấy hash bằng sp_DangNhap_Lay rồi so BCrypt; sai tên hoặc sai mật khẩu cùng một thông báo.
        public TaiKhoan DangNhap(string ten, string matKhau)
        {
            if (!CauHinh.DungSql) return Kho.DangNhap(ten, matKhau);
            string chung = "Sai tên đăng nhập hoặc mật khẩu.";
            var t = GoiSp("dbo.sp_DangNhap_Lay", P("@TenDangNhap", ten.Trim()));
            if (t.Rows.Count == 0 || (!CauHinh.DangNhapTam && !MatKhau.Kiem(Convert.ToString(t.Rows[0]["MatKhauHash"]), matKhau))) throw new InvalidOperationException(chung);
            var r = t.Rows[0];
            return new TaiKhoan { Ma = Convert.ToString(r["MaNguoiDung"]), TenDangNhap = ten.Trim(), HoTen = Convert.ToString(r["HoTen"]), MaVaiTro = Convert.ToString(r["MaVaiTro"]), MaDonVi = Convert.ToString(r["MaDonVi"]), MatKhauBam = "" };
        }
        // Created by TV4 - 05/12/2026: Nhận hàng phiếu nhập đã duyệt, cộng tồn (sp_PhieuNhap_NhanHang).
        public void NhanHang(PhieuNhap p, string nguoi)
        {
            if (!CauHinh.DungSql) { Kho.NhanHang(p, nguoi); return; }
            GoiSp("dbo.sp_PhieuNhap_NhanHang", P("@MaPhieuNhap", p.Ma), P("@NguoiNhan", nguoi));
            DuLieuMau.DatLai();
        }
        // Created by TV4 - 05/12/2026: Xuất kho phiếu đã duyệt, trừ tồn, ghi lịch sử cấp phát (sp_PhieuXuat_XuatKho).
        public void XuatKho(PhieuXuat p, string nguoi)
        {
            if (!CauHinh.DungSql) { Kho.XuatKho(p, nguoi); return; }
            GoiSp("dbo.sp_PhieuXuat_XuatKho", P("@MaPhieuXuat", p.Ma), P("@NguoiXuat", nguoi));
            DuLieuMau.DatLai();
        }
        // Created by TV4 - 05/12/2026: Đóng đợt theo kiểm tra của thủ kho (sp_Dot_Dong).
        public void DongDotThuKho(Dot d, string lyDo, string nguoi)
        {
            if (!CauHinh.DungSql) { Kho.DongDotThuKho(d, lyDo, nguoi); return; }
            GoiSp("dbo.sp_Dot_Dong", P("@MaDotCapPhat", d.Ma), P("@NguoiThucHien", nguoi), P("@LyDo", String.IsNullOrWhiteSpace(lyDo) ? null : lyDo.Trim()));
            DuLieuMau.DatLai();
        }
        #endregion
    }
}
