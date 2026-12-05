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
        public List<Dot> DocDanhSachDot() { YeuCauVaiTro(VaiTro.TLQN); return dal.DocDanhSachDot(); }
        public Dictionary<string,string> DonViLapDot() { YeuCauVaiTro(VaiTro.TLQN); return dal.DonViLapDot(); }
        public void LamMoiDuLieuDot() { YeuCauVaiTro(VaiTro.TLQN,VaiTro.HV,VaiTro.TBQN,VaiTro.TK); dal.LamMoiDuLieuDot(); }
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
        partial void KiemLapXuat(Dot d,string ma,bool xacNhanMayXong);
        // Created by TV2 - 05/12/2026: LapXuat (vai trò TLQN).
        public void LapXuat(Dot d,string ma,bool xacNhanMayXong=false)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemLapXuat(d, ma, xacNhanMayXong);
            dal.LapXuat(d, ma, xacNhanMayXong);
        }
        partial void KiemDongDot(Dot d, string lyDo);
        // Created by TV2 - 05/12/2026: DongDot (vai trò TLQN).
        public void DongDot(Dot d, string lyDo)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            KiemDongDot(d, lyDo);
            dal.DongDot(d, lyDo.Trim());
        }

        public List<object[]> DocQuyenHuong(string qn,DateTime ngay)
        {
            YeuCauVaiTro(VaiTro.TLQN,VaiTro.HV);
            if(PhienLamViec.MaVaiTro==VaiTro.HV && TimQn(qn).DonVi!=PhienLamViec.MaDonVi) throw new InvalidOperationException("Chỉ xem quân nhân của đơn vị mình.");
            return dal.DocQuyenHuong(qn,ngay);
        }
        public List<LichSu> DocLichSu() { YeuCauVaiTro(VaiTro.TLQN,VaiTro.TBQN,VaiTro.TK); return dal.DocLichSu(); }
        public void TrinhLaiXuat(PhieuXuat p)
        {
            YeuCauVaiTro(VaiTro.TLQN);
            if(p==null || p.TrangThai!=Hang.TU_CHOI) throw new InvalidOperationException("Chỉ trình lại phiếu bị từ chối.");
            dal.TrinhLaiXuat(p.Ma);
        }
        #endregion
    }
}
