using System;
using System.Windows.Forms;
using static QuanLyQuanTrang.GUI.TienIch;
namespace QuanLyQuanTrang.GUI
{
    // Mục đích: Nhập lý do trả báo cáo; người lập TV2.
    public partial class frmLyDo : Form
    {
        #region Constructor
        // Created by TV2 - 05/12/2026: Khởi tạo hộp thoại.
        public frmLyDo() { InitializeComponent(); }
        #endregion
        #region Method/Function
        // Created by TV3 - 05/12/2026: Đổi chữ cho hộp thoại dùng lại ở nhiều nơi (từ chối duyệt, trả báo cáo).
        public void DatNoiDung(string tieuDe, string nhan, string nut) { Text = tieuDe; lblTieuDe.Text = tieuDe; lblLyDo.Text = nhan; btnDongY.Text = nut; }
        #endregion
        #region Property
        public string LyDo { get { return txtLyDo.Text.Trim(); } }
        #endregion
        #region Event
        // Created by TV2 - 05/12/2026: Kiểm tra lý do trước khi xác nhận.
        private void BtnDongYClickEventHandler(object sender, EventArgs e)
        { try { if(String.IsNullOrWhiteSpace(LyDo))throw new InvalidOperationException("Nhập lý do."); DialogResult=DialogResult.OK; Close(); } catch(Exception ex){ Loi(ex); } }
        #endregion
    }
}
