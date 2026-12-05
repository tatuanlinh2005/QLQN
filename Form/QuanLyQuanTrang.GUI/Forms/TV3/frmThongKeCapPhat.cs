using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanTrang.BLL;
using QuanLyQuanTrang.DTO;
using static QuanLyQuanTrang.GUI.TienIch;

namespace QuanLyQuanTrang.GUI
{
    // Mục đích: Thống kê thực cấp, niên hạn, may đo và tiến độ (nối sp_ThongKeCapPhat). Người lập: TV3.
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
                try
                {
                    GanPhanTrang(dgvTheoDot, pnlTrangTheoDot, btnDauTheoDot, btnTruocTheoDot, btnSauTheoDot, btnCuoiTheoDot, cboSoDongTheoDot, lblTrangTheoDot);
                    GanPhanTrang(dgvTheoDonVi, pnlTrangTheoDonVi, btnDauTheoDonVi, btnTruocTheoDonVi, btnSauTheoDonVi, btnCuoiTheoDonVi, cboSoDongTheoDonVi, lblTrangTheoDonVi);
                    GanPhanTrang(dgvTheoQuanTrang, pnlTrangTheoQuanTrang, btnDauTheoQuanTrang, btnTruocTheoQuanTrang, btnSauTheoQuanTrang, btnCuoiTheoQuanTrang, cboSoDongTheoQuanTrang, lblTrangTheoQuanTrang);
                    GanPhanTrang(dgvNienHan, pnlTrangNienHan, btnDauNienHan, btnTruocNienHan, btnSauNienHan, btnCuoiNienHan, cboSoDongNienHan, lblTrangNienHan);
                    GanPhanTrang(dgvMayDo, pnlTrangMayDo, btnDauMayDo, btnTruocMayDo, btnSauMayDo, btnCuoiMayDo, cboSoDongMayDo, lblTrangMayDo);
                    GanPhanTrang(dgvTienDo, pnlTrangTienDo, btnDauTienDo, btnTruocTienDo, btnSauTienDo, btnCuoiTienDo, cboSoDongTienDo, lblTrangTienDo);
                    KhoiTao();
                }
                catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion

        #region Method/Function
        private string TenDv(string ma)
        {
            string ten;
            return !String.IsNullOrEmpty(ma) && Db.DonVi.TryGetValue(ma, out ten) ? ten : (ma ?? "");
        }

        private string TenCo(string ma)
        {
            string ten;
            return !String.IsNullOrEmpty(ma) && Db.Co.TryGetValue(ma, out ten) ? ten : (ma ?? "");
        }

        private QuanTrang TimQtAnToan(string ma)
        {
            return Db.QuanTrang.FirstOrDefault(q => q.Ma == ma) ?? new QuanTrang { Ma = ma, Ten = ma, Dvt = "" };
        }

        private string TenQnAnToan(string ma)
        {
            var qn = Db.QuanNhan.FirstOrDefault(q => q.Ma == ma);
            return qn == null ? ma : qn.Ten;
        }

        // Created by TV3 - 05/12/2026: Nạp bộ lọc theo dữ liệu chung.
        private void KhoiTao()
        {
            busy = true;
            Nap(cboDotCapPhat, Db.Dot.OrderBy(d => d.Ma).Select(d => new KeyValuePair<string, string>(d.Ma, d.Ma + " – " + d.Ten)), true);
            Nap(cboDonVi, Db.DonVi.OrderBy(d => d.Key).Select(d => new KeyValuePair<string, string>(d.Key, d.Key + " – " + d.Value)), true);
            Nap(cboQuanTrang, Db.QuanTrang.OrderBy(q => q.Ma).Select(q => new KeyValuePair<string, string>(q.Ma, q.Ten)), true);
            Nap(cboLoaiDot, new[] { "Định kỳ", "May đo" }, true);
            dtpTuNgay.Value = new DateTime(Db.Ngay.Year - 2, 1, 1);
            dtpDenNgay.Value = Db.Ngay.Date;
            dtpNgayTraCuu.Value = Db.Ngay.Date;
            updSoNgayCanhBao.Value = 30;
            busy = false;
            ThongKe();
        }

        // Created by TV3 - 05/12/2026: Phân nhóm niên hạn tính tại ngày tra cứu.
        private string TinhTrang(LichSu h)
        {
            DateTime ngay = dtpNgayTraCuu.Value.Date;
            return h.HetHan.Date <= ngay ? "Hết hạn"
                : h.HetHan.Date <= ngay.AddDays((double)updSoNgayCanhBao.Value) ? "Sắp hết"
                : "Còn hạn";
        }

        // Created by TV3 - 05/12/2026: Áp dụng bộ lọc thực cấp theo đợt, đơn vị, mặt hàng và thời gian.
        private void ThongKe()
        {
            bool snapshot = tabBaoCaoCapPhat.SelectedTab == tabMayDo || tabBaoCaoCapPhat.SelectedTab == tabTienDo;
            bool han = tabBaoCaoCapPhat.SelectedTab == tabNienHan;
            dtpTuNgay.Enabled = dtpDenNgay.Enabled = cboDonVi.Enabled = !snapshot;
            cboQuanTrang.Enabled = !snapshot || tabBaoCaoCapPhat.SelectedTab == tabMayDo;
            cboLoaiDot.Enabled = tabBaoCaoCapPhat.SelectedTab != tabMayDo;
            dtpNgayTraCuu.Enabled = updSoNgayCanhBao.Enabled = han;
            btnXemChiTiet.Enabled = !snapshot;
            lblPhamVi.Text = snapshot ? "Trạng thái hiện tại; không lọc ngày xuất/đơn vị." : "Chỉ tính phiếu đã xuất kho.";

            DateTime tu = dtpTuNgay.Value.Date, den = dtpDenNgay.Value.Date;
            if (!snapshot && tu > den) throw new InvalidOperationException("Từ ngày không được sau đến ngày.");

            string maDot = Ma(cboDotCapPhat), maDv = Ma(cboDonVi), maQt = Ma(cboQuanTrang), loaiDot = Ma(cboLoaiDot);
            var dvTap = maDv == "" ? null : Db.TapDonViCon(maDv);

            filtered = Db.LichSu().Where(h =>
            {
                if (h.Nhan.Date < tu || h.Nhan.Date > den) return false;
                if (maDot != "" && h.Phieu.Dot != maDot) return false;
                if (dvTap != null && !dvTap.Contains(h.Dong.DonVi)) return false;
                if (maQt != "" && h.Dong.Qt != maQt) return false;
                if (loaiDot != "")
                {
                    var d = Db.TimDot(h.Phieu.Dot);
                    if (d == null || d.Loai != loaiDot) return false;
                }
                return true;
            }).ToList();

            var a = han ? filtered.Where(h => h.Nhan.Date <= dtpNgayTraCuu.Value.Date).ToList() : filtered;
            lblSoPhieu.Text = a.Select(h => h.Phieu.Ma).Distinct().Count().ToString();
            lblSoQuanNhan.Text = a.Select(h => h.Dong.Qn).Distinct().Count().ToString();
            lblSoLichSu.Text = a.Count.ToString();
            pnlPhieu.Visible = pnlQuanNhan.Visible = pnlLichSu.Visible = !snapshot;

            Bang(dgvTheoDot, filtered.GroupBy(h => new { h.Phieu.Dot, h.Dong.Qt })
                .OrderBy(g => g.Key.Dot).ThenBy(g => g.Key.Qt)
                .Select(g =>
                {
                    var d = Db.TimDot(g.Key.Dot);
                    var qt = TimQtAnToan(g.Key.Qt);
                    return new object[] { g.Key.Dot, d == null ? g.Key.Dot : d.Ten, g.Key.Qt, qt.Ten, qt.Dvt, g.Sum(h => h.Dong.Sl), g.Select(h => h.Dong.Qn).Distinct().Count() };
                }));

            if (!snapshot && maDot == "" && loaiDot == "")
            {
                var spRows = Db.ThongKeCapPhat(tu, den, maDv)
                    .Where(r => maQt == "" || Convert.ToString(r[2]) == maQt)
                    .Select(r => new object[] { r[0], r[1], r[2], r[3], r[4], r[5], r[6] });
                Bang(dgvTheoDonVi, spRows);
            }
            else
            {
                Bang(dgvTheoDonVi, filtered.GroupBy(h => new { h.Dong.DonVi, h.Dong.Qt })
                    .OrderBy(g => g.Key.DonVi).ThenBy(g => g.Key.Qt)
                    .Select(g =>
                    {
                        var qt = TimQtAnToan(g.Key.Qt);
                        return new object[] { g.Key.DonVi, TenDv(g.Key.DonVi), g.Key.Qt, qt.Ten, qt.Dvt, g.Sum(h => h.Dong.Sl), g.Select(h => h.Dong.Qn).Distinct().Count() };
                    }));
            }

            Bang(dgvTheoQuanTrang, filtered.GroupBy(h => new { h.Dong.Qt, Co = h.Dong.Co ?? "" })
                .OrderBy(g => g.Key.Qt).ThenBy(g => g.Key.Co)
                .Select(g =>
                {
                    var qt = TimQtAnToan(g.Key.Qt);
                    return new object[] { g.Key.Qt, qt.Ten, TenCo(g.Key.Co), qt.Dvt, g.Sum(h => h.Dong.Sl), g.Select(h => h.Dong.Qn).Distinct().Count() };
                }));

            Bang(dgvNienHan, filtered.Where(h => h.Nhan.Date <= dtpNgayTraCuu.Value.Date)
                .GroupBy(h => h.Dong.Qt)
                .OrderBy(g => g.Key)
                .Select(g =>
                {
                    var qt = TimQtAnToan(g.Key);
                    return new object[] { g.Key, qt.Ten, qt.Dvt, g.Where(h => TinhTrang(h) == "Còn hạn").Sum(h => h.Dong.Sl), g.Where(h => TinhTrang(h) == "Sắp hết").Sum(h => h.Dong.Sl), g.Where(h => TinhTrang(h) == "Hết hạn").Sum(h => h.Dong.Sl) };
                }));

            var dts = Db.Dot.Where(d => maDot == "" || d.Ma == maDot);
            Bang(dgvMayDo, dts.Where(d => d.Loai == "May đo" && d.Chot.HasValue).SelectMany(d =>
                Db.Nguon(d).Where(n => maQt == "" || n.Qt == maQt).GroupBy(n => n.Qt).Select(g =>
                {
                    int need = g.Sum(x => x.Sl), nhap = Db.DaNhapMay(d, g.Key), cap = Db.DaXuatMay(d, g.Key);
                    var qt = TimQtAnToan(g.Key);
                    return new object[] { d.Ma, d.Ncc, qt.Ten, qt.Dvt, need, nhap, cap, need - cap };
                })));

            Bang(dgvTienDo, dts.Where(d => loaiDot == "" || d.Loai == loaiDot).Select(d =>
            {
                var pn = Db.TimPn(d.Ma);
                var px = Db.TimPx(d.Ma);
                return new object[] { d.Ma, d.Ten, d.Loai, d.TrangThai, Db.SoDaGui(d) + "/" + d.DonVi.Count, pn == null ? "—" : pn.Ma + " • " + pn.TrangThai, px == null ? "—" : px.Ma + " • " + px.TrangThai };
            }));

            var qtChart = maQt;
            if (qtChart == "") qtChart = filtered.Select(h => h.Dong.Qt).OrderBy(q => q).FirstOrDefault();
            chtThongKe.Series["DaCap"].Points.Clear();
            if (!String.IsNullOrEmpty(qtChart))
            {
                var q = TimQtAnToan(qtChart);
                lblBieuDo.Text = q.Ten + " (" + q.Dvt + ")";
                foreach (var g in filtered.Where(h => h.Dong.Qt == qtChart).GroupBy(h => h.Phieu.Dot).OrderBy(g => g.Key))
                    chtThongKe.Series["DaCap"].Points.AddXY(g.Key, g.Sum(h => h.Dong.Sl));
            }
            else
            {
                lblBieuDo.Text = "Không có kết quả cấp phát";
            }

            lblThongBao.Text = snapshot
                ? (Db.DungSql ? "Số liệu hiện tại ngày " + Ngay(Db.Ngay) + "." : "Dữ liệu tại ngày demo " + Ngay(Db.Ngay) + ".")
                : han
                    ? "Dòng lịch sử: còn hạn " + a.Count(h => TinhTrang(h) == "Còn hạn") + ", sắp hết " + a.Count(h => TinhTrang(h) == "Sắp hết") + ", hết hạn " + a.Count(h => TinhTrang(h) == "Hết hạn") + "."
                    : "Đã lọc " + filtered.Count + " dòng lịch sử thực cấp.";
        }

        // Created by TV3 - 05/12/2026: Lấy bảng thống kê hiện tại.
        private DataGridView BangHienTai()
        {
            switch (tabBaoCaoCapPhat.SelectedTab.Name)
            {
                case "tabDot": return dgvTheoDot;
                case "tabDonVi": return dgvTheoDonVi;
                case "tabQuanTrang": return dgvTheoQuanTrang;
                case "tabNienHan": return dgvNienHan;
                case "tabMayDo": return dgvMayDo;
                default: return dgvTienDo;
            }
        }

        // Created by TV3 - 05/12/2026: Drill-down theo dòng đang chọn.
        private void ChiTiet()
        {
            var g = BangHienTai();
            if (g.CurrentRow == null) return;
            IEnumerable<LichSu> a = filtered;
            string ma = O(g);
            if (g == dgvTheoDot) a = a.Where(h => h.Phieu.Dot == ma && h.Dong.Qt == O(g, 2));
            else if (g == dgvTheoDonVi) a = a.Where(h => h.Dong.DonVi == ma && h.Dong.Qt == O(g, 2));
            else if (g == dgvTheoQuanTrang) a = a.Where(h => h.Dong.Qt == ma && TenCo(h.Dong.Co) == O(g, 2));
            else if (g == dgvNienHan) a = a.Where(h => h.Dong.Qt == ma && h.Nhan.Date <= dtpNgayTraCuu.Value.Date);
            else return;

            using (var f = new frmChiTietBaoCao())
            {
                f.HienThi(a.Select(h => new object[]
                {
                    h.Phieu.Ma,
                    h.Dong.Qn,
                    TenQnAnToan(h.Dong.Qn),
                    h.Dong.DonVi,
                    TimQtAnToan(h.Dong.Qt).Ten,
                    TenCo(h.Dong.Co),
                    h.Dong.Sl,
                    Ngay(h.Nhan),
                    Ngay(h.HetHan),
                    h.Nhan.Date > dtpNgayTraCuu.Value.Date ? "Chưa nhận" : TinhTrang(h)
                }));
                f.ShowDialog(this);
            }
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
            try
            {
                if (Db.DungSql) Db.LamMoi();
                KhoiTao();
            }
            catch (Exception ex) { Loi(ex); }
        }

        // Created by TV3 - 05/12/2026: Xử lý sự kiện ChonTabEventHandler.
        private void ChonTabEventHandler(object sender, EventArgs e)
        {
            try { if (!busy) ThongKe(); }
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
            try { Xuat(BangHienTai(), "BaoCaoCapPhat"); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
