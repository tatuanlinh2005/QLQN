using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyQuanTrang.DAL;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.BLL
{
    // Mục đích: Nghiệp vụ của Trợ lý quân nhu: đợt cấp phát, tổng hợp nhu cầu, phiếu nhập, phiếu xuất.
    // Người lập: TV2. Kiểm tra đầu vào viết ở TV2BLL.Kiem.cs (partial void Kiem...).
    public partial class TV2BLL : BllCoSo
    {
        #region Declaration
        private readonly TV2DAL dal = new TV2DAL();
        #endregion

        #region Method/Function
        partial void KiemLuuDot(Dot d, bool them);
        // Created by TV2 - 05/12/2026: LuuDot (vai trò TLQN).
        public void LuuDot(Dot d, bool them)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemLuuDot(d, them);
            dal.LuuDot(d, them);
        }
        partial void KiemLuuPhieuNhap(PhieuNhap p, bool them);
        // Created by TV2 - 05/12/2026: LuuPhieuNhap (vai trò TLQN).
        public void LuuPhieuNhap(PhieuNhap p, bool them)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemLuuPhieuNhap(p, them);
            dal.LuuPhieuNhap(p, them);
        }
        partial void KiemTraLai(Dot d,BaoCao b,string lyDo);
        // Created by TV2 - 05/12/2026: TraLai (vai trò TLQN).
        public void TraLai(Dot d,BaoCao b,string lyDo)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemTraLai(d, b, lyDo);
            dal.TraLai(d, b, lyDo);
        }
        partial void KiemChotMay(Dot d);
        // Created by TV2 - 05/12/2026: ChotMay (vai trò TLQN).
        public void ChotMay(Dot d)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemChotMay(d);
            dal.ChotMay(d);
        }
        partial void KiemGuiMay(Dot d);
        // Created by TV2 - 05/12/2026: GuiMay (vai trò TLQN).
        public void GuiMay(Dot d)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemGuiMay(d);
            dal.GuiMay(d);
        }
        partial void KiemBaoMayXong(Dot d);
        // Created by TV2 - 05/12/2026: BaoMayXong (vai trò TLQN).
        public void BaoMayXong(Dot d)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemBaoMayXong(d);
            dal.BaoMayXong(d);
        }
        partial void KiemLapXuat(Dot d,string ma,bool xacNhanMayXong=false);
        // Created by TV2 - 05/12/2026: LapXuat (vai trò TLQN).
        public void LapXuat(Dot d,string ma,bool xacNhanMayXong=false)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemLapXuat(d, ma, xacNhanMayXong);
            dal.LapXuat(d, ma, xacNhanMayXong);
        }
        partial void KiemDongDot(Dot d);
        // Created by TV2 - 05/12/2026: DongDot (vai trò TLQN).
        public void DongDot(Dot d)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemDongDot(d);
            dal.DongDot(d);
        }
        partial void KiemGuiMau(Dot d,BaoCao b);
        // Created by TV2 - 05/12/2026: GuiMau (vai trò TLQN).
        public void GuiMau(Dot d,BaoCao b)
        {
            
            KiemGuiMau(d, b);
            dal.GuiMau(d, b);
        }
        partial void KiemGuiMauV01();
        // Created by TV2 - 05/12/2026: GuiMauV01 (vai trò TLQN).
        public void GuiMauV01()
        {
            
            KiemGuiMauV01();
            dal.GuiMauV01();
        }

        #endregion
    }
}