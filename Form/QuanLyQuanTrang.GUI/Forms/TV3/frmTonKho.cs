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
    // Mục đích: Xem tồn kho theo kho, quân trang và cỡ (chỉ đọc). Người lập: TV3.
    public partial class frmTonKho : Form
    {
        #region Declaration
        private readonly TV3BLL Db = new TV3BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV3 - 05/12/2026: Khởi tạo Form.
        public frmTonKho()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvTonKho, pnlTrangTonKho, btnDauTonKho, btnTruocTonKho, btnSauTonKho, btnCuoiTonKho, cboSoDongTonKho, lblTrangTonKho);
                    busy = true; Nap(cboLocKho, Db.Kho, true); busy = false;
                    TaiBang();
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV3 - 05/12/2026: Dựng bảng tồn theo kho, quân trang, cỡ. Hàng may đo (KC_MD) là tồn chung của kho; giữ chỗ là phiếu xuất đã duyệt chưa xuất.
        private void TaiBang()
        {
            var rows = new List<object[]>();
            foreach (var k in Db.Kho.OrderBy(x => x.Key))
            {
                if (Ma(cboLocKho) != "" && k.Key != Ma(cboLocKho)) continue;
                foreach (var q in Db.QuanTrang.OrderBy(x => x.Ma))
                {
                    if (!Tim(q.Ma + " " + q.Ten, txtTimKiem.Text)) continue;
                    foreach (var co in q.Co)
                    {
                        int ton = Db.Ton(k.Key, q.Ma, co), giu = Db.DaGiu(k.Key, q.Ma, co);
                        if (chkChiCoTon.Checked && ton == 0 && giu == 0) continue;
                        rows.Add(new object[] { k.Key, q.Ma, q.Ten, Db.Co.ContainsKey(co) ? Db.Co[co] : co, ton, giu, ton - giu, co == "KC_MD" ? "Tồn may đo chung của kho" : co == "KC00" ? "Không chia cỡ" : "" });
                    }
                }
            }
            Bang(dgvTonKho, rows);
            lblTrangThai.Text = rows.Count + " dòng, tổng tồn " + rows.Sum(r => (int)r[4]) + ".";
        }
        #endregion
        #region Event
        // Created by TV3 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnXuatClickEventHandler.
        private void BtnXuatClickEventHandler(object sender, EventArgs e)
        {
            try { Xuat(dgvTonKho, "TonKho"); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
