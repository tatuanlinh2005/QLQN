using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Reflection;
using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.DTO.Hang;

namespace QuanLyQuanTrang.DAL
{
    // Mục đích: Các đối tượng dữ liệu mô phỏng tương ứng với CSDL. Người lập: TV2 (Trợ lý) + nhóm.

    // Mục đích: Kho dữ liệu trong bộ nhớ, dùng chung giữa mọi Form; không truy cập SQL. Người lập: TV2 (Trợ lý) + nhóm.
    public sealed partial class DuLieuMau
    {
        #region Declaration
        private static DuLieuMau instance;
        public DateTime Ngay = NGAY_GOC;
        public readonly Dictionary<string,string> DonVi = new Dictionary<string,string> { {"C01","Đại đội mẫu 1"},{"C02","Đại đội mẫu 2"},{"C03","Đại đội mẫu 3"},{"K01","Khoa mẫu A"},{"V01","Viện mẫu B"} };
        public readonly Dictionary<string,string> Kho = new Dictionary<string,string> { {"KH01","Kho quân trang mẫu 1"},{"KH02","Kho quân trang mẫu 2"} };
        public readonly Dictionary<string,string> Ncc = new Dictionary<string,string> { {"NCC01","Nhà cung cấp giả lập A"},{"NCC02","Nhà cung cấp giả lập B"} };
        public readonly Dictionary<string,string> Co = new Dictionary<string,string> { {"KC00","Không áp dụng"},{"KC01","S"},{"KC02","M"},{"KC03","L"},{"KC04","XL"},{"KC05","39"},{"KC06","40"},{"KC07","41"},{"KC08","42"},{"KC09","56"},{"KC10","57"},{"KC11","58"},{"KC12","59"},{"KC_MD","May đo"} };
        public readonly List<QuanTrang> QuanTrang = new List<QuanTrang>();
        public readonly List<QuanNhan> QuanNhan = new List<QuanNhan>();
        public readonly List<Dot> Dot = new List<Dot>();
        public readonly List<BaoCao> BaoCao = new List<BaoCao>();
        public readonly List<NhuCau> NhuCau = new List<NhuCau>();
        public readonly List<PhieuNhap> PhieuNhap = new List<PhieuNhap>();
        public readonly List<PhieuXuat> PhieuXuat = new List<PhieuXuat>();
        #endregion
        #region Constructor
        // Created by TV2 - 05/12/2026: Nạp dữ liệu mẫu từ tài nguyên nhúng.
        private DuLieuMau() { NapDuLieu(); NapBoSung(); }
        // Created by TV2 - 05/12/2026: Kho rỗng để nạp từ SQL Server (xem Sql/NapTuSql.cs).
        private DuLieuMau(bool rong) { }
        #endregion
        #region Property
        public static DuLieuMau Instance { get { if (instance == null) instance = CauHinh.DungSql ? TaiTuSql() : new DuLieuMau(); return instance; } }
        #endregion
        #region Method/Function
        // Created by TV2 - 05/12/2026: Khôi phục toàn bộ trạng thái demo.
        public static void DatLai() { instance = CauHinh.DungSql ? TaiTuSql() : new DuLieuMau(); }
        // Created by TV2 - 05/12/2026: Đọc dữ liệu TSV nhúng từ script 06.
        private static IEnumerable<string[]> Doc(string ten)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("QuanLyQuanTrang.DAL.Data." + ten + ".tsv"))
            {
                if (stream == null) throw new InvalidOperationException("Thiếu dữ liệu: " + ten);
                using (var reader = new StreamReader(stream))
                {
                    string line; while ((line = reader.ReadLine()) != null) if (line.Length > 0) yield return line.Split('\t');
                }
            }
        }
        // Created by TV2 - 05/12/2026: Quy đổi mốc ngày tương đối của script SQL.
        private static DateTime? Moc(string s) { return s.Length == 0 ? (DateTime?)null : NGAY_GOC.AddDays(Int32.Parse(s)); }
        // Created by TV2 - 05/12/2026: Sinh đúng danh mục, hồ sơ và chứng từ theo script 06.
        private void NapDuLieu()
        {
            string[] ten = {"Quần áo hè","Giày","Quần áo đông","Khăn mặt","Mũ","Dép"};
            string[] dvt = {"Bộ","Đôi","Bộ","Cái","Cái","Đôi"};
            string[][] co = {new[]{"KC01","KC02","KC03","KC04","KC_MD"},new[]{"KC05","KC06","KC07","KC08"},new[]{"KC01","KC02","KC03","KC04","KC_MD"},new[]{"KC00"},new[]{"KC09","KC10","KC11","KC12"},new[]{"KC05","KC06","KC07","KC08"}};
            for (int i=0;i<6;i++) QuanTrang.Add(new QuanTrang {Ma="QT"+(i+1).ToString("00"),Ten=ten[i],Dvt=dvt[i],Co=co[i]});
            string[] ho={"Nguyễn","Trần","Lê","Phạm","Hoàng","Vũ","Đỗ","Bùi"}, dem={"Văn","Minh","Đức","Quang","Thanh"}, tenQn={"An","Bình","Nam","Hải","Long","Huy"};
            for (int i=1;i<=175;i++) QuanNhan.Add(new QuanNhan { Ma="QN"+i.ToString("000000"),Ten=ho[i%8]+" "+dem[(i/8)%5]+" "+tenQn[(i/40)%6],DonVi=i<=35?"C01":i<=71?"C02":i<=109?"C03":i<=141?"K01":"V01",DoiTuong=i<=109?"DT01":((i<=141?(i-109):(i-141))%2==0?"DT02":"DT03"),SoDo=new[]{86+i%17,70+i%16,90+i%15,40+i%7,55+i%9,94+i%13,61+i%10}});
            foreach (var a in Doc("Dot")) Dot.Add(new Dot {Ma=a[0],Ten=a[1],Kho=a[2],Ncc=a[3],Hen=Moc(a[4]).Value,Han=Moc(a[5]).Value,Chot=Moc(a[6]),GuiMay=Moc(a[7]),BaoXong=a.Length>10?Moc(a[10]):null,TrangThai=a[8],LyDo=a[8]==TU_CHOI?"Cần điều chỉnh phạm vi và lịch cấp phát.":a[8]==DA_DONG?(a[9].Length==0?"Đủ báo cáo, không phát sinh nhu cầu.":"Hoàn thành cấp phát theo chứng từ."):""});
            foreach (var a in Doc("DotDonVi")) TimDot(a[0]).DonVi.Add(a[1]);
            foreach (var a in Doc("DotQuanTrang")) TimDot(a[0]).QuanTrang.Add(a[1]);
            int id=1; foreach (var a in Doc("BaoCao")) BaoCao.Add(new BaoCao {Ma=id++,Dot=a[0],DonVi=a[1],TrangThai=a[2],NgayGui=Moc(a[3]),LyDo=a[4]});
            foreach (var a in Doc("NhuCau")) NhuCau.Add(new NhuCau {Dot=a[0],Qn=a[1],Qt=a[2],Sl=Int32.Parse(a[3])});
            foreach (var a in Doc("PhieuNhap")) PhieuNhap.Add(new PhieuNhap {Ma=a[0],Dot=a[1],Kho=a[2],Ncc=a[3],TrangThai=a[4],Lap=Moc(a[5]).Value,Duyet=Moc(a[6]),Nhap=Moc(a[7]),LyDo=a[8]});
            foreach (var a in Doc("ChiTietNhap")) PhieuNhap.Single(p=>p.Ma==a[0]).Dong.Add(new DongNhap {Qt=a[1],Co=a[2],Sl=Int32.Parse(a[3])});
            foreach (var a in Doc("Dot").Where(a=>a[9].Length>0))
            {
                var d=TimDot(a[0]); var p=new PhieuXuat {Ma="PX"+a[0].Substring(3),Dot=d.Ma,Kho=d.Kho,TrangThai=a[9],Lap=d.Loai=="May đo"?(d.Hen<NGAY_GOC?d.Hen.AddDays(-4):NGAY_GOC.AddDays(-2)):d.Chot.Value,LyDo=a[9]==TU_CHOI?"Cần đối chiếu chứng từ với danh sách nguồn đã chốt.":"",Duyet=a[9]==CHO_DUYET?(DateTime?)null:a[9]==DA_XUAT?d.Hen.AddDays(-1):NGAY_GOC.AddDays(-1),Xuat=a[9]==DA_XUAT?(DateTime?)d.Hen:null};
                p.Dong=PhanBoTuNguon(d); if(p.Xuat.HasValue) foreach(var x in p.Dong) { x.Co=CoDuKien(d,x.Qn,x.Qt); x.HetHanDaCap=p.Xuat.Value.AddMonths(NienHan(x.Qn,x.Qt)); } PhieuXuat.Add(p);
            }
            if (QuanNhan.Count!=175 || Dot.Count!=15 || NhuCau.Count!=860 || PhieuNhap.Count!=9 || PhieuXuat.Count!=9 || LichSu().Count()!=227) throw new InvalidOperationException("Dữ liệu mẫu không khớp script 06.");
        }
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
        // Created by TV2 - 05/12/2026: Kiểm tra trạng thái báo cáo được tính.
        
        // Created by TV2 - 05/12/2026: Chọn tập nhu cầu hợp lệ của đợt.
        public IEnumerable<NhuCau> Nguon(Dot d) { return NhuCau.Where(n=>n.Dot==d.Ma && HopLe(TimBc(d.Ma,TimQn(n.Qn).DonVi))); }
        // Chi tiết báo cáo được chọn, kể cả đang lập hoặc bị trả lại; không dùng để chốt.
        public IEnumerable<NhuCau> ChiTietBaoCao(Dot d, BaoCao b)
        {
            if (d==null || b==null || b.Dot!=d.Ma || !d.DonVi.Contains(b.DonVi))
                return Enumerable.Empty<NhuCau>();
            return NhuCau.Where(n=>n.Dot==d.Ma && TimQn(n.Qn).DonVi==b.DonVi);
        }
        // Created by TV2 - 05/12/2026: Tạo phân bổ; chưa chốt kích cỡ thực xuất.
        public List<PhanBo> PhanBoTuNguon(Dot d) { return Nguon(d).Select(n=>new PhanBo {Qn=n.Qn,Qt=n.Qt,Sl=n.Sl,DonVi=TimQn(n.Qn).DonVi,BaoCao=TimBc(d.Ma,TimQn(n.Qn).DonVi).Ma}).ToList(); }
        // Created by TV2 - 05/12/2026: Xác định kích cỡ dự kiến theo đúng công thức dữ liệu mẫu.
        public string CoDuKien(Dot d,string qn,string qt)
        {
            if (d.Loai=="May đo") return "KC_MD";
            int i=Int32.Parse(qn.Substring(2));
            if(qt=="QT01"||qt=="QT03") return "KC"+(i%4+1).ToString("00");
            if(qt=="QT02"||qt=="QT06") return "KC"+((i/2)%4+5).ToString("00");
            if(qt=="QT05") return "KC"+((i/3)%4+9).ToString("00");
            return "KC00";
        }
        // Created by TV2 - 05/12/2026: Định mức giả lập theo đối tượng, kể cả tiêu chuẩn khăn mặt cũ.
        public int DinhMuc(string qn,string qt,DateTime ngay) { var tc=HieuLuc(qt,TimQn(qn).DoiTuong,ngay); if(tc!=null) return tc.SoLuong; return qt=="QT04"?(TimQn(qn).DoiTuong=="DT01" && ngay<NGAY_GOC.AddDays(-30)?1:2):qt=="QT01" && TimQn(qn).DoiTuong!="DT02"?2:1; }
        // Created by TV2 - 05/12/2026: Niên hạn mẫu.
        public int NienHan(string qn,string qt) { var tc=HieuLuc(qt,TimQn(qn).DoiTuong,Ngay); if(tc!=null) return tc.NienHan; return qt=="QT03" || qt=="QT02" && TimQn(qn).DoiTuong=="DT02"?24:12; }
        // Created by TV2 - 05/12/2026: Lịch sử chỉ lấy phiếu đã xuất, bảo toàn kích cỡ và đơn vị.
        public IEnumerable<LichSu> LichSu() { return PhieuXuat.Where(p=>p.TrangThai==DA_XUAT && p.Xuat.HasValue).SelectMany(p=>p.Dong.Select(x=>new LichSu{Phieu=p,Dong=x,Nhan=p.Xuat.Value,HetHan=x.HetHanDaCap ?? p.Xuat.Value.AddMonths(NienHan(x.Qn,x.Qt))})); }
        // Created by TV2 - 05/12/2026: Quyền hưởng còn lại tại ngày kiểm tra.
        public int ConDuocCap(string qn,string qt,DateTime ngay) { return Math.Max(0,DinhMuc(qn,qt,ngay)-LichSu().Where(h=>h.Dong.Qn==qn && h.Dong.Qt==qt && h.Nhan<=ngay && h.HetHan>ngay).Sum(h=>h.Dong.Sl)); }
        // Created by TV2 - 05/12/2026: Tồn kho từ chứng từ đã hoàn thành, không tính phiếu chờ duyệt.
        public int Ton(string kho,string qt,string co) { if (TonSql != null) return TonTuBang(kho,qt,co); return PhieuNhap.Where(p=>p.Kho==kho && p.TrangThai==DA_NHAP).SelectMany(p=>p.Dong).Where(x=>x.Qt==qt && (co==null||x.Co==co)).Sum(x=>x.Sl)-PhieuXuat.Where(p=>p.Kho==kho && p.TrangThai==DA_XUAT).SelectMany(p=>p.Dong).Where(x=>x.Qt==qt && (co==null||x.Co==co)).Sum(x=>x.Sl); }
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
                if(!d.DonVi.Contains(TimQn(x.Qn).DonVi)||!d.QuanTrang.Contains(x.Qt)||x.Sl<=0) return "Nguồn báo cáo sai phạm vi: "+x.Qn;
                if(x.Sl>ConDuocCap(x.Qn,x.Qt,Ngay)) return "Vượt quyền hưởng: "+x.Qn+" / "+x.Qt;
                if(Dot.Any(o=>o.Ma!=d.Ma && o.Chot.HasValue && o.TrangThai!=DA_DONG && (TimPx(o.Ma)==null||TimPx(o.Ma).TrangThai!=DA_XUAT) && Nguon(o).Any(n=>n.Qn==x.Qn&&n.Qt==x.Qt))) return "Trùng nhu cầu đã chốt: "+x.Qn+" / "+x.Qt;
                if(d.Loai=="May đo" && (!TimQt(x.Qt).Co.Contains("KC_MD")||TimQn(x.Qn).SoDo.Any(v=>v<=0))) return "Thiếu thông tin may đo: "+x.Qn;
            }
            return "";
        }
        // Created by TV2 - 05/12/2026: Chốt nguồn may đo, giữ ngày gửi riêng.
        public void ChotMay(Dot d) { string loi=KiemTraChot(d); if(d.Loai!="May đo"||loi!="") throw new InvalidOperationException(loi!=""?loi:"Không phải đợt may đo."); d.Chot=Ngay; d.TrangThai=DANG_MAY; }
        // Created by TV2 - 05/12/2026: Xác nhận gửi danh sách bên ngoài phần mềm.
        public void GuiMay(Dot d) { if(d.TrangThai!=DANG_MAY||!d.Chot.HasValue||d.GuiMay.HasValue) throw new InvalidOperationException("Không thể xác nhận gửi."); d.GuiMay=Ngay; }
        // Trợ lý ghi ngày NCC báo may xong (tương ứng sp_Dot_GhiBaoMayXong). Mốc này mở quyền lập phiếu nhập và phiếu xuất may đo.
        public string KiemTraBaoMayXong(Dot d)
        {
            if(d==null) return "Chưa chọn đợt.";
            if(d.Loai!="May đo") return "Chỉ đợt may đo mới có bước báo may xong.";
            if(d.BaoXong.HasValue) return "Đợt đã ghi ngày báo may xong: "+d.BaoXong.Value.ToString("dd/MM/yyyy")+".";
            if(d.TrangThai!=DANG_MAY||!d.Chot.HasValue||!d.GuiMay.HasValue) return "Đợt phải đang may và đã gửi danh sách cho NCC.";
            if(Ngay<d.GuiMay.Value) return "Ngày báo may xong không được trước ngày gửi danh sách.";
            return "";
        }
        public void BaoMayXong(Dot d) { string loi=KiemTraBaoMayXong(d); if(loi!="") throw new InvalidOperationException(loi); d.BaoXong=Ngay; }
        // Trả báo cáo trước khi chốt, kể cả sau hạn. Không cho gửi lại quá hạn.
        public bool CoTheTraLai(Dot d, BaoCao b)
        {
            return d!=null && b!=null && b.Dot==d.Ma && d.DonVi.Contains(b.DonVi)
                && d.TrangThai==DANG_MO && !d.Chot.HasValue && TimPx(d.Ma)==null && b.TrangThai==DA_GUI;
        }
        public void TraLai(Dot d,BaoCao b,string lyDo)
        {
            if (!CoTheTraLai(d,b) || String.IsNullOrWhiteSpace(lyDo) || lyDo.Trim().Length>500)
                throw new InvalidOperationException("Không đủ điều kiện trả báo cáo hoặc lý do không hợp lệ.");
            b.TrangThai=DANG_LAP; b.NgayGui=null; b.LyDo=lyDo.Trim();
        }
        // Created by TV2 - 05/12/2026: Mô phỏng cán bộ V01 gửi báo cáo, tách khỏi quyền trợ lý.
        public bool CoTheGuiMau(Dot d,BaoCao b)
        {
            return d!=null&&b!=null&&b.Dot==d.Ma&&d.DonVi.Contains(b.DonVi)&&d.TrangThai==DANG_MO&&!d.Chot.HasValue&&Ngay<=d.Han&&b.TrangThai==DANG_LAP;
        }
        // Nút DEMO mô phỏng đơn vị đã rà soát và gửi lại; không cho trợ lý sửa số lượng.
        public void GuiMau(Dot d,BaoCao b)
        {
            if(!CoTheGuiMau(d,b)) throw new InvalidOperationException("Không thể gửi báo cáo mẫu.");
            foreach(var x in ChiTietBaoCao(d,b))
            {
                if(!d.QuanTrang.Contains(x.Qt)||x.Sl<=0||x.Sl>ConDuocCap(x.Qn,x.Qt,Ngay))
                    throw new InvalidOperationException("Báo cáo còn sai, cần cán bộ đơn vị sửa: "+x.Qn+" / "+x.Qt);
                if(d.Loai=="May đo"&&(!TimQt(x.Qt).Co.Contains("KC_MD")||TimQn(x.Qn).SoDo.Any(v=>v<=0)))
                    throw new InvalidOperationException("Báo cáo còn thiếu số đo: "+x.Qn);
            }
            b.TrangThai=DA_GUI;b.NgayGui=Ngay;b.LyDo="";
        }
        public void GuiMauV01() { var d=TimDot("DCP003");GuiMau(d,TimBc(d.Ma,"V01")); }
        // Created by TV2 - 05/12/2026: Điều kiện tạo chứng từ may đo.
        public bool MaySanSang(Dot d) { return d!=null && d.Loai=="May đo" && (d.TrangThai==DANG_MAY||d.TrangThai==DA_LAP_PHIEU) && d.Chot.HasValue && d.GuiMay.HasValue && d.BaoXong.HasValue && Ngay>=d.BaoXong.Value && Nguon(d).Any(); }
        // Điều kiện lập phiếu xuất dùng chung cho Form 02, 04 và bước lưu.
        public string KiemTraLapXuat(Dot d)
        {
            if (d==null) return "Chưa chọn đợt.";
            if (TimPx(d.Ma)!=null) return "Đợt đã có phiếu xuất.";
            if (d.Loai=="Định kỳ") return KiemTraChot(d);
            if(d.TrangThai==DANG_MAY && d.Chot.HasValue && d.GuiMay.HasValue && !d.BaoXong.HasValue) return "NCC chưa báo may xong: cần ghi ngày báo may xong trước khi lập phiếu.";
            if(d.BaoXong.HasValue && Ngay<d.BaoXong.Value) return "Ngày lập phiếu không được trước ngày báo may xong.";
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
        // Created by TV2 - 05/12/2026: Lập phiếu xuất trong bộ nhớ, không thay đổi tồn kho.
        public void LapXuat(Dot d,string ma,bool xacNhanMayXong=false)
        {
            if(d==null||String.IsNullOrWhiteSpace(ma)||ma.Length>15||PhieuXuat.Any(p=>p.Ma.Equals(ma,StringComparison.OrdinalIgnoreCase))||TimPx(d.Ma)!=null) throw new InvalidOperationException("Mã phiếu không hợp lệ hoặc đợt đã có phiếu.");
            string loi=KiemTraLapXuat(d);
            if(loi!="") throw new InvalidOperationException(loi);
            var pb=PhanBoTuNguon(d); if(pb.Count==0) throw new InvalidOperationException("Không có dòng phân bổ.");
            PhieuXuat.Add(new PhieuXuat{Ma=ma,Dot=d.Ma,Kho=d.Kho,TrangThai=CHO_DUYET,Lap=Ngay,Dong=pb,NguoiLap=PhienLamViec.Ma});
            foreach(var b in BaoCao.Where(b=>b.Dot==d.Ma&&b.TrangThai==DA_GUI)) b.TrangThai=DA_GOP;
            if(!d.Chot.HasValue)d.Chot=Ngay;d.TrangThai=DA_LAP_PHIEU;
        }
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
        public void DongDot(Dot d)
        {
            if(!CoTheDongDot(d)) throw new InvalidOperationException("Đợt chưa đủ điều kiện đóng.");
            if(d.TrangThai==DANG_MO) { d.Chot=Ngay; d.LyDo="Không phát sinh nhu cầu hợp lệ."; }
            else d.LyDo="Hoàn thành cấp phát theo chứng từ.";
            d.TrangThai=DA_DONG;
        }
        #endregion
    }
}
