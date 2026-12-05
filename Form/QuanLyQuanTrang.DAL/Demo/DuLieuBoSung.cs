using System;
using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.DTO.Hang;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Phần dữ liệu và nghiệp vụ bổ sung cho các form của TV1, TV3, TV4 (cùng kho dữ liệu trong bộ nhớ với Trợ lý). Người lập: cả nhóm.
    public sealed partial class DuLieuMau
    {
        #region Declaration
        public readonly List<TaiKhoan> DsTaiKhoan = new List<TaiKhoan>();
        public readonly List<TieuChuan> DsTieuChuan = new List<TieuChuan>();
        public readonly Dictionary<string, string> DsDoiTuong = new Dictionary<string, string> { { "DT01", "Học viên" }, { "DT02", "Sĩ quan" }, { "DT03", "Quân nhân chuyên nghiệp" } };
        // Khóa "mã quân nhân|mã quân trang" -> mã kích cỡ đã khai báo (bảng ThongSoQuanNhan).
        public readonly Dictionary<string, string> ThongSo = new Dictionary<string, string>();
        #endregion

        #region Nạp dữ liệu bổ sung
        private static string Dinh(DateTime? d) { return d.HasValue ? d.Value.ToString("dd/MM/yyyy") : ""; }
        // Created by TV4 - 05/12/2026: Băm mật khẩu thử nghiệm. Bản nối SQL thay bằng BCrypt.Net so với MatKhauHash của sp_DangNhap_Lay.
        public static string Bam(string tenDangNhap, string matKhau)
        {
            using (var sha = SHA256.Create())
            {
                byte[] b = sha.ComputeHash(Encoding.UTF8.GetBytes("QLQT|" + (tenDangNhap ?? "").Trim().ToLowerInvariant() + "|" + matKhau));
                return String.Concat(b.Select(x => x.ToString("x2")));
            }
        }
        // Created by TV4 - 05/12/2026: Tài khoản mẫu giống bảng NguoiDung của script 06 (mật khẩu Demo@12345).
        private void NapBoSung()
        {
            string[][] tk = {
                new[]{"ND01","quantri","Quản trị mẫu",VaiTro.QTV,"HV"}, new[]{"ND02","troly","Trợ lý mẫu",VaiTro.TLQN,"HV"},
                new[]{"ND03","truongban","Trưởng ban mẫu",VaiTro.TBQN,"HV"}, new[]{"ND04","thukho","Thủ kho mẫu",VaiTro.TK,"HV"},
                new[]{"ND05","c01","Cán bộ mẫu C01",VaiTro.HV,"C01"}, new[]{"ND06","c02","Cán bộ mẫu C02",VaiTro.HV,"C02"},
                new[]{"ND07","c03","Cán bộ mẫu C03",VaiTro.HV,"C03"}, new[]{"ND08","k01","Cán bộ mẫu K01",VaiTro.HV,"K01"},
                new[]{"ND09","v01","Cán bộ mẫu V01",VaiTro.HV,"V01"} };
            foreach (var a in tk) DsTaiKhoan.Add(new TaiKhoan { Ma = a[0], TenDangNhap = a[1], HoTen = a[2], MaVaiTro = a[3], MaDonVi = a[4], MatKhauBam = Bam(a[1], "Demo@12345") });
            string[] sq = { "Thiếu úy", "Trung úy", "Thượng úy", "Đại úy" }, cn = { "Thượng sĩ", "Thiếu tá QNCN", "Trung tá QNCN" };
            foreach (var q in QuanNhan)
            {
                int i = Int32.Parse(q.Ma.Substring(2));
                q.NgaySinh = new DateTime(1990 + i % 12, 1 + i % 12, 1 + i % 28);
                q.CapBac = q.DoiTuong == "DT01" ? "Học viên" : q.DoiTuong == "DT02" ? sq[i % 4] : cn[i % 3];
                q.ChucVu = q.DoiTuong == "DT01" ? "Học viên" : q.DoiTuong == "DT02" ? "Giảng viên" : "Nhân viên";
                q.GhiChuMay = "";
                q.NgayCapNhatSoDo = q.SoDo.All(v => v > 0) ? (DateTime?)NGAY_GOC.AddDays(-(i % 60) - 1) : null;
                foreach (var t in QuanTrang)
                    if (t.Co.Any(c => c != "KC00" && c != "KC_MD")) ThongSo[q.Ma + "|" + t.Ma] = CoMacDinh(q.Ma, t.Ma);
            }
            // Tiêu chuẩn: đúng công thức bảng TieuChuanCapPhat của script 06 (kể cả phiên bản cũ của khăn mặt cho học viên).
            foreach (var t in QuanTrang)
                foreach (var d in DsDoiTuong.Keys)
                    DsTieuChuan.Add(new TieuChuan
                    {
                        Ma = "TC" + t.Ma.Substring(2) + d.Substring(2), Qt = t.Ma, DoiTuong = d,
                        SoLuong = t.Ma == "QT01" && d != "DT02" || t.Ma == "QT04" ? 2 : 1,
                        NienHan = t.Ma == "QT03" || (t.Ma == "QT02" && d == "DT02") ? 24 : 12,
                        Tu = NGAY_GOC.AddDays(t.Ma == "QT04" && d == "DT01" ? -30 : -1000)
                    });
            DsTieuChuan.Add(new TieuChuan { Ma = "TC0401A", Qt = "QT04", DoiTuong = "DT01", SoLuong = 1, NienHan = 12, Tu = NGAY_GOC.AddDays(-1000), Den = NGAY_GOC.AddDays(-31) });
            foreach (var d in Dot) { d.NguoiTao = "ND02"; if (d.TrangThai != CHO_DUYET && d.TrangThai != TU_CHOI) d.NguoiDuyet = "ND03"; }
            foreach (var p in PhieuNhap) { p.NguoiLap = "ND02"; if (p.Duyet.HasValue) p.NguoiDuyet = "ND03"; if (p.Nhap.HasValue) p.NguoiThucHien = "ND04"; }
            foreach (var p in PhieuXuat) { p.NguoiLap = "ND02"; if (p.Duyet.HasValue) p.NguoiDuyet = "ND03"; if (p.Xuat.HasValue) p.NguoiThucHien = "ND04"; }
        }
        // Kích cỡ khai báo mặc định (đúng công thức script 06).
        private string CoMacDinh(string qn, string qt)
        {
            int i = Int32.Parse(qn.Substring(2));
            if (qt == "QT01" || qt == "QT03") return "KC" + (i % 4 + 1).ToString("00");
            if (qt == "QT02" || qt == "QT06") return "KC" + ((i / 2) % 4 + 5).ToString("00");
            if (qt == "QT05") return "KC" + ((i / 3) % 4 + 9).ToString("00");
            return "KC00";
        }
        #endregion

        #region Đăng nhập và vai trò
        public TaiKhoan TimTk(string ma) { return DsTaiKhoan.FirstOrDefault(t => t.Ma == ma); }
        // Created by TV4 - 05/12/2026: Đăng nhập. Sai tên hoặc sai mật khẩu dùng cùng một thông báo.
        public TaiKhoan DangNhap(string ten, string matKhau)
        {
            string chung = "Sai tên đăng nhập hoặc mật khẩu.";
            if (String.IsNullOrWhiteSpace(ten) || String.IsNullOrEmpty(matKhau)) throw new InvalidOperationException(chung);
            var t = DsTaiKhoan.FirstOrDefault(x => String.Equals(x.TenDangNhap, ten.Trim(), StringComparison.OrdinalIgnoreCase));
            if (t == null || t.MatKhauBam != Bam(t.TenDangNhap, matKhau)) throw new InvalidOperationException(chung);
            if (t.Khoa) throw new InvalidOperationException("Tài khoản đã bị khóa.");
            return t;
        }
        // Quyền thật nằm ở lớp dữ liệu (tương ứng SP): sai vai trò thì báo lỗi kèm mã.
        private void CanVaiTro(string nguoi, string vaiTro, int maLoi, string noiDung)
        {
            var t = TimTk(nguoi);
            if (t == null || t.Khoa || t.MaVaiTro != vaiTro) throw new InvalidOperationException("[" + maLoi + "] " + noiDung);
        }
        #endregion

        #region TV1 - Đơn vị
        // Created by TV1 - 05/12/2026: Quân nhân của một đơn vị.
        public IEnumerable<QuanNhan> QuanNhanDonVi(string donVi) { return QuanNhan.Where(q => q.DonVi == donVi); }
        // Created by TV1 - 05/12/2026: Thêm quân nhân (tương ứng sp_QuanNhan_Them).
        public void ThemQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("[60101] Mã quân nhân bắt buộc, tối đa 10 ký tự.");
            ma = ma.Trim().ToUpperInvariant();
            if (QuanNhan.Any(q => q.Ma == ma)) throw new InvalidOperationException("[60102] Mã quân nhân " + ma + " đã tồn tại.");
            KiemTraQuanNhan(donVi, ten, ngaySinh, doiTuong);
            QuanNhan.Add(new QuanNhan { Ma = ma, Ten = ten.Trim(), DonVi = donVi, DoiTuong = doiTuong, SoDo = new int[7], NgaySinh = ngaySinh, CapBac = capBac, ChucVu = chucVu, GhiChuMay = "" });
        }
        // Created by TV1 - 05/12/2026: Sửa quân nhân (tương ứng sp_QuanNhan_Sua); chỉ sửa quân nhân thuộc đơn vị mình.
        public void SuaQuanNhan(string donVi, string ma, string ten, DateTime? ngaySinh, string capBac, string chucVu, string doiTuong)
        {
            var q = QuanNhan.FirstOrDefault(x => x.Ma == ma);
            if (q == null || q.DonVi != donVi) throw new InvalidOperationException("[60103] Không tìm thấy quân nhân trong đơn vị.");
            KiemTraQuanNhan(donVi, ten, ngaySinh, doiTuong);
            q.Ten = ten.Trim(); q.NgaySinh = ngaySinh; q.CapBac = capBac; q.ChucVu = chucVu; q.DoiTuong = doiTuong;
        }
        private void KiemTraQuanNhan(string donVi, string ten, DateTime? ngaySinh, string doiTuong)
        {
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 100) throw new InvalidOperationException("[60104] Họ tên bắt buộc, tối đa 100 ký tự.");
            if (!DonVi.ContainsKey(donVi)) throw new InvalidOperationException("[60105] Đơn vị không hợp lệ.");
            if (!DsDoiTuong.ContainsKey(doiTuong ?? "")) throw new InvalidOperationException("[60106] Chưa chọn đối tượng.");
            if (ngaySinh.HasValue && ngaySinh.Value.Date >= Ngay.Date) throw new InvalidOperationException("[60107] Ngày sinh phải trước ngày hiện tại.");
        }
        // Các cỡ có thể chọn khi khai thông số: không gồm KC00 và KC_MD (hàng may đo dùng chung).
        public IEnumerable<string> CoKhaiBao(string qt) { return TimQt(qt).Co.Where(c => c != "KC00" && c != "KC_MD"); }
        // Created by TV1 - 05/12/2026: Lưu kích cỡ cho một quân trang của một quân nhân (tương ứng sp_ThongSo_Luu).
        public void LuuThongSo(string donVi, string qn, string qt, string co)
        {
            var q = QuanNhan.FirstOrDefault(x => x.Ma == qn);
            if (q == null || q.DonVi != donVi) throw new InvalidOperationException("Quân nhân không thuộc đơn vị.");
            if (!CoKhaiBao(qt).Contains(co ?? "")) throw new InvalidOperationException("Kích cỡ " + co + " không thuộc danh sách cỡ của " + TimQt(qt).Ten + ".");
            ThongSo[qn + "|" + qt] = co;
        }
        // Created by TV1 - 05/12/2026: Kích cỡ đã khai (rỗng nếu quân trang không có cỡ).
        public string CoDaKhai(string qn, string qt) { string c; return ThongSo.TryGetValue(qn + "|" + qt, out c) ? c : ""; }
        // Created by TV1 - 05/12/2026: Ghi 7 số đo may đo (tương ứng sp_QuanNhan_CapNhatSoDo).
        public void LuuSoDo(string donVi, string qn, int[] so, string ghiChu)
        {
            var q = QuanNhan.FirstOrDefault(x => x.Ma == qn);
            if (q == null || q.DonVi != donVi) throw new InvalidOperationException("Quân nhân không thuộc đơn vị.");
            if (so == null || so.Length != 7 || so.Any(v => v <= 0 || v > 300)) throw new InvalidOperationException("Cả 7 số đo phải lớn hơn 0 và không vượt 300 cm.");
            if ((ghiChu ?? "").Length > 200) throw new InvalidOperationException("Ghi chú tối đa 200 ký tự.");
            q.SoDo = (int[])so.Clone(); q.GhiChuMay = ghiChu ?? ""; q.NgayCapNhatSoDo = Ngay;
        }
        // Created by TV1 - 05/12/2026: Đợt đang mở mà đơn vị có tham gia.
        public IEnumerable<Dot> DotMoCuaDonVi(string donVi) { return Dot.Where(d => d.DonVi.Contains(donVi) && d.TrangThai == DANG_MO && !d.Chot.HasValue); }
        // Created by TV1 - 05/12/2026: Mở hoặc tiếp tục báo cáo (tương ứng sp_BaoCao_Mo).
        public BaoCao MoBaoCao(Dot d, string donVi)
        {
            if (d == null || !d.DonVi.Contains(donVi)) throw new InvalidOperationException("Đơn vị không thuộc đợt này.");
            var b = TimBc(d.Ma, donVi);
            if (b != null) return b;
            if (d.TrangThai != DANG_MO || d.Chot.HasValue) throw new InvalidOperationException("Đợt không còn mở để lập báo cáo.");
            int ma = BaoCao.Count == 0 ? 1 : BaoCao.Max(x => x.Ma) + 1;
            b = new BaoCao { Ma = ma, Dot = d.Ma, DonVi = donVi, TrangThai = DANG_LAP, LyDo = "" };
            BaoCao.Add(b);
            return b;
        }
        // Created by TV1 - 05/12/2026: Thêm hoặc sửa một dòng báo cáo (tương ứng sp_BaoCao_LuuDong).
        public void LuuDongBaoCao(Dot d, BaoCao b, string qn, string qt, int sl)
        {
            if (d == null || b == null || b.Dot != d.Ma) throw new InvalidOperationException("Chưa chọn báo cáo.");
            if (b.TrangThai != DANG_LAP) throw new InvalidOperationException("Báo cáo đã gửi hoặc đã gộp vào phiếu, chỉ được xem.");
            if (d.TrangThai != DANG_MO || d.Chot.HasValue || Ngay > d.Han) throw new InvalidOperationException("Đợt đã hết hạn tổng hợp hoặc đã chốt.");
            var q = QuanNhan.FirstOrDefault(x => x.Ma == qn);
            if (q == null || q.DonVi != b.DonVi) throw new InvalidOperationException("Quân nhân không thuộc đơn vị lập báo cáo.");
            if (!d.QuanTrang.Contains(qt)) throw new InvalidOperationException("Quân trang nằm ngoài phạm vi của đợt.");
            if (sl <= 0) throw new InvalidOperationException("Số lượng phải lớn hơn 0.");
            int con = ConDuocCap(qn, qt, Ngay);
            if (sl > con) throw new InvalidOperationException("Vượt quyền hưởng: " + qn + " còn được cấp " + con + " " + TimQt(qt).Ten + ".");
            var cu = NhuCau.FirstOrDefault(n => n.Dot == d.Ma && n.Qn == qn && n.Qt == qt);
            if (cu != null) cu.Sl = sl; else NhuCau.Add(new NhuCau { Dot = d.Ma, Qn = qn, Qt = qt, Sl = sl });
        }
        // Created by TV1 - 05/12/2026: Xóa một dòng báo cáo đang lập.
        public void XoaDongBaoCao(Dot d, BaoCao b, string qn, string qt)
        {
            if (b == null || b.TrangThai != DANG_LAP) throw new InvalidOperationException("Báo cáo đã gửi hoặc đã gộp vào phiếu, không xóa được.");
            var cu = NhuCau.FirstOrDefault(n => n.Dot == d.Ma && n.Qn == qn && n.Qt == qt);
            if (cu == null) throw new InvalidOperationException("Không có dòng để xóa.");
            NhuCau.Remove(cu);
        }
        // Created by TV1 - 05/12/2026: Gửi báo cáo (tương ứng sp_BaoCao_Gui). Quá hạn tổng hợp thì chặn.
        public void GuiBaoCao(Dot d, BaoCao b)
        {
            if (d == null || b == null) throw new InvalidOperationException("Chưa chọn báo cáo.");
            if (b.TrangThai != DANG_LAP) throw new InvalidOperationException("Chỉ gửi được báo cáo đang lập.");
            if (Ngay > d.Han) throw new InvalidOperationException("Đã quá hạn tổng hợp " + Dinh(d.Han) + ", không gửi được báo cáo.");
            GuiMau(d, b);
        }
        // Created by TV1 - 05/12/2026: Trạng thái báo cáo của đơn vị trong một đợt ("Chưa lập" nếu chưa có).
        public string TrangThaiBaoCao(Dot d, string donVi) { var b = TimBc(d.Ma, donVi); return b == null ? "Chưa lập" : b.TrangThai; }
        #endregion

        #region Quyền hưởng
        // Created by TV2 - 05/12/2026: Quyền hưởng còn lại theo từng quân trang tại một ngày (tương ứng fn_QuyenHuongConLai).
        public IEnumerable<object[]> QuyenHuong(string qn, DateTime ngay)
        {
            foreach (var t in QuanTrang)
            {
                int dm = DinhMuc(qn, t.Ma, ngay), con = ConDuocCap(qn, t.Ma, ngay);
                yield return new object[] { t.Ma, t.Ten, t.Dvt, dm, dm - con, con };
            }
        }
        #endregion

        #region Tiêu chuẩn
        // Created by TV3 - 05/12/2026: Tiêu chuẩn hiệu lực tại một ngày, hiệu lực tính cả hai đầu (tương ứng fn_TieuChuanHieuLuc).
        public TieuChuan HieuLuc(string qt, string doiTuong, DateTime ngay)
        {
            return DsTieuChuan.FirstOrDefault(t => t.Qt == qt && t.DoiTuong == doiTuong && t.Tu.Date <= ngay.Date && (!t.Den.HasValue || t.Den.Value.Date >= ngay.Date));
        }
        // Created by TV3 - 05/12/2026: Thêm phiên bản tiêu chuẩn; hai phiên bản của cùng quân trang và đối tượng không được chồng ngày.
        public void ThemTieuChuan(string qt, string doiTuong, int soLuong, int nienHan, DateTime tu, DateTime? den)
        {
            if (!QuanTrang.Any(q => q.Ma == qt) || !DsDoiTuong.ContainsKey(doiTuong ?? "")) throw new InvalidOperationException("Chọn quân trang và đối tượng.");
            if (soLuong <= 0 || nienHan <= 0) throw new InvalidOperationException("Số lượng định mức và niên hạn phải lớn hơn 0.");
            if (den.HasValue && den.Value.Date < tu.Date) throw new InvalidOperationException("Đến ngày không được trước từ ngày.");
            foreach (var t in DsTieuChuan.Where(x => x.Qt == qt && x.DoiTuong == doiTuong))
            {
                bool chong = tu.Date <= (t.Den ?? DateTime.MaxValue).Date && t.Tu.Date <= (den ?? DateTime.MaxValue).Date;
                if (chong) throw new InvalidOperationException("Chồng ngày với phiên bản " + t.Ma + " (" + Dinh(t.Tu) + " – " + (t.Den.HasValue ? Dinh(t.Den) : "chưa kết thúc") + "). Hãy kết thúc phiên bản cũ trước.");
            }
            string ma = "TC" + qt.Substring(2) + doiTuong.Substring(2) + (char)('A' + DsTieuChuan.Count(x => x.Qt == qt && x.DoiTuong == doiTuong));
            DsTieuChuan.Add(new TieuChuan { Ma = ma, Qt = qt, DoiTuong = doiTuong, SoLuong = soLuong, NienHan = nienHan, Tu = tu.Date, Den = den });
        }
        // Created by TV3 - 05/12/2026: Kết thúc một phiên bản đang không có ngày kết thúc.
        public void KetThucTieuChuan(string ma, DateTime den)
        {
            var t = DsTieuChuan.FirstOrDefault(x => x.Ma == ma);
            if (t == null) throw new InvalidOperationException("Chưa chọn phiên bản.");
            if (t.Den.HasValue) throw new InvalidOperationException("Phiên bản này đã có ngày kết thúc.");
            if (den.Date < t.Tu.Date) throw new InvalidOperationException("Ngày kết thúc không được trước ngày bắt đầu.");
            t.Den = den.Date;
        }
        #endregion

        #region Danh mục
        // Created by TV3 - 05/12/2026: Kiểm tra mục danh mục đã được dùng chưa (tương ứng lỗi khóa ngoại 547).
        public bool DaDung(string loai, string ma)
        {
            switch (loai)
            {
                case "DonVi": return QuanNhan.Any(q => q.DonVi == ma) || Dot.Any(d => d.DonVi.Contains(ma)) || BaoCao.Any(b => b.DonVi == ma) || DsTaiKhoan.Any(t => t.MaDonVi == ma) || DonVi.Count <= 1;
                case "Kho": return Dot.Any(d => d.Kho == ma) || PhieuNhap.Any(p => p.Kho == ma) || PhieuXuat.Any(p => p.Kho == ma);
                case "Ncc": return Dot.Any(d => d.Ncc == ma) || PhieuNhap.Any(p => p.Ncc == ma);
                case "DoiTuong": return QuanNhan.Any(q => q.DoiTuong == ma) || DsTieuChuan.Any(t => t.DoiTuong == ma);
                case "QuanTrang":
                    return NhuCau.Any(n => n.Qt == ma) || Dot.Any(d => d.QuanTrang.Contains(ma)) || PhieuNhap.Any(p => p.Dong.Any(x => x.Qt == ma))
                        || PhieuXuat.Any(p => p.Dong.Any(x => x.Qt == ma)) || DsTieuChuan.Any(t => t.Qt == ma) || ThongSo.Keys.Any(k => k.EndsWith("|" + ma));
                default: return true;
            }
        }
        private Dictionary<string, string> TuDien(string loai)
        {
            switch (loai) { case "DonVi": return DonVi; case "Kho": return Kho; case "Ncc": return Ncc; case "DoiTuong": return DsDoiTuong; default: throw new InvalidOperationException("Loại danh mục không hợp lệ."); }
        }
        // Created by TV3 - 05/12/2026: Thêm hoặc sửa một mục danh mục đơn giản (mã, tên).
        public void LuuDanhMuc(string loai, string ma, string ten, bool them)
        {
            var d = TuDien(loai);
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || ten.Trim().Length > 150) throw new InvalidOperationException("Tên bắt buộc, tối đa 150 ký tự.");
            ma = ma.Trim().ToUpperInvariant();
            if (them) { if (d.ContainsKey(ma)) throw new InvalidOperationException("Mã " + ma + " đã tồn tại."); d[ma] = ten.Trim(); }
            else { if (!d.ContainsKey(ma)) throw new InvalidOperationException("Không tìm thấy mục cần sửa."); d[ma] = ten.Trim(); }
        }
        // Created by TV3 - 05/12/2026: Xóa mục danh mục; đã được dùng thì báo rõ, không xóa.
        public void XoaDanhMuc(string loai, string ma)
        {
            var d = TuDien(loai);
            if (!d.ContainsKey(ma)) throw new InvalidOperationException("Không tìm thấy mục cần xóa.");
            if (DaDung(loai, ma)) throw new InvalidOperationException("Không xóa được " + ma + ": đã được sử dụng ở dữ liệu khác (vi phạm khóa ngoại, lỗi 547).");
            d.Remove(ma);
        }
        // Created by TV3 - 05/12/2026: Thêm hoặc sửa quân trang cùng các cỡ.
        public void LuuQuanTrang(string ma, string ten, string dvt, string[] co, bool them)
        {
            if (String.IsNullOrWhiteSpace(ma) || ma.Trim().Length > 10) throw new InvalidOperationException("Mã quân trang bắt buộc, tối đa 10 ký tự.");
            if (String.IsNullOrWhiteSpace(ten) || String.IsNullOrWhiteSpace(dvt)) throw new InvalidOperationException("Nhập tên và đơn vị tính.");
            if (co == null || co.Length == 0) throw new InvalidOperationException("Chọn ít nhất một cỡ (KC00 nếu quân trang không chia cỡ).");
            if (co.Contains("KC00") && co.Length > 1) throw new InvalidOperationException("KC00 (không áp dụng) không đi cùng cỡ khác.");
            ma = ma.Trim().ToUpperInvariant();
            var q = QuanTrang.FirstOrDefault(x => x.Ma == ma);
            if (them) { if (q != null) throw new InvalidOperationException("Mã quân trang " + ma + " đã tồn tại."); QuanTrang.Add(new QuanTrang { Ma = ma, Ten = ten.Trim(), Dvt = dvt.Trim(), Co = co }); return; }
            if (q == null) throw new InvalidOperationException("Không tìm thấy quân trang.");
            var bo = q.Co.Except(co).Where(c => c != "KC00").ToList();
            if (bo.Any() && DaDung("QuanTrang", ma)) throw new InvalidOperationException("Quân trang đã được dùng, không bỏ cỡ " + String.Join(", ", bo) + ".");
            q.Ten = ten.Trim(); q.Dvt = dvt.Trim(); q.Co = co;
        }
        // Created by TV3 - 05/12/2026: Xóa quân trang chưa dùng.
        public void XoaQuanTrang(string ma)
        {
            var q = QuanTrang.FirstOrDefault(x => x.Ma == ma);
            if (q == null) throw new InvalidOperationException("Không tìm thấy quân trang.");
            if (DaDung("QuanTrang", ma)) throw new InvalidOperationException("Không xóa được " + ma + ": quân trang đã được sử dụng (vi phạm khóa ngoại, lỗi 547).");
            QuanTrang.Remove(q);
        }
        #endregion

        #region Duyệt (trưởng ban)
        private void CanTruongBan(string nguoi) { CanVaiTro(nguoi, VaiTro.TBQN, 60301, "Chỉ trưởng ban quân nhu được duyệt."); }
        private void KiemTraNguoiDuyet(string nguoi, string nguoiTao) { if (!String.IsNullOrEmpty(nguoiTao) && nguoiTao == nguoi) throw new InvalidOperationException("[60302] Người duyệt phải khác người lập."); }
        private void KiemTraLyDo(bool dongY, string lyDo)
        {
            if (!dongY && (String.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length > 500)) throw new InvalidOperationException("[60303] Từ chối phải ghi lý do (tối đa 500 ký tự).");
        }
        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối đợt (tương ứng sp_Dot_Duyet).
        public void DuyetDot(Dot d, bool dongY, string lyDo, string nguoi)
        {
            CanTruongBan(nguoi);
            if (d == null || d.TrangThai != CHO_DUYET) throw new InvalidOperationException("[60304] Chỉ duyệt được đợt đang chờ duyệt.");
            KiemTraNguoiDuyet(nguoi, d.NguoiTao); KiemTraLyDo(dongY, lyDo);
            d.NguoiDuyet = nguoi; d.TrangThai = dongY ? DANG_MO : TU_CHOI; d.LyDo = dongY ? "" : lyDo.Trim();
        }
        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối phiếu nhập (tương ứng sp_PhieuNhap_Duyet).
        public void DuyetPhieuNhap(PhieuNhap p, bool dongY, string lyDo, string nguoi)
        {
            CanTruongBan(nguoi);
            if (p == null || p.TrangThai != CHO_DUYET) throw new InvalidOperationException("[60305] Chỉ duyệt được phiếu nhập đang chờ duyệt.");
            KiemTraNguoiDuyet(nguoi, p.NguoiLap); KiemTraLyDo(dongY, lyDo);
            p.NguoiDuyet = nguoi; p.Duyet = Ngay; p.TrangThai = dongY ? DA_DUYET : TU_CHOI; p.LyDo = dongY ? "" : lyDo.Trim();
        }
        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối phiếu xuất (tương ứng sp_PhieuXuat_Duyet).
        public void DuyetPhieuXuat(PhieuXuat p, bool dongY, string lyDo, string nguoi)
        {
            CanTruongBan(nguoi);
            if (p == null || p.TrangThai != CHO_DUYET) throw new InvalidOperationException("[60306] Chỉ duyệt được phiếu xuất đang chờ duyệt.");
            KiemTraNguoiDuyet(nguoi, p.NguoiLap); KiemTraLyDo(dongY, lyDo);
            p.NguoiDuyet = nguoi; p.Duyet = Ngay; p.TrangThai = dongY ? DA_DUYET : TU_CHOI; p.LyDo = dongY ? "" : lyDo.Trim();
        }
        #endregion

        #region Kho (thủ kho)
        // Created by TV3 - 05/12/2026: Số đã giữ chỗ bởi phiếu xuất đã duyệt nhưng chưa xuất kho.
        public int DaGiu(string kho, string qt, string co)
        {
            int s = 0;
            foreach (var p in PhieuXuat.Where(x => x.Kho == kho && x.TrangThai == DA_DUYET))
            {
                var d = TimDot(p.Dot);
                foreach (var x in p.Dong.Where(y => y.Qt == qt))
                    if (CoXuat(d, x.Qn, qt, false) == co) s += x.Sl;
            }
            return s;
        }
        // Created by TV3 - 05/12/2026: Tồn khả dụng = tồn trừ số đã giữ chỗ (tương ứng fn_TonKhaDung).
        public int TonKhaDung(string kho, string qt, string co) { return Ton(kho, qt, co) - DaGiu(kho, qt, co); }
        // Kích cỡ thực xuất của một quân nhân: KC_MD với may đo, KC00 nếu không chia cỡ, còn lại theo thông số đã khai.
        public string CoXuat(Dot d, string qn, string qt, bool baoLoi)
        {
            if (d != null && d.Loai == "May đo") return "KC_MD";
            if (TimQt(qt).Co.All(c => c == "KC00")) return "KC00";
            string co = CoDaKhai(qn, qt);
            if (co == "" && baoLoi) throw new InvalidOperationException("[60416] Quân nhân " + qn + " chưa khai kích cỡ " + TimQt(qt).Ten + ".");
            return co;
        }
        // Created by TV4 - 05/12/2026: Nhận hàng vào kho (tương ứng sp_PhieuNhap_NhanHang). Tồn kho tính từ các phiếu đã nhập nên tăng ngay.
        public void NhanHang(PhieuNhap p, string nguoi)
        {
            CanVaiTro(nguoi, VaiTro.TK, 60401, "Chỉ thủ kho được nhận hàng.");
            if (p == null) throw new InvalidOperationException("[60402] Không tìm thấy phiếu nhập.");
            if (p.TrangThai != DA_DUYET) throw new InvalidOperationException("[60403] Phiếu nhập chưa được duyệt hoặc đã nhận hàng (trạng thái: " + p.TrangThai + ").");
            if (nguoi == p.NguoiLap || nguoi == p.NguoiDuyet) throw new InvalidOperationException("[60404] Người nhận hàng phải khác người lập và người duyệt phiếu.");
            if (p.Dong.Count == 0) throw new InvalidOperationException("[60405] Phiếu nhập không có chi tiết.");
            if (!String.IsNullOrEmpty(p.Dot))
            {
                var d = TimDot(p.Dot);
                if (d == null || d.Kho != p.Kho || d.Ncc != p.Ncc) throw new InvalidOperationException("[60406] Phiếu nhập may đo phải đúng kho và nhà cung cấp của đợt.");
                if (!d.BaoXong.HasValue || Ngay < d.BaoXong.Value) throw new InvalidOperationException("[60407] Chưa đến ngày nhà cung cấp báo may xong của đợt " + d.Ma + ".");
            }
            p.TrangThai = DA_NHAP; p.Nhap = Ngay; p.NguoiThucHien = nguoi;
        }
        // Created by TV4 - 05/12/2026: Bảng cần xuất theo (quân trang, cỡ) so với tồn: {mã QT, tên, cỡ, cần xuất, tồn, thiếu}.
        public List<object[]> CanXuat(PhieuXuat p)
        {
            var d = TimDot(p.Dot);
            return p.Dong.GroupBy(x => new { x.Qt, Co = x.Co ?? CoXuat(d, x.Qn, x.Qt, false) }).OrderBy(g => g.Key.Qt).ThenBy(g => g.Key.Co).Select(g =>
            {
                int can = g.Sum(x => x.Sl), ton = Ton(p.Kho, g.Key.Qt, g.Key.Co);
                return new object[] { g.Key.Qt, TimQt(g.Key.Qt).Ten, g.Key.Co == "" ? "(chưa khai)" : g.Key.Co, can, ton, p.TrangThai == DA_XUAT ? 0 : Math.Max(0, can - ton) };
            }).ToList();
        }
        // Created by TV4 - 05/12/2026: Xuất kho (tương ứng sp_PhieuXuat_XuatKho). Thiếu tồn thì không xuất gì; xong thì ghi lịch sử cấp phát từng quân nhân.
        public void XuatKho(PhieuXuat p, string nguoi)
        {
            CanVaiTro(nguoi, VaiTro.TK, 60411, "Chỉ thủ kho được xuất kho.");
            if (p == null) throw new InvalidOperationException("[60412] Không tìm thấy phiếu xuất.");
            if (p.TrangThai != DA_DUYET) throw new InvalidOperationException("[60413] Phiếu xuất chưa được duyệt hoặc đã xuất kho (trạng thái: " + p.TrangThai + ").");
            if (nguoi == p.NguoiLap || nguoi == p.NguoiDuyet) throw new InvalidOperationException("[60414] Người xuất kho phải khác người lập và người duyệt phiếu.");
            if (p.Dong.Count == 0) throw new InvalidOperationException("[60415] Phiếu xuất không có dòng cấp phát.");
            var d = TimDot(p.Dot);
            var co = p.Dong.Select(x => CoXuat(d, x.Qn, x.Qt, true)).ToList();   // thiếu thông số thì báo 60416 trước khi đụng tới tồn
            var nhom = p.Dong.Select((x, i) => new { x.Qt, Co = co[i], x.Sl }).GroupBy(x => new { x.Qt, x.Co }).ToList();
            var thieu = nhom.Where(g => g.Sum(x => x.Sl) > Ton(p.Kho, g.Key.Qt, g.Key.Co)).Select(g => TimQt(g.Key.Qt).Ten + " cỡ " + g.Key.Co + " cần " + g.Sum(x => x.Sl) + ", tồn " + Ton(p.Kho, g.Key.Qt, g.Key.Co)).ToList();
            if (thieu.Count > 0) throw new InvalidOperationException("[60417] Tồn kho không đủ, chưa xuất gì: " + String.Join("; ", thieu) + ".");
            if (d != null && d.Loai == "May đo")
            {
                var vuot = nhom.Where(g => g.Sum(x => x.Sl) > ConHangMay(d, g.Key.Qt)).Select(g => TimQt(g.Key.Qt).Ten + " cần " + g.Sum(x => x.Sl) + ", đã nhập còn " + ConHangMay(d, g.Key.Qt)).ToList();
                if (vuot.Count > 0) throw new InvalidOperationException("[60418] Hàng may đo xuất vượt số đã nhập của đợt " + d.Ma + ": " + String.Join("; ", vuot) + ".");
            }
            for (int i = 0; i < p.Dong.Count; i++) { p.Dong[i].Co = co[i]; p.Dong[i].HetHanDaCap = Ngay.Date.AddMonths(NienHan(p.Dong[i].Qn, p.Dong[i].Qt)); }
            p.TrangThai = DA_XUAT; p.Xuat = Ngay; p.NguoiThucHien = nguoi;
        }
        // Created by TV4 - 05/12/2026: Bảng đối chiếu đợt: {mã QT, tên, đã nhập, đã xuất, chênh lệch}. Đợt định kỳ không có nhập nên chỉ có số xuất.
        public List<object[]> DoiChieuDot(Dot d)
        {
            var px = TimPx(d.Ma);
            var kq = new List<object[]>();
            if (d.Loai == "May đo")
                foreach (var qt in d.QuanTrang.OrderBy(x => x))
                {
                    int nhap = DaNhapMay(d, qt), xuat = DaXuatMay(d, qt);
                    if (nhap != 0 || xuat != 0 || Nguon(d).Any(n => n.Qt == qt)) kq.Add(new object[] { qt, TimQt(qt).Ten, nhap, xuat, nhap - xuat });
                }
            else if (px != null && px.TrangThai == DA_XUAT)
                foreach (var g in px.Dong.GroupBy(x => x.Qt).OrderBy(g => g.Key))
                    kq.Add(new object[] { g.Key, TimQt(g.Key).Ten, 0, g.Sum(x => x.Sl), 0 });
            return kq;
        }
        // Created by TV4 - 05/12/2026: Đợt thủ kho đóng được: đợt đã lập phiếu có phiếu xuất đã xuất kho, hoặc đợt không phát sinh nhu cầu.
        public IEnumerable<Dot> DotCoTheDong() { return Dot.Where(d => CoTheDongDot(d)); }
        // Created by TV4 - 05/12/2026: Đóng đợt (tương ứng sp_Dot_Dong). Lệch nhập - xuất thì phải ghi lý do và số lệch được lưu vào lý do đóng.
        public void DongDotThuKho(Dot d, string lyDo, string nguoi)
        {
            CanVaiTro(nguoi, VaiTro.TK, 60421, "Chỉ thủ kho được đóng đợt.");
            if (d == null) throw new InvalidOperationException("[60422] Không tìm thấy đợt.");
            var px = TimPx(d.Ma); var pn = TimPn(d.Ma);
            if (!CoTheDongDot(d))
            {
                if (d.TrangThai == DA_LAP_PHIEU && (px == null || px.TrangThai != DA_XUAT)) throw new InvalidOperationException("[60423] Phiếu xuất của đợt chưa xuất kho.");
                if (d.TrangThai == DA_LAP_PHIEU && d.Loai == "May đo") throw new InvalidOperationException("[60424] Đợt may đo chưa có phiếu nhập đã nhập kho đúng kho và nhà cung cấp.");
                if (d.TrangThai == DANG_MO) throw new InvalidOperationException("[60426] Đợt đang mở còn nhu cầu hoặc chưa đủ báo cáo, chưa đóng được.");
                throw new InvalidOperationException("[60429] Đợt ở trạng thái " + d.TrangThai + " không đóng được.");
            }
            string mac;
            if (d.TrangThai == DA_LAP_PHIEU)
            {
                var lech = DoiChieuDot(d).Where(r => (int)r[4] != 0).Select(r => r[1] + ": " + ((int)r[4] > 0 ? "+" : "") + r[4]).ToList();
                if (lech.Count > 0)
                {
                    if (String.IsNullOrWhiteSpace(lyDo)) throw new InvalidOperationException("[60425] Nhập và xuất đang chênh lệch (" + String.Join("; ", lech) + "). Phải ghi lý do.");
                    mac = "Chênh lệch nhập – xuất (" + String.Join("; ", lech) + "). Lý do: " + lyDo.Trim();
                }
                else mac = String.IsNullOrWhiteSpace(lyDo) ? "Hoàn thành cấp phát theo chứng từ." : lyDo.Trim();
            }
            else mac = String.IsNullOrWhiteSpace(lyDo) ? "Không phát sinh nhu cầu hợp lệ." : lyDo.Trim();
            if (mac.Length > 500) throw new InvalidOperationException("Lý do đóng đợt tối đa 500 ký tự.");
            DongDot(d);
            d.LyDo = mac;
        }
        #endregion
    }
}
