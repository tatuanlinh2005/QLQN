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
    // Mục đích: Lập phiếu xuất gộp và phân bổ quân nhân. Người lập: TV2.
    public partial class frmLapPhieuXuat : Form
    {
        #region Declaration
        private readonly TV2BLL Db = new TV2BLL();
        private bool busy;
        private int mode;
        private PhieuXuat current;
        private Dot dot;
        #endregion
        #region Constructor
        // Created by TV2 - 05/12/2026: Khởi tạo Form.
        public frmLapPhieuXuat()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvPhieuXuat, pnlTrangPhieuXuat, btnDauPhieuXuat, btnTruocPhieuXuat, btnSauPhieuXuat, btnCuoiPhieuXuat, cboSoDongPhieuXuat, lblTrangPhieuXuat, () => ChonPhieuEventHandler(dgvPhieuXuat, EventArgs.Empty));
                    GanPhanTrang(dgvChiTietPhieuXuat, pnlTrangChiTietPhieuXuat, btnDauChiTietPhieuXuat, btnTruocChiTietPhieuXuat, btnSauChiTietPhieuXuat, btnCuoiChiTietPhieuXuat, cboSoDongChiTietPhieuXuat, lblTrangChiTietPhieuXuat);
                    GanPhanTrang(dgvPhanBoDonVi, pnlTrangPhanBoDonVi, btnDauPhanBoDonVi, btnTruocPhanBoDonVi, btnSauPhanBoDonVi, btnCuoiPhanBoDonVi, cboSoDongPhanBoDonVi, lblTrangPhanBoDonVi);
                    GanPhanTrang(dgvPhanBoQuanNhan, pnlTrangPhanBoQuanNhan, btnDauPhanBoQuanNhan, btnTruocPhanBoQuanNhan, btnSauPhanBoQuanNhan, btnCuoiPhanBoQuanNhan, cboSoDongPhanBoQuanNhan, lblTrangPhanBoQuanNhan);
                    GanPhanTrang(dgvDoiChieuTonKho, pnlTrangDoiChieuTonKho, btnDauDoiChieuTonKho, btnTruocDoiChieuTonKho, btnSauDoiChieuTonKho, btnCuoiDoiChieuTonKho, cboSoDongDoiChieuTonKho, lblTrangDoiChieuTonKho);
                    busy=true;Nap(cboLocLoaiDot,new[]{"Định kỳ","May đo"},true);Nap(cboLocTrangThai,new[]{CHO_DUYET,DA_DUYET,DA_XUAT,TU_CHOI},true);txtMaPhieuXuat.MaxLength=15;busy=false;TaiDanhSach("PX004"); } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV2 - 05/12/2026: Lọc và tải phiếu đã lập.
        private void TaiDanhSach(string ma=null)
        {
            busy=true;Bang(dgvPhieuXuat,Db.PhieuXuat.Where(p=>Tim(p.Ma+" "+p.Dot,txtTimKiem.Text)&&(Ma(cboLocLoaiDot)==""||Db.TimDot(p.Dot).Loai==Ma(cboLocLoaiDot))&&(Ma(cboLocTrangThai)==""||p.TrangThai==Ma(cboLocTrangThai))).OrderBy(p=>p.Ma).Select(p=>new object[]{p.Ma,p.Dot,Db.TimDot(p.Dot).Ten,Db.TimDot(p.Dot).Loai,p.Kho,Ngay(p.Lap),p.TrangThai}),ma);busy=false;HienThi(Db.PhieuXuat.FirstOrDefault(p=>p.Ma==O(dgvPhieuXuat)));
        }
        // Created by TV2 - 05/12/2026: Hiển thị phiếu, đọc phân bổ đã lưu.
        private void HienThi(PhieuXuat p)
        {
            busy=true;mode=0;current=p;dot=p==null?null:Db.TimDot(p.Dot);txtMaPhieuXuat.Text=p==null?"":p.Ma;Nap(cboDotCapPhat,dot==null?Enumerable.Empty<KeyValuePair<string,string>>():new[]{new KeyValuePair<string,string>(dot.Ma,dot.Ma+" – "+dot.Ten)});txtKho.Text=p==null?"":p.Kho;txtLoaiDot.Text=dot==null?"":dot.Loai;lblTrangThaiPhieu.Text=p==null?"Chưa chọn phiếu":p.TrangThai+" | Lập: "+Ngay(p.Lap)+" | Duyệt: "+Ngay(p.Duyet)+" | Xuất: "+Ngay(p.Xuat)+(String.IsNullOrEmpty(p.LyDo)?"":" | "+p.LyDo);chkCanCu.Checked=false;busy=false;TaiChiTiet(p==null?new List<PhanBo>():p.Dong);CheDo();
        }
        // Created by TV2 - 05/12/2026: Mở màn lập phiếu, nhận đợt từ Form tổng hợp.
        public void BatDau(string ma=null)
        {
            var a=Db.Dot.Where(d=>Db.KiemTraLapXuat(d)=="").ToList();
            if(ma!=null&&!a.Any(d=>d.Ma==ma)){Bao(Db.KiemTraLapXuat(Db.TimDot(ma)));return;}
            if(a.Count==0){Bao("Không còn đợt đủ điều kiện lập phiếu. Kiểm tra báo cáo ở Form Tổng hợp nhu cầu.");return;}
            busy=true;mode=1;current=null;Nap(cboDotCapPhat,a.Select(d=>new KeyValuePair<string,string>(d.Ma,d.Ma+" – "+d.Ten)),false,ma);busy=false;XemTruoc();CheDo();
        }
        // Created by TV2 - 05/12/2026: Xem trước nhu cầu; chưa khóa và chưa tạo chứng từ.
        private void XemTruoc()
        {
            dot=Db.TimDot(Ma(cboDotCapPhat));if(dot==null)return;int i=1;string ma="PX"+dot.Ma.Substring(Math.Min(3,dot.Ma.Length));while(ma.Length>15||Db.PhieuXuat.Any(p=>p.Ma.Equals(ma,StringComparison.OrdinalIgnoreCase)))ma="PX"+(i++).ToString("000");txtMaPhieuXuat.Text=ma;txtKho.Text=dot.Kho;txtLoaiDot.Text=dot.Loai;lblTrangThaiPhieu.Text="Xem trước • Đã gửi "+Db.SoDaGui(dot)+"/"+dot.DonVi.Count+" báo cáo • Hạn "+Ngay(dot.Han);chkCanCu.Checked=false;TaiChiTiet(Db.PhanBoTuNguon(dot));
            string loi=Db.KiemTraLapXuat(dot);lblThongBao.Text=loi==""?"Đủ điều kiện nguồn; tồn kho thiếu không chặn lập phiếu.":loi;
        }
        // Created by TV2 - 05/12/2026: Tổng hợp từ đúng một tập phân bổ, không sửa trực tiếp.
        private void TaiChiTiet(List<PhanBo> a)
        {
            Bang(dgvChiTietPhieuXuat,a.GroupBy(x=>x.Qt).Select(g=>new object[]{g.Key,Db.TimQt(g.Key).Ten,Db.TimQt(g.Key).Dvt,g.Sum(x=>x.Sl)}));Bang(dgvPhanBoDonVi,a.GroupBy(x=>new{x.DonVi,x.Qt}).Select(g=>new object[]{g.Key.DonVi,g.Key.Qt,Db.TimQt(g.Key.Qt).Ten,Db.TimQt(g.Key.Qt).Dvt,g.Sum(x=>x.Sl)}));
            Bang(dgvPhanBoQuanNhan,a.Select(x=>new object[]{x.Qn,Db.TimQn(x.Qn).Ten,x.DonVi,x.BaoCao,Db.TimQt(x.Qt).Ten,Db.Co[x.Co??Db.CoDuKien(dot,x.Qn,x.Qt)]+(x.Co==null?" (DK)":""),x.Sl}));
            var pn=dot==null?null:Db.TimPn(dot.Ma);
            bool actual=current!=null&&current.TrangThai==DA_XUAT;
            bool may=dot!=null&&dot.Loai=="May đo";
            // Các cột phụ chỉ xuất hiện với hàng may đo, giữ nguyên cột tồn thường.
            colDoiChieuTonKho6.Visible=colDoiChieuTonKho7.Visible=colDoiChieuTonKho8.Visible=colDoiChieuTonKho10.Visible=may;
            colDoiChieuTonKho5.HeaderText=may?"Tồn chung KC_MD":"Tồn kho";
            colDoiChieuTonKho9.HeaderText=may?"Thiếu đúng đợt":"Thiếu";
            Bang(dgvDoiChieuTonKho,dot==null||actual?Enumerable.Empty<object[]>():a.GroupBy(x=>new{x.Qt,Co=Db.CoDuKien(dot,x.Qn,x.Qt)}).Select(g=>
            {
                int n=g.Sum(x=>x.Sl),t=Db.Ton(dot.Kho,g.Key.Qt,g.Key.Co);
                if(!may) return new object[]{g.Key.Qt,Db.TimQt(g.Key.Qt).Ten,Db.Co[g.Key.Co],n,t,null,null,null,Math.Max(0,n-t),null};
                int nhap=Db.DaNhapMay(dot,g.Key.Qt),xuat=Db.DaXuatMay(dot,g.Key.Qt),con=Db.ConHangMay(dot,g.Key.Qt);
                int thieu=Math.Max(0,n-Math.Max(0,con));
                string danhGia=Db.CoTheXuatMay(dot,g.Key.Qt)>=n?"Đủ nguồn":"Chưa đủ nguồn";
                return new object[]{g.Key.Qt,Db.TimQt(g.Key.Qt).Ten,Db.Co[g.Key.Co],n,t,nhap,xuat,con,thieu,danhGia};
            }));
            lblNguonNhap.Text=actual?"Phiếu đã xuất; không đối chiếu tồn hiện tại.":dot==null?"":may?(pn==null?"Chưa lập PN":pn.Ma+" • "+pn.TrangThai)+" | Kiểm tra nguồn đúng đợt và tồn chung trước khi xuất.":"Tồn kho dự kiến theo cỡ. Thiếu hàng không làm giảm số lượng trên phiếu.";
            lblThongBao.Text=a.Count+" dòng phân bổ • "+a.Select(x=>x.Qn).Distinct().Count()+" quân nhân • Không thay đổi tồn khi lập.";
        }
        // Created by TV2 - 05/12/2026: Trạng thái giao diện.
        private void CheDo(){bool edit=mode!=0;txtMaPhieuXuat.ReadOnly=mode!=1;cboDotCapPhat.Enabled=mode==1;btnThem.Enabled=!edit;btnSua.Enabled=!edit&&current!=null&&current.TrangThai==TU_CHOI;btnHuy.Enabled=chkCanCu.Enabled=edit;btnLuu.Enabled=mode==1?Db.KiemTraLapXuat(dot)=="":mode==2&&current!=null&&current.TrangThai==TU_CHOI&&dot!=null&&dot.TrangThai==DA_LAP_PHIEU;chkCanCu.Text=dot!=null&&dot.Loai=="May đo"?"Đã nhận thông báo may xong và kiểm tra nguồn đã chốt":"Đã kiểm tra báo cáo và nguồn nhu cầu";dgvPhieuXuat.Enabled=txtTimKiem.Enabled=cboLocLoaiDot.Enabled=cboLocTrangThai.Enabled=btnTaiLai.Enabled=!edit;}
        // Created by TV2 - 05/12/2026: Tạo phiếu hoặc trình lại cùng mã từ nguồn đã khóa.
        private void Luu()
        {
            if(mode==0)return;if(!chkCanCu.Checked)throw new InvalidOperationException("Cần xác nhận căn cứ lập phiếu.");string ma=txtMaPhieuXuat.Text.Trim();
            if(mode==1)Db.LapXuat(dot,ma,chkCanCu.Checked);else{if(current==null||current.TrangThai!=TU_CHOI||dot.TrangThai!=DA_LAP_PHIEU)throw new InvalidOperationException("Phiếu không đủ điều kiện trình lại.");var pb=Db.PhanBoTuNguon(dot);if(pb.Count==0||Db.BaoCao.Any(b=>b.Dot==dot.Ma&&b.TrangThai==DA_GUI))throw new InvalidOperationException("Nguồn đã khóa không hợp lệ.");current.Dong=pb;current.TrangThai=CHO_DUYET;current.Duyet=null;current.Xuat=null;current.LyDo="";current.Lap=Db.Ngay;}
            busy=true;txtTimKiem.Clear();Chon(cboLocLoaiDot,"");Chon(cboLocTrangThai,"");busy=false;TaiDanhSach(ma);Bao("Đã trình duyệt phiếu "+ma+"; chưa thay đổi tồn kho.");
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
            try { TaiDanhSach(current==null?null:current.Ma); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChonPhieuEventHandler.
        private void ChonPhieuEventHandler(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvPhieuXuat)) return;
            try { if(!busy&&mode==0)HienThi(Db.PhieuXuat.FirstOrDefault(p=>p.Ma==O(dgvPhieuXuat))); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChonDotEventHandler.
        private void ChonDotEventHandler(object sender, EventArgs e)
        {
            try { if(!busy&&mode==1){XemTruoc();CheDo();} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ThemEventHandler.
        private void ThemEventHandler(object sender, EventArgs e)
        {
            try { BatDau(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện SuaEventHandler.
        private void SuaEventHandler(object sender, EventArgs e)
        {
            try { if(current!=null&&current.TrangThai==TU_CHOI){mode=2;chkCanCu.Checked=false;CheDo();} }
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
            try { TaiDanhSach(O(dgvPhieuXuat)); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
