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
    public sealed partial class KhoDuLieuSql
    {
        #region Declaration
        public readonly List<TaiKhoan> DsTaiKhoan = new List<TaiKhoan>();
        public readonly List<TieuChuan> DsTieuChuan = new List<TieuChuan>();
        public readonly Dictionary<string, string> DsDoiTuong = new Dictionary<string, string>();
        // Khóa "mã quân nhân|mã quân trang" -> mã kích cỡ đã khai báo (bảng ThongSoQuanNhan).
        public readonly Dictionary<string, string> ThongSo = new Dictionary<string, string>();
        #endregion

        #region Đăng nhập và vai trò
        public TaiKhoan TimTk(string ma) { return DsTaiKhoan.FirstOrDefault(t => t.Ma == ma); }

        #endregion

        #region TV1 - Đơn vị
        // Created by TV1 - 05/12/2026: Quân nhân của một đơn vị.
        public IEnumerable<QuanNhan> QuanNhanDonVi(string donVi) { return QuanNhan.Where(q => q.DonVi == donVi && q.HoatDong); }

        // Các cỡ có thể chọn khi khai thông số: không gồm KC00 và KC_MD (hàng may đo dùng chung).
        public IEnumerable<string> CoKhaiBao(string qt) { return TimQt(qt).Co.Where(c => c != "KC00" && c != "KC_MD"); }

        // Created by TV1 - 05/12/2026: Kích cỡ đã khai (rỗng nếu quân trang không có cỡ).
        public string CoDaKhai(string qn, string qt) { string c; return ThongSo.TryGetValue(qn + "|" + qt, out c) ? c : ""; }

        // Created by TV1 - 05/12/2026: Đợt đang mở mà đơn vị có tham gia.
        public IEnumerable<Dot> DotMoCuaDonVi(string donVi) { return Dot.Where(d => d.DonVi.Contains(donVi) && d.TrangThai == DANG_MO && !d.Chot.HasValue); }

        // Created by TV1 - 05/12/2026: Trạng thái báo cáo của đơn vị trong một đợt ("Chưa lập" nếu chưa có).
        public string TrangThaiBaoCao(Dot d, string donVi) { var b = TimBc(d.Ma, donVi); return b == null ? "Chưa lập" : b.TrangThai; }
        #endregion

        #region Quyền hưởng
        // Created by TV2 - 05/12/2026: Quyền hưởng còn lại theo từng quân trang tại một ngày (tương ứng fn_QuyenHuongConLai).
        public IEnumerable<object[]> QuyenHuong(string qn, DateTime ngay)
        {
            foreach (var t in QuanTrang.Where(q=>q.HoatDong))
            {
                int dm = DinhMuc(qn, t.Ma, ngay), con = ConDuocCap(qn, t.Ma, ngay);
                yield return new object[] { t.Ma, t.Ten, t.Dvt, dm, SoConHan(qn,t.Ma,ngay), con };
            }
        }
        #endregion

        #region Tiêu chuẩn
        // Created by TV3 - 05/12/2026: Tiêu chuẩn hiệu lực tại một ngày, hiệu lực tính cả hai đầu (tương ứng fn_TieuChuanHieuLuc).
        public TieuChuan HieuLuc(string qt, string doiTuong, DateTime ngay)
        {
            return DsTieuChuan.FirstOrDefault(t => t.Qt == qt && t.DoiTuong == doiTuong && t.Tu.Date <= ngay.Date && (!t.Den.HasValue || t.Den.Value.Date >= ngay.Date));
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

        // Created by TV4 - 05/12/2026: Bảng cần xuất theo (quân trang, cỡ) so với tồn: {mã QT, tên, cỡ, cần xuất, tồn, thiếu}.
        public List<object[]> CanXuat(PhieuXuat p)
        {
            var d = TimDot(p.Dot);
            return p.Dong.GroupBy(x => new { x.Qt, Co = String.IsNullOrEmpty(x.Co) ? CoXuat(d, x.Qn, x.Qt, false) : x.Co }).OrderBy(g => g.Key.Qt).ThenBy(g => g.Key.Co).Select(g =>
            {
                int can = g.Sum(x => x.Sl), ton = Ton(p.Kho, g.Key.Qt, g.Key.Co);
                return new object[] { g.Key.Qt, TimQt(g.Key.Qt).Ten, g.Key.Co == "" ? "(chưa khai)" : g.Key.Co, can, ton, p.TrangThai == DA_XUAT ? 0 : Math.Max(0, can - ton) };
            }).ToList();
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

        #endregion
    }
}
