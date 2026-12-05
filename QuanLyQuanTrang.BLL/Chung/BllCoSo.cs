using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyQuanTrang.DAL;
using QuanLyQuanTrang.DTO;

namespace QuanLyQuanTrang.BLL
{
    // Mục đích: Lớp nghiệp vụ gốc, chỉ ĐỌC và tính luật hiển thị (kiểm tra điều kiện, tổng hợp). Mọi lớp TVnBLL kế thừa lớp này.
    // Các phương thức GHI nằm ở lớp TVnBLL của từng thành viên, có kiểm tra vai trò rồi mới gọi lớp DAL.
    // Mỗi phương thức chỉ chuyển tiếp xuống kho dữ liệu; thêm phương thức đọc mới thì thêm một dòng tương tự.
    public abstract partial class BllCoSo
    {
        #region Declaration
        // Kho dữ liệu hiện hành (Demo: bộ nhớ, Sql: nạp từ SQL Server). Luật chỉ-đọc tính trên kho này.
        protected static DuLieuMau KhoDuLieu { get { return DuLieuMau.Instance; } }
        // Created by Nhóm - 05/12/2026: Ngày nghiệp vụ. Demo cho đặt tay; Sql luôn là ngày hôm nay.
        public DateTime Ngay { get { return KhoDuLieu.Ngay; } set { if (CauHinh.DungSql) throw new InvalidOperationException("Ngày nghiệp vụ lấy theo ngày hệ thống khi nối SQL Server."); KhoDuLieu.Ngay = value; } }
        public bool DungSql { get { return CauHinh.DungSql; } }
        #endregion

        #region Property

        public Dictionary<string,string> DonVi { get { return KhoDuLieu.DonVi; } }
        public Dictionary<string,string> Kho { get { return KhoDuLieu.Kho; } }
        public Dictionary<string,string> Ncc { get { return KhoDuLieu.Ncc; } }
        public Dictionary<string,string> Co { get { return KhoDuLieu.Co; } }
        public List<QuanTrang> QuanTrang { get { return KhoDuLieu.QuanTrang; } }
        public List<QuanNhan> QuanNhan { get { return KhoDuLieu.QuanNhan; } }
        public List<Dot> Dot { get { return KhoDuLieu.Dot; } }
        public List<BaoCao> BaoCao { get { return KhoDuLieu.BaoCao; } }
        public List<NhuCau> NhuCau { get { return KhoDuLieu.NhuCau; } }
        public List<PhieuNhap> PhieuNhap { get { return KhoDuLieu.PhieuNhap; } }
        public List<PhieuXuat> PhieuXuat { get { return KhoDuLieu.PhieuXuat; } }
        public List<TaiKhoan> DsTaiKhoan { get { return KhoDuLieu.DsTaiKhoan; } }
        public List<TieuChuan> DsTieuChuan { get { return KhoDuLieu.DsTieuChuan; } }
        public Dictionary<string, string> DsDoiTuong { get { return KhoDuLieu.DsDoiTuong; } }
        public Dictionary<string, string> ThongSo { get { return KhoDuLieu.ThongSo; } }
        #endregion

        #region Method/Function
        public List<object[]> CanXuat(PhieuXuat p) { return KhoDuLieu.CanXuat(p); }
        public IEnumerable<NhuCau> ChiTietBaoCao(Dot d, BaoCao b) { return KhoDuLieu.ChiTietBaoCao(d, b); }
        public string CoDaKhai(string qn, string qt) { return KhoDuLieu.CoDaKhai(qn, qt); }
        public string CoDuKien(Dot d,string qn,string qt) { return KhoDuLieu.CoDuKien(d, qn, qt); }
        public IEnumerable<string> CoKhaiBao(string qt) { return KhoDuLieu.CoKhaiBao(qt); }
        public bool CoTheDongDot(Dot d) { return KhoDuLieu.CoTheDongDot(d); }
        public bool CoTheGuiMau(Dot d,BaoCao b) { return KhoDuLieu.CoTheGuiMau(d, b); }
        public bool CoTheTraLai(Dot d, BaoCao b) { return KhoDuLieu.CoTheTraLai(d, b); }
        public int CoTheXuatMay(Dot d,string qt) { return KhoDuLieu.CoTheXuatMay(d, qt); }
        public string CoXuat(Dot d, string qn, string qt, bool baoLoi) { return KhoDuLieu.CoXuat(d, qn, qt, baoLoi); }
        public int ConDuocCap(string qn,string qt,DateTime ngay) { return KhoDuLieu.ConDuocCap(qn, qt, ngay); }
        public int ConHangMay(Dot d, string qt) { return KhoDuLieu.ConHangMay(d, qt); }
        public bool DaDung(string loai, string ma) { return KhoDuLieu.DaDung(loai, ma); }
        public int DaGiu(string kho, string qt, string co) { return KhoDuLieu.DaGiu(kho, qt, co); }
        public int DaNhapMay(Dot d, string qt) { return KhoDuLieu.DaNhapMay(d, qt); }
        public int DaXuatMay(Dot d, string qt) { return KhoDuLieu.DaXuatMay(d, qt); }
        public int DinhMuc(string qn,string qt,DateTime ngay) { return KhoDuLieu.DinhMuc(qn, qt, ngay); }
        public List<object[]> DoiChieuDot(Dot d) { return KhoDuLieu.DoiChieuDot(d); }
        public IEnumerable<Dot> DotCoTheDong() { return KhoDuLieu.DotCoTheDong(); }
        public IEnumerable<Dot> DotMoCuaDonVi(string donVi) { return KhoDuLieu.DotMoCuaDonVi(donVi); }
        public TieuChuan HieuLuc(string qt, string doiTuong, DateTime ngay) { return KhoDuLieu.HieuLuc(qt, doiTuong, ngay); }
        public string KiemTraBaoMayXong(Dot d) { return KhoDuLieu.KiemTraBaoMayXong(d); }
        public string KiemTraChot(Dot d) { return KhoDuLieu.KiemTraChot(d); }
        public string KiemTraLapXuat(Dot d) { return KhoDuLieu.KiemTraLapXuat(d); }
        public IEnumerable<LichSu> LichSu() { return KhoDuLieu.LichSu(); }
        public bool MaySanSang(Dot d) { return KhoDuLieu.MaySanSang(d); }
        public IEnumerable<NhuCau> Nguon(Dot d) { return KhoDuLieu.Nguon(d); }
        public List<DongNhap> NhapMay(Dot d) { return KhoDuLieu.NhapMay(d); }
        public int NienHan(string qn,string qt) { return KhoDuLieu.NienHan(qn, qt); }
        public List<PhanBo> PhanBoTuNguon(Dot d) { return KhoDuLieu.PhanBoTuNguon(d); }
        public IEnumerable<QuanNhan> QuanNhanDonVi(string donVi) { return KhoDuLieu.QuanNhanDonVi(donVi); }
        public IEnumerable<object[]> QuyenHuong(string qn, DateTime ngay) { return KhoDuLieu.QuyenHuong(qn, ngay); }
        public int SoDaGui(Dot d) { return KhoDuLieu.SoDaGui(d); }
        public BaoCao TimBc(string dot,string dv) { return KhoDuLieu.TimBc(dot, dv); }
        public Dot TimDot(string ma) { return KhoDuLieu.TimDot(ma); }
        public PhieuNhap TimPn(string dot) { return KhoDuLieu.TimPn(dot); }
        public PhieuXuat TimPx(string dot) { return KhoDuLieu.TimPx(dot); }
        public QuanNhan TimQn(string ma) { return KhoDuLieu.TimQn(ma); }
        public QuanTrang TimQt(string ma) { return KhoDuLieu.TimQt(ma); }
        public int Ton(string kho,string qt,string co) { return KhoDuLieu.Ton(kho, qt, co); }
        public int TonKhaDung(string kho, string qt, string co) { return KhoDuLieu.TonKhaDung(kho, qt, co); }
        public string TrangThaiBaoCao(Dot d, string donVi) { return KhoDuLieu.TrangThaiBaoCao(d, donVi); }
        // Created by Nhóm - 05/12/2026: Chặn người không đúng vai trò dùng chức năng ghi.
        protected static void YeuCauVaiTro(params string[] vaiTro)
        {
            if (!PhienLamViec.DaDangNhap || !vaiTro.Contains(PhienLamViec.MaVaiTro))
                throw new InvalidOperationException("Vai trò hiện tại không được dùng chức năng này (cần: " + String.Join(", ", vaiTro.Select(v => VaiTro.Ten(v))) + ").");
        }
        #endregion
    }
}