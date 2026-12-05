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
    // Mục đích: Theo dõi báo cáo, tổng hợp nhu cầu và may đo. Người lập: TV2.
    public partial class frmTongHopNhuCau : Form
    {
        #region Declaration
        private readonly TV2BLL Db = new TV2BLL();
        private Dot current;
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV2 - 05/12/2026: Khởi tạo Form.
        public frmTongHopNhuCau()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvTienDoBaoCao, pnlTrangTienDoBaoCao, btnDauTienDoBaoCao, btnTruocTienDoBaoCao, btnSauTienDoBaoCao, btnCuoiTienDoBaoCao, cboSoDongTienDoBaoCao, lblTrangTienDoBaoCao, () => ChonBaoCaoEventHandler(dgvTienDoBaoCao, EventArgs.Empty));
                    GanPhanTrang(dgvTongHopQuanTrang, pnlTrangTongHopQuanTrang, btnDauTongHopQuanTrang, btnTruocTongHopQuanTrang, btnSauTongHopQuanTrang, btnCuoiTongHopQuanTrang, cboSoDongTongHopQuanTrang, lblTrangTongHopQuanTrang);
                    GanPhanTrang(dgvTongHopDonVi, pnlTrangTongHopDonVi, btnDauTongHopDonVi, btnTruocTongHopDonVi, btnSauTongHopDonVi, btnCuoiTongHopDonVi, cboSoDongTongHopDonVi, lblTrangTongHopDonVi);
                    GanPhanTrang(dgvChiTietBaoCao, pnlTrangChiTietBaoCao, btnDauChiTietBaoCao, btnTruocChiTietBaoCao, btnSauChiTietBaoCao, btnCuoiChiTietBaoCao, cboSoDongChiTietBaoCao, lblTrangChiTietBaoCao);
                    GanPhanTrang(dgvDoiChieuTonKho, pnlTrangDoiChieuTonKho, btnDauDoiChieuTonKho, btnTruocDoiChieuTonKho, btnSauDoiChieuTonKho, btnCuoiDoiChieuTonKho, cboSoDongDoiChieuTonKho, lblTrangDoiChieuTonKho);
                    GanPhanTrang(dgvDanhSachMayDo, pnlTrangDanhSachMayDo, btnDauDanhSachMayDo, btnTruocDanhSachMayDo, btnSauDanhSachMayDo, btnCuoiDanhSachMayDo, cboSoDongDanhSachMayDo, lblTrangDanhSachMayDo);
                    TaiDot("DCP003"); } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV2 - 05/12/2026: Nạp các đợt đã mở hoặc đã thực hiện.
        private void TaiDot(string ma)
        {
            busy=true;Nap(cboDotCapPhat,Db.Dot.Where(d=>new[]{DANG_MO,DANG_MAY,DA_LAP_PHIEU,DA_DONG}.Contains(d.TrangThai)).Select(d=>new KeyValuePair<string,string>(d.Ma,d.Ma+" – "+d.Ten)),false,ma);busy=false;TaiDuLieu();
        }
        // Created by TV2 - 05/12/2026: Nhận mã đợt từ màn hình kế hoạch.
        public void ChonDot(string ma) { Chon(cboDotCapPhat,ma);TaiDuLieu(); }
        // Created by TV2 - 05/12/2026: Tính lại dữ liệu trực tiếp từ báo cáo hợp lệ.
        private void TaiDuLieu()
        {
            busy=true;current=Db.TimDot(Ma(cboDotCapPhat));if(current==null){busy=false;return;}var d=current;var src=Db.Nguon(d).ToList();var select=O(dgvTienDoBaoCao);
            lblThongTinDot.Text=d.Loai+"  |  "+d.TrangThai+"  |  "+d.Kho+(d.Ncc==""?"":"  |  "+d.Ncc);lblTienDo.Text="Đã gửi: "+Db.SoDaGui(d)+"/"+d.DonVi.Count+"   •   Hạn: "+Ngay(d.Han);prgTienDoBaoCao.Maximum=Math.Max(1,d.DonVi.Count);prgTienDoBaoCao.Value=Db.SoDaGui(d);
            Bang(dgvTienDoBaoCao,d.DonVi.Select(u=>{var b=Db.TimBc(d.Ma,u);return new object[]{u,b!=null&&b.NgayGui.HasValue?u.ToLowerInvariant():"—",b==null?"—":Ngay(b.NgayGui),Db.NhuCau.Count(n=>n.Dot==d.Ma&&Db.TimQn(n.Qn).DonVi==u),b==null?"Chưa lập":b.TrangThai};}),select);
            Bang(dgvTongHopQuanTrang,d.QuanTrang.Select(q=>{var n=src.Where(x=>x.Qt==q).Sum(x=>x.Sl);var st=src.Where(x=>x.Qt==q).GroupBy(x=>Db.CoDuKien(d,x.Qn,x.Qt)).Sum(g=>Math.Max(0,g.Sum(x=>x.Sl)-Db.Ton(d.Kho,q,g.Key)));var ton=Db.TimQt(q).Co.Where(c=>c!="KC_MD").Sum(c=>Db.Ton(d.Kho,q,c));return new object[]{Db.TimQt(q).Ten,Db.TimQt(q).Dvt,n,d.Loai=="May đo"?(object)"—":ton,d.Loai=="May đo"?(object)"—":st};}));
            Bang(dgvTongHopDonVi,src.GroupBy(n=>new{Dv=Db.TimQn(n.Qn).DonVi,n.Qt}).Select(g=>new object[]{g.Key.Dv,g.Key.Qt,Db.TimQt(g.Key.Qt).Ten,Db.TimQt(g.Key.Qt).Dvt,g.Sum(n=>n.Sl)}));
            Bang(dgvDoiChieuTonKho,d.Loai=="May đo"?Enumerable.Empty<object[]>():src.GroupBy(n=>new{n.Qt,Co=Db.CoDuKien(d,n.Qn,n.Qt)}).Select(g=>{int n=g.Sum(x=>x.Sl),t=Db.Ton(d.Kho,g.Key.Qt,g.Key.Co);return new object[]{g.Key.Qt,Db.TimQt(g.Key.Qt).Ten,Db.Co[g.Key.Co],n,t,Math.Max(0,n-t)};}));
            Bang(dgvDanhSachMayDo,d.Loai!="May đo"?Enumerable.Empty<object[]>():src.Select(n=>{var q=Db.TimQn(n.Qn);return new object[]{q.Ma,q.Ten,q.DonVi,n.Qt,q.SoDo[0],q.SoDo[1],q.SoDo[2],q.SoDo[3],q.SoDo[4],q.SoDo[5],q.SoDo[6],n.Sl};}));
            if(d.Loai=="May đo"){if(tabTongHopNhuCau.TabPages.Contains(tabKichCo))tabTongHopNhuCau.TabPages.Remove(tabKichCo);if(!tabTongHopNhuCau.TabPages.Contains(tabMayDo))tabTongHopNhuCau.TabPages.Add(tabMayDo);}else{if(tabTongHopNhuCau.TabPages.Contains(tabMayDo))tabTongHopNhuCau.TabPages.Remove(tabMayDo);if(!tabTongHopNhuCau.TabPages.Contains(tabKichCo))tabTongHopNhuCau.TabPages.Add(tabKichCo);}
            btnChotMayDo.Enabled=d.Loai=="May đo"&&Db.KiemTraChot(d)=="";btnXuatDanhSachMay.Enabled=d.Loai=="May đo"&&d.Chot.HasValue&&src.Count>0;btnXacNhanGuiNCC.Enabled=d.Loai=="May đo"&&d.TrangThai==DANG_MAY&&d.Chot.HasValue&&!d.GuiMay.HasValue&&src.Count>0;btnBaoMayXong.Enabled=Db.KiemTraBaoMayXong(d)=="";btnLapPhieuXuat.Enabled=Db.KiemTraLapXuat(d)=="";busy=false;TaiChiTiet();
        }
        // Created by TV2 - 05/12/2026: Chi tiết báo cáo đơn vị đang chọn.
        private void TaiChiTiet()
        {
            if(current==null)return;string dv=O(dgvTienDoBaoCao);var b=Db.TimBc(current.Ma,dv);var src=Db.ChiTietBaoCao(current,b);Bang(dgvChiTietBaoCao,src.Select(x=>new object[]{x.Qn,Db.TimQn(x.Qn).Ten,dv,Db.TimQt(x.Qt).Ten,Db.Co[Db.CoDuKien(current,x.Qn,x.Qt)],Db.DinhMuc(x.Qn,x.Qt,Db.Ngay),Db.ConDuocCap(x.Qn,x.Qt,Db.Ngay),x.Sl}));btnTraLaiBaoCao.Enabled=Db.CoTheTraLai(current,b);
            var demo=ChonBaoCaoDemo();
            btnGuiMau.Enabled=demo!=null;
            btnGuiMau.Text=demo==null?"Demo: gửi báo cáo":"Demo: "+demo.DonVi+" gửi";
            string loi=Db.KiemTraLapXuat(current);
            string thongBao=current.TrangThai==DANG_MO?Db.KiemTraChot(current):current.BaoXong.HasValue?"NCC báo may xong ngày "+Ngay(current.BaoXong):current.GuiMay.HasValue?"Đã gửi NCC ngày "+Ngay(current.GuiMay):"Nguồn đã khóa / chỉ tra cứu.";
            if(thongBao=="") thongBao="Đủ điều kiện chốt nhu cầu.";
            if(b==null) thongBao="Đơn vị chưa lập báo cáo. | "+thongBao;
            else if(b.TrangThai==DANG_LAP) thongBao="Báo cáo đang lập, không tính vào tổng nhu cầu."+(String.IsNullOrEmpty(b.LyDo)?"":" Lý do trả: "+b.LyDo);
            else if(current.TrangThai==DANG_MAY && loi=="") thongBao+=" | Cần ghi ngày NCC báo may xong để lập phiếu.";
            lblThongBao.Text=thongBao;
        }
        // Ưu tiên báo cáo đang lập được chọn, giữ tiện ích V01 của kịch bản DCP003.
        private BaoCao ChonBaoCaoDemo()
        {
            if(current==null)return null;
            var b=Db.TimBc(current.Ma,O(dgvTienDoBaoCao));
            if(Db.CoTheGuiMau(current,b))return b;
            if(current.Ma=="DCP003")
            {
                b=Db.TimBc(current.Ma,"V01");
                if(Db.CoTheGuiMau(current,b))return b;
            }
            return null;
        }
        #endregion
        #region Event
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChonDotEventHandler.
        private void ChonDotEventHandler(object sender, EventArgs e)
        {
            try { if(!busy)TaiDuLieu(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện TaiLaiEventHandler.
        private void TaiLaiEventHandler(object sender, EventArgs e)
        {
            try { TaiDot(Ma(cboDotCapPhat)); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChonBaoCaoEventHandler.
        private void ChonBaoCaoEventHandler(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvTienDoBaoCao)) return;
            try { if(!busy)TaiChiTiet(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện TraLaiEventHandler.
        private void TraLaiEventHandler(object sender, EventArgs e)
        {
            try { if(current==null)return;using(var dlg=new frmLyDo()){if(dlg.ShowDialog(this)!=DialogResult.OK)return;Db.TraLai(current,Db.TimBc(current.Ma,O(dgvTienDoBaoCao)),dlg.LyDo);TaiDuLieu();} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChotMayEventHandler.
        private void ChotMayEventHandler(object sender, EventArgs e)
        {
            try { if(current!=null&&XacNhan("Chốt danh sách may đo và khóa báo cáo nguồn.")){Db.ChotMay(current);TaiDuLieu();} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện XuatMayEventHandler.
        private void XuatMayEventHandler(object sender, EventArgs e)
        {
            try { if(current!=null&&current.Chot.HasValue)Xuat(dgvDanhSachMayDo,"MayDo_"+current.Ma); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện GuiNccEventHandler.
        private void BaoMayXongEventHandler(object sender, EventArgs e)
        {
            try { if(current!=null&&XacNhan("Ghi nhận nhà cung cấp đã báo may xong vào ngày "+Ngay(Db.Ngay)+"?")){Db.BaoMayXong(current);TaiDuLieu();} }
            catch (Exception ex) { Loi(ex); }
        }
        private void GuiNccEventHandler(object sender, EventArgs e)
        {
            try { if(current!=null&&XacNhan("Xác nhận danh sách đã được gửi nhà cung cấp ngoài phần mềm.")){Db.GuiMay(current);TaiDuLieu();} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện LapXuatEventHandler.
        private void LapXuatEventHandler(object sender, EventArgs e)
        {
            try { if(current!=null&&frmMain.Current!=null){string loi=Db.KiemTraLapXuat(current);if(loi!="")throw new InvalidOperationException(loi);frmMain.Current.OpenPage(typeof(frmLapPhieuXuat),current.Ma);} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện GuiMauEventHandler.
        private void GuiMauEventHandler(object sender, EventArgs e)
        {
            try { var b=ChonBaoCaoDemo();if(b!=null&&XacNhan("Mô phỏng cán bộ "+b.DonVi+" đã kiểm tra và gửi báo cáo. Không phải quyền của trợ lý.")){Db.GuiMau(current,b);TaiDuLieu();} }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
