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
    // Mục đích: Xem và thêm phiên bản tiêu chuẩn, tra tiêu chuẩn hiệu lực theo ngày. Người lập: TV3.
    public partial class frmTieuChuan : Form
    {
        #region Declaration
        private readonly TV3BLL Db = new TV3BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV3 - 05/12/2026: Khởi tạo Form.
        public frmTieuChuan()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvTieuChuan, pnlTrangTieuChuan, btnDauTieuChuan, btnTruocTieuChuan, btnSauTieuChuan, btnCuoiTieuChuan, cboSoDongTieuChuan, lblTrangTieuChuan);
                    busy = true; Nap(cboLocQuanTrang, Db.QuanTrang.Select(q => new KeyValuePair<string, string>(q.Ma, q.Ten)), true); Nap(cboLocDoiTuong, Db.DsDoiTuong, true);
                    Nap(cboQuanTrang, Db.QuanTrang.Select(q => new KeyValuePair<string, string>(q.Ma, q.Ten))); Nap(cboDoiTuong, Db.DsDoiTuong); busy = false;
                    dtpTuNgay.Value = dtpDenNgay.Value = dtpNgayXem.Value = Db.Ngay; dtpDenNgay.Enabled = false; btnKetThuc.Enabled = false;
                    TaiBang(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV3 - 05/12/2026: Nạp lưới phiên bản tiêu chuẩn theo bộ lọc.
        private void TaiBang(string ma)
        {
            DateTime hom = Db.Ngay.Date;
            busy = true;
            Bang(dgvTieuChuan, Db.DsTieuChuan.Where(t => (Ma(cboLocQuanTrang) == "" || t.Qt == Ma(cboLocQuanTrang)) && (Ma(cboLocDoiTuong) == "" || t.DoiTuong == Ma(cboLocDoiTuong)))
                .OrderBy(t => t.Qt).ThenBy(t => t.DoiTuong).ThenBy(t => t.Tu)
                .Select(t => new object[] { t.Ma, Db.TimQt(t.Qt).Ten, Db.DsDoiTuong[t.DoiTuong], t.SoLuong, t.NienHan, Ngay(t.Tu), t.Den.HasValue ? Ngay(t.Den) : "—",
                    t.Tu.Date <= hom && (!t.Den.HasValue || t.Den.Value.Date >= hom) ? "Hiệu lực" : "Không" }), ma);
            busy = false;
        }
        #endregion
        #region Event
        // Created by TV3 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện DgvTieuChuanSelectionChangedEventHandler.
        private void DgvTieuChuanSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvTieuChuan)) return; btnKetThuc.Enabled = Db.DsTieuChuan.Any(t => t.Ma == O(dgvTieuChuan) && !t.Den.HasValue); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện ChkCoDenCheckedChangedEventHandler.
        private void ChkCoDenCheckedChangedEventHandler(object sender, EventArgs e)
        {
            try { dtpDenNgay.Enabled = chkCoDen.Checked; }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnThemClickEventHandler.
        private void BtnThemClickEventHandler(object sender, EventArgs e)
        {
            try { Db.ThemTieuChuan(Ma(cboQuanTrang), Ma(cboDoiTuong), (int)nudSoLuong.Value, (int)nudNienHan.Value, dtpTuNgay.Value.Date, chkCoDen.Checked ? (DateTime?)dtpDenNgay.Value.Date : null);
            TaiBang(null); lblTrangThai.Text = "Đã thêm phiên bản tiêu chuẩn."; }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnKetThucClickEventHandler.
        private void BtnKetThucClickEventHandler(object sender, EventArgs e)
        {
            try { string ma = O(dgvTieuChuan); if (ma == "") throw new InvalidOperationException("Chưa chọn phiên bản.");
            if (!XacNhan("Kết thúc phiên bản " + ma + " vào ngày " + Ngay(dtpDenNgay.Value.Date) + " (lấy theo ô Đến ngày).")) return;
            Db.KetThucTieuChuan(ma, dtpDenNgay.Value.Date); TaiBang(ma); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnXemClickEventHandler.
        private void BtnXemClickEventHandler(object sender, EventArgs e)
        {
            try { var sb = new System.Text.StringBuilder(); DateTime ngay = dtpNgayXem.Value.Date;
            foreach (var q in Db.QuanTrang.OrderBy(x => x.Ma))
                foreach (var d in Db.DsDoiTuong.OrderBy(x => x.Key))
                {
                    var t = Db.HieuLuc(q.Ma, d.Key, ngay);
                    sb.AppendLine(q.Ten + " – " + d.Value + ": " + (t == null ? "không có tiêu chuẩn hiệu lực" : t.SoLuong + " " + q.Dvt + ", niên hạn " + t.NienHan + " tháng (" + t.Ma + ")"));
                }
            txtKetQua.Text = sb.ToString(); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
