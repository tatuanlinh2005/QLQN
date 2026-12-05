using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanTrang.BLL;
using static QuanLyQuanTrang.GUI.TienIch;

namespace QuanLyQuanTrang.GUI
{
    public partial class frmDanhMuc : Form
    {
        private readonly TV3BLL Db = new TV3BLL();
        private int mode; // 0 = xem, 1 = them, 2 = sua

        public frmDanhMuc()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                GanPhanTrang(dgvDonVi, pnlTrangDonVi, btnDvDau, btnDvTruoc, btnDvSau, btnDvCuoi, cboDvTrang, lblDvTrang, () => HienChiTiet("DonVi"));
                GanPhanTrang(dgvKho, pnlTrangKho, btnKhoDau, btnKhoTruoc, btnKhoSau, btnKhoCuoi, cboKhoTrang, lblKhoTrang, () => HienChiTiet("Kho"));
                GanPhanTrang(dgvNcc, pnlTrangNcc, btnNccDau, btnNccTruoc, btnNccSau, btnNccCuoi, cboNccTrang, lblNccTrang, () => HienChiTiet("Ncc"));
                GanPhanTrang(dgvDoiTuong, pnlTrangDoiTuong, btnDtDau, btnDtTruoc, btnDtSau, btnDtCuoi, cboDtTrang, lblDtTrang, () => HienChiTiet("DoiTuong"));

                NapTatCa();
                CheDo(0);
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }

        private string LoaiHienTai()
        {
            switch (tabDanhMuc.SelectedIndex)
            {
                case 0: return "DonVi";
                case 1: return "Kho";
                case 2: return "Ncc";
                default: return "DoiTuong";
            }
        }

        private DataGridView GridHienTai()
        {
            switch (tabDanhMuc.SelectedIndex)
            {
                case 0: return dgvDonVi;
                case 1: return dgvKho;
                case 2: return dgvNcc;
                default: return dgvDoiTuong;
            }
        }

        private void NapTatCa(string chonDonVi = null, string chonKho = null, string chonNcc = null, string chonDt = null)
        {
            NapDonVi(chonDonVi);
            NapKho(chonKho);
            NapNcc(chonNcc);
            NapDoiTuong(chonDt);
            CapNhatTrangThai();
        }

        private void NapDonViChaCombo(string loaiTruMa)
        {
            var dict = new Dictionary<string, string> { { "", "(Không có)" } };
            foreach (var dv in Db.DsDonViChiTiet)
            {
                if (!string.IsNullOrEmpty(loaiTruMa) && string.Equals(dv.Ma, loaiTruMa, StringComparison.OrdinalIgnoreCase))
                    continue;
                dict[dv.Ma] = string.IsNullOrEmpty(dv.CapDonVi)
                    ? dv.Ma + " — " + dv.Ten
                    : dv.Ma + " — " + dv.Ten + " (" + dv.CapDonVi + ")";
            }
            Nap(cboDonViCha, dict, false);
        }

        private void NapDonVi(string chon = null)
        {
            var q = txtTimDonVi.Text.Trim();
            var tenTheoMa = Db.DsDonViChiTiet.ToDictionary(x => x.Ma, x => x.Ten);
            var rows = Db.DsDonViChiTiet
                .Where(x => string.IsNullOrEmpty(q)
                    || Tim(x.Ma, q)
                    || Tim(x.Ten, q)
                    || Tim(x.CapDonVi, q)
                    || Tim(x.MaDonViCha, q))
                .Select(x => new object[]
                {
                    x.Ma,
                    x.Ten,
                    x.CapDonVi ?? "",
                    !string.IsNullOrEmpty(x.MaDonViCha)
                        ? (tenTheoMa.ContainsKey(x.MaDonViCha) ? x.MaDonViCha + " - " + tenTheoMa[x.MaDonViCha] : x.MaDonViCha)
                        : "—"
                })
                .ToList();

            Bang(dgvDonVi, rows, chon);
            HienChiTiet("DonVi");
        }

        private void NapKho(string chon = null)
        {
            var q = txtTimKho.Text.Trim();
            var rows = Db.DsKhoChiTiet
                .Where(x => string.IsNullOrEmpty(q)
                    || Tim(x.Ma, q)
                    || Tim(x.Ten, q)
                    || Tim(x.ViTri, q))
                .Select(x => new object[] { x.Ma, x.Ten, x.ViTri ?? "" })
                .ToList();

            Bang(dgvKho, rows, chon);
            HienChiTiet("Kho");
        }

        private void NapNcc(string chon = null)
        {
            var q = txtTimNcc.Text.Trim();
            var rows = Db.DsNccChiTiet
                .Where(x => string.IsNullOrEmpty(q)
                    || Tim(x.Ma, q)
                    || Tim(x.Ten, q)
                    || Tim(x.SoDienThoai, q)
                    || Tim(x.DiaChi, q))
                .Select(x => new object[] { x.Ma, x.Ten, x.SoDienThoai ?? "", x.DiaChi ?? "" })
                .ToList();

            Bang(dgvNcc, rows, chon);
            HienChiTiet("Ncc");
        }

        private void NapDoiTuong(string chon = null)
        {
            var q = txtTimDoiTuong.Text.Trim();
            var rows = Db.DsDoiTuong
                .Where(kv => string.IsNullOrEmpty(q) || Tim(kv.Key, q) || Tim(kv.Value, q))
                .Select(kv => new object[] { kv.Key, kv.Value })
                .ToList();

            Bang(dgvDoiTuong, rows, chon);
            HienChiTiet("DoiTuong");
        }

        private void HienChiTiet(string loai)
        {
            if (mode == 1 && loai == LoaiHienTai())
                return;

            switch (loai)
            {
                case "DonVi":
                    {
                        var ma = O(dgvDonVi, 0);
                        var dv = Db.DsDonViChiTiet.FirstOrDefault(x => x.Ma == ma);
                        if (dv == null)
                        {
                            txtMaDonVi.Clear();
                            txtTenDonVi.Clear();
                            cboCapDonVi.SelectedIndex = -1;
                            cboCapDonVi.Text = "";
                            NapDonViChaCombo(null);
                            Chon(cboDonViCha, "");
                            return;
                        }
                        txtMaDonVi.Text = dv.Ma;
                        txtTenDonVi.Text = dv.Ten;
                        cboCapDonVi.Text = dv.CapDonVi ?? "";
                        NapDonViChaCombo(dv.Ma);
                        Chon(cboDonViCha, dv.MaDonViCha ?? "");
                        break;
                    }
                case "Kho":
                    {
                        var ma = O(dgvKho, 0);
                        var k = Db.DsKhoChiTiet.FirstOrDefault(x => x.Ma == ma);
                        if (k == null)
                        {
                            txtMaKho.Clear();
                            txtTenKho.Clear();
                            txtViTriKho.Clear();
                            return;
                        }
                        txtMaKho.Text = k.Ma;
                        txtTenKho.Text = k.Ten;
                        txtViTriKho.Text = k.ViTri ?? "";
                        break;
                    }
                case "Ncc":
                    {
                        var ma = O(dgvNcc, 0);
                        var n = Db.DsNccChiTiet.FirstOrDefault(x => x.Ma == ma);
                        if (n == null)
                        {
                            txtMaNcc.Clear();
                            txtTenNcc.Clear();
                            txtSdtNcc.Clear();
                            txtDiaChiNcc.Clear();
                            return;
                        }
                        txtMaNcc.Text = n.Ma;
                        txtTenNcc.Text = n.Ten;
                        txtSdtNcc.Text = n.SoDienThoai ?? "";
                        txtDiaChiNcc.Text = n.DiaChi ?? "";
                        break;
                    }
                default:
                    {
                        var ma = O(dgvDoiTuong, 0);
                        if (string.IsNullOrEmpty(ma) || !Db.DsDoiTuong.ContainsKey(ma))
                        {
                            txtMaDoiTuong.Clear();
                            txtTenDoiTuong.Clear();
                            return;
                        }
                        txtMaDoiTuong.Text = ma;
                        txtTenDoiTuong.Text = Db.DsDoiTuong[ma];
                        break;
                    }
            }
        }

        private void CapNhatTrangThai()
        {
            var loai = LoaiHienTai();
            switch (loai)
            {
                case "DonVi":
                    lblTrangThai.Text = string.Format("Đơn vị: {0} bản ghi", Db.DsDonViChiTiet.Count);
                    break;
                case "Kho":
                    lblTrangThai.Text = string.Format("Kho hàng: {0} bản ghi", Db.DsKhoChiTiet.Count);
                    break;
                case "Ncc":
                    lblTrangThai.Text = string.Format("Nhà cung cấp: {0} bản ghi", Db.DsNccChiTiet.Count);
                    break;
                default:
                    lblTrangThai.Text = string.Format("Đối tượng: {0} bản ghi", Db.DsDoiTuong.Count);
                    break;
            }
        }

        private void CheDo(int m)
        {
            mode = m;
            var them = mode == 1;
            var nhapLieu = mode != 0;

            pnlDsDonVi.Enabled = !nhapLieu;
            pnlDsKho.Enabled = !nhapLieu;
            pnlDsNcc.Enabled = !nhapLieu;
            pnlDsDoiTuong.Enabled = !nhapLieu;

            txtMaDonVi.ReadOnly = !them;
            txtTenDonVi.ReadOnly = !nhapLieu;
            cboCapDonVi.Enabled = nhapLieu;
            cboDonViCha.Enabled = nhapLieu;

            txtMaKho.ReadOnly = !them;
            txtTenKho.ReadOnly = !nhapLieu;
            txtViTriKho.ReadOnly = !nhapLieu;

            txtMaNcc.ReadOnly = !them;
            txtTenNcc.ReadOnly = !nhapLieu;
            txtSdtNcc.ReadOnly = !nhapLieu;
            txtDiaChiNcc.ReadOnly = !nhapLieu;

            txtMaDoiTuong.ReadOnly = !them;
            txtTenDoiTuong.ReadOnly = !nhapLieu;

            var coDong = GridHienTai().CurrentRow != null;
            btnThem.Enabled = !nhapLieu;
            btnSua.Enabled = !nhapLieu && coDong;
            btnXoa.Enabled = !nhapLieu && coDong;
            btnLuu.Enabled = nhapLieu;
            btnHuy.Enabled = nhapLieu;
        }

        private void tabDanhMuc_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (mode != 0)
            {
                e.Cancel = true;
                Bao("Vui lòng Lưu hoặc Hủy thao tác đang nhập trước khi chuyển tab.");
            }
        }

        private void tabDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (mode != 0)
                return;

            HienChiTiet(LoaiHienTai());
            CapNhatTrangThai();
            CheDo(0);
        }

        private void TimKiem_TextChanged(object sender, EventArgs e)
        {
            if (mode != 0)
                return;

            switch (LoaiHienTai())
            {
                case "DonVi": NapDonVi(); break;
                case "Kho": NapKho(); break;
                case "Ncc": NapNcc(); break;
                default: NapDoiTuong(); break;
            }
            CheDo(0);
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            try
            {
                var dv = O(dgvDonVi, 0);
                var kho = O(dgvKho, 0);
                var ncc = O(dgvNcc, 0);
                var dt = O(dgvDoiTuong, 0);
                if (Db.DungSql) Db.LamMoi();
                NapTatCa(dv, kho, ncc, dt);
                CheDo(0);
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }

        private void dgvDonVi_SelectionChanged(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvDonVi) || mode != 0) return;
            HienChiTiet("DonVi");
            if (tabDanhMuc.SelectedIndex == 0) CheDo(0);
        }

        private void dgvKho_SelectionChanged(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvKho) || mode != 0) return;
            HienChiTiet("Kho");
            if (tabDanhMuc.SelectedIndex == 1) CheDo(0);
        }

        private void dgvNcc_SelectionChanged(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvNcc) || mode != 0) return;
            HienChiTiet("Ncc");
            if (tabDanhMuc.SelectedIndex == 2) CheDo(0);
        }

        private void dgvDoiTuong_SelectionChanged(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvDoiTuong) || mode != 0) return;
            HienChiTiet("DoiTuong");
            if (tabDanhMuc.SelectedIndex == 3) CheDo(0);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            switch (LoaiHienTai())
            {
                case "DonVi":
                    txtMaDonVi.Clear();
                    txtTenDonVi.Clear();
                    cboCapDonVi.SelectedIndex = -1;
                    cboCapDonVi.Text = "";
                    NapDonViChaCombo(null);
                    Chon(cboDonViCha, "");
                    CheDo(1);
                    txtMaDonVi.Focus();
                    break;
                case "Kho":
                    txtMaKho.Clear();
                    txtTenKho.Clear();
                    txtViTriKho.Clear();
                    CheDo(1);
                    txtMaKho.Focus();
                    break;
                case "Ncc":
                    txtMaNcc.Clear();
                    txtTenNcc.Clear();
                    txtSdtNcc.Clear();
                    txtDiaChiNcc.Clear();
                    CheDo(1);
                    txtMaNcc.Focus();
                    break;
                default:
                    txtMaDoiTuong.Clear();
                    txtTenDoiTuong.Clear();
                    CheDo(1);
                    txtMaDoiTuong.Focus();
                    break;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(O(GridHienTai(), 0)))
                return;

            CheDo(2);
            switch (LoaiHienTai())
            {
                case "DonVi": txtTenDonVi.Focus(); break;
                case "Kho": txtTenKho.Focus(); break;
                case "Ncc": txtTenNcc.Focus(); break;
                default: txtTenDoiTuong.Focus(); break;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var them = mode == 1;
                var loai = LoaiHienTai();
                string ma;

                switch (loai)
                {
                    case "DonVi":
                        ma = txtMaDonVi.Text.Trim().ToUpperInvariant();
                        var cha = Ma(cboDonViCha);
                        Db.LuuDonVi(
                            ma,
                            txtTenDonVi.Text.Trim(),
                            cboCapDonVi.Text.Trim(),
                            string.IsNullOrEmpty(cha) ? null : cha,
                            them);
                        CheDo(0);
                        NapDonVi(ma);
                        break;
                    case "Kho":
                        ma = txtMaKho.Text.Trim().ToUpperInvariant();
                        Db.LuuKho(ma, txtTenKho.Text.Trim(), txtViTriKho.Text.Trim(), them);
                        CheDo(0);
                        NapKho(ma);
                        break;
                    case "Ncc":
                        ma = txtMaNcc.Text.Trim().ToUpperInvariant();
                        Db.LuuNcc(ma, txtTenNcc.Text.Trim(), txtSdtNcc.Text.Trim(), txtDiaChiNcc.Text.Trim(), them);
                        CheDo(0);
                        NapNcc(ma);
                        break;
                    default:
                        ma = txtMaDoiTuong.Text.Trim().ToUpperInvariant();
                        Db.LuuDoiTuong(ma, txtTenDoiTuong.Text.Trim(), them);
                        CheDo(0);
                        NapDoiTuong(ma);
                        break;
                }

                CapNhatTrangThai();
                CheDo(0);
                Bao("Đã lưu thông tin danh mục.");
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            CheDo(0);
            HienChiTiet(LoaiHienTai());
            CheDo(0);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                var loai = LoaiHienTai();
                var ma = O(GridHienTai(), 0);
                if (string.IsNullOrEmpty(ma))
                    return;

                if (!XacNhan("Bạn có chắc muốn xóa mục [" + ma + "]?"))
                    return;

                Db.XoaDanhMuc(loai, ma);
                switch (loai)
                {
                    case "DonVi": NapDonVi(); break;
                    case "Kho": NapKho(); break;
                    case "Ncc": NapNcc(); break;
                    default: NapDoiTuong(); break;
                }
                CapNhatTrangThai();
                CheDo(0);
                Bao("Đã xóa [" + ma + "].");
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }
    }
}
