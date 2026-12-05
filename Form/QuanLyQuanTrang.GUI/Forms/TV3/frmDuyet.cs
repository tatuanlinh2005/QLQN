using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanTrang.BLL;
using QuanLyQuanTrang.DTO;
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
        private static readonly string[] trangThaiDot = { CHO_DUYET, DANG_MO, DANG_MAY, DA_LAP_PHIEU, DA_DONG, TU_CHOI };
        private static readonly string[] trangThaiNhap = { CHO_DUYET, DA_DUYET, DA_NHAP, TU_CHOI };
        private static readonly string[] trangThaiXuat = { CHO_DUYET, DA_DUYET, DA_XUAT, TU_CHOI };
        #endregion

        #region Constructor
        // Created by TV3 - 05/12/2026: Khởi tạo Form.
        public frmDuyet()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try
                {
                    GanPhanTrang(dgvDot, pnlTrangDot, btnDauDot, btnTruocDot, btnSauDot, btnCuoiDot, cboSoDongDot, lblTrangDot, HienThiDot);
                    GanPhanTrang(dgvPhieuNhap, pnlTrangPhieuNhap, btnDauPhieuNhap, btnTruocPhieuNhap, btnSauPhieuNhap, btnCuoiPhieuNhap, cboSoDongPhieuNhap, lblTrangPhieuNhap, HienThiNhap);
                    GanPhanTrang(dgvChiTietNhap, pnlTrangChiTietNhap, btnDauChiTietNhap, btnTruocChiTietNhap, btnSauChiTietNhap, btnCuoiChiTietNhap, cboSoDongChiTietNhap, lblTrangChiTietNhap);
                    GanPhanTrang(dgvPhieuXuat, pnlTrangPhieuXuat, btnDauPhieuXuat, btnTruocPhieuXuat, btnSauPhieuXuat, btnCuoiPhieuXuat, cboSoDongPhieuXuat, lblTrangPhieuXuat, HienThiXuat);
                    GanPhanTrang(dgvChiTietXuat, pnlTrangChiTietXuat, btnDauChiTietXuat, btnTruocChiTietXuat, btnSauChiTietXuat, btnCuoiChiTietXuat, cboSoDongChiTietXuat, lblTrangChiTietXuat);
                    busy = true;
                    Nap(cboLocDot, trangThaiDot, true, CHO_DUYET);
                    Nap(cboLocNhap, trangThaiNhap, true, CHO_DUYET);
                    Nap(cboLocXuat, trangThaiXuat, true, CHO_DUYET);
                    busy = false;
                    TaiDot(null);
                    TaiNhap(null);
                    TaiXuat(null);
                    CapNhatNut();
                }
                catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion

        #region Method/Function
        private string TenNguoi(string ma)
        {
            if (String.IsNullOrEmpty(ma)) return "—";
            var tk = Db.DsTaiKhoan.FirstOrDefault(t => t.Ma == ma);
            return tk == null ? ma : tk.HoTen + " (" + ma + ")";
        }

        private string TenKho(string ma)
        {
            string ten;
            return !String.IsNullOrEmpty(ma) && Db.Kho.TryGetValue(ma, out ten) ? ma + " – " + ten : (ma ?? "—");
        }

        private string TenNcc(string ma)
        {
            string ten;
            return !String.IsNullOrEmpty(ma) && Db.Ncc.TryGetValue(ma, out ten) ? ma + " – " + ten : (ma ?? "—");
        }

        private string TenDv(string ma)
        {
            string ten;
            return !String.IsNullOrEmpty(ma) && Db.DonVi.TryGetValue(ma, out ten) ? ma + " (" + ten + ")" : (ma ?? "");
        }

        private string TenQt(string ma)
        {
            var q = Db.QuanTrang.FirstOrDefault(x => x.Ma == ma);
            return q == null ? ma : q.Ten;
        }

        private string TenCo(string ma)
        {
            string ten;
            return !String.IsNullOrEmpty(ma) && Db.Co.TryGetValue(ma, out ten) ? ten : (ma ?? "");
        }

        // Created by TV3 - 05/12/2026: Nạp lưới đợt theo bộ lọc và từ khóa.
        private void TaiDot(string ma)
        {
            busy = true;
            string loc = Ma(cboLocDot), q = txtTimDot.Text.Trim();
            Bang(dgvDot, Db.Dot
                .Where(d => (loc == "" || d.TrangThai == loc) && (q == "" || Tim(d.Ma + " " + d.Ten, q)))
                .OrderBy(d => d.Ma)
                .Select(d => new object[] { d.Ma, d.Ten, d.Loai, d.Kho, Ngay(d.Han), Ngay(d.Hen), d.TrangThai }), ma);
            busy = false;
            HienThiDot();
        }

        // Created by TV3 - 05/12/2026: Hiển thị chi tiết đợt đang chọn.
        private void HienThiDot()
        {
            var d = Db.TimDot(O(dgvDot));
            if (d == null)
            {
                txtChiTietDot.Clear();
            }
            else
            {
                txtChiTietDot.Text =
                    "Mã đợt: " + d.Ma + "  |  Loại: " + d.Loai + (d.Ncc != "" ? " – NCC: " + TenNcc(d.Ncc) : "") + Environment.NewLine +
                    "Kho: " + TenKho(d.Kho) + "  |  Hạn tổng hợp: " + Ngay(d.Han) + "  |  Hẹn cấp phát: " + Ngay(d.Hen) + Environment.NewLine +
                    "Người tạo: " + TenNguoi(d.NguoiTao) +
                    (!String.IsNullOrEmpty(d.NguoiDuyet) ? "  |  Người duyệt: " + TenNguoi(d.NguoiDuyet) : "") +
                    "  |  Trạng thái: " + d.TrangThai + Environment.NewLine +
                    "Đơn vị (" + d.DonVi.Count + "): " + String.Join(", ", d.DonVi.Select(TenDv)) + Environment.NewLine +
                    "Quân trang (" + d.QuanTrang.Count + "): " + String.Join(", ", d.QuanTrang.Select(q => q + " – " + TenQt(q))) +
                    (!String.IsNullOrWhiteSpace(d.LyDo) ? Environment.NewLine + (d.TrangThai == TU_CHOI ? "Lý do từ chối: " : "Ghi chú / Lý do đóng: ") + d.LyDo : "");
            }
            if (tabDuyet.SelectedTab == tabDot) CapNhatNut();
        }

        // Created by TV3 - 05/12/2026: Nạp lưới phiếu nhập theo bộ lọc và từ khóa.
        private void TaiNhap(string ma)
        {
            busy = true;
            string loc = Ma(cboLocNhap), q = txtTimNhap.Text.Trim();
            Bang(dgvPhieuNhap, Db.PhieuNhap
                .Where(p => (loc == "" || p.TrangThai == loc) && (q == "" || Tim(p.Ma + " " + p.Dot + " " + p.Ncc, q)))
                .OrderBy(p => p.Ma)
                .Select(p => new object[] { p.Ma, p.Loai, p.Dot == "" ? "—" : p.Dot, p.Kho, p.Ncc, Ngay(p.Lap), p.TrangThai }), ma);
            busy = false;
            HienThiNhap();
        }

        // Created by TV3 - 05/12/2026: Hiển thị chi tiết phiếu nhập đang chọn.
        private void HienThiNhap()
        {
            var p = Db.PhieuNhap.FirstOrDefault(x => x.Ma == O(dgvPhieuNhap));
            lblThongTinNhap.Text = p == null ? "" :
                "Người lập: " + TenNguoi(p.NguoiLap) +
                (p.Duyet.HasValue ? "  |  Duyệt: " + TenNguoi(p.NguoiDuyet) + " (" + Ngay(p.Duyet) + ")" : "") +
                (p.TrangThai == TU_CHOI && !String.IsNullOrWhiteSpace(p.LyDo) ? "  |  Lý do: " + p.LyDo : "");
            Bang(dgvChiTietNhap, p == null ? new List<object[]>() : p.Dong.Select(x => new object[] { TenQt(x.Qt), TenCo(x.Co), x.Sl }).ToList());
            if (tabDuyet.SelectedTab == tabNhap) CapNhatNut();
        }

        // Created by TV3 - 05/12/2026: Nạp lưới phiếu xuất theo bộ lọc và từ khóa.
        private void TaiXuat(string ma)
        {
            busy = true;
            string loc = Ma(cboLocXuat), q = txtTimXuat.Text.Trim();
            Bang(dgvPhieuXuat, Db.PhieuXuat
                .Where(p => (loc == "" || p.TrangThai == loc) && (q == "" || Tim(p.Ma + " " + p.Dot, q)))
                .OrderBy(p => p.Ma)
                .Select(p => new object[] { p.Ma, p.Dot, p.Kho, Ngay(p.Lap), p.Dong.Count, p.Dong.Sum(x => x.Sl), p.TrangThai }), ma);
            busy = false;
            HienThiXuat();
        }

        // Created by TV3 - 05/12/2026: Hiển thị chi tiết phiếu xuất đang chọn, gộp theo quân trang và đơn vị.
        private void HienThiXuat()
        {
            var p = Db.PhieuXuat.FirstOrDefault(x => x.Ma == O(dgvPhieuXuat));
            lblThongTinXuat.Text = p == null ? "" :
                "Người lập: " + TenNguoi(p.NguoiLap) +
                (p.Duyet.HasValue ? "  |  Duyệt: " + TenNguoi(p.NguoiDuyet) + " (" + Ngay(p.Duyet) + ")" : "") +
                (p.TrangThai == TU_CHOI && !String.IsNullOrWhiteSpace(p.LyDo) ? "  |  Lý do: " + p.LyDo : "");
            Bang(dgvChiTietXuat, p == null ? new List<object[]>() : p.Dong
                .GroupBy(x => new { x.Qt, x.DonVi })
                .OrderBy(g => g.Key.Qt).ThenBy(g => g.Key.DonVi)
                .Select(g => new object[] { TenQt(g.Key.Qt), g.Key.DonVi, g.Select(x => x.Qn).Distinct().Count(), g.Sum(x => x.Sl) }).ToList());
            if (tabDuyet.SelectedTab == tabXuat) CapNhatNut();
        }

        // Created by TV3 - 05/12/2026: Bật/tắt nút Đồng ý và Từ chối theo vai trò TBQN và trạng thái Chờ duyệt.
        private void CapNhatNut()
        {
            bool laTruongBan = PhienLamViec.MaVaiTro == VaiTro.TBQN;
            bool choDuyet = false;
            string moTa = "";
            if (tabDuyet.SelectedTab == tabDot)
            {
                var d = Db.TimDot(O(dgvDot));
                choDuyet = d != null && d.TrangThai == CHO_DUYET;
                moTa = d == null ? "Không có đợt nào." : "Đợt " + d.Ma + " (" + d.TrangThai + ").";
            }
            else if (tabDuyet.SelectedTab == tabNhap)
            {
                var p = Db.PhieuNhap.FirstOrDefault(x => x.Ma == O(dgvPhieuNhap));
                choDuyet = p != null && p.TrangThai == CHO_DUYET;
                moTa = p == null ? "Không có phiếu nhập nào." : "Phiếu nhập " + p.Ma + " (" + p.TrangThai + ").";
            }
            else
            {
                var p = Db.PhieuXuat.FirstOrDefault(x => x.Ma == O(dgvPhieuXuat));
                choDuyet = p != null && p.TrangThai == CHO_DUYET;
                moTa = p == null ? "Không có phiếu xuất nào." : "Phiếu xuất " + p.Ma + " (" + p.TrangThai + ").";
            }
            btnDongY.Enabled = btnTuChoi.Enabled = laTruongBan && choDuyet;
            lblTrangThai.Text = laTruongBan ? moTa : moTa + " Chỉ Trưởng ban Quân nhu mới có quyền duyệt.";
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

        // Created by TV3 - 05/12/2026: Duyệt hoặc từ chối đối tượng ở tab đang mở.
        private void XuLy(bool dongY)
        {
            if (tabDuyet.SelectedTab == tabDot)
            {
                var d = Db.TimDot(O(dgvDot));
                if (d == null) throw new InvalidOperationException("Chưa chọn đợt.");
                string ly = null;
                if (dongY) { if (!XacNhan("Đồng ý duyệt đợt " + d.Ma + "?")) return; }
                else { ly = HoiLyDo("đợt " + d.Ma); if (ly == null) return; }
                Db.DuyetDot(d, dongY, ly, PhienLamViec.Ma);
                TaiDot(d.Ma);
                string kq = (dongY ? "Đã duyệt đợt " : "Đã từ chối đợt ") + d.Ma + ".";
                lblTrangThai.Text = kq;
                Bao(kq);
            }
            else if (tabDuyet.SelectedTab == tabNhap)
            {
                var p = Db.PhieuNhap.FirstOrDefault(x => x.Ma == O(dgvPhieuNhap));
                if (p == null) throw new InvalidOperationException("Chưa chọn phiếu nhập.");
                string ly = null;
                if (dongY) { if (!XacNhan("Đồng ý duyệt phiếu nhập " + p.Ma + "?")) return; }
                else { ly = HoiLyDo("phiếu nhập " + p.Ma); if (ly == null) return; }
                Db.DuyetPhieuNhap(p, dongY, ly, PhienLamViec.Ma);
                TaiNhap(p.Ma);
                string kq = (dongY ? "Đã duyệt phiếu nhập " : "Đã từ chối phiếu nhập ") + p.Ma + ".";
                lblTrangThai.Text = kq;
                Bao(kq);
            }
            else
            {
                var p = Db.PhieuXuat.FirstOrDefault(x => x.Ma == O(dgvPhieuXuat));
                if (p == null) throw new InvalidOperationException("Chưa chọn phiếu xuất.");
                string ly = null;
                if (dongY) { if (!XacNhan("Đồng ý duyệt phiếu xuất " + p.Ma + "?")) return; }
                else { ly = HoiLyDo("phiếu xuất " + p.Ma); if (ly == null) return; }
                Db.DuyetPhieuXuat(p, dongY, ly, PhienLamViec.Ma);
                TaiXuat(p.Ma);
                string kq = (dongY ? "Đã duyệt phiếu xuất " : "Đã từ chối phiếu xuất ") + p.Ma + ".";
                lblTrangThai.Text = kq;
                Bao(kq);
            }
        }
        #endregion

        #region Event
        private void LocDotEventHandler(object sender, EventArgs e)
        {
            try { if (!busy) TaiDot(null); }
            catch (Exception ex) { Loi(ex); }
        }
        private void DgvDotSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (!busy && !DangVeTrang(dgvDot)) HienThiDot(); }
            catch (Exception ex) { Loi(ex); }
        }
        private void LocNhapEventHandler(object sender, EventArgs e)
        {
            try { if (!busy) TaiNhap(null); }
            catch (Exception ex) { Loi(ex); }
        }
        private void DgvPhieuNhapSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (!busy && !DangVeTrang(dgvPhieuNhap)) HienThiNhap(); }
            catch (Exception ex) { Loi(ex); }
        }
        private void LocXuatEventHandler(object sender, EventArgs e)
        {
            try { if (!busy) TaiXuat(null); }
            catch (Exception ex) { Loi(ex); }
        }
        private void DgvPhieuXuatSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (!busy && !DangVeTrang(dgvPhieuXuat)) HienThiXuat(); }
            catch (Exception ex) { Loi(ex); }
        }
        private void TabDuyetSelectedIndexChangedEventHandler(object sender, EventArgs e)
        {
            try { CapNhatNut(); }
            catch (Exception ex) { Loi(ex); }
        }
        private void BtnTaiLaiClickEventHandler(object sender, EventArgs e)
        {
            try
            {
                if (Db.DungSql) Db.LamMoi();
                TaiDot(O(dgvDot));
                TaiNhap(O(dgvPhieuNhap));
                TaiXuat(O(dgvPhieuXuat));
            }
            catch (Exception ex) { Loi(ex); }
        }
        private void BtnDongYClickEventHandler(object sender, EventArgs e)
        {
            try { XuLy(true); }
            catch (Exception ex) { Loi(ex); }
        }
        private void BtnTuChoiClickEventHandler(object sender, EventArgs e)
        {
            try { XuLy(false); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
