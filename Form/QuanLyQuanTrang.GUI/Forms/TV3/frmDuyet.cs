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
    // Mục đích: Trưởng ban duyệt hoặc từ chối đợt, phiếu nhập, phiếu xuất. Người lập: TV3.
    public partial class frmDuyet : Form
    {
        #region Declaration
        private readonly TV3BLL Db = new TV3BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV3 - 05/12/2026: Khởi tạo Form.
        public frmDuyet()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvDot, pnlTrangDot, btnDauDot, btnTruocDot, btnSauDot, btnCuoiDot, cboSoDongDot, lblTrangDot);
                    GanPhanTrang(dgvPhieuNhap, pnlTrangPhieuNhap, btnDauPhieuNhap, btnTruocPhieuNhap, btnSauPhieuNhap, btnCuoiPhieuNhap, cboSoDongPhieuNhap, lblTrangPhieuNhap);
                    GanPhanTrang(dgvChiTietNhap, pnlTrangChiTietNhap, btnDauChiTietNhap, btnTruocChiTietNhap, btnSauChiTietNhap, btnCuoiChiTietNhap, cboSoDongChiTietNhap, lblTrangChiTietNhap);
                    GanPhanTrang(dgvPhieuXuat, pnlTrangPhieuXuat, btnDauPhieuXuat, btnTruocPhieuXuat, btnSauPhieuXuat, btnCuoiPhieuXuat, cboSoDongPhieuXuat, lblTrangPhieuXuat);
                    GanPhanTrang(dgvChiTietXuat, pnlTrangChiTietXuat, btnDauChiTietXuat, btnTruocChiTietXuat, btnSauChiTietXuat, btnCuoiChiTietXuat, cboSoDongChiTietXuat, lblTrangChiTietXuat);
                    busy = true; foreach (var c in new[] { cboLocDot, cboLocNhap, cboLocXuat }) { Nap(c, trangThai, true); Chon(c, CHO_DUYET); } busy = false;
                    TaiDot(null); TaiNhap(null); TaiXuat(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV3 - 05/12/2026: Tên trạng thái để lọc ("" = tất cả).
        private static readonly string[] trangThai = { CHO_DUYET, DA_DUYET, TU_CHOI };
        private string Loc(ComboBox c) { return Ma(c); }
        // Created by TV3 - 05/12/2026: Nạp lưới đợt theo bộ lọc.
        private void TaiDot(string ma)
        {
            busy = true;
            Bang(dgvDot, Db.Dot.Where(d => Loc(cboLocDot) == "" || d.TrangThai == Loc(cboLocDot)).OrderBy(d => d.Ma)
                .Select(d => new object[] { d.Ma, d.Ten, d.Loai, d.Kho, Ngay(d.Han), Ngay(d.Hen), d.TrangThai }), ma);
            busy = false; HienThiDot();
        }
        // Created by TV3 - 05/12/2026: Hiển thị chi tiết đợt đang chọn.
        private void HienThiDot()
        {
            var d = Db.TimDot(O(dgvDot));
            btnDongYDot.Enabled = btnTuChoiDot.Enabled = d != null && d.TrangThai == CHO_DUYET;
            if (d == null) { txtChiTietDot.Clear(); return; }
            txtChiTietDot.Text = "Loại: " + d.Loai + (d.Ncc != "" ? " – NCC " + d.Ncc : "") + "  |  Kho: " + d.Kho + "  |  Người tạo: " + d.NguoiTao + Environment.NewLine +
                "Đơn vị: " + String.Join(", ", d.DonVi) + Environment.NewLine + "Quân trang: " + String.Join(", ", d.QuanTrang.Select(q => Db.TimQt(q).Ten)) +
                (d.TrangThai == TU_CHOI ? Environment.NewLine + "Lý do từ chối: " + d.LyDo : "");
        }
        // Created by TV3 - 05/12/2026: Nạp lưới phiếu nhập theo bộ lọc.
        private void TaiNhap(string ma)
        {
            busy = true;
            Bang(dgvPhieuNhap, Db.PhieuNhap.Where(p => Loc(cboLocNhap) == "" || p.TrangThai == Loc(cboLocNhap)).OrderBy(p => p.Ma)
                .Select(p => new object[] { p.Ma, p.Loai, p.Dot == "" ? "—" : p.Dot, p.Kho, p.Ncc, Ngay(p.Lap), p.TrangThai }), ma);
            busy = false; HienThiNhap();
        }
        // Created by TV3 - 05/12/2026: Hiển thị chi tiết phiếu nhập đang chọn.
        private void HienThiNhap()
        {
            var p = Db.PhieuNhap.FirstOrDefault(x => x.Ma == O(dgvPhieuNhap));
            btnDongYNhap.Enabled = btnTuChoiNhap.Enabled = p != null && p.TrangThai == CHO_DUYET;
            Bang(dgvChiTietNhap, p == null ? new List<object[]>() : p.Dong.Select(x => new object[] { Db.TimQt(x.Qt).Ten, Db.Co.ContainsKey(x.Co) ? Db.Co[x.Co] : x.Co, x.Sl }).ToList());
        }
        // Created by TV3 - 05/12/2026: Nạp lưới phiếu xuất theo bộ lọc.
        private void TaiXuat(string ma)
        {
            busy = true;
            Bang(dgvPhieuXuat, Db.PhieuXuat.Where(p => Loc(cboLocXuat) == "" || p.TrangThai == Loc(cboLocXuat)).OrderBy(p => p.Ma)
                .Select(p => new object[] { p.Ma, p.Dot, p.Kho, Ngay(p.Lap), p.Dong.Count, p.Dong.Sum(x => x.Sl), p.TrangThai }), ma);
            busy = false; HienThiXuat();
        }
        // Created by TV3 - 05/12/2026: Hiển thị chi tiết phiếu xuất đang chọn, gộp theo quân trang và đơn vị.
        private void HienThiXuat()
        {
            var p = Db.PhieuXuat.FirstOrDefault(x => x.Ma == O(dgvPhieuXuat));
            btnDongYXuat.Enabled = btnTuChoiXuat.Enabled = p != null && p.TrangThai == CHO_DUYET;
            Bang(dgvChiTietXuat, p == null ? new List<object[]>() : p.Dong.GroupBy(x => new { x.Qt, x.DonVi }).OrderBy(g => g.Key.Qt).ThenBy(g => g.Key.DonVi)
                .Select(g => new object[] { Db.TimQt(g.Key.Qt).Ten, g.Key.DonVi, g.Select(x => x.Qn).Distinct().Count(), g.Sum(x => x.Sl) }).ToList());
        }
        // Created by TV3 - 05/12/2026: Hỏi lý do từ chối (bắt buộc, tối đa 500 ký tự); trả null nếu hủy.
        private string HoiLyDo(string doiTuong)
        {
            using (var f = new frmLyDo())
            {
                f.DatNoiDung("Từ chối " + doiTuong, "&Lý do từ chối (*)", "Từ chối");
                return f.ShowDialog(this) == DialogResult.OK ? f.LyDo : null;
            }
        }
        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối đợt đang chọn.
        private void XuLyDot(bool dongY)
        {
            var d = Db.TimDot(O(dgvDot)); if (d == null) throw new InvalidOperationException("Chưa chọn đợt.");
            string ly = null; if (!dongY) { ly = HoiLyDo("đợt " + d.Ma); if (ly == null) return; }
            Db.DuyetDot(d, dongY, ly, PhienLamViec.Ma); TaiDot(d.Ma);
            lblTrangThai.Text = (dongY ? "Đã duyệt đợt " : "Đã từ chối đợt ") + d.Ma + ".";
        }
        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối phiếu nhập đang chọn.
        private void XuLyNhap(bool dongY)
        {
            var p = Db.PhieuNhap.FirstOrDefault(x => x.Ma == O(dgvPhieuNhap)); if (p == null) throw new InvalidOperationException("Chưa chọn phiếu nhập.");
            string ly = null; if (!dongY) { ly = HoiLyDo("phiếu nhập " + p.Ma); if (ly == null) return; }
            Db.DuyetPhieuNhap(p, dongY, ly, PhienLamViec.Ma); TaiNhap(p.Ma);
            lblTrangThai.Text = (dongY ? "Đã duyệt phiếu nhập " : "Đã từ chối phiếu nhập ") + p.Ma + ".";
        }
        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối phiếu xuất đang chọn.
        private void XuLyXuat(bool dongY)
        {
            var p = Db.PhieuXuat.FirstOrDefault(x => x.Ma == O(dgvPhieuXuat)); if (p == null) throw new InvalidOperationException("Chưa chọn phiếu xuất.");
            string ly = null; if (!dongY) { ly = HoiLyDo("phiếu xuất " + p.Ma); if (ly == null) return; }
            Db.DuyetPhieuXuat(p, dongY, ly, PhienLamViec.Ma); TaiXuat(p.Ma);
            lblTrangThai.Text = (dongY ? "Đã duyệt phiếu xuất " : "Đã từ chối phiếu xuất ") + p.Ma + ".";
        }
        #endregion
        #region Event
        // Created by TV3 - 05/12/2026: Xử lý sự kiện LocDotEventHandler.
        private void LocDotEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiDot(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện DgvDotSelectionChangedEventHandler.
        private void DgvDotSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvDot)) return; HienThiDot(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnDongYDotClickEventHandler.
        private void BtnDongYDotClickEventHandler(object sender, EventArgs e)
        {
            try { XuLyDot(true); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnTuChoiDotClickEventHandler.
        private void BtnTuChoiDotClickEventHandler(object sender, EventArgs e)
        {
            try { XuLyDot(false); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện LocNhapEventHandler.
        private void LocNhapEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiNhap(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện DgvPhieuNhapSelectionChangedEventHandler.
        private void DgvPhieuNhapSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvPhieuNhap)) return; HienThiNhap(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnDongYNhapClickEventHandler.
        private void BtnDongYNhapClickEventHandler(object sender, EventArgs e)
        {
            try { XuLyNhap(true); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnTuChoiNhapClickEventHandler.
        private void BtnTuChoiNhapClickEventHandler(object sender, EventArgs e)
        {
            try { XuLyNhap(false); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện LocXuatEventHandler.
        private void LocXuatEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiXuat(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện DgvPhieuXuatSelectionChangedEventHandler.
        private void DgvPhieuXuatSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvPhieuXuat)) return; HienThiXuat(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnDongYXuatClickEventHandler.
        private void BtnDongYXuatClickEventHandler(object sender, EventArgs e)
        {
            try { XuLyXuat(true); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnTuChoiXuatClickEventHandler.
        private void BtnTuChoiXuatClickEventHandler(object sender, EventArgs e)
        {
            try { XuLyXuat(false); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
