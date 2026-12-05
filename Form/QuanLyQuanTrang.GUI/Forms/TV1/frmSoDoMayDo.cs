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
    // Mục đích: Nhập 7 số đo may đo cho quân nhân của đơn vị. Người lập: TV1.
    public partial class frmSoDoMayDo : Form
    {
        #region Declaration
        private readonly TV1BLL Db = new TV1BLL();
        private bool busy;
        private QuanNhan current;
        #endregion
        #region Constructor
        // Created by TV1 - 05/12/2026: Khởi tạo Form.
        public frmSoDoMayDo()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvQuanNhan, pnlTrangQuanNhan, btnDauQuanNhan, btnTruocQuanNhan, btnSauQuanNhan, btnCuoiQuanNhan, cboSoDongQuanNhan, lblTrangQuanNhan);
                    if (PhienLamViec.MaVaiTro != VaiTro.HV || !Db.DonVi.ContainsKey(PhienLamViec.MaDonVi)) throw new InvalidOperationException("Form này dành cho cán bộ đơn vị.");
                    TaiDanhSach(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV1 - 05/12/2026: Nạp lưới số đo của quân nhân trong đơn vị.
        private void TaiDanhSach(string ma)
        {
            busy = true;
            Bang(dgvQuanNhan, Db.QuanNhanDonVi(PhienLamViec.MaDonVi).Where(q => Tim(q.Ma + " " + q.Ten, txtTimKiem.Text)).OrderBy(q => q.Ma)
                .Select(q => new object[] { q.Ma, q.Ten, q.SoDo[0], q.SoDo[1], q.SoDo[2], q.SoDo[3], q.SoDo[4], q.SoDo[5], q.SoDo[6], q.NgayCapNhatSoDo.HasValue ? Ngay(q.NgayCapNhatSoDo) : "Chưa đủ" }), ma);
            busy = false;
            HienThi(Db.QuanNhan.FirstOrDefault(q => q.Ma == O(dgvQuanNhan)));
            int thieu = Db.QuanNhanDonVi(PhienLamViec.MaDonVi).Count(q => q.SoDo.Any(v => v <= 0));
            lblTrangThai.Text = "Còn " + thieu + " quân nhân chưa đủ 7 số đo.";
        }
        // Created by TV1 - 05/12/2026: Đưa số đo của quân nhân đang chọn lên các ô nhập.
        private void HienThi(QuanNhan q)
        {
            current = q; pnlThongTin.Enabled = q != null;
            if (q == null) return;
            lblChiTiet.Text = "Số đo may đo – " + q.Ma + " " + q.Ten;
            var o = new[] { nudSo1, nudSo2, nudSo3, nudSo4, nudSo5, nudSo6, nudSo7 };
            for (int i = 0; i < 7; i++) o[i].Value = Math.Max(0, Math.Min(300, q.SoDo[i]));
            txtGhiChuMay.Text = q.GhiChuMay;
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
        // Created by TV1 - 05/12/2026: Xử lý sự kiện BtnLuuClickEventHandler.
        private void BtnLuuClickEventHandler(object sender, EventArgs e)
        {
            try { if (current == null) throw new InvalidOperationException("Chưa chọn quân nhân.");
            var so = new[] { nudSo1, nudSo2, nudSo3, nudSo4, nudSo5, nudSo6, nudSo7 }.Select(n => (int)n.Value).ToArray();
            string ma = current.Ma;
            Db.LuuSoDo(PhienLamViec.MaDonVi, ma, so, txtGhiChuMay.Text.Trim());
            TaiDanhSach(ma); Bao("Đã lưu số đo của " + ma + "; ngày cập nhật " + Ngay(Db.Ngay) + "."); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
