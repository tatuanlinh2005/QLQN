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
    // Mục đích: Lập dòng nhu cầu cho đợt đang mở của đơn vị, hiển thị quyền hưởng còn lại. Người lập: TV1.
    public partial class frmLapBaoCao : Form
    {
        #region Declaration
        private readonly TV1BLL Db = new TV1BLL();
        private bool busy;
        private Dot dot;
        private BaoCao bc;
        #endregion
        #region Constructor
        // Created by TV1 - 05/12/2026: Khởi tạo Form.
        public frmLapBaoCao()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvDong, pnlTrangDong, btnDauDong, btnTruocDong, btnSauDong, btnCuoiDong, cboSoDongDong, lblTrangDong);
                    if (PhienLamViec.MaVaiTro != VaiTro.HV || !Db.DonVi.ContainsKey(PhienLamViec.MaDonVi)) throw new InvalidOperationException("Form này dành cho cán bộ đơn vị.");
                    NapDot();
                    TaiDot(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV1 - 05/12/2026: Chọn đợt theo mã (dùng khi chuyển từ form Báo cáo của đơn vị).
        public void ChonDot(string ma) { Chon(cboDot, ma); }
        // Created by TV1 - 05/12/2026: Nạp danh sách đợt của đơn vị: đợt đang mở hoặc đã có báo cáo.
        private void NapDot()
        {
            string dv = PhienLamViec.MaDonVi;
            busy = true;
            Nap(cboDot, Db.Dot.Where(d => d.DonVi.Contains(dv) && (Db.TimBc(d.Ma, dv) != null || (d.TrangThai == DANG_MO && !d.Chot.HasValue))).OrderBy(d => d.Ma)
                .Select(d => new KeyValuePair<string, string>(d.Ma, d.Ma + " – " + d.Ten)));
            Nap(cboQuanNhan, Db.QuanNhanDonVi(dv).OrderBy(q => q.Ma).Select(q => new KeyValuePair<string, string>(q.Ma, q.Ma + " – " + q.Ten)));
            busy = false;
        }
        // Created by TV1 - 05/12/2026: Nạp lại các lưới và ô theo đợt đang chọn.
        private void TaiDot(string chon)
        {
            dot = Db.TimDot(Ma(cboDot)); string dv = PhienLamViec.MaDonVi;
            if (dot == null) { Bang(dgvDong, new List<object[]>()); pnlNhap.Enabled = false; return; }
            bc = Db.TimBc(dot.Ma, dv);
            txtTinhTrang.Text = Db.TrangThaiBaoCao(dot, dv); txtHan.Text = Ngay(dot.Han);
            busy = true;
            Nap(cboQuanTrang, dot.QuanTrang.OrderBy(q => q).Select(q => new KeyValuePair<string, string>(q, Db.TimQt(q).Ten)));
            Bang(dgvDong, Db.NhuCau.Where(n => n.Dot == dot.Ma && Db.TimQn(n.Qn).DonVi == dv).OrderBy(n => n.Qn).ThenBy(n => n.Qt)
                .Select(n => new object[] { n.Qn, Db.TimQn(n.Qn).Ten, Db.TimQt(n.Qt).Ten, n.Sl, Db.ConDuocCap(n.Qn, n.Qt, Db.Ngay) }), chon);
            busy = false;
            bool sua = (bc == null || bc.TrangThai == DANG_LAP) && dot.TrangThai == DANG_MO && !dot.Chot.HasValue && Db.Ngay <= dot.Han;
            pnlNhap.Enabled = sua;
            lblTrangThai.Text = sua ? "Báo cáo đang lập, được thêm, sửa, xóa dòng. Gửi báo cáo ở màn hình Báo cáo của đơn vị." : "Báo cáo chỉ xem (đã gửi, đã gộp, đợt đã chốt hoặc quá hạn).";
            CapNhatQuyen();
        }
        // Created by TV1 - 05/12/2026: Hiển thị quyền hưởng còn lại của quân nhân với quân trang đang chọn.
        private void CapNhatQuyen()
        {
            string qn = Ma(cboQuanNhan), qt = Ma(cboQuanTrang);
            txtQuyen.Text = qn == "" || qt == "" ? "" : Db.ConDuocCap(qn, qt, Db.Ngay).ToString();
        }
        #endregion
        #region Event
        // Created by TV1 - 05/12/2026: Xử lý sự kiện CboDotSelectedIndexChangedEventHandler.
        private void CboDotSelectedIndexChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiDot(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện DgvDongSelectionChangedEventHandler.
        private void DgvDongSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvDong) || dgvDong.CurrentRow == null) return;
            string qn = O(dgvDong, 0);
            var n = Db.NhuCau.FirstOrDefault(x => x.Dot == dot.Ma && x.Qn == qn && Db.TimQt(x.Qt).Ten == O(dgvDong, 2));
            if (n == null) return;
            Chon(cboQuanNhan, n.Qn); Chon(cboQuanTrang, n.Qt); nudSoLuong.Value = Math.Max(1, Math.Min(100, n.Sl)); CapNhatQuyen(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện CboKhoaSelectedIndexChangedEventHandler.
        private void CboKhoaSelectedIndexChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; CapNhatQuyen(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện BtnLuuDongClickEventHandler.
        private void BtnLuuDongClickEventHandler(object sender, EventArgs e)
        {
            try { if (dot == null) throw new InvalidOperationException("Chưa chọn đợt.");
            var b = Db.MoBaoCao(dot, PhienLamViec.MaDonVi);
            Db.LuuDongBaoCao(dot, b, Ma(cboQuanNhan), Ma(cboQuanTrang), (int)nudSoLuong.Value);
            string qn = Ma(cboQuanNhan); TaiDot(qn); Chon(cboQuanNhan, qn); Bao("Đã lưu dòng báo cáo."); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện BtnXoaDongClickEventHandler.
        private void BtnXoaDongClickEventHandler(object sender, EventArgs e)
        {
            try { if (bc == null) throw new InvalidOperationException("Chưa có báo cáo.");
            if (!XacNhan("Xóa dòng báo cáo của " + Ma(cboQuanNhan) + " – " + Db.TimQt(Ma(cboQuanTrang)).Ten + ".")) return;
            Db.XoaDongBaoCao(dot, bc, Ma(cboQuanNhan), Ma(cboQuanTrang)); TaiDot(null); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
