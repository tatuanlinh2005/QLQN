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
    // Mục đích: Thống kê thực cấp, niên hạn, may đo và tiến độ. Người lập: TV3.
    public partial class frmThongKeCapPhat : Form
    {
        #region Declaration
        private readonly TV3BLL Db = new TV3BLL();
        private bool busy;
        private List<LichSu> filtered = new List<LichSu>();
        #endregion
        #region Constructor
        // Created by TV3 - 05/12/2026: Khởi tạo Form.
        public frmThongKeCapPhat()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvTheoDot, pnlTrangTheoDot, btnDauTheoDot, btnTruocTheoDot, btnSauTheoDot, btnCuoiTheoDot, cboSoDongTheoDot, lblTrangTheoDot);
                    GanPhanTrang(dgvTheoDonVi, pnlTrangTheoDonVi, btnDauTheoDonVi, btnTruocTheoDonVi, btnSauTheoDonVi, btnCuoiTheoDonVi, cboSoDongTheoDonVi, lblTrangTheoDonVi);
                    GanPhanTrang(dgvTheoQuanTrang, pnlTrangTheoQuanTrang, btnDauTheoQuanTrang, btnTruocTheoQuanTrang, btnSauTheoQuanTrang, btnCuoiTheoQuanTrang, cboSoDongTheoQuanTrang, lblTrangTheoQuanTrang);
                    GanPhanTrang(dgvNienHan, pnlTrangNienHan, btnDauNienHan, btnTruocNienHan, btnSauNienHan, btnCuoiNienHan, cboSoDongNienHan, lblTrangNienHan);
                    GanPhanTrang(dgvMayDo, pnlTrangMayDo, btnDauMayDo, btnTruocMayDo, btnSauMayDo, btnCuoiMayDo, cboSoDongMayDo, lblTrangMayDo);
                    GanPhanTrang(dgvTienDo, pnlTrangTienDo, btnDauTienDo, btnTruocTienDo, btnSauTienDo, btnCuoiTienDo, cboSoDongTienDo, lblTrangTienDo);
                    KhoiTao(); } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV3 - 05/12/2026: Nạp bộ lọc theo dữ liệu chung.
        private void KhoiTao()
        {busy=true;Nap(cboDotCapPhat,Db.Dot.Select(d=>new KeyValuePair<string,string>(d.Ma,d.Ma+" – "+d.Ten)),true);Nap(cboDonVi,Db.DonVi,true);Nap(cboQuanTrang,Db.QuanTrang.Select(q=>new KeyValuePair<string,string>(q.Ma,q.Ten)),true);Nap(cboLoaiDot,new[]{"Định kỳ","May đo"},true);dtpTuNgay.Value=new DateTime(2025,1,1);dtpDenNgay.Value=Db.Ngay;dtpNgayTraCuu.Value=Db.Ngay;updSoNgayCanhBao.Value=30;busy=false;ThongKe();}
        // Created by TV3 - 05/12/2026: Phân nhóm niên hạn tính tại ngày tra cứu.
        private string TinhTrang(LichSu h){return h.HetHan<=dtpNgayTraCuu.Value.Date?"Hết hạn":h.HetHan<=dtpNgayTraCuu.Value.Date.AddDays((double)updSoNgayCanhBao.Value)?"Sắp hết":"Còn hạn";}
        // Created by TV3 - 05/12/2026: Áp dụng bộ lọc thực cấp theo đợt, đơn vị, mặt hàng và thời gian.
        private void ThongKe()
        {
            bool snapshot=tabBaoCaoCapPhat.SelectedTab==tabMayDo||tabBaoCaoCapPhat.SelectedTab==tabTienDo;
            bool han=tabBaoCaoCapPhat.SelectedTab==tabNienHan;dtpTuNgay.Enabled=dtpDenNgay.Enabled=cboDonVi.Enabled=!snapshot;cboQuanTrang.Enabled=!snapshot||tabBaoCaoCapPhat.SelectedTab==tabMayDo;cboLoaiDot.Enabled=tabBaoCaoCapPhat.SelectedTab!=tabMayDo;dtpNgayTraCuu.Enabled=updSoNgayCanhBao.Enabled=han;btnXemChiTiet.Enabled=!snapshot;lblPhamVi.Text=snapshot?"Trạng thái hiện tại; không lọc ngày xuất/đơn vị.":"Chỉ tính phiếu đã xuất kho.";
            if(!snapshot&&dtpTuNgay.Value.Date>dtpDenNgay.Value.Date)throw new InvalidOperationException("Từ ngày không được sau đến ngày.");
            filtered=Db.LichSu().Where(h=>h.Nhan>=dtpTuNgay.Value.Date&&h.Nhan<=dtpDenNgay.Value.Date&&(Ma(cboDotCapPhat)==""||h.Phieu.Dot==Ma(cboDotCapPhat))&&(Ma(cboDonVi)==""||h.Dong.DonVi==Ma(cboDonVi))&&(Ma(cboQuanTrang)==""||h.Dong.Qt==Ma(cboQuanTrang))&&(Ma(cboLoaiDot)==""||Db.TimDot(h.Phieu.Dot).Loai==Ma(cboLoaiDot))).ToList();
            var a=han?filtered.Where(h=>h.Nhan<=dtpNgayTraCuu.Value.Date).ToList():filtered;lblSoPhieu.Text=a.Select(h=>h.Phieu.Ma).Distinct().Count().ToString();lblSoQuanNhan.Text=a.Select(h=>h.Dong.Qn).Distinct().Count().ToString();lblSoLichSu.Text=a.Count.ToString();
            // Các số tổng quan không áp dụng cho các tab snapshot.
            pnlPhieu.Visible=pnlQuanNhan.Visible=pnlLichSu.Visible=!snapshot;
            Bang(dgvTheoDot,filtered.GroupBy(h=>new{h.Phieu.Dot,h.Dong.Qt}).OrderBy(g=>g.Key.Dot).ThenBy(g=>g.Key.Qt).Select(g=>new object[]{g.Key.Dot,Db.TimDot(g.Key.Dot).Ten,g.Key.Qt,Db.TimQt(g.Key.Qt).Ten,Db.TimQt(g.Key.Qt).Dvt,g.Sum(h=>h.Dong.Sl),g.Select(h=>h.Dong.Qn).Distinct().Count()}));
            Bang(dgvTheoDonVi,filtered.GroupBy(h=>new{h.Dong.DonVi,h.Dong.Qt}).OrderBy(g=>g.Key.DonVi).ThenBy(g=>g.Key.Qt).Select(g=>new object[]{g.Key.DonVi,Db.DonVi[g.Key.DonVi],g.Key.Qt,Db.TimQt(g.Key.Qt).Ten,Db.TimQt(g.Key.Qt).Dvt,g.Sum(h=>h.Dong.Sl),g.Select(h=>h.Dong.Qn).Distinct().Count()}));
            Bang(dgvTheoQuanTrang,filtered.GroupBy(h=>new{h.Dong.Qt,h.Dong.Co}).OrderBy(g=>g.Key.Qt).ThenBy(g=>g.Key.Co).Select(g=>new object[]{g.Key.Qt,Db.TimQt(g.Key.Qt).Ten,Db.Co[g.Key.Co],Db.TimQt(g.Key.Qt).Dvt,g.Sum(h=>h.Dong.Sl),g.Select(h=>h.Dong.Qn).Distinct().Count()}));
            Bang(dgvNienHan,filtered.Where(h=>h.Nhan<=dtpNgayTraCuu.Value.Date).GroupBy(h=>h.Dong.Qt).Select(g=>new object[]{g.Key,Db.TimQt(g.Key).Ten,Db.TimQt(g.Key).Dvt,g.Where(h=>TinhTrang(h)=="Còn hạn").Sum(h=>h.Dong.Sl),g.Where(h=>TinhTrang(h)=="Sắp hết").Sum(h=>h.Dong.Sl),g.Where(h=>TinhTrang(h)=="Hết hạn").Sum(h=>h.Dong.Sl)}));
            var dts=Db.Dot.Where(d=>Ma(cboDotCapPhat)==""||d.Ma==Ma(cboDotCapPhat));
            Bang(dgvMayDo,dts.Where(d=>d.Loai=="May đo"&&d.Chot.HasValue).SelectMany(d=>Db.Nguon(d).Where(n=>Ma(cboQuanTrang)==""||n.Qt==Ma(cboQuanTrang)).GroupBy(n=>n.Qt).Select(g=>{int need=g.Sum(x=>x.Sl),nhap=Db.DaNhapMay(d,g.Key),cap=Db.DaXuatMay(d,g.Key);return new object[]{d.Ma,d.Ncc,Db.TimQt(g.Key).Ten,Db.TimQt(g.Key).Dvt,need,nhap,cap,need-cap};}))); 
            Bang(dgvTienDo,dts.Where(d=>Ma(cboLoaiDot)==""||d.Loai==Ma(cboLoaiDot)).Select(d=>{var pn=Db.TimPn(d.Ma);var px=Db.TimPx(d.Ma);return new object[]{d.Ma,d.Ten,d.Loai,d.TrangThai,Db.SoDaGui(d)+"/"+d.DonVi.Count,pn==null?"—":pn.Ma+" • "+pn.TrangThai,px==null?"—":px.Ma+" • "+px.TrangThai};}));
            var qtChart=Ma(cboQuanTrang); if(qtChart=="")qtChart=filtered.Select(h=>h.Dong.Qt).OrderBy(q=>q).FirstOrDefault();
            chtThongKe.Series["DaCap"].Points.Clear();
            if(qtChart!=null && qtChart!=""){var q=Db.TimQt(qtChart);lblBieuDo.Text=q.Ten+" ("+q.Dvt+")";foreach(var g in filtered.Where(h=>h.Dong.Qt==qtChart).GroupBy(h=>h.Phieu.Dot).OrderBy(g=>g.Key))chtThongKe.Series["DaCap"].Points.AddXY(g.Key,g.Sum(h=>h.Dong.Sl));}
            else lblBieuDo.Text="Không có kết quả cấp phát";
            lblThongBao.Text=snapshot?"Dữ liệu tại ngày demo "+Ngay(Db.Ngay):han?"Dòng lịch sử: còn hạn "+a.Count(h=>TinhTrang(h)=="Còn hạn")+", sắp hết "+a.Count(h=>TinhTrang(h)=="Sắp hết")+", hết hạn "+a.Count(h=>TinhTrang(h)=="Hết hạn"):"Đã lọc "+filtered.Count+" dòng lịch sử thực cấp.";
        }
        // Created by TV3 - 05/12/2026: Lấy bảng thống kê hiện tại.
        private DataGridView BangHienTai(){switch(tabBaoCaoCapPhat.SelectedTab.Name){case "tabDot":return dgvTheoDot;case "tabDonVi":return dgvTheoDonVi;case "tabQuanTrang":return dgvTheoQuanTrang;case "tabNienHan":return dgvNienHan;case "tabMayDo":return dgvMayDo;default:return dgvTienDo;}}
        // Created by TV3 - 05/12/2026: Drill-down theo dòng đang chọn.
        private void ChiTiet()
        {
            var g=BangHienTai();if(g.CurrentRow==null)return;IEnumerable<LichSu> a=filtered;string ma=O(g);if(g==dgvTheoDot)a=a.Where(h=>h.Phieu.Dot==ma&&h.Dong.Qt==O(g,2));else if(g==dgvTheoDonVi)a=a.Where(h=>h.Dong.DonVi==ma&&h.Dong.Qt==O(g,2));else if(g==dgvTheoQuanTrang)a=a.Where(h=>h.Dong.Qt==ma&&Db.Co[h.Dong.Co]==O(g,2));else if(g==dgvNienHan)a=a.Where(h=>h.Dong.Qt==ma&&h.Nhan<=dtpNgayTraCuu.Value.Date);else return;
            using(var f=new frmChiTietBaoCao()){f.HienThi(a.Select(h=>new object[]{h.Phieu.Ma,h.Dong.Qn,Db.TimQn(h.Dong.Qn).Ten,h.Dong.DonVi,Db.TimQt(h.Dong.Qt).Ten,Db.Co[h.Dong.Co],h.Dong.Sl,Ngay(h.Nhan),Ngay(h.HetHan),h.Nhan>dtpNgayTraCuu.Value.Date?"Chưa nhận":TinhTrang(h)}));f.ShowDialog(this);}
        }
        #endregion
        #region Event
        // Created by TV3 - 05/12/2026: Xử lý sự kiện ThongKeEventHandler.
        private void ThongKeEventHandler(object sender, EventArgs e)
        {
            try { ThongKe(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện TaiLaiEventHandler.
        private void TaiLaiEventHandler(object sender, EventArgs e)
        {
            try { KhoiTao(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện ChonTabEventHandler.
        private void ChonTabEventHandler(object sender, EventArgs e)
        {
            try { if(!busy)ThongKe(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện ChiTietEventHandler.
        private void ChiTietEventHandler(object sender, EventArgs e)
        {
            try { ChiTiet(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện XuatEventHandler.
        private void XuatEventHandler(object sender, EventArgs e)
        {
            try { Xuat(BangHienTai(),"BaoCaoCapPhat"); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
