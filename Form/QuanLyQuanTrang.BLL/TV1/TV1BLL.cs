using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyQuanTrang.DAL;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.BLL
{
    // Mục đích: Nghiệp vụ của cán bộ đơn vị: quân nhân, thông số kích cỡ, số đo, lập và gửi báo cáo.
    // Người lập: TV1. Kiểm tra đầu vào viết ở TV1BLL.Kiem.cs (partial void Kiem...).
    public partial class TV1BLL : BllCoSo
    {
        #region Declaration
        private readonly TV1DAL dal = new TV1DAL();
        #endregion

        #region Method/Function
        partial void KiemThemQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong);
        // Created by TV1 - 05/12/2026: ThemQuanNhan (vai trò HV).
        public void ThemQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong)
        {
            YeuCauVaiTro(VaiTro.HV);
            KiemThemQuanNhan(donVi, ma, ten, ngaySinh, capBac, chucVu, doiTuong);
            dal.ThemQuanNhan(donVi, ma, ten, ngaySinh, capBac, chucVu, doiTuong);
        }
        partial void KiemSuaQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong);
        // Created by TV1 - 05/12/2026: SuaQuanNhan (vai trò HV).
        public void SuaQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong)
        {
            YeuCauVaiTro(VaiTro.HV);
            KiemSuaQuanNhan(donVi, ma, ten, ngaySinh, capBac, chucVu, doiTuong);
            dal.SuaQuanNhan(donVi, ma, ten, ngaySinh, capBac, chucVu, doiTuong);
        }
        partial void KiemLuuThongSo(string donVi, string qn, string qt, string co);
        // Created by TV1 - 05/12/2026: LuuThongSo (vai trò HV).
        public void LuuThongSo(string donVi, string qn, string qt, string co)
        {
            YeuCauVaiTro(VaiTro.HV);
            KiemLuuThongSo(donVi, qn, qt, co);
            dal.LuuThongSo(donVi, qn, qt, co);
        }
        partial void KiemLuuSoDo(string donVi, string qn, int[] so, string ghiChu);
        // Created by TV1 - 05/12/2026: LuuSoDo (vai trò HV).
        public void LuuSoDo(string donVi, string qn, int[] so, string ghiChu)
        {
            YeuCauVaiTro(VaiTro.HV);
            KiemLuuSoDo(donVi, qn, so, ghiChu);
            dal.LuuSoDo(donVi, qn, so, ghiChu);
        }
        partial void KiemMoBaoCao(Dot d, string donVi);
        // Created by TV1 - 05/12/2026: MoBaoCao (vai trò HV).
        public BaoCao MoBaoCao(Dot d, string donVi)
        {
            YeuCauVaiTro(VaiTro.HV);
            KiemMoBaoCao(d, donVi);
            return dal.MoBaoCao(d, donVi);
        }
        partial void KiemLuuDongBaoCao(Dot d, BaoCao b, string qn, string qt, int sl);
        // Created by TV1 - 05/12/2026: LuuDongBaoCao (vai trò HV).
        public void LuuDongBaoCao(Dot d, BaoCao b, string qn, string qt, int sl)
        {
            YeuCauVaiTro(VaiTro.HV);
            KiemLuuDongBaoCao(d, b, qn, qt, sl);
            dal.LuuDongBaoCao(d, b, qn, qt, sl);
        }
        partial void KiemXoaDongBaoCao(Dot d, BaoCao b, string qn, string qt);
        // Created by TV1 - 05/12/2026: XoaDongBaoCao (vai trò HV).
        public void XoaDongBaoCao(Dot d, BaoCao b, string qn, string qt)
        {
            YeuCauVaiTro(VaiTro.HV);
            KiemXoaDongBaoCao(d, b, qn, qt);
            dal.XoaDongBaoCao(d, b, qn, qt);
        }
        partial void KiemGuiBaoCao(Dot d, BaoCao b);
        // Created by TV1 - 05/12/2026: GuiBaoCao (vai trò HV).
        public void GuiBaoCao(Dot d, BaoCao b)
        {
            YeuCauVaiTro(VaiTro.HV);
            KiemGuiBaoCao(d, b);
            dal.GuiBaoCao(d, b);
        }

        #endregion
    }
}