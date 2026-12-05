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
    // Mục đích: Hộp thoại chi tiết lịch sử, không phải phân hệ độc lập. Người lập: TV2.
    public partial class frmChiTietBaoCao : Form
    {
        #region Declaration

        #endregion
        #region Constructor
        // Created by TV2 - 05/12/2026: Khởi tạo Form.
        public frmChiTietBaoCao()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvChiTiet, pnlTrangChiTiet, btnDauChiTiet, btnTruocChiTiet, btnSauChiTiet, btnCuoiChiTiet, cboSoDongChiTiet, lblTrangChiTiet);
                     } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV2 - 05/12/2026: Hiển thị lịch sử chi tiết của dòng đã chọn.
        public void HienThi(IEnumerable<object[]> rows){Bang(dgvChiTiet,rows);}
        #endregion
        #region Event
        // Created by TV2 - 05/12/2026: Xử lý sự kiện XuatEventHandler.
        private void XuatEventHandler(object sender, EventArgs e)
        {
            try { Xuat(dgvChiTiet,"ChiTietCapPhat"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV2 - 05/12/2026: Xử lý sự kiện DongEventHandler.
        private void DongEventHandler(object sender, EventArgs e)
        {
            try { Close(); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
