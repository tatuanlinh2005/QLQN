using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Resources;
using System.Reflection;
using System.IO;
using System.Text;
using System.Runtime.CompilerServices;

namespace QuanLyQuanTrang.GUI
{
    // Mục đích: Chuẩn hóa nạp control, thông báo và xuất dữ liệu. Người lập: Nhóm.
    internal static class TienIch
    {
        #region Declaration
        private static readonly ResourceManager resources = new ResourceManager("QuanLyQuanTrang.GUI.Properties.ThongBao", Assembly.GetExecutingAssembly());
        internal class LuaChon { public string Ma, Ten; public override string ToString() { return Ten; } }
        // Mỗi DataGridView có trạng thái riêng; không giữ Form đã bị Dispose.
        private static readonly ConditionalWeakTable<DataGridView, PhanTrang> phanTrang =
            new ConditionalWeakTable<DataGridView, PhanTrang>();
        private sealed class PhanTrang
        {
            public List<object[]> DuLieu = new List<object[]>();
            public int Trang;
            public readonly int SoDong = 10;
            public bool DangVe;
            public Button Dau, Truoc, Sau, Cuoi;
            public Label ThongTin;
            public Action SauChuyenTrang;
            public int TongTrang { get { return DuLieu.Count == 0 ? 0 : (DuLieu.Count - 1) / SoDong + 1; } }
        }
        #endregion
        #region Method/Function
        #region Phan trang
        // Gắn các control đã khai báo trong Designer, không tạo giao diện lúc chạy.
        public static void GanPhanTrang(DataGridView dgv, Panel pnl, Button dau,
            Button truoc, Button sau, Button cuoi, ComboBox cbo, Label lbl, Action sauChuyenTrang = null)
        {
            var p = new PhanTrang
            {
                Dau = dau,
                Truoc = truoc,
                Sau = sau,
                Cuoi = cuoi,
                ThongTin = lbl,
                SauChuyenTrang = sauChuyenTrang
            };
            phanTrang.Add(dgv, p);
            // Không sắp xếp cục bộ một trang: truy vấn nguồn quyết định thứ tự toàn bộ dữ liệu.
            foreach (DataGridViewColumn col in dgv.Columns)
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            // Cố định 10 dòng/trang; giữ control Designer để tương thích các Form cũ.
            cbo.SelectedItem = "10";
            cbo.TabStop = false;
            cbo.Enabled = false;
            cbo.Visible = false;
            const string tienTo = "cboSoDong";
            if (cbo.Name.StartsWith(tienTo, StringComparison.Ordinal))
            {
                Control nhanSoDong = pnl.Controls["lblDong" + cbo.Name.Substring(tienTo.Length)];
                if (nhanSoDong != null) nhanSoDong.Visible = false;
            }
            int phai = lbl.Right;
            lbl.Left = cuoi.Right + 8;
            lbl.Width = Math.Max(0, phai - lbl.Left);
            dau.Click += (sender, e) => ChuyenTrang(dgv, p, 0);
            truoc.Click += (sender, e) => ChuyenTrang(dgv, p, p.Trang - 1);
            sau.Click += (sender, e) => ChuyenTrang(dgv, p, p.Trang + 1);
            cuoi.Click += (sender, e) => ChuyenTrang(dgv, p, p.TongTrang - 1);
            dgv.EnabledChanged += (sender, e) => { pnl.Enabled = dgv.Enabled; };
            pnl.Enabled = dgv.Enabled;
            CapNhatThanhTrang(p);
        }
        // Bỏ qua SelectionChanged trung gian khi xóa/nạp lại dòng.
        public static bool DangVeTrang(DataGridView dgv)
        {
            PhanTrang p;
            return phanTrang.TryGetValue(dgv, out p) && p.DangVe;
        }
        private static void ChuyenTrang(DataGridView dgv, PhanTrang p, int trang)
        {
            try
            {
                if (!dgv.Enabled || p.DangVe) return;
                p.Trang = Math.Max(0, Math.Min(trang, p.TongTrang - 1));
                VeTrang(dgv, p, 0);
                if (p.SauChuyenTrang != null) p.SauChuyenTrang();
            }
            catch (Exception ex) { Loi(ex); }
        }
        private static void CapNhatThanhTrang(PhanTrang p)
        {
            int tong = p.DuLieu.Count;
            int dau = p.Trang * p.SoDong;
            p.Dau.Enabled = p.Truoc.Enabled = p.Trang > 0 && tong > 0;
            p.Sau.Enabled = p.Cuoi.Enabled = p.Trang + 1 < p.TongTrang;
            p.ThongTin.Text = tong == 0 ? "0/0 | 0 dòng" :
                (p.Trang + 1) + "/" + p.TongTrang + " | " + (dau + 1) + "–" +
                Math.Min(dau + p.SoDong, tong) + "/" + tong;
        }
        private static void VeTrang(DataGridView dgv, PhanTrang p, int viTri)
        {
            p.DangVe = true;
            dgv.SuspendLayout();
            try
            {
                VeDong(dgv, p.DuLieu.Skip(p.Trang * p.SoDong).Take(p.SoDong));
                if (dgv.Rows.Count > 0)
                {
                    int i = Math.Max(0, Math.Min(viTri, dgv.Rows.Count - 1));
                    dgv.ClearSelection();
                    dgv.CurrentCell = dgv.Rows[i].Cells[0];
                    dgv.Rows[i].Selected = true;
                }
                CapNhatThanhTrang(p);
            }
            finally { dgv.ResumeLayout(); p.DangVe = false; }
        }
        #endregion

        // Created by Nhóm - 05/12/2026: Thông báo lỗi có nội dung từ Resource.
        public static void Loi(Exception ex) { MessageBox.Show(String.Format(resources.GetString("Loi"), ex.Message), Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Exclamation); }
        // Created by Nhóm - 05/12/2026: Thông báo kết quả.
        public static void Bao(string noiDung) { MessageBox.Show(String.Format(resources.GetString("ThongTin"), noiDung), Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        // Created by Nhóm - 05/12/2026: Yêu cầu xác nhận thao tác.
        public static bool XacNhan(string noiDung) { return MessageBox.Show(String.Format(resources.GetString("XacNhan"), noiDung), Application.ProductName, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes; }
        // Created by Nhóm - 05/12/2026: Nạp ComboBox theo mã và tên hiển thị.
        public static void Nap(ComboBox cbo, IEnumerable<KeyValuePair<string, string>> a, bool all = false, string selected = null)
        {
            cbo.BeginUpdate(); try { cbo.Items.Clear(); if (all) cbo.Items.Add(new LuaChon { Ma = "", Ten = "Tất cả" }); foreach (var v in a) cbo.Items.Add(new LuaChon { Ma = v.Key, Ten = v.Value }); if (cbo.Items.Count > 0) cbo.SelectedIndex = 0; if (selected != null) Chon(cbo, selected); } finally { cbo.EndUpdate(); }
        }
        // Created by Nhóm - 05/12/2026: Nạp danh sách giá trị đơn.
        public static void Nap(ComboBox cbo, IEnumerable<string> a, bool all = false, string selected = null) { Nap(cbo, a.Select(s => new KeyValuePair<string, string>(s, s)), all, selected); }
        // Created by Nhóm - 05/12/2026: Lấy mã được chọn.
        public static string Ma(ComboBox cbo) { var a = cbo.SelectedItem as LuaChon; return a == null ? "" : a.Ma; }
        // Created by Nhóm - 05/12/2026: Chọn mã trên danh sách.
        public static void Chon(ComboBox cbo, string ma) { for (int i = 0; i < cbo.Items.Count; i++) if (((LuaChon)cbo.Items[i]).Ma == ma) { cbo.SelectedIndex = i; return; } }
        // Created by Nhóm - 05/12/2026: Nạp dòng vào DataGridView đã có cột Designer.
        public static void Bang(DataGridView dgv, IEnumerable<object[]> rows, string select = null)
        {
            PhanTrang p;
            if (!phanTrang.TryGetValue(dgv, out p)) { VeDong(dgv, rows, select); return; }
            // Lọc/tổng hợp hoàn tất trước khi phân trang; tìm mã cần chọn trên toàn bộ kết quả.
            p.DuLieu = rows.ToList();
            int viTri = select == null ? 0 : p.DuLieu.FindIndex(a => a.Length > 0 && Convert.ToString(a[0]) == select);
            viTri = Math.Max(0, viTri);
            p.Trang = viTri / p.SoDong;
            VeTrang(dgv, p, viTri % p.SoDong);
        }
        private static void VeDong(DataGridView dgv, IEnumerable<object[]> rows, string select = null)
        {
            dgv.Rows.Clear(); foreach (var a in rows) { int i = dgv.Rows.Add(a); var row = dgv.Rows[i]; foreach (DataGridViewCell c in row.Cells) { string s = Convert.ToString(c.Value); if (s == "Từ chối" || s == "Hết hạn") c.Style.ForeColor = Color.FromArgb(160, 55, 45); else if (s == "Đã gửi" || s == "Đã nhập kho" || s == "Đã xuất kho" || s == "Đã gộp vào phiếu") c.Style.ForeColor = Color.FromArgb(36, 110, 70); else if (s == "Đang lập" || s == "Chờ duyệt" || s == "Đang may") c.Style.ForeColor = Color.FromArgb(145, 105, 30); } }
            if (dgv.Rows.Count > 0 && dgv.CurrentRow == null) dgv.CurrentCell = dgv.Rows[0].Cells[0];
            if (select != null) foreach (DataGridViewRow r in dgv.Rows) if (Convert.ToString(r.Cells[0].Value) == select) { dgv.CurrentCell = r.Cells[0]; break; }
        }
        // Created by Nhóm - 05/12/2026: Đọc ô trên dòng chọn.
        public static string O(DataGridView dgv, int col = 0) { return dgv.CurrentRow == null ? "" : Convert.ToString(dgv.CurrentRow.Cells[col].Value); }
        // Created by Nhóm - 05/12/2026: Định dạng ngày.
        public static string Ngay(DateTime? d) { return d.HasValue ? d.Value.ToString("dd/MM/yyyy") : "—"; }
        // Created by Nhóm - 05/12/2026: Kiểm tra tìm kiếm không phân biệt hoa thường.
        public static bool Tim(string s, string q) { return (s ?? "").IndexOf(q ?? "", StringComparison.CurrentCultureIgnoreCase) >= 0; }
        // Created by Nhóm - 05/12/2026: Xuất CSV UTF-8 BOM để Excel đọc tiếng Việt.
        public static void Xuat(DataGridView dgv, string ten)
        {
            using (var dlg = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = ten + ".csv", AddExtension = true })
            { if (dlg.ShowDialog() != DialogResult.OK) return; var lines = new List<string> { String.Join(",", dgv.Columns.Cast<DataGridViewColumn>().Select(c => Csv(c.HeaderText))) }; PhanTrang p; if (phanTrang.TryGetValue(dgv, out p)) lines.AddRange(p.DuLieu.Select(r => String.Join(",", r.Select(c => Csv(Convert.ToString(c)))))); else lines.AddRange(dgv.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).Select(r => String.Join(",", r.Cells.Cast<DataGridViewCell>().Select(c => Csv(Convert.ToString(c.Value)))))); File.WriteAllLines(dlg.FileName, lines, new UTF8Encoding(true)); Bao("Đã xuất dữ liệu CSV."); }
        }
        // Created by Nhóm - 05/12/2026: Escape CSV và ngăn nội dung được đọc thành công thức.
        private static string Csv(string s) { if (!String.IsNullOrEmpty(s) && "=+-@".Contains(s[0])) s = "'" + s; return "\"" + (s ?? "").Replace("\"", "\"\"") + "\""; }
        #endregion
    }
}
