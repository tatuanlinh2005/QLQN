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
            busy=true;
            TienIch.Nap(cboLocLoaiDot,new[]{"Định kỳ","May đo"},true);TienIch.Nap(cboLocTrangThai,new[]{CHO_DUYET,DANG_MO,DANG_MAY,DA_LAP_PHIEU,DA_DONG,TU_CHOI},true);
            TienIch.Nap(cboLoaiDot,new[]{"Định kỳ","May đo"});TienIch.Nap(cboKho,Db.Kho);TienIch.Nap(cboNhaCungCap,Db.Ncc,true);txtMaDotCapPhat.MaxLength=15;txtTenDot.MaxLength=150;
            busy=false;TaiDanhSach("DCP003");
        }
        // Created by TV2 - 05/12/2026: Lấy danh sách có lọc.
        private void TaiDanhSach(string ma=null)
        {
            busy=true;Bang(dgvDotCapPhat,Db.Dot.Where(d=>Tim(d.Ma+" "+d.Ten,txtTimKiem.Text)&&(Ma(cboLocLoaiDot)==""||d.Loai==Ma(cboLocLoaiDot))&&(Ma(cboLocTrangThai)==""||d.TrangThai==Ma(cboLocTrangThai))).OrderBy(d=>d.Ma).Select(d=>new object[]{d.Ma,d.Ten,d.Loai,d.Kho,Ngay(d.Han),Ngay(d.Hen),d.TrangThai}),ma);busy=false;HienThi(Db.TimDot(O(dgvDotCapPhat)));
        }
        // Lấy danh mục quân trang phù hợp với loại đợt đang chọn.
        private IEnumerable<QuanTrang> DanhMucQuanTrang()
        {
            return Db.QuanTrang.Where(q => Ma(cboLoaiDot) != "May đo" || q.Co.Contains("KC_MD"));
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
            foreach (var q in DanhMucQuanTrang().Where(q => maDaChon.Contains(q.Ma)))
                lstQuanTrangDaChon.Items.Add(new TienIch.LuaChon { Ma = q.Ma, Ten = q.Ma + " – " + q.Ten });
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
            return Db.DonVi.OrderBy(u => u.Key).Select(u =>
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
            foreach (var u in DanhMucDonVi().Where(u => maDaChon.Contains(u.Ma)))
                lstDonViDaChon.Items.Add(u);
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
            busy=true;current=d;mode=0;txtMaDotCapPhat.Text=d==null?"":d.Ma;txtTenDot.Text=d==null?"":d.Ten;Chon(cboLoaiDot,d==null?"Định kỳ":d.Loai);Chon(cboKho,d==null?"KH01":d.Kho);Chon(cboNhaCungCap,d==null?"":d.Ncc);
            dtpHanTongHop.Value=d==null?Db.Ngay.AddDays(7):d.Han;dtpNgayHenCapPhat.Value=d==null?Db.Ngay.AddDays(10):d.Hen;NapQuanTrang(d==null?new string[0]:d.QuanTrang.ToArray());NapDonVi(d==null?new string[0]:d.DonVi.ToArray());
            lblTinhTrang.Text=d==null?"Chưa chọn đợt":"Trạng thái: "+d.TrangThai+"   |   Báo cáo: "+Db.SoDaGui(d)+"/"+d.DonVi.Count;lblLyDo.Text=d==null?"":d.LyDo;busy=false;CheDo();
        }
        // Created by TV2 - 05/12/2026: Bật/tắt theo trạng thái, không cấp quyền phê duyệt.
        private void CheDo()
        {
            bool edit=mode!=0;txtMaDotCapPhat.ReadOnly=mode!=1;txtTenDot.ReadOnly=!edit;cboLoaiDot.Enabled=edit;cboKho.Enabled=edit;cboNhaCungCap.Enabled=edit&&Ma(cboLoaiDot)=="May đo";dtpHanTongHop.Enabled=edit;dtpNgayHenCapPhat.Enabled=edit;cboQuanTrang.Enabled=edit;btnThemQuanTrang.Enabled=edit;CapNhatSoQuanTrang();cboDonVi.Enabled=edit;btnThemDonVi.Enabled=edit;CapNhatSoDonVi();dgvDotCapPhat.Enabled=!edit;txtTimKiem.Enabled=cboLocLoaiDot.Enabled=cboLocTrangThai.Enabled=btnTaiLai.Enabled=!edit;btnThem.Enabled=!edit;btnSua.Enabled=!edit&&current!=null&&current.TrangThai==TU_CHOI;btnLuu.Enabled=btnHuy.Enabled=edit;btnTongHop.Enabled=!edit&&current!=null&&new[]{DANG_MO,DANG_MAY,DA_LAP_PHIEU,DA_DONG}.Contains(current.TrangThai);btnDongDot.Enabled=!edit&&Db.CoTheDongDot(current);
        }
        // Created by TV2 - 05/12/2026: Lưu kế hoạch mới hoặc trình lại kế hoạch bị từ chối.
        private void Luu()
        {
            if(mode==0)return;string ma=txtMaDotCapPhat.Text.Trim(),ten=txtTenDot.Text.Trim();var qt=LayQuanTrangDaChon();var dv=LayDonViDaChon();string ncc=Ma(cboLoaiDot)=="May đo"?Ma(cboNhaCungCap):"";
            if(ma==""||ma.Length>15||ten==""||ten.Length>150||qt.Count==0||dv.Count==0||Ma(cboKho)==""||Ma(cboLoaiDot)=="May đo"&&ncc==""||dtpHanTongHop.Value.Date<Db.Ngay||dtpNgayHenCapPhat.Value.Date<dtpHanTongHop.Value.Date)throw new InvalidOperationException("Nhập đủ kế hoạch, phạm vi và ngày hợp lệ.");
            if(mode==1&&Db.Dot.Any(d=>d.Ma.Equals(ma,StringComparison.OrdinalIgnoreCase)))throw new InvalidOperationException("Mã đợt đã tồn tại.");
            if(mode==2&&(current==null||current.TrangThai!=TU_CHOI))throw new InvalidOperationException("Chỉ sửa kế hoạch bị từ chối.");
            var dNew=mode==1?new Dot{Ma=ma,NguoiTao=PhienLamViec.Ma}:current;dNew.Ten=ten;dNew.Kho=Ma(cboKho);dNew.Ncc=ncc;dNew.Han=dtpHanTongHop.Value.Date;dNew.Hen=dtpNgayHenCapPhat.Value.Date;dNew.QuanTrang=qt;dNew.DonVi=dv;dNew.TrangThai=CHO_DUYET;dNew.LyDo="";Db.LuuDot(dNew,mode==1);mode=0;busy=true;txtTimKiem.Clear();Chon(cboLocLoaiDot,"");Chon(cboLocTrangThai,"");busy=false;TaiDanhSach(ma);Bao("Đã trình duyệt kế hoạch "+ma+" trong dữ liệu demo.");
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
                        String.Equals(Db.DonVi[u.Ma], tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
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
            try { TaiDanhSach(current==null?null:current.Ma); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ChonDotEventHandler.
        private void ChonDotEventHandler(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvDotCapPhat)) return;
            try { if(!busy&&mode==0)HienThi(Db.TimDot(O(dgvDotCapPhat))); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện LoaiDotEventHandler.
        private void LoaiDotEventHandler(object sender, EventArgs e)
        {
            try { if(!busy&&mode!=0){var q=LayQuanTrangDaChon();NapQuanTrang(q);if(Ma(cboLoaiDot)!="May đo")Chon(cboNhaCungCap,"");CheDo();} }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện ThemEventHandler.
        private void ThemEventHandler(object sender, EventArgs e)
        {
            try { HienThi(null);mode=1;txtMaDotCapPhat.Text="DCP"+(Db.Dot.Select(d=>{int n;return d.Ma.StartsWith("DCP")&&Int32.TryParse(d.Ma.Substring(3),out n)?n:0;}).DefaultIfEmpty(15).Max()+1).ToString("000");lblTinhTrang.Text="Lập mới • Chưa lưu";CheDo(); }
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
            try { if(current!=null&&frmMain.Current!=null)frmMain.Current.OpenPage(typeof(frmTongHopNhuCau),current.Ma); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện DongDotEventHandler.
        private void DongDotEventHandler(object sender, EventArgs e)
        {
            try { if(current!=null&&XacNhan("Đóng đợt "+current.Ma+"?")){Db.DongDot(current);TaiDanhSach(current.Ma);} }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
