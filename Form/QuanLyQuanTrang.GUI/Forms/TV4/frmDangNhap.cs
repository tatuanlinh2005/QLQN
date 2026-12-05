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
    // Mục đích: Đăng nhập và mở phiên làm việc. Người lập: TV4.
    public partial class frmDangNhap : Form
    {
        #region Declaration
        private readonly TV4BLL Db = new TV4BLL();
        private bool busy;
        #endregion
        #region Constructor
        // Created by TV4 - 05/12/2026: Khởi tạo Form.
        public frmDangNhap()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    lblThongBao.Text = "";
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function

        #endregion
        #region Event
        // Created by TV4 - 05/12/2026: Xử lý sự kiện ChkHienMatKhauCheckedChangedEventHandler.
        private void ChkHienMatKhauCheckedChangedEventHandler(object sender, EventArgs e)
        {
            try { txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked; }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện BtnDangNhapClickEventHandler.
        private void BtnDangNhapClickEventHandler(object sender, EventArgs e)
        {
            try { try
            {
                var t = Db.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                PhienLamViec.Dat(t);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ex) { lblThongBao.Text = ex.Message; txtMatKhau.Clear(); txtMatKhau.Focus(); } }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV4 - 05/12/2026: Xử lý sự kiện BtnThoatClickEventHandler.
        private void BtnThoatClickEventHandler(object sender, EventArgs e)
        {
            try { DialogResult = DialogResult.Cancel; Close(); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
