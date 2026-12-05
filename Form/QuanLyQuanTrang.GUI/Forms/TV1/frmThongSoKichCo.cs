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
    // Mục đích: Khai kích cỡ quân trang cho quân nhân của đơn vị. Người lập: TV1.
    public partial class frmThongSoKichCo : Form
    {
        #region Declaration
        private readonly TV1BLL Db = new TV1BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV1 - 05/12/2026: Khởi tạo Form.
        public frmThongSoKichCo()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvThongSo, pnlTrangThongSo, btnDauThongSo, btnTruocThongSo, btnSauThongSo, btnCuoiThongSo, cboSoDongThongSo, lblTrangThongSo);
                    if (PhienLamViec.MaVaiTro != VaiTro.HV || !Db.DonVi.ContainsKey(PhienLamViec.MaDonVi)) throw new InvalidOperationException("Form này dành cho cán bộ đơn vị.");
                    busy = true; Nap(cboQuanNhan, Db.QuanNhanDonVi(PhienLamViec.MaDonVi).OrderBy(q => q.Ma).Select(q => new KeyValuePair<string, string>(q.Ma, q.Ma + " – " + q.Ten))); busy = false;
                    TaiBang(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV1 - 05/12/2026: Nạp lưới quân trang có chia cỡ của quân nhân đang chọn.
        private void TaiBang(string qt)
        {
            string qn = Ma(cboQuanNhan);
            busy = true;
            Bang(dgvThongSo, Db.QuanTrang.Where(t => Db.CoKhaiBao(t.Ma).Any()).Select(t => new object[] { t.Ma, t.Ten, t.Dvt,
                String.Join(", ", Db.CoKhaiBao(t.Ma).Select(c => Db.Co[c])), Db.CoDaKhai(qn, t.Ma) == "" ? "(chưa khai)" : Db.Co[Db.CoDaKhai(qn, t.Ma)] }), qt);
            busy = false;
            HienThi();
        }
        // Created by TV1 - 05/12/2026: Nạp các cỡ hợp lệ của quân trang đang chọn.
        private void HienThi()
        {
            string qt = O(dgvThongSo);
            txtQuanTrang.Text = qt == "" ? "" : Db.TimQt(qt).Ten;
            cboKichCo.Items.Clear();
            if (qt != "") Nap(cboKichCo, Db.CoKhaiBao(qt).Select(c => new KeyValuePair<string, string>(c, Db.Co[c])), false, Db.CoDaKhai(Ma(cboQuanNhan), qt));
            btnLuu.Enabled = qt != "";
        }
        #endregion
        #region Event
        // Created by TV1 - 05/12/2026: Xử lý sự kiện CboQuanNhanSelectedIndexChangedEventHandler.
        private void CboQuanNhanSelectedIndexChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện DgvThongSoSelectionChangedEventHandler.
        private void DgvThongSoSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvThongSo)) return; HienThi(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện BtnLuuClickEventHandler.
        private void BtnLuuClickEventHandler(object sender, EventArgs e)
        {
            try { string qn = Ma(cboQuanNhan), qt = O(dgvThongSo);
            Db.LuuThongSo(PhienLamViec.MaDonVi, qn, qt, Ma(cboKichCo));
            TaiBang(qt); lblTrangThai.Text = "Đã lưu " + Db.TimQt(qt).Ten + " cỡ " + Db.Co[Db.CoDaKhai(qn, qt)] + " cho " + qn + "."; }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
