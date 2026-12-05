using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanTrang.DTO;
using QuanLyQuanTrang.BLL;
using static QuanLyQuanTrang.DTO.Hang;
using static QuanLyQuanTrang.GUI.TienIch;

namespace QuanLyQuanTrang.GUI
{
    // Mục đích: Lập phiếu nhập thường và may đo. Người lập: TV2.
    public partial class frmLapPhieuNhap : Form
    {
        #region Declaration
        private readonly TV2BLL Db = new TV2BLL();
        private bool busy;
        private int mode;
        private PhieuNhap current;
        private List<DongNhap> draft = new List<DongNhap>();
        #endregion
        #region Constructor
        // Created by TV2 - 05/12/2026: Khởi tạo Form.
        public frmLapPhieuNhap()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    Db.LamMoiDuLieuDot();
                    GanPhanTrang(dgvPhieuNhap, pnlTrangPhieuNhap, btnDauPhieuNhap, btnTruocPhieuNhap, btnSauPhieuNhap, btnCuoiPhieuNhap, cboSoDongPhieuNhap, lblTrangPhieuNhap, () => ChonPhieuEventHandler(dgvPhieuNhap, EventArgs.Empty));
                    GanPhanTrang(dgvChiTietPhieuNhap, pnlTrangChiTietPhieuNhap, btnDauChiTietPhieuNhap, btnTruocChiTietPhieuNhap, btnSauChiTietPhieuNhap, btnCuoiChiTietPhieuNhap, cboSoDongChiTietPhieuNhap, lblTrangChiTietPhieuNhap, () => ChonDongEventHandler(dgvChiTietPhieuNhap, EventArgs.Empty));
                    KhoiTao(); } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV2 - 05/12/2026: Nạp danh mục và bộ lọc.
        private void KhoiTao()
        {
            busy=true;Nap(cboLocLoaiNhap,new[]{"Thường","May đo"},true);Nap(cboLocTrangThai,new[]{CHO_DUYET,DA_DUYET,DA_NHAP,TU_CHOI},true);Nap(cboLoaiNhap,new[]{"Thường","May đo"});Nap(cboKho,Db.Kho);Nap(cboNhaCungCap,Db.Ncc);Nap(cboQuanTrang,Db.QuanTrang.Where(q=>q.HoatDong).Select(q=>new KeyValuePair<string,string>(q.Ma,q.Ma+" – "+q.Ten)));txtMaPhieuNhap.MaxLength=15;cboKho.SelectedIndexChanged+=(sender,e)=>{if(!busy&&mode!=0)chkCanCu.Checked=false;};cboNhaCungCap.SelectedIndexChanged+=(sender,e)=>{if(!busy&&mode!=0)chkCanCu.Checked=false;};NapCo();busy=false;TaiDanhSach();
        }
        // Created by TV2 - 05/12/2026: Tra cứu phiếu nhập.
        private void TaiDanhSach(string ma=null)
        {
            busy=true;Bang(dgvPhieuNhap,Db.PhieuNhap.Where(p=>Tim(p.Ma+" "+p.Dot+" "+p.Ncc,txtTimKiem.Text)&&(Ma(cboLocLoaiNhap)==""||p.Loai==Ma(cboLocLoaiNhap))&&(Ma(cboLocTrangThai)==""||p.TrangThai==Ma(cboLocTrangThai))).OrderBy(p=>p.Ma).Select(p=>new object[]{p.Ma,p.Loai,p.Kho,p.Ncc,p.Dot==""?"—":p.Dot,Ngay(p.Lap),p.TrangThai}),ma);busy=false;HienThi(Db.PhieuNhap.FirstOrDefault(p=>p.Ma==O(dgvPhieuNhap)));
        }
        // Created by TV2 - 05/12/2026: Nạp đợt may đo hợp lệ hoặc đợt gắn với phiếu đang xem.
        private void NapDot(string ma,bool newMode)
        {
            var a=newMode?Db.Dot.Where(d=>Db.MaySanSang(d)&&Db.TimPn(d.Ma)==null):Db.Dot.Where(d=>d.Ma==ma);Nap(cboDotCapPhat,a.Select(d=>new KeyValuePair<string,string>(d.Ma,d.Ma+" – "+d.Ten)),true,ma??"");
        }
        // Created by TV2 - 05/12/2026: Nạp kích cỡ thường theo mặt hàng.
        private void NapCo()
        {
            var q=Db.QuanTrang.FirstOrDefault(x=>x.Ma==Ma(cboQuanTrang));Nap(cboKichCo,q==null?Enumerable.Empty<KeyValuePair<string,string>>():q.Co.Where(c=>c!="KC_MD").Select(c=>new KeyValuePair<string,string>(c,Db.Co[c])));
        }
        // Created by TV2 - 05/12/2026: Hiển thị phiếu đã lưu hoặc màn hình trống.
        private void HienThi(PhieuNhap p)
        {
            busy=true;current=p;mode=0;txtMaPhieuNhap.Text=p==null?"":p.Ma;Chon(cboLoaiNhap,p==null?"Thường":p.Loai);NapDot(p==null?"":p.Dot,false);if(p==null){cboKho.SelectedIndex=-1;cboNhaCungCap.SelectedIndex=-1;}else{Chon(cboKho,p.Kho);Chon(cboNhaCungCap,p.Ncc); }draft=p==null?new List<DongNhap>():p.Dong.Select(x=>new DongNhap{Qt=x.Qt,Co=x.Co,Sl=x.Sl}).ToList();lblTrangThaiPhieu.Text=p==null?"Chưa chọn phiếu":p.TrangThai+"   |   Lập: "+p.NguoiLap+" - "+Ngay(p.Lap)+"   |   Duyệt: "+Ngay(p.Duyet)+"   |   Nhập: "+Ngay(p.Nhap);lblLyDoTuChoi.Text=p==null?"":p.LyDo;chkCanCu.Checked=false;busy=false;TaiDong();CheDo();
        }
        // Created by TV2 - 05/12/2026: Hiển thị các dòng chi tiết và số lượng theo mặt hàng.
        private void TaiDong()
        {busy=true;Bang(dgvChiTietPhieuNhap,draft.Select(x=>new object[]{x.Qt,Db.TimQt(x.Qt).Ten,x.Co,Db.Co[x.Co],Db.TimQt(x.Qt).Dvt,x.Sl}));busy=false;lblThongBao.Text=draft.Count+" dòng • "+String.Join("; ",draft.GroupBy(x=>Db.TimQt(x.Qt).Dvt).Select(g=>g.Sum(x=>(long)x.Sl)+" "+g.Key))+"  |  Tồn chỉ thay đổi khi Thủ kho xác nhận.";}
        // Created by TV2 - 05/12/2026: Điều khiển trạng thái nhập liệu.
        private void CheDo()
        {
            bool edit=mode!=0,thuong=Ma(cboLoaiNhap)=="Thường";txtMaPhieuNhap.ReadOnly=mode!=1;cboLoaiNhap.Enabled=mode==1;cboDotCapPhat.Enabled=mode==1&&!thuong;cboKho.Enabled=cboNhaCungCap.Enabled=edit&&thuong;cboQuanTrang.Enabled=cboKichCo.Enabled=updSoLuong.Enabled=btnThemChiTiet.Enabled=btnXoaChiTiet.Enabled=edit&&thuong;btnThem.Enabled=!edit;btnSua.Enabled=!edit&&current!=null&&current.TrangThai==TU_CHOI;btnLuu.Enabled=btnHuy.Enabled=chkCanCu.Enabled=edit;dgvPhieuNhap.Enabled=txtTimKiem.Enabled=cboLocLoaiNhap.Enabled=cboLocTrangThai.Enabled=btnTaiLai.Enabled=!edit;
        }
        // Created by TV2 - 05/12/2026: Lấy nguồn may tự động, không nhập tay số lượng.
        private void LayMay()
        {
            chkCanCu.Checked=false;var d=Db.TimDot(Ma(cboDotCapPhat));if(d==null){busy=true;cboKho.SelectedIndex=-1;cboNhaCungCap.SelectedIndex=-1;draft.Clear();busy=false;TaiDong();return;}busy=true;Chon(cboKho,d.Kho);Chon(cboNhaCungCap,d.Ncc);draft=Db.NhapMay(d);busy=false;TaiDong();
        }
        // Created by TV2 - 05/12/2026: Lưu phiếu qua BLL, không tác động tồn.
        private void Luu()
        {
            if(mode==0)return;string ma=txtMaPhieuNhap.Text.Trim(),loai=Ma(cboLoaiNhap),dot=loai=="May đo"?Ma(cboDotCapPhat):"",kho=Ma(cboKho),ncc=Ma(cboNhaCungCap);if(!chkCanCu.Checked||ma==""||ma.Length>15||kho==""||ncc=="")throw new InvalidOperationException("Thiếu thông tin hoặc chưa xác nhận căn cứ.");
            if(mode==1&&Db.PhieuNhap.Any(p=>p.Ma.Equals(ma,StringComparison.OrdinalIgnoreCase)))throw new InvalidOperationException("Mã phiếu đã tồn tại.");if(mode==2&&(current==null||current.TrangThai!=TU_CHOI))throw new InvalidOperationException("Chỉ trình lại phiếu bị từ chối.");
            if(loai=="May đo"){var d=Db.TimDot(dot);if(!Db.MaySanSang(d)||Db.PhieuNhap.Any(p=>p.Dot==dot&&(current==null||p.Ma!=current.Ma)))throw new InvalidOperationException("Đợt may chưa đủ điều kiện hoặc đã có phiếu nhập.");kho=d.Kho;ncc=d.Ncc;draft=Db.NhapMay(d);}else if(draft.Any(x=>x.Sl<=0||x.Co=="KC_MD"||!Db.TimQt(x.Qt).Co.Contains(x.Co)))throw new InvalidOperationException("Chi tiết nhập thường không hợp lệ.");
            if(draft.Count==0)throw new InvalidOperationException("Phiếu phải có chi tiết.");var pNew=new PhieuNhap{Ma=ma,NguoiLap=PhienLamViec.Ma};pNew.Dot=dot;pNew.Kho=kho;pNew.Ncc=ncc;pNew.TrangThai=CHO_DUYET;pNew.Lap=Db.Ngay;pNew.Duyet=null;pNew.Nhap=null;pNew.LyDo="";pNew.Dong=draft.Select(x=>new DongNhap{Qt=x.Qt,Co=x.Co,Sl=x.Sl}).ToList();Db.LuuPhieuNhap(pNew,mode==1);busy=true;txtTimKiem.Clear();Chon(cboLocLoaiNhap,"");Chon(cboLocTrangThai,"");busy=false;TaiDanhSach(ma);Bao("Đã trình duyệt phiếu "+ma+"; tồn kho chưa thay đổi.");
        }
        #endregion
        #region Event
        // Created by TV2 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if(!busy&&mode==0)TaiDanhSach(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện TaiLaiEventHandler.
        private void TaiLaiEventHandler(object sender, EventArgs e)
        {
            try { var ma=current==null?null:current.Ma; Db.LamMoiDuLieuDot(); busy=true; Nap(cboKho,Db.Kho);Nap(cboNhaCungCap,Db.Ncc);Nap(cboQuanTrang,Db.QuanTrang.Where(q=>q.HoatDong).Select(q=>new KeyValuePair<string,string>(q.Ma,q.Ma+" – "+q.Ten)));NapCo();busy=false;TaiDanhSach(ma); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChonPhieuEventHandler.
        private void ChonPhieuEventHandler(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvPhieuNhap)) return;
            try { if(!busy&&mode==0)HienThi(Db.PhieuNhap.FirstOrDefault(p=>p.Ma==O(dgvPhieuNhap))); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện LoaiNhapEventHandler.
        private void LoaiNhapEventHandler(object sender, EventArgs e)
        {
            try { if(!busy&&mode==1){busy=true;bool may=Ma(cboLoaiNhap)=="May đo";NapDot("",may);draft.Clear();chkCanCu.Checked=false;
                if(!may){cboKho.SelectedIndex=-1;cboNhaCungCap.SelectedIndex=-1;}busy=false;
                if(may)LayMay();else TaiDong();CheDo();} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChonDotEventHandler.
        private void ChonDotEventHandler(object sender, EventArgs e)
        {
            try { if(!busy&&mode==1&&Ma(cboLoaiNhap)=="May đo")LayMay(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện QuanTrangEventHandler.
        private void QuanTrangEventHandler(object sender, EventArgs e)
        {
            try { if(!busy){busy=true;NapCo();busy=false;} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ThemDongEventHandler.
        private void ThemDongEventHandler(object sender, EventArgs e)
        {
            try { if(mode==0||Ma(cboLoaiNhap)!="Thường")return;string qt=Ma(cboQuanTrang),co=Ma(cboKichCo);if(qt==""||co=="")throw new InvalidOperationException("Chọn mặt hàng và kích cỡ.");draft.RemoveAll(x=>x.Qt==qt&&x.Co==co);draft.Add(new DongNhap{Qt=qt,Co=co,Sl=(int)updSoLuong.Value});chkCanCu.Checked=false;TaiDong(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện XoaDongEventHandler.
        private void XoaDongEventHandler(object sender, EventArgs e)
        {
            try { if(mode!=0&&Ma(cboLoaiNhap)=="Thường"){draft.RemoveAll(x=>x.Qt==O(dgvChiTietPhieuNhap)&&x.Co==O(dgvChiTietPhieuNhap,2));chkCanCu.Checked=false;TaiDong();} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChonDongEventHandler.
        private void ChonDongEventHandler(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvChiTietPhieuNhap)) return;
            try { if(!busy&&mode!=0&&Ma(cboLoaiNhap)=="Thường"&&dgvChiTietPhieuNhap.CurrentRow!=null){busy=true;Chon(cboQuanTrang,O(dgvChiTietPhieuNhap));NapCo();Chon(cboKichCo,O(dgvChiTietPhieuNhap,2));updSoLuong.Value=Convert.ToDecimal(dgvChiTietPhieuNhap.CurrentRow.Cells[5].Value);busy=false;} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ThemEventHandler.
        private void ThemEventHandler(object sender, EventArgs e)
        {
            try { HienThi(null);mode=1;int i=1;while(Db.PhieuNhap.Any(p=>p.Ma=="PN"+i.ToString("000")))i++;txtMaPhieuNhap.Text="PN"+i.ToString("000");lblTrangThaiPhieu.Text="Lập mới • Chưa lưu";CheDo(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện SuaEventHandler.
        private void SuaEventHandler(object sender, EventArgs e)
        {
            try { if(current==null||current.TrangThai!=TU_CHOI)return;mode=2;if(current.Loai=="May đo")LayMay();CheDo(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện LuuEventHandler.
        private void LuuEventHandler(object sender, EventArgs e)
        {
            try { Luu(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện HuyEventHandler.
        private void HuyEventHandler(object sender, EventArgs e)
        {
            try { TaiDanhSach(O(dgvPhieuNhap)); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
