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
    // Mục đích: Thủ kho xuất hàng theo phiếu xuất đã duyệt. Người lập: TV4.
    public partial class frmXuatKho : Form
    {
        #region Declaration
        private readonly TV4BLL Db = new TV4BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV4 - 05/12/2026: Khởi tạo Form.
        public frmXuatKho()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvPhieuXuat, pnlTrangPhieuXuat, btnDauPhieuXuat, btnTruocPhieuXuat, btnSauPhieuXuat, btnCuoiPhieuXuat, cboSoDongPhieuXuat, lblTrangPhieuXuat);
                    GanPhanTrang(dgvCanXuat, pnlTrangCanXuat, btnDauCanXuat, btnTruocCanXuat, btnSauCanXuat, btnCuoiCanXuat, cboSoDongCanXuat, lblTrangCanXuat);
                    GanPhanTrang(dgvQuanNhan, pnlTrangQuanNhan, btnDauQuanNhan, btnTruocQuanNhan, btnSauQuanNhan, btnCuoiQuanNhan, cboSoDongQuanNhan, lblTrangQuanNhan);
                    busy = true; Nap(cboLocKho, Db.Kho, true); Nap(cboLocTrangThai, new[] { DA_DUYET, DA_XUAT, CHO_DUYET, TU_CHOI }, true); Chon(cboLocTrangThai, DA_DUYET); busy = false;
                    TaiBang(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV4 - 05/12/2026: Nạp lưới phiếu xuất theo kho và trạng thái.
        private void TaiBang(string ma)
        {
            busy = true;
            Bang(dgvPhieuXuat, Db.PhieuXuat.Where(p => (Ma(cboLocKho) == "" || p.Kho == Ma(cboLocKho)) && (Ma(cboLocTrangThai) == "" || p.TrangThai == Ma(cboLocTrangThai))).OrderBy(p => p.Ma)
                .Select(p => new object[] { p.Ma, p.Dot, Db.TimDot(p.Dot).Loai, p.Kho, Ngay(p.Lap), Ngay(p.Duyet), p.Dong.Count, p.Dong.Sum(x => x.Sl), p.TrangThai }), ma);
            busy = false; HienThi();
        }
        // Created by TV4 - 05/12/2026: Hiển thị chi tiết phiếu xuất đang chọn và so sánh với tồn kho.
        private void HienThi()
        {
            var p = Db.PhieuXuat.FirstOrDefault(x => x.Ma == O(dgvPhieuXuat));
            btnXuatKho.Enabled = p != null && p.TrangThai == DA_DUYET;
            if (p == null) { Bang(dgvCanXuat, new List<object[]>()); Bang(dgvQuanNhan, new List<object[]>()); lblTrangThai.Text = ""; return; }
            var can = Db.CanXuat(p); var d = Db.TimDot(p.Dot);
            Bang(dgvCanXuat, can.Select(r => new object[] { r[0], r[1], r[2] is string && Db.Co.ContainsKey((string)r[2]) ? Db.Co[(string)r[2]] : r[2], r[3], r[4], r[5] }));
            Bang(dgvQuanNhan, p.Dong.OrderBy(x => x.Qn).ThenBy(x => x.Qt).Select(x =>
            {
                string co = x.Co ?? Db.CoXuat(d, x.Qn, x.Qt, false);
                return new object[] { x.Qn, Db.TimQn(x.Qn).Ten, x.DonVi, Db.TimQt(x.Qt).Ten, co == "" ? "(chưa khai)" : (Db.Co.ContainsKey(co) ? Db.Co[co] : co), x.Sl };
            }));
            int thieu = can.Sum(r => (int)r[5]);
            lblTrangThai.Text = p.TrangThai == DA_XUAT ? "Phiếu đã xuất kho ngày " + Ngay(p.Xuat) + "." :
                p.TrangThai != DA_DUYET ? "Phiếu ở trạng thái " + p.TrangThai + ", chưa xuất kho được." :
                thieu > 0 ? "Thiếu tồn " + thieu + " món: nếu bấm Xuất kho, hệ thống báo lỗi và không xuất gì." : "Đủ tồn, có thể xuất kho.";
        }
        #endregion
        #region Event
        // Created by TV4 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện DgvPhieuXuatSelectionChangedEventHandler.
        private void DgvPhieuXuatSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvPhieuXuat)) return; HienThi(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện BtnXuatKhoClickEventHandler.
        private void BtnXuatKhoClickEventHandler(object sender, EventArgs e)
        {
            try { var p = Db.PhieuXuat.FirstOrDefault(x => x.Ma == O(dgvPhieuXuat)); if (p == null) throw new InvalidOperationException("Chưa chọn phiếu xuất.");
            if (!XacNhan("Xuất kho phiếu " + p.Ma + ": trừ tồn và ghi lịch sử cấp phát " + p.Dong.Count + " dòng.")) return;
            Db.XuatKho(p, PhienLamViec.Ma); TaiBang(p.Ma); Bao("Đã xuất kho phiếu " + p.Ma + "."); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện BtnXuatClickEventHandler.
        private void BtnXuatClickEventHandler(object sender, EventArgs e)
        {
            try { Xuat(dgvQuanNhan, "XuatKho"); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
