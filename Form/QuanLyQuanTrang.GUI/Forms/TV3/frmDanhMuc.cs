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
    // Mục đích: Quản trị đơn vị, kho, nhà cung cấp, đối tượng. Người lập: TV3.
    public partial class frmDanhMuc : Form
    {
        #region Declaration
        private readonly TV3BLL Db = new TV3BLL();
        private bool busy;
        private readonly Dictionary<string, bool> them = new Dictionary<string, bool>();
        #endregion
        #region Constructor
        // Created by TV3 - 05/12/2026: Khởi tạo Form.
        public frmDanhMuc()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                try {
                    GanPhanTrang(dgvDonVi, pnlTrangDonVi, btnDauDonVi, btnTruocDonVi, btnSauDonVi, btnCuoiDonVi, cboSoDongDonVi, lblTrangDonVi);
                    GanPhanTrang(dgvKho, pnlTrangKho, btnDauKho, btnTruocKho, btnSauKho, btnCuoiKho, cboSoDongKho, lblTrangKho);
                    GanPhanTrang(dgvNcc, pnlTrangNcc, btnDauNcc, btnTruocNcc, btnSauNcc, btnCuoiNcc, cboSoDongNcc, lblTrangNcc);
                    GanPhanTrang(dgvDoiTuong, pnlTrangDoiTuong, btnDauDoiTuong, btnTruocDoiTuong, btnSauDoiTuong, btnCuoiDoiTuong, cboSoDongDoiTuong, lblTrangDoiTuong);
                    foreach (var l in new[] { "DonVi", "Kho", "Ncc", "DoiTuong" }) { them[l] = true; TaiBang(l, null); }
                } catch (Exception ex) { Loi(ex); }
            }
        }
        #endregion
        #region Method/Function
        // Created by TV3 - 05/12/2026: Từ điển của loại danh mục.
        private Dictionary<string, string> TuDien(string loai)
        {
            switch (loai) { case "DonVi": return Db.DonVi; case "Kho": return Db.Kho; case "Ncc": return Db.Ncc; default: return Db.DsDoiTuong; }
        }
        // Created by TV3 - 05/12/2026: Tìm control theo tên và loại danh mục.
        private T Tim<T>(string tien, string loai) where T : Control { return (T)Controls.Find(tien + loai, true)[0]; }
        // Created by TV3 - 05/12/2026: Nạp lưới của loại danh mục.
        private void TaiBang(string loai, string ma)
        {
            busy = true;
            Bang(Tim<DataGridView>("dgv", loai), TuDien(loai).OrderBy(x => x.Key).Select(x => new object[] { x.Key, x.Value }), ma);
            busy = false; HienThi(loai);
        }
        // Created by TV3 - 05/12/2026: Đưa dòng đang chọn lên vùng nhập.
        private void HienThi(string loai)
        {
            var g = Tim<DataGridView>("dgv", loai); var m = Tim<TextBox>("txtMa", loai); var t = Tim<TextBox>("txtTen", loai);
            string ma = O(g, 0);
            if (ma == "") { Moi(loai); return; }
            m.ReadOnly = true; m.Text = ma; t.Text = O(g, 1); them[loai] = false;
        }
        // Created by TV3 - 05/12/2026: Xóa trắng vùng nhập.
        private void Moi(string loai)
        {
            var m = Tim<TextBox>("txtMa", loai); m.ReadOnly = false; m.Clear(); Tim<TextBox>("txtTen", loai).Clear(); them[loai] = true; m.Focus();
        }
        // Created by TV3 - 05/12/2026: Lưu (thêm hoặc sửa) một mục.
        private void Luu(string loai)
        {
            string ma = Tim<TextBox>("txtMa", loai).Text.Trim().ToUpperInvariant();
            Db.LuuDanhMuc(loai, ma, Tim<TextBox>("txtTen", loai).Text, them[loai]);
            TaiBang(loai, ma); lblTrangThai.Text = "Đã lưu " + ma + ".";
        }
        // Created by TV3 - 05/12/2026: Xóa một mục; đang được dùng thì bị chặn.
        private void Xoa(string loai)
        {
            string ma = Tim<TextBox>("txtMa", loai).Text.Trim(); if (ma == "") throw new InvalidOperationException("Chưa chọn mục cần xóa.");
            if (!XacNhan("Xóa " + ma + ".")) return;
            Db.XoaDanhMuc(loai, ma); TaiBang(loai, null); lblTrangThai.Text = "Đã xóa " + ma + ".";
        }
        #endregion
        #region Event
        // Created by TV3 - 05/12/2026: Xử lý sự kiện DgvDonViSelectionChangedEventHandler.
        private void DgvDonViSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvDonVi)) return; HienThi("DonVi"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnMoiDonViClickEventHandler.
        private void BtnMoiDonViClickEventHandler(object sender, EventArgs e)
        {
            try { Moi("DonVi"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnLuuDonViClickEventHandler.
        private void BtnLuuDonViClickEventHandler(object sender, EventArgs e)
        {
            try { Luu("DonVi"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnXoaDonViClickEventHandler.
        private void BtnXoaDonViClickEventHandler(object sender, EventArgs e)
        {
            try { Xoa("DonVi"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện DgvKhoSelectionChangedEventHandler.
        private void DgvKhoSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvKho)) return; HienThi("Kho"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnMoiKhoClickEventHandler.
        private void BtnMoiKhoClickEventHandler(object sender, EventArgs e)
        {
            try { Moi("Kho"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnLuuKhoClickEventHandler.
        private void BtnLuuKhoClickEventHandler(object sender, EventArgs e)
        {
            try { Luu("Kho"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnXoaKhoClickEventHandler.
        private void BtnXoaKhoClickEventHandler(object sender, EventArgs e)
        {
            try { Xoa("Kho"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện DgvNccSelectionChangedEventHandler.
        private void DgvNccSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvNcc)) return; HienThi("Ncc"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnMoiNccClickEventHandler.
        private void BtnMoiNccClickEventHandler(object sender, EventArgs e)
        {
            try { Moi("Ncc"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnLuuNccClickEventHandler.
        private void BtnLuuNccClickEventHandler(object sender, EventArgs e)
        {
            try { Luu("Ncc"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnXoaNccClickEventHandler.
        private void BtnXoaNccClickEventHandler(object sender, EventArgs e)
        {
            try { Xoa("Ncc"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện DgvDoiTuongSelectionChangedEventHandler.
        private void DgvDoiTuongSelectionChangedEventHandler(object sender, EventArgs e)
        {
            try { if (busy || DangVeTrang(dgvDoiTuong)) return; HienThi("DoiTuong"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnMoiDoiTuongClickEventHandler.
        private void BtnMoiDoiTuongClickEventHandler(object sender, EventArgs e)
        {
            try { Moi("DoiTuong"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnLuuDoiTuongClickEventHandler.
        private void BtnLuuDoiTuongClickEventHandler(object sender, EventArgs e)
        {
            try { Luu("DoiTuong"); }
            catch (Exception ex) { Loi(ex); }
        }
        // Created by TV3 - 05/12/2026: Xử lý sự kiện BtnXoaDoiTuongClickEventHandler.
        private void BtnXoaDoiTuongClickEventHandler(object sender, EventArgs e)
        {
            try { Xoa("DoiTuong"); }
            catch (Exception ex) { Loi(ex); }
        }
        #endregion
    }
}
