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
    // Mục đích: Tra cứu lịch sử cấp phát theo quân nhân, đơn vị, quân trang (chỉ đọc). Người lập: TV2.
    public partial class frmLichSuCapPhat : Form
    {
        #region Declaration
        private readonly TV2BLL Db = new TV2BLL();
        private bool busy;
        private List<LichSu> dsLichSu = new List<LichSu>();
        #endregion
        #region Constructor
        // Created by TV2 - 05/12/2026: Khởi tạo Form.
        public frmLichSuCapPhat()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    Db.LamMoiDuLieuDot();
                    dsLichSu = Db.DocLichSu();
                    GanPhanTrang(dgvLichSu, pnlTrangLichSu, btnDauLichSu, btnTruocLichSu, btnSauLichSu, btnCuoiLichSu, cboSoDongLichSu, lblTrangLichSu);
                    busy = true; Nap(cboLocDonVi, Db.DonVi, true); Nap(cboLocQuanTrang, Db.QuanTrang.Select(q => new KeyValuePair<string, string>(q.Ma, q.Ten)), true); Nap(cboLocTrangThai, new[] { "Đang dùng", "Hết hạn", "Đã thu hồi" }, true); busy = false;
                    TaiBang();
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV2 - 05/12/2026: Lọc lịch sử theo đơn vị, quân trang, trạng thái sử dụng và từ khóa.
        private void TaiBang()
        {
            DateTime hom = Db.Ngay.Date;
            var ds = dsLichSu.Select(h => new { h, tt = h.Dong.TrangThaiSuDung=="Đã thu hồi"?"Đã thu hồi":h.HetHan.Date <= hom ? "Hết hạn" : "Đang dùng" })
                .Where(x => (Ma(cboLocDonVi) == "" || x.h.Dong.DonVi == Ma(cboLocDonVi)) && (Ma(cboLocQuanTrang) == "" || x.h.Dong.Qt == Ma(cboLocQuanTrang))
                         && (Ma(cboLocTrangThai) == "" || x.tt == Ma(cboLocTrangThai)) && Tim(x.h.Dong.Qn + " " + Db.TimQn(x.h.Dong.Qn).Ten, txtTimKiem.Text))
                .OrderByDescending(x => x.h.Nhan).ThenBy(x => x.h.Dong.Qn).ToList();
            Bang(dgvLichSu, ds.Select(x => new object[] { x.h.Phieu.Ma, x.h.Dong.Qn, Db.TimQn(x.h.Dong.Qn).Ten, x.h.Dong.DonVi, Db.TimQt(x.h.Dong.Qt).Ten,
                x.h.Dong.Co == null ? "—" : (Db.Co.ContainsKey(x.h.Dong.Co) ? Db.Co[x.h.Dong.Co] : x.h.Dong.Co), x.h.Dong.Sl, Ngay(x.h.Nhan), Ngay(x.h.HetHan), x.tt }));
            lblTrangThai.Text = ds.Count + " dòng lịch sử, " + ds.Select(x=>x.h.Dong.Qn).Distinct().Count() + " quân nhân.";
        }
        #endregion
        #region Event
        // Created by TV2 - 05/12/2026: Xử lý sự kiện LocEventHandler.
        private void LocEventHandler(object sender, EventArgs e)
        {
            try { if (busy) return; TaiBang(); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện BtnXuatClickEventHandler.
        private void BtnXuatClickEventHandler(object sender, EventArgs e)
        {
            try { Xuat(dgvLichSu, "LichSuCapPhat"); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
