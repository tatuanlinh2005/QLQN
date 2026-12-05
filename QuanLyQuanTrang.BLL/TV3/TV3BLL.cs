using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyQuanTrang.DAL;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.BLL
{
    // Mục đích: Nghiệp vụ của Trưởng ban (duyệt) và Quản trị (danh mục, quân trang, tiêu chuẩn).
    // Người lập: TV3. Kiểm tra đầu vào viết ở TV3BLL.Kiem.cs (partial void Kiem...).
    public partial class TV3BLL : BllCoSo
    {
        #region Declaration
        private readonly TV3DAL dal = new TV3DAL();
        #endregion

        #region Method/Function
        partial void KiemDuyetDot(Dot d, bool dongY, string lyDo, string nguoi);
        // Created by TV3 - 05/12/2026: DuyetDot (vai trò TBQN).
        public void DuyetDot(Dot d, bool dongY, string lyDo, string nguoi)
        {
            YeuCauVaiTro(VaiTro.TBQN);
            KiemDuyetDot(d, dongY, lyDo, nguoi);
            dal.DuyetDot(d, dongY, lyDo, nguoi);
        }
        partial void KiemDuyetPhieuNhap(PhieuNhap p, bool dongY, string lyDo, string nguoi);
        // Created by TV3 - 05/12/2026: DuyetPhieuNhap (vai trò TBQN).
        public void DuyetPhieuNhap(PhieuNhap p, bool dongY, string lyDo, string nguoi)
        {
            YeuCauVaiTro(VaiTro.TBQN);
            KiemDuyetPhieuNhap(p, dongY, lyDo, nguoi);
            dal.DuyetPhieuNhap(p, dongY, lyDo, nguoi);
        }
        partial void KiemDuyetPhieuXuat(PhieuXuat p, bool dongY, string lyDo, string nguoi);
        // Created by TV3 - 05/12/2026: DuyetPhieuXuat (vai trò TBQN).
        public void DuyetPhieuXuat(PhieuXuat p, bool dongY, string lyDo, string nguoi)
        {
            YeuCauVaiTro(VaiTro.TBQN);
            KiemDuyetPhieuXuat(p, dongY, lyDo, nguoi);
            dal.DuyetPhieuXuat(p, dongY, lyDo, nguoi);
        }
        partial void KiemLuuDanhMuc(string loai, string ma, string ten, bool them);
        // Created by TV3 - 05/12/2026: LuuDanhMuc (vai trò QTV).
        public void LuuDanhMuc(string loai, string ma, string ten, bool them)
        {
            YeuCauVaiTro(VaiTro.QTV);
            KiemLuuDanhMuc(loai, ma, ten, them);
            dal.LuuDanhMuc(loai, ma, ten, them);
        }
        partial void KiemXoaDanhMuc(string loai, string ma);
        // Created by TV3 - 05/12/2026: XoaDanhMuc (vai trò QTV).
        public void XoaDanhMuc(string loai, string ma)
        {
            YeuCauVaiTro(VaiTro.QTV);
            KiemXoaDanhMuc(loai, ma);
            dal.XoaDanhMuc(loai, ma);
        }
        partial void KiemLuuQuanTrang(string ma, string ten, string dvt, string[] co, bool them);
        // Created by TV3 - 05/12/2026: LuuQuanTrang (vai trò QTV).
        public void LuuQuanTrang(string ma, string ten, string dvt, string[] co, bool them)
        {
            YeuCauVaiTro(VaiTro.QTV);
            KiemLuuQuanTrang(ma, ten, dvt, co, them);
            dal.LuuQuanTrang(ma, ten, dvt, co, them);
        }
        partial void KiemXoaQuanTrang(string ma);
        // Created by TV3 - 05/12/2026: XoaQuanTrang (vai trò QTV).
        public void XoaQuanTrang(string ma)
        {
            YeuCauVaiTro(VaiTro.QTV);
            KiemXoaQuanTrang(ma);
            dal.XoaQuanTrang(ma);
        }
        partial void KiemThemTieuChuan(string qt, string doiTuong, int soLuong, int nienHan, DateTime tu, DateTime? den);
        // Created by TV3 - 05/12/2026: ThemTieuChuan (vai trò QTV).
        public void ThemTieuChuan(string qt, string doiTuong, int soLuong, int nienHan, DateTime tu, DateTime? den)
        {
            YeuCauVaiTro(VaiTro.QTV);
            KiemThemTieuChuan(qt, doiTuong, soLuong, nienHan, tu, den);
            dal.ThemTieuChuan(qt, doiTuong, soLuong, nienHan, tu, den);
        }
        partial void KiemKetThucTieuChuan(string ma, DateTime den);
        // Created by TV3 - 05/12/2026: KetThucTieuChuan (vai trò QTV).
        public void KetThucTieuChuan(string ma, DateTime den)
        {
            YeuCauVaiTro(VaiTro.QTV);
            KiemKetThucTieuChuan(ma, den);
            dal.KetThucTieuChuan(ma, den);
        }
        // Created by TV3 - 05/12/2026: Demo: khôi phục dữ liệu mẫu. Sql: nạp lại dữ liệu từ CSDL.
        public void LamMoi() { dal.LamMoi(); }
        #endregion
    }
}