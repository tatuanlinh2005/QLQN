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
    // Mục đích: Thêm, sửa, tìm quân nhân của đơn vị. Người lập: TV1.
    public partial class frmQuanNhan : Form
    {
        #region Declaration
        private readonly TV1BLL Db = new TV1BLL();
        private bool busy;
        private bool them = true;
        #endregion
        #region Constructor
        // Created by TV1 - 05/12/2026: Khởi tạo Form.
        public frmQuanNhan()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvQuanNhan, pnlTrangQuanNhan, btnDauQuanNhan, btnTruocQuanNhan, btnSauQuanNhan, btnCuoiQuanNhan, cboSoDongQuanNhan, lblTrangQuanNhan);
                    if (PhienLamViec.MaVaiTro != VaiTro.HV || !Db.DonVi.ContainsKey(PhienLamViec.MaDonVi)) throw new InvalidOperationException("Form này dành cho cán bộ đơn vị.");
                    Nap(cboDoiTuong, Db.DsDoiTuong);
                    txtDonVi.Text = Db.DonVi[PhienLamViec.MaDonVi] + " (" + PhienLamViec.MaDonVi + ")";
                    TaiDanhSach(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV1 - 05/12/2026: Nạp lưới quân nhân của đơn vị theo ô tìm kiếm.
        private void TaiDanhSach(string ma)
        {
            busy = true;
            Bang(dgvQuanNhan, Db.QuanNhanDonVi(PhienLamViec.MaDonVi).Where(q => Tim(q.Ma + " " + q.Ten, txtTimKiem.Text)).OrderBy(q => q.Ma)
                .Select(q => new object[] { q.Ma, q.Ten, Ngay(q.NgaySinh), q.CapBac, q.ChucVu, Db.DsDoiTuong[q.DoiTuong] }), ma);
            busy = false;
            HienThi(Db.QuanNhan.FirstOrDefault(q => q.Ma == O(dgvQuanNhan)));
            lblTrangThai.Text = "Đơn vị " + PhienLamViec.MaDonVi + ": " + Db.QuanNhanDonVi(PhienLamViec.MaDonVi).Count() + " quân nhân.";
        }
        // Created by TV1 - 05/12/2026: Đưa quân nhân đang chọn lên vùng nhập (chế độ sửa).
        private void HienThi(QuanNhan q)
        {
            if (q == null) { Moi(); return; }
            them = false; txtMaQuanNhan.ReadOnly = true; txtMaQuanNhan.Text = q.Ma; txtHoTen.Text = q.Ten;
            dtpNgaySinh.Value = q.NgaySinh ?? new DateTime(2000, 1, 1); txtCapBac.Text = q.CapBac; txtChucVu.Text = q.ChucVu; Chon(cboDoiTuong, q.DoiTuong);
        }
        // Created by TV1 - 05/12/2026: Xóa trắng vùng nhập để thêm quân nhân mới.
        private void Moi()
        {
            them = true; txtMaQuanNhan.ReadOnly = false; txtMaQuanNhan.Clear(); txtHoTen.Clear(); txtCapBac.Clear(); txtChucVu.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1); if (cboDoiTuong.Items.Count > 0) cboDoiTuong.SelectedIndex = 0; txtMaQuanNhan.Focus();
        }
        #endregion
        #region Event
        // Created by TV1 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiDanhSach(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện DgvQuanNhanSelectionChangedEventHandler.
        private void DgvQuanNhanSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvQuanNhan)) return; HienThi(Db.QuanNhan.FirstOrDefault(q => q.Ma == O(dgvQuanNhan))); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện BtnMoiClickEventHandler.
        private void BtnMoiClickEventHandler(object sender, EventArgs e)
        {
            try { Moi(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện BtnLuuClickEventHandler.
        private void BtnLuuClickEventHandler(object sender, EventArgs e)
        {
            try { string ma = txtMaQuanNhan.Text.Trim().ToUpperInvariant(); bool laThem = them;
            if (them) Db.ThemQuanNhan(PhienLamViec.MaDonVi, ma, txtHoTen.Text, dtpNgaySinh.Value.Date, txtCapBac.Text.Trim(), txtChucVu.Text.Trim(), Ma(cboDoiTuong));
            else Db.SuaQuanNhan(PhienLamViec.MaDonVi, ma, txtHoTen.Text, dtpNgaySinh.Value.Date, txtCapBac.Text.Trim(), txtChucVu.Text.Trim(), Ma(cboDoiTuong));
            busy = true; txtTimKiem.Clear(); busy = false; TaiDanhSach(ma);
            Bao((laThem ? "Đã thêm" : "Đã cập nhật") + " quân nhân " + ma + "."); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
