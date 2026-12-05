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
    // Mục đích: Quản trị danh mục quân trang và các cỡ. Người lập: TV3.
    public partial class frmQuanTrang : Form
    {
        #region Declaration
        private readonly TV3BLL Db = new TV3BLL();
        private bool busy;
        private bool them = true;
        #endregion
        #region Constructor
        // Created by TV3 - 05/12/2026: Khởi tạo Form.
        public frmQuanTrang()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvQuanTrang, pnlTrangQuanTrang, btnDauQuanTrang, btnTruocQuanTrang, btnSauQuanTrang, btnCuoiQuanTrang, cboSoDongQuanTrang, lblTrangQuanTrang);
                    foreach (var c in Db.Co) clbCo.Items.Add(new LuaChon { Ma = c.Key, Ten = c.Key + " – " + c.Value });
                    TaiBang(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV3 - 05/12/2026: Nạp lưới quân trang.
        private void TaiBang(string ma)
        {
            busy = true;
            Bang(dgvQuanTrang, Db.QuanTrang.Where(q => Tim(q.Ma + " " + q.Ten, txtTimKiem.Text)).OrderBy(q => q.Ma)
                .Select(q => new object[] { q.Ma, q.Ten, q.Dvt, String.Join(", ", q.Co.Select(c => Db.Co.ContainsKey(c) ? Db.Co[c] : c)) }), ma);
            busy = false; HienThi(Db.QuanTrang.FirstOrDefault(q => q.Ma == O(dgvQuanTrang)));
        }
        // Created by TV3 - 05/12/2026: Đưa quân trang đang chọn lên vùng nhập.
        private void HienThi(QuanTrang q)
        {
            if (q == null) { Moi(); return; }
            them = false; txtMa.ReadOnly = true; txtMa.Text = q.Ma; txtTen.Text = q.Ten; txtDvt.Text = q.Dvt;
            for (int i = 0; i < clbCo.Items.Count; i++) clbCo.SetItemChecked(i, q.Co.Contains(((LuaChon)clbCo.Items[i]).Ma));
        }
        // Created by TV3 - 05/12/2026: Xóa trắng vùng nhập.
        private void Moi()
        {
            them = true; txtMa.ReadOnly = false; txtMa.Clear(); txtTen.Clear(); txtDvt.Clear();
            for (int i = 0; i < clbCo.Items.Count; i++) clbCo.SetItemChecked(i, false);
            txtMa.Focus();
        }
        #endregion
        #region Event
        // Created by TV3 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện DgvQuanTrangSelectionChangedEventHandler.
        private void DgvQuanTrangSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvQuanTrang)) return; HienThi(Db.QuanTrang.FirstOrDefault(q => q.Ma == O(dgvQuanTrang))); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnMoiClickEventHandler.
        private void BtnMoiClickEventHandler(object sender, EventArgs e)
        {
            try { Moi(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnLuuClickEventHandler.
        private void BtnLuuClickEventHandler(object sender, EventArgs e)
        {
            try { string ma = txtMa.Text.Trim().ToUpperInvariant();
            var co = clbCo.CheckedItems.Cast<LuaChon>().Select(c => c.Ma).ToArray();
            Db.LuuQuanTrang(ma, txtTen.Text, txtDvt.Text, co, them);
            busy = true; txtTimKiem.Clear(); busy = false; TaiBang(ma); lblTrangThai.Text = "Đã lưu quân trang " + ma + "."; }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnXoaClickEventHandler.
        private void BtnXoaClickEventHandler(object sender, EventArgs e)
        {
            try { string ma = txtMa.Text.Trim(); if (ma == "") throw new InvalidOperationException("Chưa chọn quân trang.");
            if (!XacNhan("Xóa quân trang " + ma + ".")) return;
            Db.XoaQuanTrang(ma); TaiBang(null); lblTrangThai.Text = "Đã xóa quân trang " + ma + "."; }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
