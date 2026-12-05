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
    // Mục đích: Thủ kho đóng đợt đã xuất kho, đối chiếu nhập và xuất của đợt may đo. Người lập: TV4.
    public partial class frmDongDot : Form
    {
        #region Declaration
        private readonly TV4BLL Db = new TV4BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV4 - 05/12/2026: Khởi tạo Form.
        public frmDongDot()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvDot, pnlTrangDot, btnDauDot, btnTruocDot, btnSauDot, btnCuoiDot, cboSoDongDot, lblTrangDot);
                    GanPhanTrang(dgvDoiChieu, pnlTrangDoiChieu, btnDauDoiChieu, btnTruocDoiChieu, btnSauDoiChieu, btnCuoiDoiChieu, cboSoDongDoiChieu, lblTrangDoiChieu);
                    chkChiDuDieuKien.Checked = true;
                    TaiBang(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV4 - 05/12/2026: Nạp lưới đợt (mặc định chỉ đợt đủ điều kiện đóng).
        private void TaiBang(string ma)
        {
            busy = true;
            Bang(dgvDot, Db.Dot.Where(d => !chkChiDuDieuKien.Checked ? d.TrangThai != CHO_DUYET && d.TrangThai != TU_CHOI : Db.CoTheDongDot(d)).OrderBy(d => d.Ma)
                .Select(d => new object[] { d.Ma, d.Ten, d.Loai, d.TrangThai, Db.TimPx(d.Ma) == null ? "—" : Db.TimPx(d.Ma).TrangThai, Db.TimPn(d.Ma) == null ? "—" : Db.TimPn(d.Ma).TrangThai, Db.CoTheDongDot(d) ? "Có" : "Chưa" }), ma);
            busy = false; HienThi();
        }
        // Created by TV4 - 05/12/2026: Hiển thị đối chiếu và điền sẵn lý do khi khớp.
        private void HienThi()
        {
            var d = Db.TimDot(O(dgvDot));
            var rows = d == null ? new List<object[]>() : Db.DoiChieuDot(d);
            Bang(dgvDoiChieu, rows);
            bool duoc = d != null && Db.CoTheDongDot(d);
            btnDongDot.Enabled = duoc; txtLyDo.Enabled = duoc;
            bool lech = rows.Any(r => (int)r[4] != 0);
            if (d == null) { txtLyDo.Clear(); lblTrangThai.Text = ""; return; }
            if (!duoc) { txtLyDo.Clear(); lblTrangThai.Text = d.TrangThai == DA_DONG ? "Đợt đã đóng: " + d.LyDo : "Đợt chưa đủ điều kiện đóng (cần phiếu xuất đã xuất kho; đợt may đo cần thêm phiếu nhập đã nhập kho)."; return; }
            if (lech) { txtLyDo.Clear(); lblTrangThai.Text = "Nhập và xuất đang chênh lệch: phải ghi lý do, số lệch được lưu vào lý do đóng đợt."; }
            else { txtLyDo.Text = d.TrangThai == DA_LAP_PHIEU ? "Hoàn thành cấp phát theo chứng từ." : "Không phát sinh nhu cầu hợp lệ."; lblTrangThai.Text = "Nhập và xuất khớp, lý do đã điền sẵn (sửa được)."; }
        }
        #endregion
        #region Event
        // Created by TV4 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện DgvDotSelectionChangedEventHandler.
        private void DgvDotSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvDot)) return; HienThi(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện BtnDongDotClickEventHandler.
        private void BtnDongDotClickEventHandler(object sender, EventArgs e)
        {
            try { var d = Db.TimDot(O(dgvDot)); if (d == null) throw new InvalidOperationException("Chưa chọn đợt.");
            if (!XacNhan("Đóng đợt " + d.Ma + ". Sau khi đóng không còn thay đổi.")) return;
            Db.DongDotThuKho(d, txtLyDo.Text, PhienLamViec.Ma); TaiBang(d.Ma); Bao("Đã đóng đợt " + d.Ma + "."); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
