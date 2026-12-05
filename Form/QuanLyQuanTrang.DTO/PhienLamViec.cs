using System;

namespace QuanLyQuanTrang.DTO
{
    public static class VaiTro
    {
        public const string QTV = "VT_QTV", TLQN = "VT_TLQN", TBQN = "VT_TBQN", TK = "VT_TK", HV = "VT_HV";
        // Created by TV4 - 05/12/2026: Tên hiển thị của vai trò.
        public static string Ten(string ma)
        {
            switch (ma)
            {
                case QTV: return "Quản trị";
                case TLQN: return "Trợ lý quân nhu";
                case TBQN: return "Trưởng ban quân nhu";
                case TK: return "Thủ kho";
                case HV: return "Cán bộ đơn vị";
                default: return ma;
            }
        }
    }

    // Mục đích: Giữ thông tin người đăng nhập cho mọi form. Người lập: TV4.
    public static class PhienLamViec
    {
        public static string Ma = "", HoTen = "", MaVaiTro = "", MaDonVi = "";
        public static bool YeuCauDangNhapLai;
        public static bool DaDangNhap { get { return !String.IsNullOrEmpty(Ma); } }
        // Created by TV4 - 05/12/2026: Ghi phiên sau khi đăng nhập thành công.
        public static void Dat(TaiKhoan t) { Ma = t.Ma; HoTen = t.HoTen; MaVaiTro = t.MaVaiTro; MaDonVi = t.MaDonVi; YeuCauDangNhapLai = false; }
        // Created by TV4 - 05/12/2026: Xóa phiên khi đăng xuất.
        public static void Xoa() { Ma = HoTen = MaVaiTro = MaDonVi = ""; }
    }

    public class TaiKhoan { public string Ma, TenDangNhap, HoTen, MaVaiTro, MaDonVi, MatKhauBam; public bool Khoa; }
    public class TieuChuan { public string Ma, Qt, DoiTuong; public int SoLuong, NienHan; public DateTime Tu; public DateTime? Den; }

}
