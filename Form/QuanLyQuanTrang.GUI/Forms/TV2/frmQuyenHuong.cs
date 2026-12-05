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
    // Mục đích: Xem quyền hưởng còn lại của quân nhân tại một ngày (chỉ đọc). Người lập: TV2.
    public partial class frmQuyenHuong : Form
    {
        #region Declaration
        private readonly TV2BLL Db = new TV2BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV2 - 05/12/2026: Khởi tạo Form.
        public frmQuyenHuong()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvQuyenHuong, pnlTrangQuyenHuong, btnDauQuyenHuong, btnTruocQuyenHuong, btnSauQuyenHuong, btnCuoiQuyenHuong, cboSoDongQuyenHuong, lblTrangQuyenHuong);
                    busy = true; dtpNgay.Value = Db.Ngay; Nap(cboDonVi, Db.DonVi); busy = false;
                    if (PhienLamViec.MaVaiTro == VaiTro.HV) { Chon(cboDonVi, PhienLamViec.MaDonVi); cboDonVi.Enabled = false; }
                    NapQuanNhan(); TaiBang();
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV2 - 05/12/2026: Nạp quân nhân theo đơn vị đang chọn.
        private void NapQuanNhan()
        {
            busy = true;
            Nap(cboQuanNhan, Db.QuanNhanDonVi(Ma(cboDonVi)).OrderBy(q => q.Ma).Select(q => new KeyValuePair<string, string>(q.Ma, q.Ma + " – " + q.Ten)));
            busy = false;
        }
        // Created by TV2 - 05/12/2026: Tính lại quyền hưởng của quân nhân đang chọn tại ngày chọn.
        private void TaiBang()
        {
            string qn = Ma(cboQuanNhan);
            Bang(dgvQuyenHuong, qn == "" ? new List<object[]>() : Db.QuyenHuong(qn, dtpNgay.Value.Date).ToList());
            lblTrangThai.Text = qn == "" ? "" : "Quyền hưởng của " + Db.TimQn(qn).Ten + " tại ngày " + Ngay(dtpNgay.Value.Date) + ".";
        }
        #endregion
        #region Event
        // Created by TV2 - 05/12/2026: Xử lý sự kiện CboDonViSelectedIndexChangedEventHandler.
        private void CboDonViSelectedIndexChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; NapQuanNhan(); TaiBang(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện BtnXuatClickEventHandler.
        private void BtnXuatClickEventHandler(object sender, EventArgs e)
        {
            try { Xuat(dgvQuyenHuong, "QuyenHuong"); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
