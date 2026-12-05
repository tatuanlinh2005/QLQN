using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanTrang.GUI
{
    partial class frmTieuChuan
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTieuDe;
        private Label lblDuongDan;

        private Panel pnlDanhSach;
        private Label lblLocQuanTrang;
        private ComboBox cboLocQuanTrang;
        private Label lblLocDoiTuong;
        private ComboBox cboLocDoiTuong;
        private Button btnTaiLai;
        private DataGridView dgvTieuChuan;
        private DataGridViewTextBoxColumn colMaTc;
        private DataGridViewTextBoxColumn colMaQt;
        private DataGridViewTextBoxColumn colTenQt;
        private DataGridViewTextBoxColumn colDoiTuong;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colNienHan;
        private DataGridViewTextBoxColumn colTuNgay;
        private DataGridViewTextBoxColumn colDenNgay;
        private Panel pnlTrangTieuChuan;
        private Button btnDau;
        private Button btnTruoc;
        private ComboBox cboTrang;
        private Button btnSau;
        private Button btnCuoi;
        private Label lblTrang;

        private Panel pnlThongTin;
        private Label lblThongTinTieuDe;
        private Label lblMaPhienBan;
        private TextBox txtMaPhienBan;
        private Label lblQuanTrang;
        private ComboBox cboQuanTrang;
        private Label lblDoiTuong;
        private ComboBox cboDoiTuong;
        private Label lblSoLuong;
        private NumericUpDown nudSoLuong;
        private Label lblNienHan;
        private NumericUpDown nudNienHan;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private CheckBox chkCoDen;
        private DateTimePicker dtpDenNgay;

        private Panel pnlPhu;
        private Label lblPhuTieuDe;
        private Label lblNgayXem;
        private DateTimePicker dtpNgayXem;
        private Button btnXem;
        private DataGridView dgvHieuLuc;
        private DataGridViewTextBoxColumn colHlQuanTrang;
        private DataGridViewTextBoxColumn colHlDoiTuong;
        private DataGridViewTextBoxColumn colHlMaTc;
        private DataGridViewTextBoxColumn colHlDinhMuc;
        private DataGridViewTextBoxColumn colHlNienHan;
        private Panel pnlTrangHieuLuc;
        private Button btnHlDau;
        private Button btnHlTruoc;
        private ComboBox cboHlTrang;
        private Button btnHlSau;
        private Button btnHlCuoi;
        private Label lblHlTrang;

        private Button btnThem;
        private Button btnKetThuc;
        private Button btnLuu;
        private Button btnHuy;
        private Label lblTrangThai;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTieuDe = new Label();
            this.lblDuongDan = new Label();
            this.pnlDanhSach = new Panel();
            this.lblLocQuanTrang = new Label();
            this.cboLocQuanTrang = new ComboBox();
            this.lblLocDoiTuong = new Label();
            this.cboLocDoiTuong = new ComboBox();
            this.btnTaiLai = new Button();
            this.dgvTieuChuan = new DataGridView();
            this.colMaTc = new DataGridViewTextBoxColumn();
            this.colMaQt = new DataGridViewTextBoxColumn();
            this.colTenQt = new DataGridViewTextBoxColumn();
            this.colDoiTuong = new DataGridViewTextBoxColumn();
            this.colSoLuong = new DataGridViewTextBoxColumn();
            this.colNienHan = new DataGridViewTextBoxColumn();
            this.colTuNgay = new DataGridViewTextBoxColumn();
            this.colDenNgay = new DataGridViewTextBoxColumn();
            this.pnlTrangTieuChuan = new Panel();
            this.btnDau = new Button();
            this.btnTruoc = new Button();
            this.cboTrang = new ComboBox();
            this.btnSau = new Button();
            this.btnCuoi = new Button();
            this.lblTrang = new Label();
            this.pnlThongTin = new Panel();
            this.lblThongTinTieuDe = new Label();
            this.lblMaPhienBan = new Label();
            this.txtMaPhienBan = new TextBox();
            this.lblQuanTrang = new Label();
            this.cboQuanTrang = new ComboBox();
            this.lblDoiTuong = new Label();
            this.cboDoiTuong = new ComboBox();
            this.lblSoLuong = new Label();
            this.nudSoLuong = new NumericUpDown();
            this.lblNienHan = new Label();
            this.nudNienHan = new NumericUpDown();
            this.lblTuNgay = new Label();
            this.dtpTuNgay = new DateTimePicker();
            this.chkCoDen = new CheckBox();
            this.dtpDenNgay = new DateTimePicker();
            this.pnlPhu = new Panel();
            this.lblPhuTieuDe = new Label();
            this.lblNgayXem = new Label();
            this.dtpNgayXem = new DateTimePicker();
            this.btnXem = new Button();
            this.dgvHieuLuc = new DataGridView();
            this.colHlQuanTrang = new DataGridViewTextBoxColumn();
            this.colHlDoiTuong = new DataGridViewTextBoxColumn();
            this.colHlMaTc = new DataGridViewTextBoxColumn();
            this.colHlDinhMuc = new DataGridViewTextBoxColumn();
            this.colHlNienHan = new DataGridViewTextBoxColumn();
            this.pnlTrangHieuLuc = new Panel();
            this.btnHlDau = new Button();
            this.btnHlTruoc = new Button();
            this.cboHlTrang = new ComboBox();
            this.btnHlSau = new Button();
            this.btnHlCuoi = new Button();
            this.lblHlTrang = new Label();
            this.btnThem = new Button();
            this.btnKetThuc = new Button();
            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.lblTrangThai = new Label();

            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTieuChuan)).BeginInit();
            this.pnlTrangTieuChuan.SuspendLayout();
            this.pnlThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNienHan)).BeginInit();
            this.pnlPhu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuLuc)).BeginInit();
            this.pnlTrangHieuLuc.SuspendLayout();
            this.SuspendLayout();

            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = Color.FromArgb(28, 36, 30);
            this.lblTieuDe.Location = new Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new Size(270, 36);
            this.lblTieuDe.Text = "Tiêu chuẩn cấp phát";

            // lblDuongDan
            this.lblDuongDan.AutoSize = true;
            this.lblDuongDan.Font = new Font("Segoe UI", 9.5F);
            this.lblDuongDan.ForeColor = Color.FromArgb(95, 108, 99);
            this.lblDuongDan.Location = new Point(22, 50);
            this.lblDuongDan.Name = "lblDuongDan";
            this.lblDuongDan.Size = new Size(210, 17);
            this.lblDuongDan.Text = "Trang chủ  ›  Tiêu chuẩn cấp phát";

            // pnlDanhSach
            this.pnlDanhSach.BackColor = Color.White;
            this.pnlDanhSach.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDanhSach.Controls.Add(this.lblLocQuanTrang);
            this.pnlDanhSach.Controls.Add(this.cboLocQuanTrang);
            this.pnlDanhSach.Controls.Add(this.lblLocDoiTuong);
            this.pnlDanhSach.Controls.Add(this.cboLocDoiTuong);
            this.pnlDanhSach.Controls.Add(this.btnTaiLai);
            this.pnlDanhSach.Controls.Add(this.dgvTieuChuan);
            this.pnlDanhSach.Controls.Add(this.pnlTrangTieuChuan);
            this.pnlDanhSach.Location = new Point(20, 78);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Size = new Size(1080, 260);
            this.pnlDanhSach.TabIndex = 0;

            // lblLocQuanTrang
            this.lblLocQuanTrang.AutoSize = true;
            this.lblLocQuanTrang.Location = new Point(14, 15);
            this.lblLocQuanTrang.Name = "lblLocQuanTrang";
            this.lblLocQuanTrang.Size = new Size(80, 19);
            this.lblLocQuanTrang.Text = "Quân trang:";

            // cboLocQuanTrang
            this.cboLocQuanTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocQuanTrang.FormattingEnabled = true;
            this.cboLocQuanTrang.Location = new Point(100, 11);
            this.cboLocQuanTrang.Name = "cboLocQuanTrang";
            this.cboLocQuanTrang.Size = new Size(276, 26);
            this.cboLocQuanTrang.TabIndex = 0;
            this.cboLocQuanTrang.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);

            // lblLocDoiTuong
            this.lblLocDoiTuong.AutoSize = true;
            this.lblLocDoiTuong.Location = new Point(392, 15);
            this.lblLocDoiTuong.Name = "lblLocDoiTuong";
            this.lblLocDoiTuong.Size = new Size(74, 19);
            this.lblLocDoiTuong.Text = "Đối tượng:";

            // cboLocDoiTuong
            this.cboLocDoiTuong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocDoiTuong.FormattingEnabled = true;
            this.cboLocDoiTuong.Location = new Point(472, 11);
            this.cboLocDoiTuong.Name = "cboLocDoiTuong";
            this.cboLocDoiTuong.Size = new Size(234, 26);
            this.cboLocDoiTuong.TabIndex = 1;
            this.cboLocDoiTuong.SelectedIndexChanged += new System.EventHandler(this.BoLoc_Changed);

            // btnTaiLai
            this.btnTaiLai.BackColor = Color.White;
            this.btnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnTaiLai.FlatStyle = FlatStyle.Flat;
            this.btnTaiLai.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnTaiLai.Location = new Point(720, 10);
            this.btnTaiLai.Name = "btnTaiLai";
            this.btnTaiLai.Size = new Size(96, 28);
            this.btnTaiLai.TabIndex = 2;
            this.btnTaiLai.Text = "Tải lại";
            this.btnTaiLai.UseVisualStyleBackColor = false;
            this.btnTaiLai.Click += new System.EventHandler(this.btnTaiLai_Click);

            // dgvTieuChuan
            this.dgvTieuChuan.AllowUserToAddRows = false;
            this.dgvTieuChuan.AllowUserToDeleteRows = false;
            this.dgvTieuChuan.AllowUserToResizeRows = false;
            this.dgvTieuChuan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 246);
            this.dgvTieuChuan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTieuChuan.BackgroundColor = Color.White;
            this.dgvTieuChuan.BorderStyle = BorderStyle.None;
            this.dgvTieuChuan.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.dgvTieuChuan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 228);
            this.dgvTieuChuan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvTieuChuan.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 56, 47);
            this.dgvTieuChuan.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvTieuChuan.ColumnHeadersHeight = 36;
            this.dgvTieuChuan.Columns.AddRange(new DataGridViewColumn[] {
                this.colMaTc,
                this.colMaQt,
                this.colTenQt,
                this.colDoiTuong,
                this.colSoLuong,
                this.colNienHan,
                this.colTuNgay,
                this.colDenNgay
            });
            this.dgvTieuChuan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(211, 228, 216);
            this.dgvTieuChuan.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 47, 40);
            this.dgvTieuChuan.EnableHeadersVisualStyles = false;
            this.dgvTieuChuan.GridColor = Color.FromArgb(229, 233, 226);
            this.dgvTieuChuan.Location = new Point(14, 46);
            this.dgvTieuChuan.MultiSelect = false;
            this.dgvTieuChuan.Name = "dgvTieuChuan";
            this.dgvTieuChuan.ReadOnly = true;
            this.dgvTieuChuan.RowHeadersVisible = false;
            this.dgvTieuChuan.RowTemplate.Height = 30;
            this.dgvTieuChuan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTieuChuan.Size = new Size(1050, 168);
            this.dgvTieuChuan.TabIndex = 3;
            this.dgvTieuChuan.SelectionChanged += new System.EventHandler(this.dgvTieuChuan_SelectionChanged);
            this.dgvTieuChuan.CurrentCellChanged += new System.EventHandler(this.dgvTieuChuan_SelectionChanged);

            this.colMaTc.FillWeight = 9F;
            this.colMaTc.HeaderText = "Mã TC";
            this.colMaTc.Name = "colMaTc";
            this.colMaTc.ReadOnly = true;

            this.colMaQt.FillWeight = 9F;
            this.colMaQt.HeaderText = "Mã QT";
            this.colMaQt.Name = "colMaQt";
            this.colMaQt.ReadOnly = true;

            this.colTenQt.FillWeight = 22F;
            this.colTenQt.HeaderText = "Tên quân trang";
            this.colTenQt.Name = "colTenQt";
            this.colTenQt.ReadOnly = true;

            this.colDoiTuong.FillWeight = 16F;
            this.colDoiTuong.HeaderText = "Đối tượng";
            this.colDoiTuong.Name = "colDoiTuong";
            this.colDoiTuong.ReadOnly = true;

            this.colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colSoLuong.FillWeight = 9F;
            this.colSoLuong.HeaderText = "Định mức";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;

            this.colNienHan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.colNienHan.FillWeight = 11F;
            this.colNienHan.HeaderText = "Niên hạn (tháng)";
            this.colNienHan.Name = "colNienHan";
            this.colNienHan.ReadOnly = true;

            this.colTuNgay.FillWeight = 12F;
            this.colTuNgay.HeaderText = "Từ ngày";
            this.colTuNgay.Name = "colTuNgay";
            this.colTuNgay.ReadOnly = true;

            this.colDenNgay.FillWeight = 12F;
            this.colDenNgay.HeaderText = "Đến ngày";
            this.colDenNgay.Name = "colDenNgay";
            this.colDenNgay.ReadOnly = true;

            // pnlTrangTieuChuan
            this.pnlTrangTieuChuan.Controls.Add(this.btnDau);
            this.pnlTrangTieuChuan.Controls.Add(this.btnTruoc);
            this.pnlTrangTieuChuan.Controls.Add(this.btnSau);
            this.pnlTrangTieuChuan.Controls.Add(this.btnCuoi);
            this.pnlTrangTieuChuan.Controls.Add(this.cboTrang);
            this.pnlTrangTieuChuan.Controls.Add(this.lblTrang);
            this.pnlTrangTieuChuan.Font = new Font("Segoe UI", 9F);
            this.pnlTrangTieuChuan.Location = new Point(14, 222);
            this.pnlTrangTieuChuan.Name = "pnlTrangTieuChuan";
            this.pnlTrangTieuChuan.Size = new Size(1050, 26);
            this.pnlTrangTieuChuan.TabIndex = 4;

            this.btnDau.BackColor = Color.White;
            this.btnDau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnDau.FlatStyle = FlatStyle.Flat;
            this.btnDau.Location = new Point(0, 1);
            this.btnDau.Name = "btnDau";
            this.btnDau.Size = new Size(30, 24);
            this.btnDau.Text = "«";
            this.btnDau.UseVisualStyleBackColor = false;

            this.btnTruoc.BackColor = Color.White;
            this.btnTruoc.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnTruoc.FlatStyle = FlatStyle.Flat;
            this.btnTruoc.Location = new Point(34, 1);
            this.btnTruoc.Name = "btnTruoc";
            this.btnTruoc.Size = new Size(30, 24);
            this.btnTruoc.Text = "‹";
            this.btnTruoc.UseVisualStyleBackColor = false;

            this.btnSau.BackColor = Color.White;
            this.btnSau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnSau.FlatStyle = FlatStyle.Flat;
            this.btnSau.Location = new Point(68, 1);
            this.btnSau.Name = "btnSau";
            this.btnSau.Size = new Size(30, 24);
            this.btnSau.Text = "›";
            this.btnSau.UseVisualStyleBackColor = false;

            this.btnCuoi.BackColor = Color.White;
            this.btnCuoi.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnCuoi.FlatStyle = FlatStyle.Flat;
            this.btnCuoi.Location = new Point(102, 1);
            this.btnCuoi.Name = "btnCuoi";
            this.btnCuoi.Size = new Size(30, 24);
            this.btnCuoi.Text = "»";
            this.btnCuoi.UseVisualStyleBackColor = false;

            this.cboTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTrang.Location = new Point(174, 1);
            this.cboTrang.Name = "cboTrang";
            this.cboTrang.Size = new Size(57, 24);
            this.cboTrang.Visible = false;

            this.lblTrang.AutoSize = false;
            this.lblTrang.ForeColor = Color.FromArgb(103, 115, 104);
            this.lblTrang.Location = new Point(140, 0);
            this.lblTrang.Name = "lblTrang";
            this.lblTrang.Size = new Size(900, 26);
            this.lblTrang.Text = "0/0 | 0 dòng";
            this.lblTrang.TextAlign = ContentAlignment.MiddleLeft;

            // pnlThongTin
            this.pnlThongTin.BackColor = Color.White;
            this.pnlThongTin.BorderStyle = BorderStyle.FixedSingle;
            this.pnlThongTin.Controls.Add(this.lblThongTinTieuDe);
            this.pnlThongTin.Controls.Add(this.lblMaPhienBan);
            this.pnlThongTin.Controls.Add(this.txtMaPhienBan);
            this.pnlThongTin.Controls.Add(this.lblQuanTrang);
            this.pnlThongTin.Controls.Add(this.cboQuanTrang);
            this.pnlThongTin.Controls.Add(this.lblDoiTuong);
            this.pnlThongTin.Controls.Add(this.cboDoiTuong);
            this.pnlThongTin.Controls.Add(this.lblSoLuong);
            this.pnlThongTin.Controls.Add(this.nudSoLuong);
            this.pnlThongTin.Controls.Add(this.lblNienHan);
            this.pnlThongTin.Controls.Add(this.nudNienHan);
            this.pnlThongTin.Controls.Add(this.lblTuNgay);
            this.pnlThongTin.Controls.Add(this.dtpTuNgay);
            this.pnlThongTin.Controls.Add(this.chkCoDen);
            this.pnlThongTin.Controls.Add(this.dtpDenNgay);
            this.pnlThongTin.Location = new Point(20, 350);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.Size = new Size(540, 334);
            this.pnlThongTin.TabIndex = 1;

            // lblThongTinTieuDe
            this.lblThongTinTieuDe.AutoSize = true;
            this.lblThongTinTieuDe.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblThongTinTieuDe.ForeColor = Color.FromArgb(44, 88, 65);
            this.lblThongTinTieuDe.Location = new Point(16, 14);
            this.lblThongTinTieuDe.Name = "lblThongTinTieuDe";
            this.lblThongTinTieuDe.Size = new Size(220, 20);
            this.lblThongTinTieuDe.Text = "Thông tin phiên bản tiêu chuẩn";

            // lblMaPhienBan
            this.lblMaPhienBan.AutoSize = true;
            this.lblMaPhienBan.Location = new Point(16, 52);
            this.lblMaPhienBan.Name = "lblMaPhienBan";
            this.lblMaPhienBan.Size = new Size(100, 19);
            this.lblMaPhienBan.Text = "Mã phiên bản:";

            // txtMaPhienBan
            this.txtMaPhienBan.Location = new Point(176, 48);
            this.txtMaPhienBan.Name = "txtMaPhienBan";
            this.txtMaPhienBan.ReadOnly = true;
            this.txtMaPhienBan.Size = new Size(340, 25);
            this.txtMaPhienBan.TabIndex = 0;

            // lblQuanTrang
            this.lblQuanTrang.AutoSize = true;
            this.lblQuanTrang.Location = new Point(16, 90);
            this.lblQuanTrang.Name = "lblQuanTrang";
            this.lblQuanTrang.Size = new Size(100, 19);
            this.lblQuanTrang.Text = "Quân trang (*):";

            // cboQuanTrang
            this.cboQuanTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboQuanTrang.FormattingEnabled = true;
            this.cboQuanTrang.Location = new Point(176, 86);
            this.cboQuanTrang.Name = "cboQuanTrang";
            this.cboQuanTrang.Size = new Size(340, 26);
            this.cboQuanTrang.TabIndex = 1;

            // lblDoiTuong
            this.lblDoiTuong.AutoSize = true;
            this.lblDoiTuong.Location = new Point(16, 128);
            this.lblDoiTuong.Name = "lblDoiTuong";
            this.lblDoiTuong.Size = new Size(94, 19);
            this.lblDoiTuong.Text = "Đối tượng (*):";

            // cboDoiTuong
            this.cboDoiTuong.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboDoiTuong.FormattingEnabled = true;
            this.cboDoiTuong.Location = new Point(176, 124);
            this.cboDoiTuong.Name = "cboDoiTuong";
            this.cboDoiTuong.Size = new Size(340, 26);
            this.cboDoiTuong.TabIndex = 2;

            // lblSoLuong
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new Point(16, 166);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new Size(124, 19);
            this.lblSoLuong.Text = "Số lượng ĐM (*):";

            // nudSoLuong
            this.nudSoLuong.Location = new Point(176, 163);
            this.nudSoLuong.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new Size(140, 25);
            this.nudSoLuong.TabIndex = 3;
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblNienHan
            this.lblNienHan.AutoSize = true;
            this.lblNienHan.Location = new Point(16, 204);
            this.lblNienHan.Name = "lblNienHan";
            this.lblNienHan.Size = new Size(146, 19);
            this.lblNienHan.Text = "Niên hạn (tháng) (*):";

            // nudNienHan
            this.nudNienHan.Location = new Point(176, 201);
            this.nudNienHan.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            this.nudNienHan.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNienHan.Name = "nudNienHan";
            this.nudNienHan.Size = new Size(140, 25);
            this.nudNienHan.TabIndex = 4;
            this.nudNienHan.Value = new decimal(new int[] { 12, 0, 0, 0 });

            // lblTuNgay
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new Point(16, 242);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new Size(106, 19);
            this.lblTuNgay.Text = "Hiệu lực từ (*):";

            // dtpTuNgay
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new Point(176, 239);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new Size(180, 25);
            this.dtpTuNgay.TabIndex = 5;

            // chkCoDen
            this.chkCoDen.AutoSize = true;
            this.chkCoDen.Location = new Point(16, 281);
            this.chkCoDen.Name = "chkCoDen";
            this.chkCoDen.Size = new Size(142, 23);
            this.chkCoDen.TabIndex = 6;
            this.chkCoDen.Text = "Có ngày kết thúc";
            this.chkCoDen.UseVisualStyleBackColor = true;
            this.chkCoDen.CheckedChanged += new System.EventHandler(this.chkCoDen_CheckedChanged);

            // dtpDenNgay
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new Point(176, 279);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new Size(180, 25);
            this.dtpDenNgay.TabIndex = 7;

            // pnlPhu
            this.pnlPhu.BackColor = Color.White;
            this.pnlPhu.BorderStyle = BorderStyle.FixedSingle;
            this.pnlPhu.Controls.Add(this.lblPhuTieuDe);
            this.pnlPhu.Controls.Add(this.lblNgayXem);
            this.pnlPhu.Controls.Add(this.dtpNgayXem);
            this.pnlPhu.Controls.Add(this.btnXem);
            this.pnlPhu.Controls.Add(this.dgvHieuLuc);
            this.pnlPhu.Controls.Add(this.pnlTrangHieuLuc);
            this.pnlPhu.Location = new Point(572, 350);
            this.pnlPhu.Name = "pnlPhu";
            this.pnlPhu.Size = new Size(528, 334);
            this.pnlPhu.TabIndex = 2;

            // lblPhuTieuDe
            this.lblPhuTieuDe.AutoSize = true;
            this.lblPhuTieuDe.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblPhuTieuDe.ForeColor = Color.FromArgb(44, 88, 65);
            this.lblPhuTieuDe.Location = new Point(16, 14);
            this.lblPhuTieuDe.Name = "lblPhuTieuDe";
            this.lblPhuTieuDe.Size = new Size(254, 20);
            this.lblPhuTieuDe.Text = "Tra cứu tiêu chuẩn đang hiệu lực";

            // lblNgayXem
            this.lblNgayXem.AutoSize = true;
            this.lblNgayXem.Location = new Point(16, 48);
            this.lblNgayXem.Name = "lblNgayXem";
            this.lblNgayXem.Size = new Size(64, 19);
            this.lblNgayXem.Text = "Tại ngày:";

            // dtpNgayXem
            this.dtpNgayXem.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayXem.Format = DateTimePickerFormat.Custom;
            this.dtpNgayXem.Location = new Point(88, 44);
            this.dtpNgayXem.Name = "dtpNgayXem";
            this.dtpNgayXem.Size = new Size(162, 25);
            this.dtpNgayXem.TabIndex = 0;

            // btnXem
            this.btnXem.BackColor = Color.White;
            this.btnXem.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnXem.FlatStyle = FlatStyle.Flat;
            this.btnXem.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnXem.Location = new Point(262, 43);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new Size(102, 28);
            this.btnXem.TabIndex = 1;
            this.btnXem.Text = "Tra cứu";
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);

            // dgvHieuLuc
            this.dgvHieuLuc.AllowUserToAddRows = false;
            this.dgvHieuLuc.AllowUserToDeleteRows = false;
            this.dgvHieuLuc.AllowUserToResizeRows = false;
            this.dgvHieuLuc.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 246);
            this.dgvHieuLuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHieuLuc.BackgroundColor = Color.White;
            this.dgvHieuLuc.BorderStyle = BorderStyle.None;
            this.dgvHieuLuc.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.dgvHieuLuc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 228);
            this.dgvHieuLuc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvHieuLuc.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 56, 47);
            this.dgvHieuLuc.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvHieuLuc.ColumnHeadersHeight = 36;
            this.dgvHieuLuc.Columns.AddRange(new DataGridViewColumn[] {
                this.colHlQuanTrang,
                this.colHlDoiTuong,
                this.colHlMaTc,
                this.colHlDinhMuc,
                this.colHlNienHan
            });
            this.dgvHieuLuc.DefaultCellStyle.SelectionBackColor = Color.FromArgb(211, 228, 216);
            this.dgvHieuLuc.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 47, 40);
            this.dgvHieuLuc.EnableHeadersVisualStyles = false;
            this.dgvHieuLuc.GridColor = Color.FromArgb(229, 233, 226);
            this.dgvHieuLuc.Location = new Point(16, 80);
            this.dgvHieuLuc.MultiSelect = false;
            this.dgvHieuLuc.Name = "dgvHieuLuc";
            this.dgvHieuLuc.ReadOnly = true;
            this.dgvHieuLuc.RowHeadersVisible = false;
            this.dgvHieuLuc.RowTemplate.Height = 30;
            this.dgvHieuLuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHieuLuc.Size = new Size(494, 206);
            this.dgvHieuLuc.TabIndex = 2;

            this.colHlQuanTrang.FillWeight = 34F;
            this.colHlQuanTrang.HeaderText = "Quân trang";
            this.colHlQuanTrang.Name = "colHlQuanTrang";
            this.colHlQuanTrang.ReadOnly = true;

            this.colHlDoiTuong.FillWeight = 24F;
            this.colHlDoiTuong.HeaderText = "Đối tượng";
            this.colHlDoiTuong.Name = "colHlDoiTuong";
            this.colHlDoiTuong.ReadOnly = true;

            this.colHlMaTc.FillWeight = 14F;
            this.colHlMaTc.HeaderText = "Mã TC";
            this.colHlMaTc.Name = "colHlMaTc";
            this.colHlMaTc.ReadOnly = true;

            this.colHlDinhMuc.FillWeight = 14F;
            this.colHlDinhMuc.HeaderText = "Định mức";
            this.colHlDinhMuc.Name = "colHlDinhMuc";
            this.colHlDinhMuc.ReadOnly = true;

            this.colHlNienHan.FillWeight = 14F;
            this.colHlNienHan.HeaderText = "Niên hạn";
            this.colHlNienHan.Name = "colHlNienHan";
            this.colHlNienHan.ReadOnly = true;

            // pnlTrangHieuLuc
            this.pnlTrangHieuLuc.Controls.Add(this.btnHlDau);
            this.pnlTrangHieuLuc.Controls.Add(this.btnHlTruoc);
            this.pnlTrangHieuLuc.Controls.Add(this.btnHlSau);
            this.pnlTrangHieuLuc.Controls.Add(this.btnHlCuoi);
            this.pnlTrangHieuLuc.Controls.Add(this.cboHlTrang);
            this.pnlTrangHieuLuc.Controls.Add(this.lblHlTrang);
            this.pnlTrangHieuLuc.Font = new Font("Segoe UI", 9F);
            this.pnlTrangHieuLuc.Location = new Point(16, 294);
            this.pnlTrangHieuLuc.Name = "pnlTrangHieuLuc";
            this.pnlTrangHieuLuc.Size = new Size(494, 26);
            this.pnlTrangHieuLuc.TabIndex = 3;

            this.btnHlDau.BackColor = Color.White;
            this.btnHlDau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnHlDau.FlatStyle = FlatStyle.Flat;
            this.btnHlDau.Location = new Point(0, 1);
            this.btnHlDau.Name = "btnHlDau";
            this.btnHlDau.Size = new Size(30, 24);
            this.btnHlDau.Text = "«";
            this.btnHlDau.UseVisualStyleBackColor = false;

            this.btnHlTruoc.BackColor = Color.White;
            this.btnHlTruoc.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnHlTruoc.FlatStyle = FlatStyle.Flat;
            this.btnHlTruoc.Location = new Point(34, 1);
            this.btnHlTruoc.Name = "btnHlTruoc";
            this.btnHlTruoc.Size = new Size(30, 24);
            this.btnHlTruoc.Text = "‹";
            this.btnHlTruoc.UseVisualStyleBackColor = false;

            this.btnHlSau.BackColor = Color.White;
            this.btnHlSau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnHlSau.FlatStyle = FlatStyle.Flat;
            this.btnHlSau.Location = new Point(68, 1);
            this.btnHlSau.Name = "btnHlSau";
            this.btnHlSau.Size = new Size(30, 24);
            this.btnHlSau.Text = "›";
            this.btnHlSau.UseVisualStyleBackColor = false;

            this.btnHlCuoi.BackColor = Color.White;
            this.btnHlCuoi.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnHlCuoi.FlatStyle = FlatStyle.Flat;
            this.btnHlCuoi.Location = new Point(102, 1);
            this.btnHlCuoi.Name = "btnHlCuoi";
            this.btnHlCuoi.Size = new Size(30, 24);
            this.btnHlCuoi.Text = "»";
            this.btnHlCuoi.UseVisualStyleBackColor = false;

            this.cboHlTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboHlTrang.Location = new Point(174, 1);
            this.cboHlTrang.Name = "cboHlTrang";
            this.cboHlTrang.Size = new Size(57, 24);
            this.cboHlTrang.Visible = false;

            this.lblHlTrang.AutoSize = false;
            this.lblHlTrang.ForeColor = Color.FromArgb(103, 115, 104);
            this.lblHlTrang.Location = new Point(140, 0);
            this.lblHlTrang.Name = "lblHlTrang";
            this.lblHlTrang.Size = new Size(350, 26);
            this.lblHlTrang.Text = "0/0 | 0 dòng";
            this.lblHlTrang.TextAlign = ContentAlignment.MiddleLeft;

            // btnThem
            this.btnThem.BackColor = Color.FromArgb(44, 88, 65);
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnThem.ForeColor = Color.White;
            this.btnThem.Location = new Point(20, 697);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(144, 34);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "Thêm phiên bản";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // btnKetThuc
            this.btnKetThuc.BackColor = Color.White;
            this.btnKetThuc.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnKetThuc.FlatStyle = FlatStyle.Flat;
            this.btnKetThuc.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnKetThuc.Location = new Point(176, 697);
            this.btnKetThuc.Name = "btnKetThuc";
            this.btnKetThuc.Size = new Size(124, 34);
            this.btnKetThuc.TabIndex = 4;
            this.btnKetThuc.Text = "Kết thúc PB";
            this.btnKetThuc.UseVisualStyleBackColor = false;
            this.btnKetThuc.Click += new System.EventHandler(this.btnKetThuc_Click);

            // btnLuu
            this.btnLuu.BackColor = Color.FromArgb(44, 88, 65);
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = FlatStyle.Flat;
            this.btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLuu.ForeColor = Color.White;
            this.btnLuu.Location = new Point(312, 697);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(92, 34);
            this.btnLuu.TabIndex = 5;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            // btnHuy
            this.btnHuy.BackColor = Color.White;
            this.btnHuy.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnHuy.FlatStyle = FlatStyle.Flat;
            this.btnHuy.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnHuy.Location = new Point(416, 697);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(92, 34);
            this.btnHuy.TabIndex = 6;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            // lblTrangThai
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new Font("Segoe UI", 9.5F);
            this.lblTrangThai.ForeColor = Color.FromArgb(95, 108, 99);
            this.lblTrangThai.Location = new Point(20, 738);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new Size(0, 17);

            // frmTieuChuan
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(240, 241, 235);
            this.ClientSize = new Size(1120, 760);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblDuongDan);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlThongTin);
            this.Controls.Add(this.pnlPhu);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnKetThuc);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.lblTrangThai);
            this.Font = new Font("Segoe UI", 10F);
            this.Name = "frmTieuChuan";
            this.Text = "Tiêu chuẩn cấp phát";

            this.pnlDanhSach.ResumeLayout(false);
            this.pnlDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTieuChuan)).EndInit();
            this.pnlTrangTieuChuan.ResumeLayout(false);
            this.pnlTrangTieuChuan.PerformLayout();
            this.pnlThongTin.ResumeLayout(false);
            this.pnlThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNienHan)).EndInit();
            this.pnlPhu.ResumeLayout(false);
            this.pnlPhu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuLuc)).EndInit();
            this.pnlTrangHieuLuc.ResumeLayout(false);
            this.pnlTrangHieuLuc.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
