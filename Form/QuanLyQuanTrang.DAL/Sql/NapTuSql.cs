using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Nạp toàn bộ dữ liệu từ SQL Server vào kho dữ liệu (cùng kiểu DTO với chế độ Demo).
    // Mọi thao tác ghi gọi SP rồi nạp lại (DuLieuMau.DatLai). Người lập: Nhóm; cột theo 01_Tao_CSDL_24_bang.sql.
    public sealed partial class DuLieuMau
    {
        #region Declaration
        // Khóa "mã kho|mã quân trang|mã kích cỡ" -> số lượng (bảng TonKho). null khi chạy Demo.
        public Dictionary<string, int> TonSql;
        #endregion

        #region Method/Function
        private static string S(DataRow r, string c) { return r.IsNull(c) ? "" : Convert.ToString(r[c]); }
        private static DateTime? D(DataRow r, string c) { return r.IsNull(c) ? (DateTime?)null : Convert.ToDateTime(r[c]); }
        private static int SoNguyen(DataRow r, string c) { return r.IsNull(c) ? 0 : (int)Math.Round(Convert.ToDecimal(r[c])); }
        // Created by Nhóm - 05/12/2026: Đọc các bảng và dựng kho dữ liệu.
        private static DuLieuMau TaiTuSql()
        {
            var k = new DuLieuMau(true);
            k.Ngay = DateTime.Today;
            k.TonSql = new Dictionary<string, int>();
            k.DonVi.Clear(); k.Kho.Clear(); k.Ncc.Clear(); k.Co.Clear(); k.DsDoiTuong.Clear();
            foreach (DataRow r in SqlHelper.Doc("SELECT MaDonVi, TenDonVi FROM dbo.DonVi ORDER BY MaDonVi").Rows) k.DonVi[S(r, "MaDonVi")] = S(r, "TenDonVi");
            foreach (DataRow r in SqlHelper.Doc("SELECT MaKho, TenKho FROM dbo.KhoHang ORDER BY MaKho").Rows) k.Kho[S(r, "MaKho")] = S(r, "TenKho");
            foreach (DataRow r in SqlHelper.Doc("SELECT MaNhaCungCap, TenNhaCungCap FROM dbo.NhaCungCap ORDER BY MaNhaCungCap").Rows) k.Ncc[S(r, "MaNhaCungCap")] = S(r, "TenNhaCungCap");
            foreach (DataRow r in SqlHelper.Doc("SELECT MaKichCo, TenKichCo FROM dbo.DM_KichCo ORDER BY MaKichCo").Rows) k.Co[S(r, "MaKichCo")] = S(r, "TenKichCo");
            foreach (DataRow r in SqlHelper.Doc("SELECT MaDoiTuong, TenDoiTuong FROM dbo.DM_DoiTuong ORDER BY MaDoiTuong").Rows) k.DsDoiTuong[S(r, "MaDoiTuong")] = S(r, "TenDoiTuong");

            var coTheoQt = SqlHelper.Doc("SELECT MaQuanTrang, MaKichCo FROM dbo.QuanTrang_KichCo ORDER BY MaQuanTrang, MaKichCo").Rows.Cast<DataRow>()
                .GroupBy(r => S(r, "MaQuanTrang")).ToDictionary(g => g.Key, g => g.Select(r => S(r, "MaKichCo")).ToArray());
            foreach (DataRow r in SqlHelper.Doc("SELECT MaQuanTrang, TenQuanTrang, DonViTinh FROM dbo.DM_QuanTrang WHERE TrangThai = 1 ORDER BY MaQuanTrang").Rows)
            {
                string ma = S(r, "MaQuanTrang"); string[] co; if (!coTheoQt.TryGetValue(ma, out co)) co = new string[0];
                k.QuanTrang.Add(new QuanTrang { Ma = ma, Ten = S(r, "TenQuanTrang"), Dvt = S(r, "DonViTinh"), Co = co });
            }
            foreach (DataRow r in SqlHelper.Doc("SELECT MaQuanNhan, HoTen, NgaySinh, CapBac, ChucVu, MaDonVi, MaDoiTuong, Vong1, Vong2, Vong3, RongVai, ChieuDaiTay, ChieuDaiChan, ChieuDaiThanTren, GhiChuMayDo, NgayCapNhatMayDo FROM dbo.QuanNhan WHERE TrangThai = 1 ORDER BY MaQuanNhan").Rows)
                k.QuanNhan.Add(new QuanNhan
                {
                    Ma = S(r, "MaQuanNhan"), Ten = S(r, "HoTen"), DonVi = S(r, "MaDonVi"), DoiTuong = S(r, "MaDoiTuong"), CapBac = S(r, "CapBac"), ChucVu = S(r, "ChucVu"), GhiChuMay = S(r, "GhiChuMayDo"),
                    SoDo = new[] { SoNguyen(r, "Vong1"), SoNguyen(r, "Vong2"), SoNguyen(r, "Vong3"), SoNguyen(r, "RongVai"), SoNguyen(r, "ChieuDaiTay"), SoNguyen(r, "ChieuDaiChan"), SoNguyen(r, "ChieuDaiThanTren") },
                    NgaySinh = D(r, "NgaySinh"), NgayCapNhatSoDo = D(r, "NgayCapNhatMayDo")
                });
            foreach (DataRow r in SqlHelper.Doc("SELECT MaQuanNhan, MaQuanTrang, MaKichCo FROM dbo.ThongSoQuanNhan").Rows) k.ThongSo[S(r, "MaQuanNhan") + "|" + S(r, "MaQuanTrang")] = S(r, "MaKichCo");
            foreach (DataRow r in SqlHelper.Doc("SELECT MaTieuChuan, MaQuanTrang, MaDoiTuong, SoLuongDinhMuc, NienHan, TuNgay, DenNgay FROM dbo.TieuChuanCapPhat ORDER BY MaTieuChuan").Rows)
                k.DsTieuChuan.Add(new TieuChuan { Ma = S(r, "MaTieuChuan"), Qt = S(r, "MaQuanTrang"), DoiTuong = S(r, "MaDoiTuong"), SoLuong = Convert.ToInt32(r["SoLuongDinhMuc"]), NienHan = Convert.ToInt32(r["NienHan"]), Tu = Convert.ToDateTime(r["TuNgay"]), Den = D(r, "DenNgay") });

            foreach (DataRow r in SqlHelper.Doc("SELECT MaDotCapPhat, TenDot, MaKho, MaNhaCungCap, TrangThai, LyDoTuChoi, LyDoDong, NguoiTao, NguoiDuyetKeHoach, HanTongHop, NgayHenCapPhat, NgayChotNhuCau, NgayGuiDanhSachMay, NgayBaoMayXong FROM dbo.DotCapPhat ORDER BY MaDotCapPhat").Rows)
                k.Dot.Add(new Dot
                {
                    Ma = S(r, "MaDotCapPhat"), Ten = S(r, "TenDot"), Kho = S(r, "MaKho"), Ncc = S(r, "MaNhaCungCap"), TrangThai = S(r, "TrangThai"),
                    LyDo = S(r, "LyDoDong") != "" ? S(r, "LyDoDong") : S(r, "LyDoTuChoi"), NguoiTao = S(r, "NguoiTao"), NguoiDuyet = S(r, "NguoiDuyetKeHoach"),
                    Han = Convert.ToDateTime(r["HanTongHop"]), Hen = Convert.ToDateTime(r["NgayHenCapPhat"]), Chot = D(r, "NgayChotNhuCau"), GuiMay = D(r, "NgayGuiDanhSachMay"), BaoXong = D(r, "NgayBaoMayXong")
                });
            foreach (DataRow r in SqlHelper.Doc("SELECT MaDotCapPhat, MaQuanTrang FROM dbo.DotCapPhat_QuanTrang ORDER BY MaQuanTrang").Rows) { var d = k.TimDot(S(r, "MaDotCapPhat")); if (d != null) d.QuanTrang.Add(S(r, "MaQuanTrang")); }
            foreach (DataRow r in SqlHelper.Doc("SELECT MaDotCapPhat, MaDonVi FROM dbo.DotCapPhat_DonVi ORDER BY MaDonVi").Rows) { var d = k.TimDot(S(r, "MaDotCapPhat")); if (d != null) d.DonVi.Add(S(r, "MaDonVi")); }
            foreach (DataRow r in SqlHelper.Doc("SELECT MaBaoCao, MaDotCapPhat, MaDonVi, TrangThai, LyDoTraLai, NgayGui FROM dbo.BaoCaoCapPhatDonVi ORDER BY MaBaoCao").Rows)
                k.BaoCao.Add(new BaoCao { Ma = Convert.ToInt32(r["MaBaoCao"]), Dot = S(r, "MaDotCapPhat"), DonVi = S(r, "MaDonVi"), TrangThai = S(r, "TrangThai"), LyDo = S(r, "LyDoTraLai"), NgayGui = D(r, "NgayGui") });
            foreach (DataRow r in SqlHelper.Doc("SELECT b.MaDotCapPhat, c.MaQuanNhan, c.MaQuanTrang, c.SoLuong FROM dbo.ChiTietBaoCaoCapPhat c JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaBaoCao = c.MaBaoCao ORDER BY b.MaDotCapPhat, c.MaQuanNhan, c.MaQuanTrang").Rows)
                k.NhuCau.Add(new NhuCau { Dot = S(r, "MaDotCapPhat"), Qn = S(r, "MaQuanNhan"), Qt = S(r, "MaQuanTrang"), Sl = Convert.ToInt32(r["SoLuong"]) });

            foreach (DataRow r in SqlHelper.Doc("SELECT MaPhieuNhap, MaDotCapPhat, MaKho, MaNhaCungCap, TrangThai, LyDoTuChoi, NguoiLap, NguoiDuyet, NguoiNhan, NgayLap, NgayDuyet, NgayNhap FROM dbo.PhieuNhapKho ORDER BY MaPhieuNhap").Rows)
                k.PhieuNhap.Add(new PhieuNhap { Ma = S(r, "MaPhieuNhap"), Dot = S(r, "MaDotCapPhat"), Kho = S(r, "MaKho"), Ncc = S(r, "MaNhaCungCap"), TrangThai = S(r, "TrangThai"), LyDo = S(r, "LyDoTuChoi"), NguoiLap = S(r, "NguoiLap"), NguoiDuyet = S(r, "NguoiDuyet"), NguoiThucHien = S(r, "NguoiNhan"), Lap = Convert.ToDateTime(r["NgayLap"]), Duyet = D(r, "NgayDuyet"), Nhap = D(r, "NgayNhap") });
            foreach (DataRow r in SqlHelper.Doc("SELECT MaPhieuNhap, MaQuanTrang, MaKichCo, SoLuong FROM dbo.ChiTietPhieuNhap ORDER BY MaPhieuNhap, MaQuanTrang, MaKichCo").Rows)
            { var p = k.PhieuNhap.FirstOrDefault(x => x.Ma == S(r, "MaPhieuNhap")); if (p != null) p.Dong.Add(new DongNhap { Qt = S(r, "MaQuanTrang"), Co = S(r, "MaKichCo"), Sl = Convert.ToInt32(r["SoLuong"]) }); }

            foreach (DataRow r in SqlHelper.Doc("SELECT MaPhieuXuat, MaDotCapPhat, MaKho, TrangThai, LyDoTuChoi, NguoiLap, NguoiDuyet, NguoiXuat, NgayLap, NgayDuyet, NgayXuat FROM dbo.PhieuXuatKho ORDER BY MaPhieuXuat").Rows)
                k.PhieuXuat.Add(new PhieuXuat { Ma = S(r, "MaPhieuXuat"), Dot = S(r, "MaDotCapPhat"), Kho = S(r, "MaKho"), TrangThai = S(r, "TrangThai"), LyDo = S(r, "LyDoTuChoi"), NguoiLap = S(r, "NguoiLap"), NguoiDuyet = S(r, "NguoiDuyet"), NguoiThucHien = S(r, "NguoiXuat"), Lap = Convert.ToDateTime(r["NgayLap"]), Duyet = D(r, "NgayDuyet"), Xuat = D(r, "NgayXuat") });
            var han = new Dictionary<string, DateTime>();
            foreach (DataRow r in SqlHelper.Doc("SELECT MaPhieuXuat, MaQuanTrang, MaQuanNhan, HanSuDung FROM dbo.CapPhatCaNhan").Rows) han[S(r, "MaPhieuXuat") + "|" + S(r, "MaQuanTrang") + "|" + S(r, "MaQuanNhan")] = Convert.ToDateTime(r["HanSuDung"]);
            foreach (DataRow r in SqlHelper.Doc("SELECT MaPhieuXuat, MaQuanTrang, MaQuanNhan, MaDonViNhan, MaBaoCao, MaKichCo, SoLuong FROM dbo.ChiTietPhieuXuat_QuanNhan ORDER BY MaPhieuXuat, MaDonViNhan, MaQuanNhan, MaQuanTrang").Rows)
            {
                var p = k.PhieuXuat.FirstOrDefault(x => x.Ma == S(r, "MaPhieuXuat")); if (p == null) continue;
                DateTime h; var khoa = S(r, "MaPhieuXuat") + "|" + S(r, "MaQuanTrang") + "|" + S(r, "MaQuanNhan");
                p.Dong.Add(new PhanBo { Qn = S(r, "MaQuanNhan"), Qt = S(r, "MaQuanTrang"), DonVi = S(r, "MaDonViNhan"), Co = S(r, "MaKichCo"), BaoCao = Convert.ToInt32(r["MaBaoCao"]), Sl = Convert.ToInt32(r["SoLuong"]), HetHanDaCap = han.TryGetValue(khoa, out h) ? h : (DateTime?)null });
            }
            foreach (DataRow r in SqlHelper.Doc("SELECT MaKho, MaQuanTrang, MaKichCo, SoLuong FROM dbo.TonKho").Rows) k.TonSql[S(r, "MaKho") + "|" + S(r, "MaQuanTrang") + "|" + S(r, "MaKichCo")] = Convert.ToInt32(r["SoLuong"]);
            return k;
        }
        // Created by Nhóm - 05/12/2026: Tồn từ bảng TonKho (chế độ Sql); co = null thì cộng mọi kích cỡ.
        private int TonTuBang(string kho, string qt, string co)
        {
            return TonSql.Where(x => { var a = x.Key.Split('|'); return a[0] == kho && a[1] == qt && (co == null || a[2] == co); }).Sum(x => x.Value);
        }
        #endregion
    }
}
