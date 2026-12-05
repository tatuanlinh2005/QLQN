using System;
using System.Collections.Generic;
using System.Linq;

using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.DTO.Hang;

namespace QuanLyQuanTrang.DAL
{

    // Mục đích: Kho dữ liệu trong bộ nhớ, dùng chung giữa mọi Form; không truy cập SQL. Người lập: TV2 (Trợ lý) + nhóm.
    public sealed partial class KhoDuLieuSql
    {
        #region Declaration
        private static KhoDuLieuSql instance;
        public DateTime Ngay = DateTime.Today;
        public readonly Dictionary<string,string> DonVi = new Dictionary<string,string>();
        public readonly Dictionary<string,string> Kho = new Dictionary<string,string>();
        public readonly Dictionary<string,string> Ncc = new Dictionary<string,string>();
        public readonly Dictionary<string,string> Co = new Dictionary<string,string>();
        public readonly List<QuanTrang> QuanTrang = new List<QuanTrang>();
        public readonly List<QuanNhan> QuanNhan = new List<QuanNhan>();
        public readonly List<Dot> Dot = new List<Dot>();
        public readonly List<BaoCao> BaoCao = new List<BaoCao>();
        public readonly List<NhuCau> NhuCau = new List<NhuCau>();
        public readonly List<PhieuNhap> PhieuNhap = new List<PhieuNhap>();
        public readonly List<PhieuXuat> PhieuXuat = new List<PhieuXuat>();
        #endregion
        #region Constructor
        
        // Created by TV2 - 05/12/2026: Kho rỗng để nạp từ SQL Server (xem Sql/NapTuSql.cs).
        private KhoDuLieuSql(bool rong) { }
        #endregion
        #region Property
        public static KhoDuLieuSql Instance { get { if (instance == null) instance = TaiTuSql(); return instance; } }
        #endregion
        #region Method/Function
        public static void DatLai() { instance = TaiTuSql(); }

        // Created by TV2 - 05/12/2026: Tra cứu danh mục theo mã.
        public Dot TimDot(string ma) { return Dot.FirstOrDefault(d=>d.Ma==ma); }
        // Created by TV2 - 05/12/2026: Tra cứu quân nhân.
        public QuanNhan TimQn(string ma) { return QuanNhan.Single(q=>q.Ma==ma); }
        // Created by TV2 - 05/12/2026: Tra cứu mặt hàng.
        public QuanTrang TimQt(string ma) { return QuanTrang.Single(q=>q.Ma==ma); }
        // Created by TV2 - 05/12/2026: Lấy báo cáo theo đơn vị.
        public BaoCao TimBc(string dot,string dv) { return BaoCao.FirstOrDefault(b=>b.Dot==dot && b.DonVi==dv); }
        // Created by TV2 - 05/12/2026: Tìm phiếu nhập liên kết.
        public PhieuNhap TimPn(string dot) { return PhieuNhap.FirstOrDefault(p=>p.Dot==dot); }
        // Created by TV2 - 05/12/2026: Tìm phiếu xuất liên kết.
        public PhieuXuat TimPx(string dot) { return PhieuXuat.FirstOrDefault(p=>p.Dot==dot); }

        
        // Created by TV2 - 05/12/2026: Chọn tập nhu cầu hợp lệ của đợt.
        public IEnumerable<NhuCau> Nguon(Dot d) { return NhuCau.Where(n=>n.Dot==d.Ma && HopLe(BaoCao.FirstOrDefault(b=>b.Ma==n.MaBaoCao))); }
        // Chi tiết báo cáo được chọn, kể cả đang lập hoặc bị trả lại; không dùng để chốt.
        public IEnumerable<NhuCau> ChiTietBaoCao(Dot d, BaoCao b)
        {
            if (d==null || b==null || b.Dot!=d.Ma || !d.DonVi.Contains(b.DonVi))
                return Enumerable.Empty<NhuCau>();
            return NhuCau.Where(n=>n.Dot==d.Ma && n.MaBaoCao==b.Ma);
        }
        // Created by TV2 - 05/12/2026: Tạo phân bổ; chưa chốt kích cỡ thực xuất.
        public List<PhanBo> PhanBoTuNguon(Dot d) { return Nguon(d).Select(n=>new PhanBo {Qn=n.Qn,Qt=n.Qt,Sl=n.Sl,DonVi=n.DonVi,BaoCao=n.MaBaoCao}).ToList(); }

        public string CoDuKien(Dot d,string qn,string qt) { return CoXuat(d,qn,qt,false); }

        public int DinhMuc(string qn,string qt,DateTime ngay) { var tc=HieuLuc(qt,TimQn(qn).DoiTuong,ngay); return tc==null?0:tc.SoLuong; }

        public int NienHan(string qn,string qt) { var tc=HieuLuc(qt,TimQn(qn).DoiTuong,Ngay); return tc==null?0:tc.NienHan; }

        // Created by TV2 - 05/12/2026: Lịch sử chỉ lấy phiếu đã xuất, bảo toàn kích cỡ và đơn vị.

        public IEnumerable<LichSu> LichSu() { return PhieuXuat.Where(p=>p.TrangThai==DA_XUAT).SelectMany(p=>p.Dong.Where(x=>x.HetHanDaCap.HasValue && x.NgayNhan.HasValue).Select(x=>new LichSu{Phieu=p,Dong=x,Nhan=x.NgayNhan.Value,HetHan=x.HetHanDaCap.Value})); }

        // Created by TV2 - 05/12/2026: Quyền hưởng còn lại tại ngày kiểm tra.

        public int ConDuocCap(string qn,string qt,DateTime ngay) { return Math.Max(0,DinhMuc(qn,qt,ngay)-SoConHan(qn,qt,ngay)); }
        public int SoConHan(string qn,string qt,DateTime ngay) { return LichSu().Where(h=>h.Dong.Qn==qn && h.Dong.Qt==qt && h.Nhan.Date<=ngay.Date && h.HetHan.Date>ngay.Date && h.Dong.TrangThaiSuDung!="Đã thu hồi").Sum(h=>h.Dong.Sl); }

        // Created by TV2 - 05/12/2026: Tồn kho từ chứng từ đã hoàn thành, không tính phiếu chờ duyệt.

        public int Ton(string kho,string qt,string co) { return TonTuBang(kho,qt,co); }

        // Created by TV2 - 05/12/2026: Đếm báo cáo đã gửi hoặc đã gộp, kể cả báo cáo rỗng.
        public int SoDaGui(Dot d) { return d.DonVi.Count(u=>HopLe(TimBc(d.Ma,u))); }
        // Created by TV2 - 05/12/2026: Điều kiện tiến độ và kiểm tra toàn bộ nguồn trước khi chốt.
        public string KiemTraChot(Dot d)
        {
            if (d==null) return "Chưa chọn đợt.";
            if (d.TrangThai!=DANG_MO || d.Chot.HasValue) return "Đợt không còn mở để chốt.";
            if (SoDaGui(d)<d.DonVi.Count && Ngay<=d.Han) return "Chưa đủ báo cáo và chưa hết hạn.";
            var src=Nguon(d).ToList(); if(src.Count==0) return "Không có nhu cầu dương.";
            foreach(var x in src)
            {
                if(!d.DonVi.Contains(x.DonVi)||TimQn(x.Qn).DonVi!=x.DonVi||!TimQn(x.Qn).HoatDong||!d.QuanTrang.Contains(x.Qt)||x.Sl<=0) return "Nguồn báo cáo sai phạm vi: "+x.Qn;
                if(d.Loai=="Định kỳ" && String.IsNullOrEmpty(CoDuKien(d,x.Qn,x.Qt))) return "Thiếu kích cỡ: "+x.Qn;
                if(x.Sl>ConDuocCap(x.Qn,x.Qt,Ngay)) return "Vượt quyền hưởng: "+x.Qn+" / "+x.Qt;
                if(Dot.Any(o=>o.Ma!=d.Ma && o.Chot.HasValue && o.TrangThai!=DA_DONG && (TimPx(o.Ma)==null||TimPx(o.Ma).TrangThai!=DA_XUAT) && Nguon(o).Any(n=>n.Qn==x.Qn&&n.Qt==x.Qt))) return "Trùng nhu cầu đã chốt: "+x.Qn+" / "+x.Qt;
                if(d.Loai=="May đo" && (!TimQt(x.Qt).Co.Contains("KC_MD")||TimQn(x.Qn).SoDo.Any(v=>v<=0))) return "Thiếu thông tin may đo: "+x.Qn;
            }
            return "";
        }

        // Trợ lý ghi ngày NCC báo may xong (tương ứng sp_Dot_GhiBaoMayXong). Mốc này mở quyền lập phiếu nhập và phiếu xuất may đo.
        public string KiemTraBaoMayXong(Dot d)
        {
            if(d==null) return "Chưa chọn đợt.";
            if(d.Loai!="May đo") return "Chỉ đợt may đo mới có bước báo may xong.";
            if(d.BaoXong.HasValue) return "Đợt đã ghi ngày báo may xong: "+d.BaoXong.Value.ToString("dd/MM/yyyy")+".";
            if(d.TrangThai!=DANG_MAY||!d.Chot.HasValue||!d.GuiMay.HasValue) return "Đợt phải đang may và đã gửi danh sách cho NCC.";
            if(Ngay.Date<d.GuiMay.Value.Date) return "Ngày báo may xong không được trước ngày gửi danh sách.";
            return "";
        }

        // Trả báo cáo trước khi chốt, kể cả sau hạn. Không cho gửi lại quá hạn.
        public bool CoTheTraLai(Dot d, BaoCao b)
        {
            return d!=null && b!=null && b.Dot==d.Ma && d.DonVi.Contains(b.DonVi)
                && d.TrangThai==DANG_MO && !d.Chot.HasValue && TimPx(d.Ma)==null && b.TrangThai==DA_GUI;
        }

        // Created by TV2 - 05/12/2026: Điều kiện tạo chứng từ may đo.
        public bool MaySanSang(Dot d) { return d!=null && d.Loai=="May đo" && (d.TrangThai==DANG_MAY||d.TrangThai==DA_LAP_PHIEU) && d.Chot.HasValue && d.GuiMay.HasValue && d.BaoXong.HasValue && Ngay.Date>=d.BaoXong.Value.Date && Nguon(d).Any(); }
        // Điều kiện lập phiếu xuất dùng chung cho Form 02, 04 và bước lưu.
        public string KiemTraLapXuat(Dot d)
        {
            if (d==null) return "Chưa chọn đợt.";
            if (TimPx(d.Ma)!=null) return "Đợt đã có phiếu xuất.";
            if (d.Loai=="Định kỳ") return KiemTraChot(d);
            if(d.TrangThai==DANG_MAY && d.Chot.HasValue && d.GuiMay.HasValue && !d.BaoXong.HasValue) return "NCC chưa báo may xong: cần ghi ngày báo may xong trước khi lập phiếu.";
            if(d.BaoXong.HasValue && Ngay.Date<d.BaoXong.Value.Date) return "Ngày lập phiếu không được trước ngày báo may xong.";
            return d.TrangThai==DANG_MAY && MaySanSang(d) ? "" : "Đợt may chưa chốt hoặc chưa gửi danh sách NCC.";
        }
        // Số lượng hàng may phải thuộc đúng đợt, kho, NCC và kích cỡ KC_MD.
        public int DaNhapMay(Dot d, string qt)
        {
            if(d==null || d.Loai!="May đo") return 0;
            return PhieuNhap.Where(p=>p.Dot==d.Ma && p.Kho==d.Kho && p.Ncc==d.Ncc && p.TrangThai==DA_NHAP && p.Nhap.HasValue)
                .SelectMany(p=>p.Dong).Where(x=>x.Qt==qt && x.Co=="KC_MD").Sum(x=>x.Sl);
        }
        public int DaXuatMay(Dot d, string qt)
        {
            if(d==null || d.Loai!="May đo") return 0;
            return PhieuXuat.Where(p=>p.Dot==d.Ma && p.Kho==d.Kho && p.TrangThai==DA_XUAT && p.Xuat.HasValue)
                .SelectMany(p=>p.Dong).Where(x=>x.Qt==qt && x.Co=="KC_MD").Sum(x=>x.Sl);
        }
        public int ConHangMay(Dot d, string qt) { return DaNhapMay(d,qt)-DaXuatMay(d,qt); }
        // Chỉ đối chiếu, không trừ tồn. Thủ kho phải kiểm tra lại trong giao dịch xuất.
        public int CoTheXuatMay(Dot d,string qt) { return Math.Max(0,Math.Min(ConHangMay(d,qt),Ton(d.Kho,qt,"KC_MD"))); }
        // Created by TV2 - 05/12/2026: Tạo chi tiết nhập may đo trực tiếp từ nguồn.
        public List<DongNhap> NhapMay(Dot d) { return Nguon(d).GroupBy(n=>n.Qt).Select(g=>new DongNhap{Qt=g.Key,Co="KC_MD",Sl=g.Sum(x=>x.Sl)}).ToList(); }

        // Điều kiện đóng đợt dùng chung cho nút và nghiệp vụ lưu.
        public bool CoTheDongDot(Dot d)
        {
            if(d==null) return false;
            var px=TimPx(d.Ma); var pn=TimPn(d.Ma);
            if(d.TrangThai==DA_LAP_PHIEU && px!=null && px.TrangThai==DA_XUAT && px.Xuat.HasValue)
                return d.Loai!="May đo" || (pn!=null && pn.TrangThai==DA_NHAP && pn.Nhap.HasValue && pn.Kho==d.Kho && pn.Ncc==d.Ncc);
            return d.TrangThai==DANG_MO && !d.Chot.HasValue && px==null && pn==null
                && (SoDaGui(d)==d.DonVi.Count || Ngay>d.Han) && !Nguon(d).Any();
        }

        #endregion
    }
}
