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
    // Mục đích: Thủ kho nhận hàng theo phiếu nhập đã duyệt. Người lập: TV4.
    public partial class frmNhapKho : Form
    {
        #region Declaration
        private readonly TV4BLL Db = new TV4BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV4 - 05/12/2026: Khởi tạo Form.
        public frmNhapKho()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvPhieuNhap, pnlTrangPhieuNhap, btnDauPhieuNhap, btnTruocPhieuNhap, btnSauPhieuNhap, btnCuoiPhieuNhap, cboSoDongPhieuNhap, lblTrangPhieuNhap);
                    GanPhanTrang(dgvChiTiet, pnlTrangChiTiet, btnDauChiTiet, btnTruocChiTiet, btnSauChiTiet, btnCuoiChiTiet, cboSoDongChiTiet, lblTrangChiTiet);
                    busy = true; Nap(cboLocKho, Db.Kho, true); Nap(cboLocTrangThai, new[] { DA_DUYET, DA_NHAP, CHO_DUYET, TU_CHOI }, true); Chon(cboLocTrangThai, DA_DUYET); busy = false;
                    TaiBang(null);
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV4 - 05/12/2026: Nạp lưới phiếu nhập theo kho và trạng thái.
        private void TaiBang(string ma)
        {
            busy = true;
            Bang(dgvPhieuNhap, Db.PhieuNhap.Where(p => (Ma(cboLocKho) == "" || p.Kho == Ma(cboLocKho)) && (Ma(cboLocTrangThai) == "" || p.TrangThai == Ma(cboLocTrangThai))).OrderBy(p => p.Ma)
                .Select(p => new object[] { p.Ma, p.Loai, p.Dot == "" ? "—" : p.Dot, p.Kho, p.Ncc, Ngay(p.Lap), Ngay(p.Duyet), Ngay(p.Nhap), p.TrangThai }), ma);
            busy = false; HienThi();
        }
        // Created by TV4 - 05/12/2026: Hiển thị chi tiết phiếu nhập đang chọn.
        private void HienThi()
        {
            var p = Db.PhieuNhap.FirstOrDefault(x => x.Ma == O(dgvPhieuNhap));
            btnNhanHang.Enabled = p != null && p.TrangThai == DA_DUYET;
            Bang(dgvChiTiet, p == null ? new List<object[]>() : p.Dong.Select(x => new object[] { x.Qt, Db.TimQt(x.Qt).Ten, Db.Co.ContainsKey(x.Co) ? Db.Co[x.Co] : x.Co, x.Sl, Db.Ton(p.Kho, x.Qt, x.Co) }).ToList());
            lblTrangThai.Text = p == null ? "" : p.TrangThai == DA_NHAP ? "Đã nhận hàng ngày " + Ngay(p.Nhap) + "." :
                p.TrangThai == DA_DUYET ? (p.Dot == "" ? "Phiếu đã duyệt, có thể nhận hàng." : "Phiếu nhập may đo của đợt " + p.Dot + ": cộng vào ô tồn may đo chung (KC_MD) của kho.") : "Phiếu ở trạng thái " + p.TrangThai + ", chưa nhận hàng được.";
        }
        #endregion
        #region Event
        // Created by TV4 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(null); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện DgvPhieuNhapSelectionChangedEventHandler.
        private void DgvPhieuNhapSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvPhieuNhap)) return; HienThi(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện BtnNhanHangClickEventHandler.
        private void BtnNhanHangClickEventHandler(object sender, EventArgs e)
        {
            try { var p = Db.PhieuNhap.FirstOrDefault(x => x.Ma == O(dgvPhieuNhap)); if (p == null) throw new InvalidOperationException("Chưa chọn phiếu nhập.");
            if (!XacNhan("Nhận hàng phiếu " + p.Ma + ": tồn kho tăng " + p.Dong.Sum(x => x.Sl) + " món.")) return;
            Db.NhanHang(p, PhienLamViec.Ma); TaiBang(p.Ma); Bao("Đã nhận hàng phiếu " + p.Ma + "."); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện BtnXuatClickEventHandler.
        private void BtnXuatClickEventHandler(object sender, EventArgs e)
        {
            try { Xuat(dgvChiTiet, "NhapKho"); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
