using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using QuanLyQuanTrang.BLL;
using static QuanLyQuanTrang.GUI.TienIch;

namespace QuanLyQuanTrang.GUI
{
    public partial class frmQuanTrang : Form
    {
        private readonly TV3BLL Db = new TV3BLL();
        private int mode; // 0 = xem, 1 = them, 2 = sua

        private sealed class MucCo
        {
            public string Ma;
            public string HienThi;

            public override string ToString()
            {
                return HienThi;
            }
        }

        public frmQuanTrang()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                GanPhanTrang(dgvQuanTrang, pnlTrangQuanTrang, btnDau, btnTruoc, btnSau, btnCuoi, cboTrang, lblTrang, HienChiTiet);
                NapDanhSachCo();
                Nap();
                CheDo(0);
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }

        private void NapDanhSachCo()
        {
            clbCo.Items.Clear();
            foreach (var kv in Db.Co)
            {
                var hienThi = string.Equals(kv.Key, kv.Value, StringComparison.OrdinalIgnoreCase)
                    ? kv.Key
                    : kv.Key + " — " + kv.Value;
                clbCo.Items.Add(new MucCo { Ma = kv.Key, HienThi = hienThi }, false);
            }
        }

        private void Nap(string chon = null)
        {
            var q = txtTimKiem.Text.Trim();
            var rows = Db.QuanTrang
                .Where(x => string.IsNullOrEmpty(q)
                    || Tim(x.Ma, q)
                    || Tim(x.Ten, q)
                    || Tim(x.ChungLoai, q)
                    || Tim(x.Dvt, q))
                .Select(x => new object[]
                {
                    x.Ma,
                    x.Ten,
                    x.ChungLoai ?? "",
                    x.Dvt,
                    string.Join(", ", x.Co ?? new string[0])
                })
                .ToList();

            Bang(dgvQuanTrang, rows, chon);
            HienChiTiet();
            lblTrangThai.Text = string.Format("Tổng: {0} mặt hàng quân trang", rows.Count);
        }

        private void HienChiTiet()
        {
            if (mode == 1)
                return;

            var ma = O(dgvQuanTrang, 0);
            var qt = Db.QuanTrang.FirstOrDefault(x => x.Ma == ma);
            if (qt == null)
            {
                txtMa.Clear();
                txtTen.Clear();
                txtChungLoai.Clear();
                txtDvt.Clear();
                BoChonTatCaCo();
                return;
            }

            txtMa.Text = qt.Ma;
            txtTen.Text = qt.Ten;
            txtChungLoai.Text = qt.ChungLoai ?? "";
            txtDvt.Text = qt.Dvt;
            for (var i = 0; i < clbCo.Items.Count; i++)
            {
                var muc = (MucCo)clbCo.Items[i];
                clbCo.SetItemChecked(i, qt.Co != null && qt.Co.Contains(muc.Ma));
            }
        }

        private void BoChonTatCaCo()
        {
            for (var i = 0; i < clbCo.Items.Count; i++)
                clbCo.SetItemChecked(i, false);
        }

        private void CheDo(int m)
        {
            mode = m;
            var dangNhapLieu = mode != 0;

            txtMa.ReadOnly = mode != 1;
            txtTen.ReadOnly = !dangNhapLieu;
            txtChungLoai.ReadOnly = !dangNhapLieu;
            txtDvt.ReadOnly = !dangNhapLieu;
            clbCo.Enabled = dangNhapLieu;

            pnlDanhSach.Enabled = !dangNhapLieu;
            btnThem.Enabled = !dangNhapLieu;
            btnSua.Enabled = !dangNhapLieu && dgvQuanTrang.CurrentRow != null;
            btnXoa.Enabled = !dangNhapLieu && dgvQuanTrang.CurrentRow != null;
            btnLuu.Enabled = dangNhapLieu;
            btnHuy.Enabled = dangNhapLieu;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (mode == 0)
            {
                Nap();
                CheDo(0);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            try
            {
                var ma = O(dgvQuanTrang, 0);
                if (Db.DungSql) Db.LamMoi();
                NapDanhSachCo();
                Nap(ma);
                CheDo(0);
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }

        private void dgvQuanTrang_SelectionChanged(object sender, EventArgs e)
        {
            if (DangVeTrang(dgvQuanTrang) || mode != 0)
                return;

            HienChiTiet();
            CheDo(0);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMa.Clear();
            txtTen.Clear();
            txtChungLoai.Clear();
            txtDvt.Clear();
            BoChonTatCaCo();
            CheDo(1);
            txtMa.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(O(dgvQuanTrang, 0)))
                return;

            CheDo(2);
            txtTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var dsCo = new List<string>();
                for (var i = 0; i < clbCo.Items.Count; i++)
                {
                    if (clbCo.GetItemChecked(i))
                        dsCo.Add(((MucCo)clbCo.Items[i]).Ma);
                }

                var ma = txtMa.Text.Trim().ToUpperInvariant();
                Db.LuuQuanTrang(
                    ma,
                    txtTen.Text.Trim(),
                    txtChungLoai.Text.Trim(),
                    txtDvt.Text.Trim(),
                    dsCo.ToArray(),
                    mode == 1);

                CheDo(0);
                Nap(ma);
                CheDo(0);
                Bao("Đã lưu thông tin quân trang.");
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

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                var ma = O(dgvQuanTrang, 0);
                if (string.IsNullOrEmpty(ma))
                    return;

                if (!XacNhan("Bạn có chắc muốn xóa quân trang [" + ma + "]?"))
                    return;

                Db.XoaQuanTrang(ma);
                Nap();
                CheDo(0);
                Bao("Đã xóa quân trang [" + ma + "].");
            }
            catch (Exception ex)
            {
                Loi(ex);
            }
        }
    }
}
