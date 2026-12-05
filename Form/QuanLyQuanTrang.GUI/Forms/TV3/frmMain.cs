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
    // Mục đích: Khung chính: menu theo vai trò, đăng xuất, điều hướng giữa các form. Người lập: TV3.
    public partial class frmMain : Form
    {
        #region Declaration
        private readonly TV3BLL Db = new TV3BLL();
        public static frmMain Current { get; private set; }
        private Form trang;
        private Type current;
        #endregion

        #region Constructor
        // Created by TV3 - 05/12/2026: Khởi tạo Form.
        public frmMain()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try
                {
                    Current = this;
                    ApDungVaiTro();
                    if (PhienLamViec.DaDangNhap) OpenPage(TrangDau());
                    WindowState = FormWindowState.Maximized;
                }
                catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion

        #region Method/Function
        // Vai trò được thấy từng mục menu (bảng menu theo vai trò của tài liệu phân công).
        private static readonly Dictionary<string, string> quyen = new Dictionary<string, string>
        {
            { "btnBaoCaoCuaDonVi", "HV" },
            { "btnLapBaoCao", "HV" },
            { "btnQuanNhan", "HV" },
            { "btnThongSoKichCo", "HV" },
            { "btnSoDoMayDo", "HV" },
            { "btnDotCapPhat", "TLQN" },
            { "btnTongHopNhuCau", "TLQN" },
            { "btnLapPhieuNhap", "TLQN" },
            { "btnLapPhieuXuat", "TLQN" },
            { "btnDuyet", "TBQN" },
            { "btnThongKeCapPhat", "TBQN" },
            { "btnXuatKho", "TK" },
            { "btnNhapKho", "TK" },
            { "btnDongDot", "TK" },
            { "btnTonKho", "TBQN,TK" },
            { "btnQuyenHuong", "HV,TLQN" },
            { "btnLichSuCapPhat", "TLQN,TBQN,TK" },
            { "btnQuanTrang", "QTV" },
            { "btnTieuChuan", "QTV" },
            { "btnDanhMuc", "QTV" }
        };

        private static readonly Dictionary<string, Type> loaiForm = new Dictionary<string, Type>
        {
            { "frmBaoCaoCuaDonVi", typeof(frmBaoCaoCuaDonVi) },
            { "frmLapBaoCao", typeof(frmLapBaoCao) },
            { "frmQuanNhan", typeof(frmQuanNhan) },
            { "frmThongSoKichCo", typeof(frmThongSoKichCo) },
            { "frmSoDoMayDo", typeof(frmSoDoMayDo) },
            { "frmDotCapPhat", typeof(frmDotCapPhat) },
            { "frmTongHopNhuCau", typeof(frmTongHopNhuCau) },
            { "frmLapPhieuNhap", typeof(frmLapPhieuNhap) },
            { "frmLapPhieuXuat", typeof(frmLapPhieuXuat) },
            { "frmDuyet", typeof(frmDuyet) },
            { "frmThongKeCapPhat", typeof(frmThongKeCapPhat) },
            { "frmXuatKho", typeof(frmXuatKho) },
            { "frmNhapKho", typeof(frmNhapKho) },
            { "frmDongDot", typeof(frmDongDot) },
            { "frmTonKho", typeof(frmTonKho) },
            { "frmQuyenHuong", typeof(frmQuyenHuong) },
            { "frmLichSuCapPhat", typeof(frmLichSuCapPhat) },
            { "frmQuanTrang", typeof(frmQuanTrang) },
            { "frmTieuChuan", typeof(frmTieuChuan) },
            { "frmDanhMuc", typeof(frmDanhMuc) }
        };

        // Created by TV3 - 05/12/2026: Vai trò hiện tại có được thấy mục menu này không.
        private static bool DuocPhep(Button b)
        {
            string vt = (PhienLamViec.MaVaiTro ?? "").Replace("VT_", "");
            if (vt == "") return false;
            return ("," + quyen[b.Name] + ",").Contains("," + vt + ",");
        }

        // Created by TV3 - 05/12/2026: Chỉ hiện menu đúng vai trò, hiển thị tên người dùng và vai trò lên thanh đầu.
        private void ApDungVaiTro()
        {
            foreach (Button b in pnlMenu.Controls.OfType<Button>())
                b.Visible = DuocPhep(b);
            if (!PhienLamViec.DaDangNhap)
            {
                lblNguoiDung.Text = "Chưa đăng nhập";
                Text = "Quản lý quân trang";
                return;
            }
            string tenDv;
            string donViHien = Db.DonVi.TryGetValue(PhienLamViec.MaDonVi ?? "", out tenDv)
                ? PhienLamViec.MaDonVi + " – " + tenDv
                : PhienLamViec.MaDonVi;
            lblNguoiDung.Text = PhienLamViec.HoTen + " — " + VaiTro.Ten(PhienLamViec.MaVaiTro) + " (" + donViHien + ")";
            Text = "Quản lý quân trang — " + VaiTro.Ten(PhienLamViec.MaVaiTro);
        }

        // Created by TV3 - 05/12/2026: Mở form đầu tiên của vai trò.
        private Type TrangDau()
        {
            switch (PhienLamViec.MaVaiTro)
            {
                case VaiTro.HV: return typeof(frmBaoCaoCuaDonVi);
                case VaiTro.TLQN: return typeof(frmDotCapPhat);
                case VaiTro.TBQN: return typeof(frmDuyet);
                case VaiTro.TK: return typeof(frmXuatKho);
                default: return typeof(frmQuanTrang);
            }
        }

        // Created by TV3 - 05/12/2026: Điều hướng tới form nghiệp vụ và truyền mã đợt; chặn form ngoài vai trò.
        public void OpenPage(Type loai, string maDot = null)
        {
            Button nut = pnlMenu.Controls.OfType<Button>().FirstOrDefault(b => (string)b.Tag == loai.Name);
            if (nut == null || !DuocPhep(nut)) throw new InvalidOperationException("Vai trò hiện tại không được mở màn hình này.");
            if (trang != null) { pnlNoiDung.Controls.Remove(trang); trang.Dispose(); trang = null; }
            current = loai;
            trang = (Form)Activator.CreateInstance(loai);
            trang.TopLevel = false;
            trang.FormBorderStyle = FormBorderStyle.None;
            trang.Location = new Point(0, 0);
            trang.AutoScrollMinSize = trang.ClientSize;
            trang.AutoScroll = true;
            trang.Dock = DockStyle.Fill;
            pnlNoiDung.AutoScroll = false;
            pnlNoiDung.Controls.Add(trang);
            trang.Show();
            trang.Location = new Point(0, 0);
            pnlNoiDung.AutoScrollPosition = Point.Empty;
            foreach (Button b in pnlMenu.Controls.OfType<Button>())
                b.BackColor = b == nut ? Color.FromArgb(58, 91, 74) : Color.FromArgb(35, 56, 47);
            if (maDot != null && trang is frmTongHopNhuCau) ((frmTongHopNhuCau)trang).ChonDot(maDot);
            if (maDot != null && trang is frmLapPhieuXuat) ((frmLapPhieuXuat)trang).BatDau(maDot);
            if (maDot != null && trang is frmLapBaoCao) ((frmLapBaoCao)trang).ChonDot(maDot);
            Text = "Quản lý quân trang — " + nut.Text;
        }
        #endregion

        #region Event
        // Created by TV3 - 05/12/2026: Đăng xuất và quay về màn hình đăng nhập.
        private void BtnDangXuatClickEventHandler(object sender, EventArgs e)
        {
            try
            {
                if (!XacNhan("Đăng xuất khỏi phiên làm việc?")) return;
                PhienLamViec.Xoa();
                PhienLamViec.YeuCauDangNhapLai = true;
                Close();
            }
            catch (Exception ex) { Loi(ex); }
        }

        // Created by TV3 - 05/12/2026: Mở form tương ứng mục menu được chọn.
        private void BtnMenuClickEventHandler(object sender, EventArgs e)
        {
            try { OpenPage(loaiForm[(string)((Button)sender).Tag]); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
