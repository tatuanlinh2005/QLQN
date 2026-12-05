using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.DAL.SqlHelper;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Truy cập dữ liệu của Trưởng ban (duyệt, tồn kho, thống kê) và Quản trị (danh mục, quân trang, tiêu chuẩn). Người lập: TV3.
    public class TV3DAL
    {
        #region Method/Function
        private static DuLieuMau Kho { get { return DuLieuMau.Instance; } }
        private static string S(DataRow r, string c) { return r.IsNull(c) ? "" : Convert.ToString(r[c]); }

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

        // Created by TV3 - 05/12/2026: Tra cứu tồn kho (sp_TonKho_TraCuu dùng vw_TonKho và fn_TonKhaDung).
        public List<object[]> TraCuuTonKho(string maKho, string tuKhoa, bool chiCoTon)
        {
            if (!CauHinh.DungSql)
            {
                var rows = new List<object[]>();
                string khoLoc = (maKho ?? "").Trim(), qLoc = (tuKhoa ?? "").Trim();
                foreach (var k in Kho.Kho.OrderBy(x => x.Key))
                {
                    if (khoLoc != "" && k.Key != khoLoc) continue;
                    foreach (var q in Kho.QuanTrang.OrderBy(x => x.Ma))
                    {
                        if (qLoc != "" && (q.Ma + " " + q.Ten).IndexOf(qLoc, StringComparison.CurrentCultureIgnoreCase) < 0) continue;
                        foreach (var co in q.Co)
                        {
                            int ton = Kho.Ton(k.Key, q.Ma, co), giu = Kho.DaGiu(k.Key, q.Ma, co);
                            if (chiCoTon && ton == 0 && giu == 0) continue;
                            string tenCo = Kho.Co.ContainsKey(co) ? Kho.Co[co] : co;
                            string ghiChu = co == "KC_MD" ? "Tồn may đo chung của kho" : co == "KC00" ? "Không chia cỡ" : "";
                            rows.Add(new object[] { k.Key, q.Ma, q.Ten, tenCo, ton, giu, ton - giu, ghiChu });
                        }
                    }
                }
                return rows;
            }

            var dt = GoiSp("dbo.sp_TonKho_TraCuu",
                P("@MaKho", String.IsNullOrWhiteSpace(maKho) ? null : maKho.Trim()),
                P("@TuKhoa", String.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim()),
                P("@ChiCoTon", chiCoTon));
            var ds = new List<object[]>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new object[]
                {
                    S(r, "MaKho"),
                    S(r, "MaQuanTrang"),
                    S(r, "TenQuanTrang"),
                    S(r, "TenKichCo"),
                    Convert.ToInt32(r["Ton"]),
                    Convert.ToInt32(r["DaGiuCho"]),
                    Convert.ToInt32(r["TonKhaDung"]),
                    S(r, "GhiChu")
                });
            }
            return ds;
        }

        // Created by TV3 - 05/12/2026: Thống kê cấp phát theo đơn vị và quân trang (sp_ThongKeCapPhat).
        public List<object[]> ThongKeCapPhat(DateTime tuNgay, DateTime denNgay, string maDonVi)
        {
            if (!CauHinh.DungSql)
            {
                var dvTap = String.IsNullOrWhiteSpace(maDonVi) ? null : Kho.TapDonViCon(maDonVi);
                return Kho.LichSu()
                    .Where(h => h.Nhan.Date >= tuNgay.Date && h.Nhan.Date <= denNgay.Date && (dvTap == null || dvTap.Contains(h.Dong.DonVi)))
                    .GroupBy(h => new { h.Dong.DonVi, h.Dong.Qt })
                    .OrderBy(g => g.Key.DonVi)
                    .ThenBy(g => g.Key.Qt)
                    .Select(g =>
                    {
                        var qt = Kho.TimQt(g.Key.Qt);
                        string tenDv = Kho.DonVi.ContainsKey(g.Key.DonVi) ? Kho.DonVi[g.Key.DonVi] : g.Key.DonVi;
                        return new object[]
                        {
                            g.Key.DonVi,
                            tenDv,
                            g.Key.Qt,
                            qt.Ten,
                            qt.Dvt,
                            g.Sum(h => h.Dong.Sl),
                            g.Select(h => h.Dong.Qn).Distinct().Count(),
                            g.Select(h => h.Phieu.Ma).Distinct().Count()
                        };
                    })
                    .ToList();
            }

            var dt = GoiSp("dbo.sp_ThongKeCapPhat",
                P("@TuNgay", tuNgay.Date),
                P("@DenNgay", denNgay.Date),
                P("@MaDonVi", String.IsNullOrWhiteSpace(maDonVi) ? null : maDonVi.Trim()));
            var ds = new List<object[]>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new object[]
                {
                    S(r, "MaDonVi"),
                    S(r, "TenDonVi"),
                    S(r, "MaQuanTrang"),
                    S(r, "TenQuanTrang"),
                    S(r, "DonViTinh"),
                    Convert.ToInt32(r["TongSoLuong"]),
                    Convert.ToInt32(r["SoQuanNhan"]),
                    Convert.ToInt32(r["SoPhieuXuat"])
                });
            }
            return ds;
        }

        // Created by TV3 - 05/12/2026: Xem tiêu chuẩn hiệu lực tại ngày chọn (sp_TieuChuan_XemHieuLuc -> fn_TieuChuanHieuLuc).
        public List<object[]> XemTieuChuanHieuLuc(DateTime ngay, string maQuanTrang, string maDoiTuong)
        {
            if (!CauHinh.DungSql)
            {
                var dsDemo = new List<object[]>();
                foreach (var q in Kho.QuanTrang.OrderBy(x => x.Ma))
                {
                    if (!String.IsNullOrWhiteSpace(maQuanTrang) && q.Ma != maQuanTrang) continue;
                    foreach (var d in Kho.DsDoiTuong.OrderBy(x => x.Key))
                    {
                        if (!String.IsNullOrWhiteSpace(maDoiTuong) && d.Key != maDoiTuong) continue;
                        var t = Kho.HieuLuc(q.Ma, d.Key, ngay.Date);
                        dsDemo.Add(new object[] { q.Ma, q.Ten, q.Dvt, d.Key, d.Value, t == null ? "" : t.Ma, t == null ? 0 : t.SoLuong, t == null ? 0 : t.NienHan });
                    }
                }
                return dsDemo;
            }

            var dt = GoiSp("dbo.sp_TieuChuan_XemHieuLuc",
                P("@Ngay", ngay.Date),
                P("@MaQuanTrang", String.IsNullOrWhiteSpace(maQuanTrang) ? null : maQuanTrang.Trim()),
                P("@MaDoiTuong", String.IsNullOrWhiteSpace(maDoiTuong) ? null : maDoiTuong.Trim()));
            var ds = new List<object[]>(dt.Rows.Count);
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new object[]
                {
                    S(r, "MaQuanTrang"),
                    S(r, "TenQuanTrang"),
                    S(r, "DonViTinh"),
                    S(r, "MaDoiTuong"),
                    S(r, "TenDoiTuong"),
                    r.IsNull("MaTieuChuan") ? "" : S(r, "MaTieuChuan"),
                    r.IsNull("SoLuongDinhMuc") ? 0 : Convert.ToInt32(r["SoLuongDinhMuc"]),
                    r.IsNull("NienHan") ? 0 : Convert.ToInt32(r["NienHan"])
                });
            }
            return ds;
        }

        // Created by TV3 - 05/12/2026: Thêm hoặc sửa đơn vị (sp_DonVi_Luu).
        public void LuuDonVi(string ma, string ten, string capDonVi, string maDonViCha, bool them)
        {
            if (!CauHinh.DungSql) { Kho.LuuDonVi(ma, ten, capDonVi, maDonViCha, them); return; }
            GoiSp("dbo.sp_DonVi_Luu",
                P("@MaDonVi", ma.Trim().ToUpperInvariant()),
                P("@TenDonVi", ten.Trim()),
                P("@CapDonVi", capDonVi.Trim()),
                P("@MaDonViCha", String.IsNullOrWhiteSpace(maDonViCha) ? null : maDonViCha.Trim().ToUpperInvariant()),
                P("@LaThem", them),
                P("@NguoiThucHien", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }

        // Created by TV3 - 05/12/2026: Thêm hoặc sửa kho hàng (sp_KhoHang_Luu).
        public void LuuKho(string ma, string ten, string viTri, bool them)
        {
            if (!CauHinh.DungSql) { Kho.LuuKho(ma, ten, viTri, them); return; }
            GoiSp("dbo.sp_KhoHang_Luu",
                P("@MaKho", ma.Trim().ToUpperInvariant()),
                P("@TenKho", ten.Trim()),
                P("@ViTri", String.IsNullOrWhiteSpace(viTri) ? null : viTri.Trim()),
                P("@LaThem", them),
                P("@NguoiThucHien", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }

        // Created by TV3 - 05/12/2026: Thêm hoặc sửa nhà cung cấp (sp_NhaCungCap_Luu).
        public void LuuNcc(string ma, string ten, string sdt, string diaChi, bool them)
        {
            if (!CauHinh.DungSql) { Kho.LuuNcc(ma, ten, sdt, diaChi, them); return; }
            GoiSp("dbo.sp_NhaCungCap_Luu",
                P("@MaNhaCungCap", ma.Trim().ToUpperInvariant()),
                P("@TenNhaCungCap", ten.Trim()),
                P("@SoDienThoai", String.IsNullOrWhiteSpace(sdt) ? null : sdt.Trim()),
                P("@DiaChi", String.IsNullOrWhiteSpace(diaChi) ? null : diaChi.Trim()),
                P("@LaThem", them),
                P("@NguoiThucHien", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }

        // Created by TV3 - 05/12/2026: Thêm hoặc sửa đối tượng (sp_DoiTuong_Luu).
        public void LuuDoiTuong(string ma, string ten, bool them)
        {
            if (!CauHinh.DungSql) { Kho.LuuDoiTuong(ma, ten, them); return; }
            GoiSp("dbo.sp_DoiTuong_Luu",
                P("@MaDoiTuong", ma.Trim().ToUpperInvariant()),
                P("@TenDoiTuong", ten.Trim()),
                P("@LaThem", them),
                P("@NguoiThucHien", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }

        // Created by TV3 - 05/12/2026: Thêm hoặc sửa một mục danh mục qua tên loại (chuyển tiếp tới SP tương ứng).
        public void LuuDanhMuc(string loai, string ma, string ten, bool them)
        {
            switch (loai)
            {
                case "DonVi": LuuDonVi(ma, ten, "Đơn vị", "", them); break;
                case "Kho": LuuKho(ma, ten, "", them); break;
                case "Ncc": LuuNcc(ma, ten, "", "", them); break;
                case "DoiTuong": LuuDoiTuong(ma, ten, them); break;
                default: throw new InvalidOperationException("Loại danh mục không hợp lệ.");
            }
        }

        // Created by TV3 - 05/12/2026: Xóa mục danh mục qua SP; đang được dùng thì CSDL báo lỗi 547.
        public void XoaDanhMuc(string loai, string ma)
        {
            if (!CauHinh.DungSql) { Kho.XoaDanhMuc(loai, ma); return; }
            ma = ma.Trim().ToUpperInvariant();
            string sp, param;
            switch (loai)
            {
                case "DonVi": sp = "dbo.sp_DonVi_Xoa"; param = "@MaDonVi"; break;
                case "Kho": sp = "dbo.sp_KhoHang_Xoa"; param = "@MaKho"; break;
                case "Ncc": sp = "dbo.sp_NhaCungCap_Xoa"; param = "@MaNhaCungCap"; break;
                case "DoiTuong": sp = "dbo.sp_DoiTuong_Xoa"; param = "@MaDoiTuong"; break;
                default: throw new InvalidOperationException("Loại danh mục không hợp lệ.");
            }
            try { GoiSp(sp, P(param, ma), P("@NguoiThucHien", PhienLamViec.Ma)); }
            catch (InvalidOperationException ex) when (ex.InnerException is SqlException && ((SqlException)ex.InnerException).Number == 547)
            { throw new InvalidOperationException("Không xóa được " + ma + ": đã được sử dụng ở dữ liệu khác (vi phạm khóa ngoại, lỗi 547)."); }
            DuLieuMau.DatLai();
        }

        // Created by TV3 - 05/12/2026: Thêm hoặc sửa quân trang (giữ chữ ký cũ).
        public void LuuQuanTrang(string ma, string ten, string dvt, string[] co, bool them) { LuuQuanTrang(ma, ten, null, dvt, co, them); }

        // Created by TV3 - 05/12/2026: Thêm hoặc sửa quân trang cùng chủng loại và các cỡ qua sp_QuanTrang_Luu.
        public void LuuQuanTrang(string ma, string ten, string chungLoai, string dvt, string[] co, bool them)
        {
            if (!CauHinh.DungSql) { Kho.LuuQuanTrang(ma, ten, chungLoai, dvt, co, them); return; }
            try
            {
                GoiSp("dbo.sp_QuanTrang_Luu",
                    P("@MaQuanTrang", ma.Trim().ToUpperInvariant()),
                    P("@TenQuanTrang", ten.Trim()),
                    P("@ChungLoai", String.IsNullOrWhiteSpace(chungLoai) ? null : chungLoai.Trim()),
                    P("@DonViTinh", dvt.Trim()),
                    P("@DsKichCo", String.Join(",", co)),
                    P("@LaThem", them),
                    P("@NguoiThucHien", PhienLamViec.Ma));
            }
            catch (InvalidOperationException ex) when (ex.InnerException is SqlException && ((SqlException)ex.InnerException).Number == 547)
            { throw new InvalidOperationException("Không thể bỏ kích cỡ đang được sử dụng ở dữ liệu khác (vi phạm khóa ngoại, lỗi 547)."); }
            DuLieuMau.DatLai();
        }

        // Created by TV3 - 05/12/2026: Xóa quân trang và các cỡ qua sp_QuanTrang_Xoa; đã được dùng thì lỗi 547.
        public void XoaQuanTrang(string ma)
        {
            if (!CauHinh.DungSql) { Kho.XoaQuanTrang(ma); return; }
            ma = ma.Trim().ToUpperInvariant();
            try { GoiSp("dbo.sp_QuanTrang_Xoa", P("@MaQuanTrang", ma), P("@NguoiThucHien", PhienLamViec.Ma)); }
            catch (InvalidOperationException ex) when (ex.InnerException is SqlException && ((SqlException)ex.InnerException).Number == 547)
            { throw new InvalidOperationException("Không xóa được " + ma + ": quân trang đã được sử dụng (vi phạm khóa ngoại, lỗi 547)."); }
            DuLieuMau.DatLai();
        }

        // Created by TV3 - 05/12/2026: Thêm phiên bản tiêu chuẩn qua sp_TieuChuan_Them.
        public void ThemTieuChuan(string qt, string doiTuong, int soLuong, int nienHan, DateTime tu, DateTime? den)
        {
            if (!CauHinh.DungSql) { Kho.ThemTieuChuan(qt, doiTuong, soLuong, nienHan, tu, den); return; }
            GoiSp("dbo.sp_TieuChuan_Them",
                P("@MaQuanTrang", qt),
                P("@MaDoiTuong", doiTuong),
                P("@SoLuongDinhMuc", soLuong),
                P("@NienHan", nienHan),
                P("@TuNgay", tu.Date),
                P("@DenNgay", den.HasValue ? (object)den.Value.Date : null),
                P("@NguoiThucHien", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }

        // Created by TV3 - 05/12/2026: Kết thúc phiên bản tiêu chuẩn đang mở qua sp_TieuChuan_KetThuc.
        public void KetThucTieuChuan(string ma, DateTime den)
        {
            if (!CauHinh.DungSql) { Kho.KetThucTieuChuan(ma, den); return; }
            GoiSp("dbo.sp_TieuChuan_KetThuc",
                P("@MaTieuChuan", ma),
                P("@DenNgay", den.Date),
                P("@NguoiThucHien", PhienLamViec.Ma));
            DuLieuMau.DatLai();
        }

        // Created by TV3 - 05/12/2026: Demo: khôi phục dữ liệu mẫu. Sql: nạp lại từ CSDL.
        public void LamMoi() { DuLieuMau.DatLai(); }
        #endregion
    }
}
