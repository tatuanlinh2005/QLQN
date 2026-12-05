using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanTrang.BLL;
using static QuanLyQuanTrang.GUI.TienIch;

namespace QuanLyQuanTrang.GUI
{
    public partial class frmTieuChuan : Form
    {
        private readonly TV3BLL Db = new TV3BLL();
        private int mode; // 0 = xem, 1 = them phien ban, 2 = ket thuc phien ban
        private bool dangNapBoLoc;

        public frmTieuChuan()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                GanPhanTrang(dgvTieuChuan, pnlTrangTieuChuan, btnDau, btnTruoc, btnSau, btnCuoi, cboTrang, lblTrang, HienChiTiet);
                GanPhanTrang(dgvHieuLuc, pnlTrangHieuLuc, btnHlDau, btnHlTruoc, btnHlSau, btnHlCuoi, cboHlTrang, lblHlTrang);

                dtpNgayXem.Value = Db.Ngay.Date;
                NapDanhMucCombo();
                Nap();
                NapHieuLuc();
                CheDo(0);
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }

        private void NapDanhMucCombo()
        {
            dangNapBoLoc = true;
            try
            {
                var dsQt = Db.QuanTrang.ToDictionary(x => x.Ma, x => x.Ma + " — " + x.Ten);
                TienIch.Nap(cboLocQuanTrang, dsQt, true);
                TienIch.Nap(cboLocDoiTuong, Db.DsDoiTuong, true);
                TienIch.Nap(cboQuanTrang, dsQt, false);
                TienIch.Nap(cboDoiTuong, Db.DsDoiTuong, false);
            }
            finally
            {
                dangNapBoLoc = false;
            }
        }

        private void Nap(string chon = null)
        {
            var locQt = Ma(cboLocQuanTrang);
            var locDt = Ma(cboLocDoiTuong);

            var rows = Db.DsTieuChuan
                .Where(x => (string.IsNullOrEmpty(locQt) || x.Qt == locQt)
                    && (string.IsNullOrEmpty(locDt) || x.DoiTuong == locDt))
                .Select(x =>
                {
                    var qt = Db.QuanTrang.FirstOrDefault(q => q.Ma == x.Qt);
                    var tenQt = qt != null ? qt.Ten : x.Qt;
                    var tenDt = Db.DsDoiTuong.ContainsKey(x.DoiTuong) ? Db.DsDoiTuong[x.DoiTuong] : x.DoiTuong;
                    return new object[]
                    {
                        x.Ma,
                        x.Qt,
                        tenQt,
                        tenDt,
                        x.SoLuong,
                        x.NienHan,
                        Ngay(x.Tu),
                        Ngay(x.Den)
                    };
                })
                .ToList();

            Bang(dgvTieuChuan, rows, chon);
            HienChiTiet();
            lblTrangThai.Text = string.Format("Tổng: {0} phiên bản tiêu chuẩn", rows.Count);
        }

        private void NapHieuLuc()
        {
            var ds = Db.XemTieuChuanHieuLuc(dtpNgayXem.Value.Date, null, null);
            var rows = ds.Select(r =>
            {
                var maTc = Convert.ToString(r[5]);
                var coTc = !string.IsNullOrEmpty(maTc);
                return new object[]
                {
                    r[0] + " - " + r[1],
                    r[4],
                    coTc ? maTc : "—",
                    coTc ? (r[6] + " " + r[2]) : "Chưa có",
                    coTc ? (r[7] + " tháng") : "—"
                };
            }).ToList();

            Bang(dgvHieuLuc, rows);
        }

        private void HienChiTiet()
        {
            if (mode == 1)
                return;

            var ma = O(dgvTieuChuan, 0);
            var tc = Db.DsTieuChuan.FirstOrDefault(x => x.Ma == ma);
            if (tc == null)
            {
                txtMaPhienBan.Clear();
                if (cboQuanTrang.Items.Count > 0) cboQuanTrang.SelectedIndex = 0;
                if (cboDoiTuong.Items.Count > 0) cboDoiTuong.SelectedIndex = 0;
                nudSoLuong.Value = 1;
                nudNienHan.Value = 12;
                dtpTuNgay.Value = Db.Ngay.Date;
                chkCoDen.Checked = false;
                dtpDenNgay.Value = Db.Ngay.Date;
                return;
            }

            txtMaPhienBan.Text = tc.Ma;
            Chon(cboQuanTrang, tc.Qt);
            Chon(cboDoiTuong, tc.DoiTuong);
            nudSoLuong.Value = Math.Max(nudSoLuong.Minimum, Math.Min(nudSoLuong.Maximum, tc.SoLuong));
            nudNienHan.Value = Math.Max(nudNienHan.Minimum, Math.Min(nudNienHan.Maximum, tc.NienHan));
            dtpTuNgay.Value = tc.Tu.Date;
            chkCoDen.Checked = tc.Den.HasValue;
            dtpDenNgay.Value = (tc.Den ?? Db.Ngay).Date;
        }

        private void CheDo(int m)
        {
            mode = m;
            var them = mode == 1;
            var ketThuc = mode == 2;
            var nhapLieu = mode != 0;

            cboQuanTrang.Enabled = them;
            cboDoiTuong.Enabled = them;
            nudSoLuong.Enabled = them;
            nudNienHan.Enabled = them;
            dtpTuNgay.Enabled = them;
            chkCoDen.Enabled = them;
            dtpDenNgay.Enabled = (them && chkCoDen.Checked) || ketThuc;

            pnlDanhSach.Enabled = !nhapLieu;
            pnlPhu.Enabled = !nhapLieu;

            var tcHienTai = Db.DsTieuChuan.FirstOrDefault(x => x.Ma == O(dgvTieuChuan, 0));
            btnThem.Enabled = !nhapLieu;
            btnKetThuc.Enabled = !nhapLieu && tcHienTai != null && !tcHienTai.Den.HasValue;
            btnLuu.Enabled = nhapLieu;
            btnHuy.Enabled = nhapLieu;
        }

        private void BoLoc_Changed(object sender, EventArgs e)
        {
            if (dangNapBoLoc || mode != 0)
                return;

            Nap();
            CheDo(0);
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            try
            {
                var chon = O(dgvTieuChuan, 0);
                var locQt = Ma(cboLocQuanTrang);
                var locDt = Ma(cboLocDoiTuong);
                if (Db.DungSql) Db.LamMoi();
                NapDanhMucCombo();
                dangNapBoLoc = true;
                try
                {
                    Chon(cboLocQuanTrang, locQt);
                    Chon(cboLocDoiTuong, locDt);
                }
                finally
                {
                    dangNapBoLoc = false;
                }
                Nap(chon);
                NapHieuLuc();
                CheDo(0);
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }

        private void dgvTieuChuan_SelectionChanged(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvTieuChuan) || mode != 0)
                return;

            HienChiTiet();
            CheDo(0);
        }

        private void chkCoDen_CheckedChanged(object sender, EventArgs e)
        {
            if (mode == 1)
                dtpDenNgay.Enabled = chkCoDen.Checked;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            try
            {
                NapHieuLuc();
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaPhienBan.Text = "(Tự động tạo)";
            if (cboQuanTrang.Items.Count > 0) cboQuanTrang.SelectedIndex = 0;
            if (cboDoiTuong.Items.Count > 0) cboDoiTuong.SelectedIndex = 0;
            nudSoLuong.Value = 1;
            nudNienHan.Value = 12;
            dtpTuNgay.Value = Db.Ngay.Date;
            chkCoDen.Checked = false;
            dtpDenNgay.Value = Db.Ngay.Date.AddYears(1);
            CheDo(1);
            cboQuanTrang.Focus();
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            var ma = O(dgvTieuChuan, 0);
            var tc = Db.DsTieuChuan.FirstOrDefault(x => x.Ma == ma);
            if (tc == null)
                return;

            HienChiTiet();
            chkCoDen.Checked = true;
            var macDinh = Db.Ngay.Date >= tc.Tu.Date ? Db.Ngay.Date : tc.Tu.Date;
            dtpDenNgay.Value = (tc.Den ?? macDinh).Date;
            CheDo(2);
            dtpDenNgay.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (mode == 1)
                {
                    var qt = Ma(cboQuanTrang);
                    var dt = Ma(cboDoiTuong);
                    var tu = dtpTuNgay.Value.Date;
                    DateTime? den = chkCoDen.Checked ? dtpDenNgay.Value.Date : (DateTime?)null;
                    Db.ThemTieuChuan(qt, dt, (int)nudSoLuong.Value, (int)nudNienHan.Value, tu, den);

                    var moi = Db.DsTieuChuan.FirstOrDefault(x => x.Qt == qt && x.DoiTuong == dt && x.Tu.Date == tu);
                    CheDo(0);
                    Nap(moi != null ? moi.Ma : null);
                    NapHieuLuc();
                    CheDo(0);
                    Bao("Đã thêm phiên bản tiêu chuẩn mới.");
                }
                else if (mode == 2)
                {
                    var ma = O(dgvTieuChuan, 0);
                    if (string.IsNullOrEmpty(ma))
                        return;

                    Db.KetThucTieuChuan(ma, dtpDenNgay.Value.Date);
                    CheDo(0);
                    Nap(ma);
                    NapHieuLuc();
                    CheDo(0);
                    Bao("Đã cập nhật ngày kết thúc tiêu chuẩn [" + ma + "].");
                }
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            CheDo(0);
            HienChiTiet();
            CheDo(0);
        }
    }
}
