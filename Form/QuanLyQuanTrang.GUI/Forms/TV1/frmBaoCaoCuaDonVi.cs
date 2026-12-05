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
    // Mục đích: Theo dõi trạng thái và gửi báo cáo nhu cầu của đơn vị. Người lập: TV1.
    public partial class frmBaoCaoCuaDonVi : Form
    {
        #region Declaration
        private readonly TV1BLL Db = new TV1BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV1 - 05/12/2026: Khởi tạo Form.
        public frmBaoCaoCuaDonVi()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvDot, pnlTrangDot, btnDauDot, btnTruocDot, btnSauDot, btnCuoiDot, cboSoDongDot, lblTrangDot);
                    if (PhienLamViec.MaVaiTro != VaiTro.HV || !Db.DonVi.ContainsKey(PhienLamViec.MaDonVi)) throw new InvalidOperationException("Form này dành cho cán bộ đơn vị.");
                    TaiBang(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV1 - 05/12/2026: Nạp lưới đợt của đơn vị kèm trạng thái báo cáo (Chưa lập, Đang lập, Đã gửi, Đã gộp vào phiếu).
        private void TaiBang(string ma)
        {
            string dv = PhienLamViec.MaDonVi;
            busy = true;
            Bang(dgvDot, Db.Dot.Where(d => d.DonVi.Contains(dv) && (Db.TimBc(d.Ma, dv) != null || d.TrangThai == DANG_MO)).OrderBy(d => d.Ma).Select(d =>
            {
                var dong = Db.NhuCau.Where(n => n.Dot == d.Ma && Db.TimQn(n.Qn).DonVi == dv).ToList();
                return new object[] { d.Ma, d.Ten, d.Loai, Ngay(d.Han), Db.TrangThaiBaoCao(d, dv), dong.Count, dong.Sum(n => n.Sl) };
            }), ma);
            busy = false;
            HienThi();
        }
        // Created by TV1 - 05/12/2026: Hiển thị lý do trả lại và bật nút phù hợp với trạng thái.
        private void HienThi()
        {
            var d = Db.TimDot(O(dgvDot)); string dv = PhienLamViec.MaDonVi;
            var b = d == null ? null : Db.TimBc(d.Ma, dv);
            txtLyDoTra.Text = b != null && b.TrangThai == DANG_LAP && !String.IsNullOrEmpty(b.LyDo) ? b.LyDo : "";
            btnGui.Enabled = b != null && b.TrangThai == DANG_LAP;
            btnLapBaoCao.Enabled = d != null;
            lblTrangThai.Text = d == null ? "" : "Hạn tổng hợp " + Ngay(d.Han) + (b != null && b.TrangThai == DANG_LAP && Db.Ngay > d.Han ? " – đã quá hạn, không gửi được." : "");
        }
        #endregion
        #region Event
        // Created by TV1 - 05/12/2026: Xử lý sự kiện DgvDotSelectionChangedEventHandler.
        private void DgvDotSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvDot)) return; HienThi(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện BtnLapBaoCaoClickEventHandler.
        private void BtnLapBaoCaoClickEventHandler(object sender, EventArgs e)
        {
            try { var d = Db.TimDot(O(dgvDot)); if (d == null) throw new InvalidOperationException("Chưa chọn đợt.");
            if (frmMain.Current != null) frmMain.Current.OpenPage(typeof(frmLapBaoCao), d.Ma); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV1 - 05/12/2026: Xử lý sự kiện BtnGuiClickEventHandler.
        private void BtnGuiClickEventHandler(object sender, EventArgs e)
        {
            try { var d = Db.TimDot(O(dgvDot)); if (d == null) throw new InvalidOperationException("Chưa chọn đợt.");
            var b = Db.TimBc(d.Ma, PhienLamViec.MaDonVi);
            if (!XacNhan("Gửi báo cáo đợt " + d.Ma + ". Sau khi gửi không sửa được.")) return;
            Db.GuiBaoCao(d, b); TaiBang(d.Ma); Bao("Đã gửi báo cáo đợt " + d.Ma + "."); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
