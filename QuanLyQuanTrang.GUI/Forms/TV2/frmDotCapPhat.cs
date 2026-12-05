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
    // Mục đích: Quản lý kế hoạch và phạm vi cấp phát. Người lập: TV2.
    public partial class frmDotCapPhat : Form
    {
        #region Declaration
        private readonly TV2BLL Db = new TV2BLL();
        private bool busy;
        private int mode;
        private Dot current;
        private List<Dot> dsDot = new List<Dot>();
        private Dictionary<string,string> dsDonVi = new Dictionary<string,string>();
        #endregion
        #region Constructor
        // Created by TV2 - 05/12/2026: Khởi tạo Form.
        public frmDotCapPhat()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvDotCapPhat, pnlTrangDotCapPhat, btnDauDotCapPhat, btnTruocDotCapPhat, btnSauDotCapPhat, btnCuoiDotCapPhat, cboSoDongDotCapPhat, lblTrangDotCapPhat, () => ChonDotEventHandler(dgvDotCapPhat, EventArgs.Empty));
                    Nap(); } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV2 - 05/12/2026: Nạp bộ lọc và danh mục kế hoạch.
        private void Nap()
        {
            Db.LamMoiDuLieuDot();
            dsDot=Db.DocDanhSachDot(); dsDonVi=Db.DonViLapDot();
            busy=true;
            TienIch.Nap(cboLocLoaiDot,new[]{"Định kỳ","May đo"},true);TienIch.Nap(cboLocTrangThai,new[]{CHO_DUYET,DANG_MO,DANG_MAY,DA_LAP_PHIEU,DA_DONG,TU_CHOI},true);
            TienIch.Nap(cboLoaiDot,new[]{"Định kỳ","May đo"});TienIch.Nap(cboKho,Db.Kho);TienIch.Nap(cboNhaCungCap,Db.Ncc,true);txtMaDotCapPhat.MaxLength=15;txtTenDot.MaxLength=150;
            busy=false;TaiDanhSach();
        }
        // Created by TV2 - 05/12/2026: Lấy danh sách có lọc.
        private void TaiDanhSach(string ma=null)
        {
            busy=true;Bang(dgvDotCapPhat,dsDot.Where(d=>Tim(d.Ma+" "+d.Ten,txtTimKiem.Text)&&(Ma(cboLocLoaiDot)==""||d.Loai==Ma(cboLocLoaiDot))&&(Ma(cboLocTrangThai)==""||d.TrangThai==Ma(cboLocTrangThai))).OrderBy(d=>d.Ma).Select(d=>new object[]{d.Ma,d.Ten,d.Loai,d.Kho,Ngay(d.Han),Ngay(d.Hen),d.TrangThai}),ma);busy=false;HienThi(dsDot.FirstOrDefault(d=>d.Ma==O(dgvDotCapPhat)));
        }
        // Lấy danh mục quân trang phù hợp với loại đợt đang chọn.
        private IEnumerable<QuanTrang> DanhMucQuanTrang()
        {
            return Db.QuanTrang.Where(q => q.HoatDong).Where(q => Ma(cboLoaiDot) != "May đo" || q.Co.Contains("KC_MD"));
        }

        // Lấy mã quân trang đã chọn, không phụ thuộc từ khóa tìm kiếm.
        private List<string> LayQuanTrangDaChon()
        {
            return lstQuanTrangDaChon.Items.Cast<TienIch.LuaChon>()
                .Select(q => q.Ma).ToList();
        }

        // Nạp lại danh sách đã chọn khi xem, lập mới hoặc đổi loại đợt.
        private void NapQuanTrang(IEnumerable<string> selected)
        {
            var maDaChon = new HashSet<string>(selected);
            lstQuanTrangDaChon.Items.Clear();
            foreach (string ma in maDaChon.OrderBy(x=>x))
            {
                var q = DanhMucQuanTrang().FirstOrDefault(x=>x.Ma==ma);
                lstQuanTrangDaChon.Items.Add(new TienIch.LuaChon { Ma=ma, Ten=q==null?ma+" (không còn trong danh mục)":ma+" – "+q.Ten });
            }
            CapNhatSoQuanTrang();
            LocQuanTrang("");
        }

        // Tìm theo chuỗi con, tương tự LIKE %tuKhoa%, không phân biệt hoa thường.
        private void LocQuanTrang(string tuKhoa)
        {
            var daChon = new HashSet<string>(LayQuanTrangDaChon());
            var ketQua = DanhMucQuanTrang()
                .Where(q => !daChon.Contains(q.Ma) && Tim(q.Ma + " " + q.Ten, tuKhoa.Trim()))
                .ToList();
            cboQuanTrang.BeginUpdate();
            try
            {
                cboQuanTrang.Items.Clear();
                foreach (var q in ketQua)
                    cboQuanTrang.Items.Add(new TienIch.LuaChon { Ma = q.Ma, Ten = q.Ma + " – " + q.Ten });
                cboQuanTrang.SelectedIndex = -1;
                cboQuanTrang.Text = tuKhoa;
                cboQuanTrang.SelectionStart = cboQuanTrang.Text.Length;
                cboQuanTrang.SelectionLength = 0;
            }
            finally { cboQuanTrang.EndUpdate(); }
        }

        private void CapNhatSoQuanTrang()
        {
            lblQuanTrangDaChon.Text = "Đã chọn (" + lstQuanTrangDaChon.Items.Count + ")";
            btnXoaQuanTrang.Enabled = mode != 0 && lstQuanTrangDaChon.SelectedIndex >= 0;
        }
        // Chỉ lấy các đơn vị trực tiếp có trong danh mục mẫu; không chọn đơn vị cha.
        private IEnumerable<TienIch.LuaChon> DanhMucDonVi()
        {
            return dsDonVi.OrderBy(u => u.Key).Select(u =>
                new TienIch.LuaChon { Ma = u.Key, Ten = u.Key + " – " + u.Value });
        }

        private List<string> LayDonViDaChon()
        {
            return lstDonViDaChon.Items.Cast<TienIch.LuaChon>()
                .Select(u => u.Ma).ToList();
        }

        private void NapDonVi(IEnumerable<string> selected)
        {
            var maDaChon = new HashSet<string>(selected);
            lstDonViDaChon.Items.Clear();
            foreach (string ma in maDaChon.OrderBy(x=>x))
            {
                var u=DanhMucDonVi().FirstOrDefault(x=>x.Ma==ma);
                lstDonViDaChon.Items.Add(u ?? new TienIch.LuaChon { Ma=ma, Ten=ma+" (không còn đủ điều kiện)" });
            }
            CapNhatSoDonVi();
            LocDonVi("");
        }

        // Tìm kiếm chuỗi con theo mã hoặc tên đơn vị, không phân biệt hoa thường.
        private void LocDonVi(string tuKhoa)
        {
            var daChon = new HashSet<string>(LayDonViDaChon());
            var ketQua = DanhMucDonVi()
                .Where(u => !daChon.Contains(u.Ma) && Tim(u.Ten, tuKhoa.Trim()))
                .ToList();
            cboDonVi.BeginUpdate();
            try
            {
                cboDonVi.Items.Clear();
                foreach (var u in ketQua) cboDonVi.Items.Add(u);
                cboDonVi.SelectedIndex = -1;
                cboDonVi.Text = tuKhoa;
                cboDonVi.SelectionStart = cboDonVi.Text.Length;
                cboDonVi.SelectionLength = 0;
            }
            finally { cboDonVi.EndUpdate(); }
        }

        private void CapNhatSoDonVi()
        {
            lblDonViDaChon.Text = "Đã chọn (" + lstDonViDaChon.Items.Count + ")";
            btnXoaDonVi.Enabled = mode != 0 && lstDonViDaChon.SelectedIndex >= 0;
        }
        // Created by TV2 - 05/12/2026: Hiển thị chi tiết một kế hoạch.
        private void HienThi(Dot d)
        {
            busy=true;current=d;mode=0;txtMaDotCapPhat.Text=d==null?"":d.Ma;txtTenDot.Text=d==null?"":d.Ten;Chon(cboLoaiDot,d==null?"Định kỳ":d.Loai);cboKho.SelectedIndex=-1;if(d==null){if(cboKho.Items.Count>0)cboKho.SelectedIndex=0;}else Chon(cboKho,d.Kho);Chon(cboNhaCungCap,d==null?"":d.Ncc);
            dtpHanTongHop.Value=d==null?Db.Ngay.AddDays(7):d.Han;dtpNgayHenCapPhat.Value=d==null?Db.Ngay.AddDays(10):d.Hen;NapQuanTrang(d==null?new string[0]:d.QuanTrang.ToArray());NapDonVi(d==null?new string[0]:d.DonVi.ToArray());
            lblTinhTrang.Text=d==null?"Chưa chọn đợt":"Trạng thái: "+d.TrangThai+"   |   Báo cáo: "+d.SoBaoCaoDaGui+"/"+d.DonVi.Count;lblLyDo.Text=d==null?"":d.LyDo;busy=false;CheDo();
        }
        // Created by TV2 - 05/12/2026: Bật/tắt theo trạng thái, không cấp quyền phê duyệt.
        private void CheDo()
        {
            bool edit=mode!=0;txtMaDotCapPhat.ReadOnly=mode!=1;txtTenDot.ReadOnly=!edit;cboLoaiDot.Enabled=mode==1;cboKho.Enabled=edit;cboNhaCungCap.Enabled=edit&&Ma(cboLoaiDot)=="May đo";dtpHanTongHop.Enabled=edit;dtpNgayHenCapPhat.Enabled=edit;cboQuanTrang.Enabled=edit;btnThemQuanTrang.Enabled=edit;CapNhatSoQuanTrang();cboDonVi.Enabled=edit;btnThemDonVi.Enabled=edit;CapNhatSoDonVi();dgvDotCapPhat.Enabled=!edit;txtTimKiem.Enabled=cboLocLoaiDot.Enabled=cboLocTrangThai.Enabled=btnTaiLai.Enabled=!edit;btnThem.Enabled=!edit;btnSua.Enabled=!edit&&current!=null&&current.TrangThai==TU_CHOI;btnLuu.Enabled=btnHuy.Enabled=edit;btnTongHop.Enabled=!edit&&current!=null&&new[]{DANG_MO,DANG_MAY,DA_LAP_PHIEU,DA_DONG}.Contains(current.TrangThai);btnDongDot.Enabled=!edit&&current!=null&&current.DuocDong;
        }
        // Created by TV2 - 05/12/2026: Lưu kế hoạch mới hoặc trình lại kế hoạch bị từ chối.
        private void Luu()
        {
            if(mode==0) return;
            bool them=mode==1;
            if (!them && current==null) throw new InvalidOperationException("Chưa chọn kế hoạch.");
            string loai=Ma(cboLoaiDot), ncc=Ma(cboNhaCungCap);
            if (loai=="May đo" && String.IsNullOrWhiteSpace(ncc)) throw new InvalidOperationException("Chọn nhà cung cấp may đo.");
            if (loai!="May đo" && loai!="Định kỳ") throw new InvalidOperationException("Chọn loại đợt.");
            // Tạo DTO độc lập; tuyệt đối không sửa current trước khi SQL thành công.
            var dNew=new Dot { Ma=txtMaDotCapPhat.Text.Trim(), Ten=txtTenDot.Text.Trim(), Kho=Ma(cboKho),
                Ncc=loai=="May đo"?ncc:"", Han=dtpHanTongHop.Value.Date, Hen=dtpNgayHenCapPhat.Value.Date,
                QuanTrang=LayQuanTrangDaChon(), DonVi=LayDonViDaChon(), NguoiTao=them?PhienLamViec.Ma:current.NguoiTao,
                TrangThai=CHO_DUYET, LyDo="", NguoiDuyet="" };
            Db.LuuDot(dNew,them);
            mode=0; current=null;
            try
            {
                busy=true; txtTimKiem.Clear(); Chon(cboLocLoaiDot,""); Chon(cboLocTrangThai,""); busy=false;
                TaiLaiDuLieu(dNew.Ma);
                Bao("Đã trình duyệt kế hoạch "+dNew.Ma+".");
            }
            catch(Exception ex) { busy=false; CheDo(); Loi(new InvalidOperationException("Đã lưu thành công, nhưng tải lại thất bại. Hãy nhấn Tải lại; không lập lại đợt. "+ex.Message,ex)); }
        }
        private void TaiLaiDuLieu(string ma)
        {
            Db.LamMoiDuLieuDot();
            dsDot=Db.DocDanhSachDot(); dsDonVi=Db.DonViLapDot();
            busy=true;
            try { TienIch.Nap(cboKho,Db.Kho); TienIch.Nap(cboNhaCungCap,Db.Ncc,true); }
            finally { busy=false; }
            TaiDanhSach(ma);
        }
        #endregion
        #region Event
        // Gõ trực tiếp vào ComboBox để lọc mã hoặc tên quân trang.
        private void TimQuanTrangEventHandler(object sender, EventArgs e)
        {
            if (busy || mode == 0) return;
            try
            {
                busy = true;
                string tuKhoa = cboQuanTrang.Text;
                int viTri = cboQuanTrang.SelectionStart;
                LocQuanTrang(tuKhoa);
                cboQuanTrang.DroppedDown = cboQuanTrang.Items.Count > 0;
                cboQuanTrang.SelectionStart = Math.Min(viTri, cboQuanTrang.Text.Length);
                cboQuanTrang.SelectionLength = 0;
            }
            catch (Exception ex) { Loi(ex); }
            finally { busy = false; }
        }

        // Thêm mặt hàng đã chọn hoặc mã/tên khớp chính xác; không thêm trùng.
        private void ThemQuanTrangEventHandler(object sender, EventArgs e)
        {
            if (busy || mode == 0) return;
            try
            {
                var chon = cboQuanTrang.SelectedItem as TienIch.LuaChon;
                string tuKhoa = cboQuanTrang.Text.Trim();
                var daChon = new HashSet<string>(LayQuanTrangDaChon());
                var q = DanhMucQuanTrang().Where(x => !daChon.Contains(x.Ma))
                    .Where(x => chon != null ? x.Ma == chon.Ma :
                        String.Equals(x.Ma, tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
                        String.Equals(x.Ten, tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
                        String.Equals(x.Ma + " – " + x.Ten, tuKhoa, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
                if (q.Count != 1)
                    throw new InvalidOperationException("Hãy chọn một quân trang trong danh sách kết quả, chưa được thêm trước đó.");
                lstQuanTrangDaChon.Items.Add(new TienIch.LuaChon { Ma = q[0].Ma, Ten = q[0].Ma + " – " + q[0].Ten });
                cboQuanTrang.DroppedDown = false;
                LocQuanTrang("");
                CapNhatSoQuanTrang();
            }
            catch (Exception ex) { Loi(ex); }
        }

        // Bỏ một mặt hàng khỏi phạm vi của kế hoạch đang chỉnh sửa.
        private void XoaQuanTrangEventHandler(object sender, EventArgs e)
        {
            if (busy || mode == 0 || lstQuanTrangDaChon.SelectedIndex < 0) return;
            try
            {
                lstQuanTrangDaChon.Items.RemoveAt(lstQuanTrangDaChon.SelectedIndex);
                LocQuanTrang("");
                CapNhatSoQuanTrang();
            }
            catch (Exception ex) { Loi(ex); }
        }

        private void ChonQuanTrangDaThemEventHandler(object sender, EventArgs e)
        {
            try { CapNhatSoQuanTrang(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Gõ trực tiếp để lọc mã hoặc tên đơn vị.
        private void TimDonViEventHandler(object sender, EventArgs e)
        {
            if (busy || mode == 0) return;
            try
            {
                busy = true;
                string tuKhoa = cboDonVi.Text;
                int viTri = cboDonVi.SelectionStart;
                LocDonVi(tuKhoa);
                cboDonVi.DroppedDown = cboDonVi.Items.Count > 0;
                cboDonVi.SelectionStart = Math.Min(viTri, cboDonVi.Text.Length);
                cboDonVi.SelectionLength = 0;
            }
            catch (Exception ex) { Loi(ex); }
            finally { busy = false; }
        }

        // Thêm đơn vị được chọn hoặc khớp chính xác mã/tên.
        private void ThemDonViEventHandler(object sender, EventArgs e)
        {
            if (busy || mode == 0) return;
            try
            {
                var chon = cboDonVi.SelectedItem as TienIch.LuaChon;
                string tuKhoa = cboDonVi.Text.Trim();
                var daChon = new HashSet<string>(LayDonViDaChon());
                var ketQua = DanhMucDonVi().Where(u => !daChon.Contains(u.Ma))
                    .Where(u => chon != null ? u.Ma == chon.Ma :
                        String.Equals(u.Ma, tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
                        String.Equals(dsDonVi[u.Ma], tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
                        String.Equals(u.Ten, tuKhoa, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
                if (ketQua.Count != 1)
                    throw new InvalidOperationException("Hãy chọn một đơn vị trong danh sách kết quả, chưa được thêm trước đó.");
                lstDonViDaChon.Items.Add(ketQua[0]);
                cboDonVi.DroppedDown = false;
                LocDonVi("");
                CapNhatSoDonVi();
            }
            catch (Exception ex) { Loi(ex); }
        }

        private void XoaDonViEventHandler(object sender, EventArgs e)
        {
            if (busy || mode == 0 || lstDonViDaChon.SelectedIndex < 0) return;
            try
            {
                lstDonViDaChon.Items.RemoveAt(lstDonViDaChon.SelectedIndex);
                LocDonVi("");
                CapNhatSoDonVi();
            }
            catch (Exception ex) { Loi(ex); }
        }

        private void ChonDonViDaThemEventHandler(object sender, EventArgs e)
        {
            try { CapNhatSoDonVi(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if(!busy&&mode==0)TaiDanhSach(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện TaiLaiEventHandler.
        private void TaiLaiEventHandler(object sender, EventArgs e)
        {
            try { TaiLaiDuLieu(current==null?null:current.Ma); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChonDotEventHandler.
        private void ChonDotEventHandler(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvDotCapPhat)) return;
            try { if(!busy&&mode==0)HienThi(dsDot.FirstOrDefault(d=>d.Ma==O(dgvDotCapPhat))); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện LoaiDotEventHandler.
        private void LoaiDotEventHandler(object sender, EventArgs e)
        {
            try { if(!busy&&mode!=0){var q=LayQuanTrangDaChon().Where(ma=>DanhMucQuanTrang().Any(x=>x.Ma==ma)).ToList();NapQuanTrang(q);if(Ma(cboLoaiDot)!="May đo")Chon(cboNhaCungCap,"");CheDo();} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ThemEventHandler.
        private void ThemEventHandler(object sender, EventArgs e)
        {
            try { HienThi(null);mode=1;txtMaDotCapPhat.Text="DCP"+(dsDot.Select(d=>{int n;return d.Ma.StartsWith("DCP")&&Int32.TryParse(d.Ma.Substring(3),out n)?n:0;}).DefaultIfEmpty(0).Max()+1).ToString("000");lblTinhTrang.Text="Lập mới • Chưa lưu";CheDo(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện SuaEventHandler.
        private void SuaEventHandler(object sender, EventArgs e)
        {
            try { if(current==null||current.TrangThai!=TU_CHOI)return;mode=2;CheDo(); }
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
            try { TaiDanhSach(O(dgvDotCapPhat)); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện TongHopEventHandler.
        private void TongHopEventHandler(object sender, EventArgs e)
        {
            try { if(current!=null&&frmMain.Current!=null){frmMain.Current.OpenPage(typeof(frmTongHopNhuCau),current.Ma);} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện DongDotEventHandler.
        private void DongDotEventHandler(object sender, EventArgs e)
        {
            try
            {
                if(current==null||!current.DuocDong)return;
                string ma=current.Ma;
                using(var dlg=new frmLyDo())
                {
                    dlg.DatNoiDung("Đóng đợt "+ma,"Lý do đóng đợt (nếu chênh lệch may đo, ghi rõ lý do)","Đóng đợt");
                    if(dlg.ShowDialog(this)!=DialogResult.OK)return;
                    Db.DongDot(current,dlg.LyDo);
                }
                current=null;
                try { TaiLaiDuLieu(ma); Bao("Đã đóng đợt "+ma+"."); }
                catch(Exception ex) { busy=false; CheDo(); Loi(new InvalidOperationException("Đã đóng đợt thành công, nhưng tải lại thất bại. Hãy nhấn Tải lại. "+ex.Message,ex)); }
            }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
