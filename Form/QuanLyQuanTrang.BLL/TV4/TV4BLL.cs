using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyQuanTrang.DAL;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.BLL
{
    // Mục đích: Nghiệp vụ của Thủ kho và đăng nhập: nhận hàng, xuất kho, đóng đợt.
    // Người lập: TV4. Kiểm tra đầu vào viết ở TV4BLL.Kiem.cs (partial void Kiem...).
    public partial class TV4BLL : BllCoSo
    {
        #region Declaration
        private readonly TV4DAL dal = new TV4DAL();
        #endregion

        #region Method/Function
        partial void KiemNhanHang(PhieuNhap p, string nguoi);
        // Created by TV4 - 05/12/2026: NhanHang (vai trò TK).
        public void NhanHang(PhieuNhap p, string nguoi)
        {
            YeuCauVaiTro(VaiTro.TK);
            KiemNhanHang(p, nguoi);
            dal.NhanHang(p, nguoi);
        }
        partial void KiemXuatKho(PhieuXuat p, string nguoi);
        // Created by TV4 - 05/12/2026: XuatKho (vai trò TK).
        public void XuatKho(PhieuXuat p, string nguoi)
        {
            YeuCauVaiTro(VaiTro.TK);
            KiemXuatKho(p, nguoi);
            dal.XuatKho(p, nguoi);
        }
        partial void KiemDongDotThuKho(Dot d, string lyDo, string nguoi);
        // Created by TV4 - 05/12/2026: DongDotThuKho (vai trò TK).
        public void DongDotThuKho(Dot d, string lyDo, string nguoi)
        {
            YeuCauVaiTro(VaiTro.TK);
            KiemDongDotThuKho(d, lyDo, nguoi);
            dal.DongDotThuKho(d, lyDo, nguoi);
        }
        // Created by TV4 - 05/12/2026: Đăng nhập; chưa có phiên nên không kiểm tra vai trò. Sai tên hoặc sai mật khẩu cùng một thông báo.
        public TaiKhoan DangNhap(string ten, string matKhau)
        {
            if (String.IsNullOrWhiteSpace(ten) || String.IsNullOrEmpty(matKhau)) throw new InvalidOperationException("Sai tên đăng nhập hoặc mật khẩu.");
            return dal.DangNhap(ten.Trim(), matKhau);
        }
        #endregion
    }
}