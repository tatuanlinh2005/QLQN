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
    // Mục đích: Xem tồn kho theo kho, quân trang và cỡ (chỉ đọc, gọi sp_TonKho_TraCuu -> vw_TonKho, fn_TonKhaDung). Người lập: TV3.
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
                try
                {
                    GanPhanTrang(dgvTonKho, pnlTrangTonKho, btnDauTonKho, btnTruocTonKho, btnSauTonKho, btnCuoiTonKho, cboSoDongTonKho, lblTrangTonKho);
                    NapBoLoc();
                    TaiBang();
                }
                catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion

        #region Method/Function
        private void NapBoLoc()
        {
            busy = true;
            string maKhoCu = Ma(cboLocKho);
            Nap(cboLocKho, Db.Kho.OrderBy(x => x.Key).Select(x => new KeyValuePair<string, string>(x.Key, x.Key + " – " + x.Value)), true, maKhoCu);
            busy = false;
        }

        // Created by TV3 - 05/12/2026: Tra cứu tồn theo kho, quân trang, cỡ.
        private void TaiBang()
        {
            var rows = Db.TraCuuTonKho(Ma(cboLocKho), txtTimKiem.Text.Trim(), chkChiCoTon.Checked);
            Bang(dgvTonKho, rows);
            int tongTon = rows.Sum(r => Convert.ToInt32(r[4]));
            int tongGiu = rows.Sum(r => Convert.ToInt32(r[5]));
            int tongKhaDung = rows.Sum(r => Convert.ToInt32(r[6]));
            lblTrangThai.Text = rows.Count + " dòng — Tổng tồn: " + tongTon.ToString("N0") + ", Đã giữ chỗ: " + tongGiu.ToString("N0") + ", Tồn khả dụng: " + tongKhaDung.ToString("N0") + ".";
        }
        #endregion

        #region Event
        // Created by TV3 - 05/12/2026: Lọc lại tồn kho khi đổi bộ lọc.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(); }
            catch (Exception ex) { Loi(ex); }
        }

        // Created by TV3 - 05/12/2026: Tải lại dữ liệu mới nhất.
        private void BtnTaiLaiClickEventHandler(object sender, EventArgs e)
        {
            try
            {
                if (Db.DungSql) Db.LamMoi();
                NapBoLoc();
                TaiBang();
            }
            catch (Exception ex) { Loi(ex); }
        }

        // Created by TV3 - 05/12/2026: Xuất CSV danh sách tồn kho.
        private void BtnXuatClickEventHandler(object sender, EventArgs e)
        {
            try { Xuat(dgvTonKho, "TonKho"); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
