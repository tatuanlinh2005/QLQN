using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanTrang.GUI
{
    partial class frmDanhMuc
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTieuDe;
        private Label lblDuongDan;
        private TabControl tabDanhMuc;

        // Tab 1: Don vi
        private TabPage tpDonVi;
        private Panel pnlDsDonVi;
        private Label lblTimDonVi;
        private TextBox txtTimDonVi;
        private Button btnTaiLaiDonVi;
        private DataGridView dgvDonVi;
        private DataGridViewTextBoxColumn colDvMa;
        private DataGridViewTextBoxColumn colDvTen;
        private DataGridViewTextBoxColumn colDvCap;
        private DataGridViewTextBoxColumn colDvCha;
        private Panel pnlTrangDonVi;
        private Button btnDvDau;
        private Button btnDvTruoc;
        private ComboBox cboDvTrang;
        private Button btnDvSau;
        private Button btnDvCuoi;
        private Label lblDvTrang;
        private Panel pnlThongTinDonVi;
        private Label lblTtDonVi;
        private Label lblMaDonVi;
        private TextBox txtMaDonVi;
        private Label lblTenDonVi;
        private TextBox txtTenDonVi;
        private Label lblCapDonVi;
        private ComboBox cboCapDonVi;
        private Label lblDonViCha;
        private ComboBox cboDonViCha;
        private Label lblGhiChuDonVi;

        // Tab 2: Kho hang
        private TabPage tpKho;
        private Panel pnlDsKho;
        private Label lblTimKho;
        private TextBox txtTimKho;
        private Button btnTaiLaiKho;
        private DataGridView dgvKho;
        private DataGridViewTextBoxColumn colKhoMa;
        private DataGridViewTextBoxColumn colKhoTen;
        private DataGridViewTextBoxColumn colKhoViTri;
        private Panel pnlTrangKho;
        private Button btnKhoDau;
        private Button btnKhoTruoc;
        private ComboBox cboKhoTrang;
        private Button btnKhoSau;
        private Button btnKhoCuoi;
        private Label lblKhoTrang;
        private Panel pnlThongTinKho;
        private Label lblTtKho;
        private Label lblMaKho;
        private TextBox txtMaKho;
        private Label lblTenKho;
        private TextBox txtTenKho;
        private Label lblViTriKho;
        private TextBox txtViTriKho;

        // Tab 3: Nha cung cap
        private TabPage tpNcc;
        private Panel pnlDsNcc;
        private Label lblTimNcc;
        private TextBox txtTimNcc;
        private Button btnTaiLaiNcc;
        private DataGridView dgvNcc;
        private DataGridViewTextBoxColumn colNccMa;
        private DataGridViewTextBoxColumn colNccTen;
        private DataGridViewTextBoxColumn colNccSdt;
        private DataGridViewTextBoxColumn colNccDiaChi;
        private Panel pnlTrangNcc;
        private Button btnNccDau;
        private Button btnNccTruoc;
        private ComboBox cboNccTrang;
        private Button btnNccSau;
        private Button btnNccCuoi;
        private Label lblNccTrang;
        private Panel pnlThongTinNcc;
        private Label lblTtNcc;
        private Label lblMaNcc;
        private TextBox txtMaNcc;
        private Label lblTenNcc;
        private TextBox txtTenNcc;
        private Label lblSdtNcc;
        private TextBox txtSdtNcc;
        private Label lblDiaChiNcc;
        private TextBox txtDiaChiNcc;

        // Tab 4: Doi tuong
        private TabPage tpDoiTuong;
        private Panel pnlDsDoiTuong;
        private Label lblTimDoiTuong;
        private TextBox txtTimDoiTuong;
        private Button btnTaiLaiDoiTuong;
        private DataGridView dgvDoiTuong;
        private DataGridViewTextBoxColumn colDtMa;
        private DataGridViewTextBoxColumn colDtTen;
        private Panel pnlTrangDoiTuong;
        private Button btnDtDau;
        private Button btnDtTruoc;
        private ComboBox cboDtTrang;
        private Button btnDtSau;
        private Button btnDtCuoi;
        private Label lblDtTrang;
        private Panel pnlThongTinDoiTuong;
        private Label lblTtDoiTuong;
        private Label lblMaDoiTuong;
        private TextBox txtMaDoiTuong;
        private Label lblTenDoiTuong;
        private TextBox txtTenDoiTuong;

        // Bottom controls
        private Button btnThem;
        private Button btnSua;
        private Button btnLuu;
        private Button btnHuy;
        private Button btnXoa;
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
            this.tabDanhMuc = new TabControl();

            // Tab 1: Don vi
            this.tpDonVi = new TabPage();
            this.pnlDsDonVi = new Panel();
            this.lblTimDonVi = new Label();
            this.txtTimDonVi = new TextBox();
            this.btnTaiLaiDonVi = new Button();
            this.dgvDonVi = new DataGridView();
            this.colDvMa = new DataGridViewTextBoxColumn();
            this.colDvTen = new DataGridViewTextBoxColumn();
            this.colDvCap = new DataGridViewTextBoxColumn();
            this.colDvCha = new DataGridViewTextBoxColumn();
            this.pnlTrangDonVi = new Panel();
            this.btnDvDau = new Button();
            this.btnDvTruoc = new Button();
            this.cboDvTrang = new ComboBox();
            this.btnDvSau = new Button();
            this.btnDvCuoi = new Button();
            this.lblDvTrang = new Label();
            this.pnlThongTinDonVi = new Panel();
            this.lblTtDonVi = new Label();
            this.lblMaDonVi = new Label();
            this.txtMaDonVi = new TextBox();
            this.lblTenDonVi = new Label();
            this.txtTenDonVi = new TextBox();
            this.lblCapDonVi = new Label();
            this.cboCapDonVi = new ComboBox();
            this.lblDonViCha = new Label();
            this.cboDonViCha = new ComboBox();
            this.lblGhiChuDonVi = new Label();

            // Tab 2: Kho
            this.tpKho = new TabPage();
            this.pnlDsKho = new Panel();
            this.lblTimKho = new Label();
            this.txtTimKho = new TextBox();
            this.btnTaiLaiKho = new Button();
            this.dgvKho = new DataGridView();
            this.colKhoMa = new DataGridViewTextBoxColumn();
            this.colKhoTen = new DataGridViewTextBoxColumn();
            this.colKhoViTri = new DataGridViewTextBoxColumn();
            this.pnlTrangKho = new Panel();
            this.btnKhoDau = new Button();
            this.btnKhoTruoc = new Button();
            this.cboKhoTrang = new ComboBox();
            this.btnKhoSau = new Button();
            this.btnKhoCuoi = new Button();
            this.lblKhoTrang = new Label();
            this.pnlThongTinKho = new Panel();
            this.lblTtKho = new Label();
            this.lblMaKho = new Label();
            this.txtMaKho = new TextBox();
            this.lblTenKho = new Label();
            this.txtTenKho = new TextBox();
            this.lblViTriKho = new Label();
            this.txtViTriKho = new TextBox();

            // Tab 3: NCC
            this.tpNcc = new TabPage();
            this.pnlDsNcc = new Panel();
            this.lblTimNcc = new Label();
            this.txtTimNcc = new TextBox();
            this.btnTaiLaiNcc = new Button();
            this.dgvNcc = new DataGridView();
            this.colNccMa = new DataGridViewTextBoxColumn();
            this.colNccTen = new DataGridViewTextBoxColumn();
            this.colNccSdt = new DataGridViewTextBoxColumn();
            this.colNccDiaChi = new DataGridViewTextBoxColumn();
            this.pnlTrangNcc = new Panel();
            this.btnNccDau = new Button();
            this.btnNccTruoc = new Button();
            this.cboNccTrang = new ComboBox();
            this.btnNccSau = new Button();
            this.btnNccCuoi = new Button();
            this.lblNccTrang = new Label();
            this.pnlThongTinNcc = new Panel();
            this.lblTtNcc = new Label();
            this.lblMaNcc = new Label();
            this.txtMaNcc = new TextBox();
            this.lblTenNcc = new Label();
            this.txtTenNcc = new TextBox();
            this.lblSdtNcc = new Label();
            this.txtSdtNcc = new TextBox();
            this.lblDiaChiNcc = new Label();
            this.txtDiaChiNcc = new TextBox();

            // Tab 4: Doi tuong
            this.tpDoiTuong = new TabPage();
            this.pnlDsDoiTuong = new Panel();
            this.lblTimDoiTuong = new Label();
            this.txtTimDoiTuong = new TextBox();
            this.btnTaiLaiDoiTuong = new Button();
            this.dgvDoiTuong = new DataGridView();
            this.colDtMa = new DataGridViewTextBoxColumn();
            this.colDtTen = new DataGridViewTextBoxColumn();
            this.pnlTrangDoiTuong = new Panel();
            this.btnDtDau = new Button();
            this.btnDtTruoc = new Button();
            this.cboDtTrang = new ComboBox();
            this.btnDtSau = new Button();
            this.btnDtCuoi = new Button();
            this.lblDtTrang = new Label();
            this.pnlThongTinDoiTuong = new Panel();
            this.lblTtDoiTuong = new Label();
            this.lblMaDoiTuong = new Label();
            this.txtMaDoiTuong = new TextBox();
            this.lblTenDoiTuong = new Label();
            this.txtTenDoiTuong = new TextBox();

            // Bottom
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.btnXoa = new Button();
            this.lblTrangThai = new Label();

            this.tabDanhMuc.SuspendLayout();
            this.tpDonVi.SuspendLayout();
            this.pnlDsDonVi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonVi)).BeginInit();
            this.pnlTrangDonVi.SuspendLayout();
            this.pnlThongTinDonVi.SuspendLayout();
            this.tpKho.SuspendLayout();
            this.pnlDsKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKho)).BeginInit();
            this.pnlTrangKho.SuspendLayout();
            this.pnlThongTinKho.SuspendLayout();
            this.tpNcc.SuspendLayout();
            this.pnlDsNcc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNcc)).BeginInit();
            this.pnlTrangNcc.SuspendLayout();
            this.pnlThongTinNcc.SuspendLayout();
            this.tpDoiTuong.SuspendLayout();
            this.pnlDsDoiTuong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoiTuong)).BeginInit();
            this.pnlTrangDoiTuong.SuspendLayout();
            this.pnlThongTinDoiTuong.SuspendLayout();
            this.SuspendLayout();

            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = Color.FromArgb(28, 36, 30);
            this.lblTieuDe.Location = new Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new Size(268, 36);
            this.lblTieuDe.Text = "Danh mục hệ thống";

            // lblDuongDan
            this.lblDuongDan.AutoSize = true;
            this.lblDuongDan.Font = new Font("Segoe UI", 9.5F);
            this.lblDuongDan.ForeColor = Color.FromArgb(95, 108, 99);
            this.lblDuongDan.Location = new Point(22, 50);
            this.lblDuongDan.Name = "lblDuongDan";
            this.lblDuongDan.Size = new Size(210, 17);
            this.lblDuongDan.Text = "Trang chủ  ›  Danh mục hệ thống";

            // tabDanhMuc
            this.tabDanhMuc.Controls.Add(this.tpDonVi);
            this.tabDanhMuc.Controls.Add(this.tpKho);
            this.tabDanhMuc.Controls.Add(this.tpNcc);
            this.tabDanhMuc.Controls.Add(this.tpDoiTuong);
            this.tabDanhMuc.Location = new Point(20, 78);
            this.tabDanhMuc.Name = "tabDanhMuc";
            this.tabDanhMuc.SelectedIndex = 0;
            this.tabDanhMuc.Size = new Size(1080, 608);
            this.tabDanhMuc.TabIndex = 0;
            this.tabDanhMuc.Selecting += new TabControlCancelEventHandler(this.tabDanhMuc_Selecting);
            this.tabDanhMuc.SelectedIndexChanged += new System.EventHandler(this.tabDanhMuc_SelectedIndexChanged);

            // =====================================================================
            // TAB 1: DON VI
            // =====================================================================
            this.tpDonVi.BackColor = Color.FromArgb(240, 241, 235);
            this.tpDonVi.Controls.Add(this.pnlDsDonVi);
            this.tpDonVi.Controls.Add(this.pnlThongTinDonVi);
            this.tpDonVi.Name = "tpDonVi";
            this.tpDonVi.Padding = new Padding(8);
            this.tpDonVi.Size = new Size(1072, 578);
            this.tpDonVi.Text = "Đơn vị";

            this.pnlDsDonVi.BackColor = Color.White;
            this.pnlDsDonVi.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDsDonVi.Controls.Add(this.lblTimDonVi);
            this.pnlDsDonVi.Controls.Add(this.txtTimDonVi);
            this.pnlDsDonVi.Controls.Add(this.btnTaiLaiDonVi);
            this.pnlDsDonVi.Controls.Add(this.dgvDonVi);
            this.pnlDsDonVi.Controls.Add(this.pnlTrangDonVi);
            this.pnlDsDonVi.Location = new Point(8, 8);
            this.pnlDsDonVi.Name = "pnlDsDonVi";
            this.pnlDsDonVi.Size = new Size(654, 560);
            this.pnlDsDonVi.TabIndex = 0;

            this.lblTimDonVi.AutoSize = true;
            this.lblTimDonVi.Location = new Point(12, 15);
            this.lblTimDonVi.Name = "lblTimDonVi";
            this.lblTimDonVi.Size = new Size(70, 19);
            this.lblTimDonVi.Text = "Tìm kiếm:";

            this.txtTimDonVi.Location = new Point(90, 11);
            this.txtTimDonVi.Name = "txtTimDonVi";
            this.txtTimDonVi.Size = new Size(310, 25);
            this.txtTimDonVi.TabIndex = 0;
            this.txtTimDonVi.TextChanged += new System.EventHandler(this.TimKiem_TextChanged);

            this.btnTaiLaiDonVi.BackColor = Color.White;
            this.btnTaiLaiDonVi.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnTaiLaiDonVi.FlatStyle = FlatStyle.Flat;
            this.btnTaiLaiDonVi.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnTaiLaiDonVi.Location = new Point(412, 10);
            this.btnTaiLaiDonVi.Name = "btnTaiLaiDonVi";
            this.btnTaiLaiDonVi.Size = new Size(96, 28);
            this.btnTaiLaiDonVi.TabIndex = 1;
            this.btnTaiLaiDonVi.Text = "Tải lại";
            this.btnTaiLaiDonVi.UseVisualStyleBackColor = false;
            this.btnTaiLaiDonVi.Click += new System.EventHandler(this.btnTaiLai_Click);

            this.dgvDonVi.AllowUserToAddRows = false;
            this.dgvDonVi.AllowUserToDeleteRows = false;
            this.dgvDonVi.AllowUserToResizeRows = false;
            this.dgvDonVi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 246);
            this.dgvDonVi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonVi.BackgroundColor = Color.White;
            this.dgvDonVi.BorderStyle = BorderStyle.None;
            this.dgvDonVi.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.dgvDonVi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 228);
            this.dgvDonVi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvDonVi.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 56, 47);
            this.dgvDonVi.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvDonVi.ColumnHeadersHeight = 36;
            this.dgvDonVi.Columns.AddRange(new DataGridViewColumn[] { this.colDvMa, this.colDvTen, this.colDvCap, this.colDvCha });
            this.dgvDonVi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(211, 228, 216);
            this.dgvDonVi.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 47, 40);
            this.dgvDonVi.EnableHeadersVisualStyles = false;
            this.dgvDonVi.GridColor = Color.FromArgb(229, 233, 226);
            this.dgvDonVi.Location = new Point(12, 46);
            this.dgvDonVi.MultiSelect = false;
            this.dgvDonVi.Name = "dgvDonVi";
            this.dgvDonVi.ReadOnly = true;
            this.dgvDonVi.RowHeadersVisible = false;
            this.dgvDonVi.RowTemplate.Height = 30;
            this.dgvDonVi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonVi.Size = new Size(628, 464);
            this.dgvDonVi.TabIndex = 2;
            this.dgvDonVi.SelectionChanged += new System.EventHandler(this.dgvDonVi_SelectionChanged);
            this.dgvDonVi.CurrentCellChanged += new System.EventHandler(this.dgvDonVi_SelectionChanged);

            this.colDvMa.FillWeight = 18F;
            this.colDvMa.HeaderText = "Mã ĐV";
            this.colDvMa.Name = "colDvMa";
            this.colDvMa.ReadOnly = true;
            this.colDvTen.FillWeight = 34F;
            this.colDvTen.HeaderText = "Tên đơn vị";
            this.colDvTen.Name = "colDvTen";
            this.colDvTen.ReadOnly = true;
            this.colDvCap.FillWeight = 24F;
            this.colDvCap.HeaderText = "Cấp đơn vị";
            this.colDvCap.Name = "colDvCap";
            this.colDvCap.ReadOnly = true;
            this.colDvCha.FillWeight = 24F;
            this.colDvCha.HeaderText = "Đơn vị cha";
            this.colDvCha.Name = "colDvCha";
            this.colDvCha.ReadOnly = true;

            this.pnlTrangDonVi.Controls.Add(this.btnDvDau);
            this.pnlTrangDonVi.Controls.Add(this.btnDvTruoc);
            this.pnlTrangDonVi.Controls.Add(this.btnDvSau);
            this.pnlTrangDonVi.Controls.Add(this.btnDvCuoi);
            this.pnlTrangDonVi.Controls.Add(this.cboDvTrang);
            this.pnlTrangDonVi.Controls.Add(this.lblDvTrang);
            this.pnlTrangDonVi.Font = new Font("Segoe UI", 9F);
            this.pnlTrangDonVi.Location = new Point(12, 520);
            this.pnlTrangDonVi.Name = "pnlTrangDonVi";
            this.pnlTrangDonVi.Size = new Size(628, 26);
            this.pnlTrangDonVi.TabIndex = 3;

            this.btnDvDau.BackColor = Color.White;
            this.btnDvDau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnDvDau.FlatStyle = FlatStyle.Flat;
            this.btnDvDau.Location = new Point(0, 1);
            this.btnDvDau.Name = "btnDvDau";
            this.btnDvDau.Size = new Size(30, 24);
            this.btnDvDau.Text = "«";
            this.btnDvDau.UseVisualStyleBackColor = false;

            this.btnDvTruoc.BackColor = Color.White;
            this.btnDvTruoc.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnDvTruoc.FlatStyle = FlatStyle.Flat;
            this.btnDvTruoc.Location = new Point(34, 1);
            this.btnDvTruoc.Name = "btnDvTruoc";
            this.btnDvTruoc.Size = new Size(30, 24);
            this.btnDvTruoc.Text = "‹";
            this.btnDvTruoc.UseVisualStyleBackColor = false;

            this.btnDvSau.BackColor = Color.White;
            this.btnDvSau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnDvSau.FlatStyle = FlatStyle.Flat;
            this.btnDvSau.Location = new Point(68, 1);
            this.btnDvSau.Name = "btnDvSau";
            this.btnDvSau.Size = new Size(30, 24);
            this.btnDvSau.Text = "›";
            this.btnDvSau.UseVisualStyleBackColor = false;

            this.btnDvCuoi.BackColor = Color.White;
            this.btnDvCuoi.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnDvCuoi.FlatStyle = FlatStyle.Flat;
            this.btnDvCuoi.Location = new Point(102, 1);
            this.btnDvCuoi.Name = "btnDvCuoi";
            this.btnDvCuoi.Size = new Size(30, 24);
            this.btnDvCuoi.Text = "»";
            this.btnDvCuoi.UseVisualStyleBackColor = false;

            this.cboDvTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboDvTrang.Location = new Point(174, 1);
            this.cboDvTrang.Name = "cboDvTrang";
            this.cboDvTrang.Size = new Size(57, 24);
            this.cboDvTrang.Visible = false;

            this.lblDvTrang.AutoSize = false;
            this.lblDvTrang.ForeColor = Color.FromArgb(103, 115, 104);
            this.lblDvTrang.Location = new Point(140, 0);
            this.lblDvTrang.Name = "lblDvTrang";
            this.lblDvTrang.Size = new Size(480, 26);
            this.lblDvTrang.Text = "0/0 | 0 dòng";
            this.lblDvTrang.TextAlign = ContentAlignment.MiddleLeft;

            this.pnlThongTinDonVi.BackColor = Color.White;
            this.pnlThongTinDonVi.BorderStyle = BorderStyle.FixedSingle;
            this.pnlThongTinDonVi.Controls.Add(this.lblTtDonVi);
            this.pnlThongTinDonVi.Controls.Add(this.lblMaDonVi);
            this.pnlThongTinDonVi.Controls.Add(this.txtMaDonVi);
            this.pnlThongTinDonVi.Controls.Add(this.lblTenDonVi);
            this.pnlThongTinDonVi.Controls.Add(this.txtTenDonVi);
            this.pnlThongTinDonVi.Controls.Add(this.lblCapDonVi);
            this.pnlThongTinDonVi.Controls.Add(this.cboCapDonVi);
            this.pnlThongTinDonVi.Controls.Add(this.lblDonViCha);
            this.pnlThongTinDonVi.Controls.Add(this.cboDonViCha);
            this.pnlThongTinDonVi.Controls.Add(this.lblGhiChuDonVi);
            this.pnlThongTinDonVi.Location = new Point(674, 8);
            this.pnlThongTinDonVi.Name = "pnlThongTinDonVi";
            this.pnlThongTinDonVi.Size = new Size(390, 560);
            this.pnlThongTinDonVi.TabIndex = 1;

            this.lblTtDonVi.AutoSize = true;
            this.lblTtDonVi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTtDonVi.ForeColor = Color.FromArgb(44, 88, 65);
            this.lblTtDonVi.Location = new Point(16, 14);
            this.lblTtDonVi.Name = "lblTtDonVi";
            this.lblTtDonVi.Size = new Size(134, 20);
            this.lblTtDonVi.Text = "Thông tin đơn vị";

            this.lblMaDonVi.AutoSize = true;
            this.lblMaDonVi.Location = new Point(16, 54);
            this.lblMaDonVi.Name = "lblMaDonVi";
            this.lblMaDonVi.Size = new Size(92, 19);
            this.lblMaDonVi.Text = "Mã đơn vị (*):";

            this.txtMaDonVi.Location = new Point(16, 78);
            this.txtMaDonVi.MaxLength = 10;
            this.txtMaDonVi.Name = "txtMaDonVi";
            this.txtMaDonVi.Size = new Size(354, 25);
            this.txtMaDonVi.TabIndex = 0;

            this.lblTenDonVi.AutoSize = true;
            this.lblTenDonVi.Location = new Point(16, 118);
            this.lblTenDonVi.Name = "lblTenDonVi";
            this.lblTenDonVi.Size = new Size(96, 19);
            this.lblTenDonVi.Text = "Tên đơn vị (*):";

            this.txtTenDonVi.Location = new Point(16, 142);
            this.txtTenDonVi.MaxLength = 150;
            this.txtTenDonVi.Name = "txtTenDonVi";
            this.txtTenDonVi.Size = new Size(354, 25);
            this.txtTenDonVi.TabIndex = 1;

            this.lblCapDonVi.AutoSize = true;
            this.lblCapDonVi.Location = new Point(16, 182);
            this.lblCapDonVi.Name = "lblCapDonVi";
            this.lblCapDonVi.Size = new Size(96, 19);
            this.lblCapDonVi.Text = "Cấp đơn vị (*):";

            this.cboCapDonVi.DropDownStyle = ComboBoxStyle.DropDown;
            this.cboCapDonVi.FormattingEnabled = true;
            this.cboCapDonVi.Items.AddRange(new object[] {
                "Học viện",
                "Tiểu đoàn",
                "Khoa",
                "Viện",
                "Đại đội",
                "Đơn vị"
            });
            this.cboCapDonVi.Location = new Point(16, 206);
            this.cboCapDonVi.Name = "cboCapDonVi";
            this.cboCapDonVi.Size = new Size(354, 26);
            this.cboCapDonVi.TabIndex = 2;

            this.lblDonViCha.AutoSize = true;
            this.lblDonViCha.Location = new Point(16, 248);
            this.lblDonViCha.Name = "lblDonViCha";
            this.lblDonViCha.Size = new Size(82, 19);
            this.lblDonViCha.Text = "Đơn vị cha:";

            this.cboDonViCha.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboDonViCha.FormattingEnabled = true;
            this.cboDonViCha.Location = new Point(16, 272);
            this.cboDonViCha.Name = "cboDonViCha";
            this.cboDonViCha.Size = new Size(354, 26);
            this.cboDonViCha.TabIndex = 3;

            this.lblGhiChuDonVi.BackColor = Color.FromArgb(247, 248, 244);
            this.lblGhiChuDonVi.BorderStyle = BorderStyle.FixedSingle;
            this.lblGhiChuDonVi.Font = new Font("Segoe UI", 9F);
            this.lblGhiChuDonVi.ForeColor = Color.FromArgb(95, 108, 99);
            this.lblGhiChuDonVi.Location = new Point(16, 322);
            this.lblGhiChuDonVi.Name = "lblGhiChuDonVi";
            this.lblGhiChuDonVi.Padding = new Padding(10, 8, 10, 8);
            this.lblGhiChuDonVi.Size = new Size(354, 88);
            this.lblGhiChuDonVi.Text = "Lưu ý cây đơn vị:\r\n• Không được chọn đơn vị làm cha của chính nó hoặc tạo vòng lặp phân cấp.\r\n• Các trường có dấu (*) là bắt buộc nhập.";

            // =====================================================================
            // TAB 2: KHO HANG
            // =====================================================================
            this.tpKho.BackColor = Color.FromArgb(240, 241, 235);
            this.tpKho.Controls.Add(this.pnlDsKho);
            this.tpKho.Controls.Add(this.pnlThongTinKho);
            this.tpKho.Name = "tpKho";
            this.tpKho.Padding = new Padding(8);
            this.tpKho.Size = new Size(1072, 578);
            this.tpKho.Text = "Kho hàng";

            this.pnlDsKho.BackColor = Color.White;
            this.pnlDsKho.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDsKho.Controls.Add(this.lblTimKho);
            this.pnlDsKho.Controls.Add(this.txtTimKho);
            this.pnlDsKho.Controls.Add(this.btnTaiLaiKho);
            this.pnlDsKho.Controls.Add(this.dgvKho);
            this.pnlDsKho.Controls.Add(this.pnlTrangKho);
            this.pnlDsKho.Location = new Point(8, 8);
            this.pnlDsKho.Name = "pnlDsKho";
            this.pnlDsKho.Size = new Size(654, 560);
            this.pnlDsKho.TabIndex = 0;

            this.lblTimKho.AutoSize = true;
            this.lblTimKho.Location = new Point(12, 15);
            this.lblTimKho.Name = "lblTimKho";
            this.lblTimKho.Size = new Size(70, 19);
            this.lblTimKho.Text = "Tìm kiếm:";

            this.txtTimKho.Location = new Point(90, 11);
            this.txtTimKho.Name = "txtTimKho";
            this.txtTimKho.Size = new Size(310, 25);
            this.txtTimKho.TabIndex = 0;
            this.txtTimKho.TextChanged += new System.EventHandler(this.TimKiem_TextChanged);

            this.btnTaiLaiKho.BackColor = Color.White;
            this.btnTaiLaiKho.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnTaiLaiKho.FlatStyle = FlatStyle.Flat;
            this.btnTaiLaiKho.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnTaiLaiKho.Location = new Point(412, 10);
            this.btnTaiLaiKho.Name = "btnTaiLaiKho";
            this.btnTaiLaiKho.Size = new Size(96, 28);
            this.btnTaiLaiKho.TabIndex = 1;
            this.btnTaiLaiKho.Text = "Tải lại";
            this.btnTaiLaiKho.UseVisualStyleBackColor = false;
            this.btnTaiLaiKho.Click += new System.EventHandler(this.btnTaiLai_Click);

            this.dgvKho.AllowUserToAddRows = false;
            this.dgvKho.AllowUserToDeleteRows = false;
            this.dgvKho.AllowUserToResizeRows = false;
            this.dgvKho.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 246);
            this.dgvKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKho.BackgroundColor = Color.White;
            this.dgvKho.BorderStyle = BorderStyle.None;
            this.dgvKho.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.dgvKho.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 228);
            this.dgvKho.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvKho.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 56, 47);
            this.dgvKho.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvKho.ColumnHeadersHeight = 36;
            this.dgvKho.Columns.AddRange(new DataGridViewColumn[] { this.colKhoMa, this.colKhoTen, this.colKhoViTri });
            this.dgvKho.DefaultCellStyle.SelectionBackColor = Color.FromArgb(211, 228, 216);
            this.dgvKho.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 47, 40);
            this.dgvKho.EnableHeadersVisualStyles = false;
            this.dgvKho.GridColor = Color.FromArgb(229, 233, 226);
            this.dgvKho.Location = new Point(12, 46);
            this.dgvKho.MultiSelect = false;
            this.dgvKho.Name = "dgvKho";
            this.dgvKho.ReadOnly = true;
            this.dgvKho.RowHeadersVisible = false;
            this.dgvKho.RowTemplate.Height = 30;
            this.dgvKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvKho.Size = new Size(628, 464);
            this.dgvKho.TabIndex = 2;
            this.dgvKho.SelectionChanged += new System.EventHandler(this.dgvKho_SelectionChanged);
            this.dgvKho.CurrentCellChanged += new System.EventHandler(this.dgvKho_SelectionChanged);

            this.colKhoMa.FillWeight = 20F;
            this.colKhoMa.HeaderText = "Mã kho";
            this.colKhoMa.Name = "colKhoMa";
            this.colKhoMa.ReadOnly = true;
            this.colKhoTen.FillWeight = 42F;
            this.colKhoTen.HeaderText = "Tên kho";
            this.colKhoTen.Name = "colKhoTen";
            this.colKhoTen.ReadOnly = true;
            this.colKhoViTri.FillWeight = 38F;
            this.colKhoViTri.HeaderText = "Vị trí";
            this.colKhoViTri.Name = "colKhoViTri";
            this.colKhoViTri.ReadOnly = true;

            this.pnlTrangKho.Controls.Add(this.btnKhoDau);
            this.pnlTrangKho.Controls.Add(this.btnKhoTruoc);
            this.pnlTrangKho.Controls.Add(this.btnKhoSau);
            this.pnlTrangKho.Controls.Add(this.btnKhoCuoi);
            this.pnlTrangKho.Controls.Add(this.cboKhoTrang);
            this.pnlTrangKho.Controls.Add(this.lblKhoTrang);
            this.pnlTrangKho.Font = new Font("Segoe UI", 9F);
            this.pnlTrangKho.Location = new Point(12, 520);
            this.pnlTrangKho.Name = "pnlTrangKho";
            this.pnlTrangKho.Size = new Size(628, 26);
            this.pnlTrangKho.TabIndex = 3;

            this.btnKhoDau.BackColor = Color.White;
            this.btnKhoDau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnKhoDau.FlatStyle = FlatStyle.Flat;
            this.btnKhoDau.Location = new Point(0, 1);
            this.btnKhoDau.Name = "btnKhoDau";
            this.btnKhoDau.Size = new Size(30, 24);
            this.btnKhoDau.Text = "«";
            this.btnKhoDau.UseVisualStyleBackColor = false;

            this.btnKhoTruoc.BackColor = Color.White;
            this.btnKhoTruoc.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnKhoTruoc.FlatStyle = FlatStyle.Flat;
            this.btnKhoTruoc.Location = new Point(34, 1);
            this.btnKhoTruoc.Name = "btnKhoTruoc";
            this.btnKhoTruoc.Size = new Size(30, 24);
            this.btnKhoTruoc.Text = "‹";
            this.btnKhoTruoc.UseVisualStyleBackColor = false;

            this.btnKhoSau.BackColor = Color.White;
            this.btnKhoSau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnKhoSau.FlatStyle = FlatStyle.Flat;
            this.btnKhoSau.Location = new Point(68, 1);
            this.btnKhoSau.Name = "btnKhoSau";
            this.btnKhoSau.Size = new Size(30, 24);
            this.btnKhoSau.Text = "›";
            this.btnKhoSau.UseVisualStyleBackColor = false;

            this.btnKhoCuoi.BackColor = Color.White;
            this.btnKhoCuoi.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnKhoCuoi.FlatStyle = FlatStyle.Flat;
            this.btnKhoCuoi.Location = new Point(102, 1);
            this.btnKhoCuoi.Name = "btnKhoCuoi";
            this.btnKhoCuoi.Size = new Size(30, 24);
            this.btnKhoCuoi.Text = "»";
            this.btnKhoCuoi.UseVisualStyleBackColor = false;

            this.cboKhoTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboKhoTrang.Location = new Point(174, 1);
            this.cboKhoTrang.Name = "cboKhoTrang";
            this.cboKhoTrang.Size = new Size(57, 24);
            this.cboKhoTrang.Visible = false;

            this.lblKhoTrang.AutoSize = false;
            this.lblKhoTrang.ForeColor = Color.FromArgb(103, 115, 104);
            this.lblKhoTrang.Location = new Point(140, 0);
            this.lblKhoTrang.Name = "lblKhoTrang";
            this.lblKhoTrang.Size = new Size(480, 26);
            this.lblKhoTrang.Text = "0/0 | 0 dòng";
            this.lblKhoTrang.TextAlign = ContentAlignment.MiddleLeft;

            this.pnlThongTinKho.BackColor = Color.White;
            this.pnlThongTinKho.BorderStyle = BorderStyle.FixedSingle;
            this.pnlThongTinKho.Controls.Add(this.lblTtKho);
            this.pnlThongTinKho.Controls.Add(this.lblMaKho);
            this.pnlThongTinKho.Controls.Add(this.txtMaKho);
            this.pnlThongTinKho.Controls.Add(this.lblTenKho);
            this.pnlThongTinKho.Controls.Add(this.txtTenKho);
            this.pnlThongTinKho.Controls.Add(this.lblViTriKho);
            this.pnlThongTinKho.Controls.Add(this.txtViTriKho);
            this.pnlThongTinKho.Location = new Point(674, 8);
            this.pnlThongTinKho.Name = "pnlThongTinKho";
            this.pnlThongTinKho.Size = new Size(390, 560);
            this.pnlThongTinKho.TabIndex = 1;

            this.lblTtKho.AutoSize = true;
            this.lblTtKho.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTtKho.ForeColor = Color.FromArgb(44, 88, 65);
            this.lblTtKho.Location = new Point(16, 14);
            this.lblTtKho.Name = "lblTtKho";
            this.lblTtKho.Size = new Size(150, 20);
            this.lblTtKho.Text = "Thông tin kho hàng";

            this.lblMaKho.AutoSize = true;
            this.lblMaKho.Location = new Point(16, 54);
            this.lblMaKho.Name = "lblMaKho";
            this.lblMaKho.Size = new Size(76, 19);
            this.lblMaKho.Text = "Mã kho (*):";

            this.txtMaKho.Location = new Point(16, 78);
            this.txtMaKho.MaxLength = 10;
            this.txtMaKho.Name = "txtMaKho";
            this.txtMaKho.Size = new Size(354, 25);
            this.txtMaKho.TabIndex = 0;

            this.lblTenKho.AutoSize = true;
            this.lblTenKho.Location = new Point(16, 118);
            this.lblTenKho.Name = "lblTenKho";
            this.lblTenKho.Size = new Size(80, 19);
            this.lblTenKho.Text = "Tên kho (*):";

            this.txtTenKho.Location = new Point(16, 142);
            this.txtTenKho.MaxLength = 100;
            this.txtTenKho.Name = "txtTenKho";
            this.txtTenKho.Size = new Size(354, 25);
            this.txtTenKho.TabIndex = 1;

            this.lblViTriKho.AutoSize = true;
            this.lblViTriKho.Location = new Point(16, 182);
            this.lblViTriKho.Name = "lblViTriKho";
            this.lblViTriKho.Size = new Size(70, 19);
            this.lblViTriKho.Text = "Vị trí kho:";

            this.txtViTriKho.Location = new Point(16, 206);
            this.txtViTriKho.MaxLength = 150;
            this.txtViTriKho.Name = "txtViTriKho";
            this.txtViTriKho.Size = new Size(354, 25);
            this.txtViTriKho.TabIndex = 2;

            // =====================================================================
            // TAB 3: NHA CUNG CAP
            // =====================================================================
            this.tpNcc.BackColor = Color.FromArgb(240, 241, 235);
            this.tpNcc.Controls.Add(this.pnlDsNcc);
            this.tpNcc.Controls.Add(this.pnlThongTinNcc);
            this.tpNcc.Name = "tpNcc";
            this.tpNcc.Padding = new Padding(8);
            this.tpNcc.Size = new Size(1072, 578);
            this.tpNcc.Text = "Nhà cung cấp";

            this.pnlDsNcc.BackColor = Color.White;
            this.pnlDsNcc.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDsNcc.Controls.Add(this.lblTimNcc);
            this.pnlDsNcc.Controls.Add(this.txtTimNcc);
            this.pnlDsNcc.Controls.Add(this.btnTaiLaiNcc);
            this.pnlDsNcc.Controls.Add(this.dgvNcc);
            this.pnlDsNcc.Controls.Add(this.pnlTrangNcc);
            this.pnlDsNcc.Location = new Point(8, 8);
            this.pnlDsNcc.Name = "pnlDsNcc";
            this.pnlDsNcc.Size = new Size(654, 560);
            this.pnlDsNcc.TabIndex = 0;

            this.lblTimNcc.AutoSize = true;
            this.lblTimNcc.Location = new Point(12, 15);
            this.lblTimNcc.Name = "lblTimNcc";
            this.lblTimNcc.Size = new Size(70, 19);
            this.lblTimNcc.Text = "Tìm kiếm:";

            this.txtTimNcc.Location = new Point(90, 11);
            this.txtTimNcc.Name = "txtTimNcc";
            this.txtTimNcc.Size = new Size(310, 25);
            this.txtTimNcc.TabIndex = 0;
            this.txtTimNcc.TextChanged += new System.EventHandler(this.TimKiem_TextChanged);

            this.btnTaiLaiNcc.BackColor = Color.White;
            this.btnTaiLaiNcc.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnTaiLaiNcc.FlatStyle = FlatStyle.Flat;
            this.btnTaiLaiNcc.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnTaiLaiNcc.Location = new Point(412, 10);
            this.btnTaiLaiNcc.Name = "btnTaiLaiNcc";
            this.btnTaiLaiNcc.Size = new Size(96, 28);
            this.btnTaiLaiNcc.TabIndex = 1;
            this.btnTaiLaiNcc.Text = "Tải lại";
            this.btnTaiLaiNcc.UseVisualStyleBackColor = false;
            this.btnTaiLaiNcc.Click += new System.EventHandler(this.btnTaiLai_Click);

            this.dgvNcc.AllowUserToAddRows = false;
            this.dgvNcc.AllowUserToDeleteRows = false;
            this.dgvNcc.AllowUserToResizeRows = false;
            this.dgvNcc.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 246);
            this.dgvNcc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNcc.BackgroundColor = Color.White;
            this.dgvNcc.BorderStyle = BorderStyle.None;
            this.dgvNcc.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.dgvNcc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 228);
            this.dgvNcc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvNcc.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 56, 47);
            this.dgvNcc.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvNcc.ColumnHeadersHeight = 36;
            this.dgvNcc.Columns.AddRange(new DataGridViewColumn[] { this.colNccMa, this.colNccTen, this.colNccSdt, this.colNccDiaChi });
            this.dgvNcc.DefaultCellStyle.SelectionBackColor = Color.FromArgb(211, 228, 216);
            this.dgvNcc.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 47, 40);
            this.dgvNcc.EnableHeadersVisualStyles = false;
            this.dgvNcc.GridColor = Color.FromArgb(229, 233, 226);
            this.dgvNcc.Location = new Point(12, 46);
            this.dgvNcc.MultiSelect = false;
            this.dgvNcc.Name = "dgvNcc";
            this.dgvNcc.ReadOnly = true;
            this.dgvNcc.RowHeadersVisible = false;
            this.dgvNcc.RowTemplate.Height = 30;
            this.dgvNcc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvNcc.Size = new Size(628, 464);
            this.dgvNcc.TabIndex = 2;
            this.dgvNcc.SelectionChanged += new System.EventHandler(this.dgvNcc_SelectionChanged);
            this.dgvNcc.CurrentCellChanged += new System.EventHandler(this.dgvNcc_SelectionChanged);

            this.colNccMa.FillWeight = 16F;
            this.colNccMa.HeaderText = "Mã NCC";
            this.colNccMa.Name = "colNccMa";
            this.colNccMa.ReadOnly = true;
            this.colNccTen.FillWeight = 34F;
            this.colNccTen.HeaderText = "Tên nhà cung cấp";
            this.colNccTen.Name = "colNccTen";
            this.colNccTen.ReadOnly = true;
            this.colNccSdt.FillWeight = 20F;
            this.colNccSdt.HeaderText = "SĐT";
            this.colNccSdt.Name = "colNccSdt";
            this.colNccSdt.ReadOnly = true;
            this.colNccDiaChi.FillWeight = 30F;
            this.colNccDiaChi.HeaderText = "Địa chỉ";
            this.colNccDiaChi.Name = "colNccDiaChi";
            this.colNccDiaChi.ReadOnly = true;

            this.pnlTrangNcc.Controls.Add(this.btnNccDau);
            this.pnlTrangNcc.Controls.Add(this.btnNccTruoc);
            this.pnlTrangNcc.Controls.Add(this.btnNccSau);
            this.pnlTrangNcc.Controls.Add(this.btnNccCuoi);
            this.pnlTrangNcc.Controls.Add(this.cboNccTrang);
            this.pnlTrangNcc.Controls.Add(this.lblNccTrang);
            this.pnlTrangNcc.Font = new Font("Segoe UI", 9F);
            this.pnlTrangNcc.Location = new Point(12, 520);
            this.pnlTrangNcc.Name = "pnlTrangNcc";
            this.pnlTrangNcc.Size = new Size(628, 26);
            this.pnlTrangNcc.TabIndex = 3;

            this.btnNccDau.BackColor = Color.White;
            this.btnNccDau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnNccDau.FlatStyle = FlatStyle.Flat;
            this.btnNccDau.Location = new Point(0, 1);
            this.btnNccDau.Name = "btnNccDau";
            this.btnNccDau.Size = new Size(30, 24);
            this.btnNccDau.Text = "«";
            this.btnNccDau.UseVisualStyleBackColor = false;

            this.btnNccTruoc.BackColor = Color.White;
            this.btnNccTruoc.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnNccTruoc.FlatStyle = FlatStyle.Flat;
            this.btnNccTruoc.Location = new Point(34, 1);
            this.btnNccTruoc.Name = "btnNccTruoc";
            this.btnNccTruoc.Size = new Size(30, 24);
            this.btnNccTruoc.Text = "‹";
            this.btnNccTruoc.UseVisualStyleBackColor = false;

            this.btnNccSau.BackColor = Color.White;
            this.btnNccSau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnNccSau.FlatStyle = FlatStyle.Flat;
            this.btnNccSau.Location = new Point(68, 1);
            this.btnNccSau.Name = "btnNccSau";
            this.btnNccSau.Size = new Size(30, 24);
            this.btnNccSau.Text = "›";
            this.btnNccSau.UseVisualStyleBackColor = false;

            this.btnNccCuoi.BackColor = Color.White;
            this.btnNccCuoi.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnNccCuoi.FlatStyle = FlatStyle.Flat;
            this.btnNccCuoi.Location = new Point(102, 1);
            this.btnNccCuoi.Name = "btnNccCuoi";
            this.btnNccCuoi.Size = new Size(30, 24);
            this.btnNccCuoi.Text = "»";
            this.btnNccCuoi.UseVisualStyleBackColor = false;

            this.cboNccTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboNccTrang.Location = new Point(174, 1);
            this.cboNccTrang.Name = "cboNccTrang";
            this.cboNccTrang.Size = new Size(57, 24);
            this.cboNccTrang.Visible = false;

            this.lblNccTrang.AutoSize = false;
            this.lblNccTrang.ForeColor = Color.FromArgb(103, 115, 104);
            this.lblNccTrang.Location = new Point(140, 0);
            this.lblNccTrang.Name = "lblNccTrang";
            this.lblNccTrang.Size = new Size(480, 26);
            this.lblNccTrang.Text = "0/0 | 0 dòng";
            this.lblNccTrang.TextAlign = ContentAlignment.MiddleLeft;

            this.pnlThongTinNcc.BackColor = Color.White;
            this.pnlThongTinNcc.BorderStyle = BorderStyle.FixedSingle;
            this.pnlThongTinNcc.Controls.Add(this.lblTtNcc);
            this.pnlThongTinNcc.Controls.Add(this.lblMaNcc);
            this.pnlThongTinNcc.Controls.Add(this.txtMaNcc);
            this.pnlThongTinNcc.Controls.Add(this.lblTenNcc);
            this.pnlThongTinNcc.Controls.Add(this.txtTenNcc);
            this.pnlThongTinNcc.Controls.Add(this.lblSdtNcc);
            this.pnlThongTinNcc.Controls.Add(this.txtSdtNcc);
            this.pnlThongTinNcc.Controls.Add(this.lblDiaChiNcc);
            this.pnlThongTinNcc.Controls.Add(this.txtDiaChiNcc);
            this.pnlThongTinNcc.Location = new Point(674, 8);
            this.pnlThongTinNcc.Name = "pnlThongTinNcc";
            this.pnlThongTinNcc.Size = new Size(390, 560);
            this.pnlThongTinNcc.TabIndex = 1;

            this.lblTtNcc.AutoSize = true;
            this.lblTtNcc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTtNcc.ForeColor = Color.FromArgb(44, 88, 65);
            this.lblTtNcc.Location = new Point(16, 14);
            this.lblTtNcc.Name = "lblTtNcc";
            this.lblTtNcc.Size = new Size(180, 20);
            this.lblTtNcc.Text = "Thông tin nhà cung cấp";

            this.lblMaNcc.AutoSize = true;
            this.lblMaNcc.Location = new Point(16, 54);
            this.lblMaNcc.Name = "lblMaNcc";
            this.lblMaNcc.Size = new Size(80, 19);
            this.lblMaNcc.Text = "Mã NCC (*):";

            this.txtMaNcc.Location = new Point(16, 78);
            this.txtMaNcc.MaxLength = 10;
            this.txtMaNcc.Name = "txtMaNcc";
            this.txtMaNcc.Size = new Size(354, 25);
            this.txtMaNcc.TabIndex = 0;

            this.lblTenNcc.AutoSize = true;
            this.lblTenNcc.Location = new Point(16, 118);
            this.lblTenNcc.Name = "lblTenNcc";
            this.lblTenNcc.Size = new Size(146, 19);
            this.lblTenNcc.Text = "Tên nhà cung cấp (*):";

            this.txtTenNcc.Location = new Point(16, 142);
            this.txtTenNcc.MaxLength = 150;
            this.txtTenNcc.Name = "txtTenNcc";
            this.txtTenNcc.Size = new Size(354, 25);
            this.txtTenNcc.TabIndex = 1;

            this.lblSdtNcc.AutoSize = true;
            this.lblSdtNcc.Location = new Point(16, 182);
            this.lblSdtNcc.Name = "lblSdtNcc";
            this.lblSdtNcc.Size = new Size(94, 19);
            this.lblSdtNcc.Text = "Số điện thoại:";

            this.txtSdtNcc.Location = new Point(16, 206);
            this.txtSdtNcc.MaxLength = 20;
            this.txtSdtNcc.Name = "txtSdtNcc";
            this.txtSdtNcc.Size = new Size(354, 25);
            this.txtSdtNcc.TabIndex = 2;

            this.lblDiaChiNcc.AutoSize = true;
            this.lblDiaChiNcc.Location = new Point(16, 246);
            this.lblDiaChiNcc.Name = "lblDiaChiNcc";
            this.lblDiaChiNcc.Size = new Size(56, 19);
            this.lblDiaChiNcc.Text = "Địa chỉ:";

            this.txtDiaChiNcc.Location = new Point(16, 270);
            this.txtDiaChiNcc.MaxLength = 255;
            this.txtDiaChiNcc.Multiline = true;
            this.txtDiaChiNcc.Name = "txtDiaChiNcc";
            this.txtDiaChiNcc.ScrollBars = ScrollBars.Vertical;
            this.txtDiaChiNcc.Size = new Size(354, 84);
            this.txtDiaChiNcc.TabIndex = 3;

            // =====================================================================
            // TAB 4: DOI TUONG
            // =====================================================================
            this.tpDoiTuong.BackColor = Color.FromArgb(240, 241, 235);
            this.tpDoiTuong.Controls.Add(this.pnlDsDoiTuong);
            this.tpDoiTuong.Controls.Add(this.pnlThongTinDoiTuong);
            this.tpDoiTuong.Name = "tpDoiTuong";
            this.tpDoiTuong.Padding = new Padding(8);
            this.tpDoiTuong.Size = new Size(1072, 578);
            this.tpDoiTuong.Text = "Đối tượng";

            this.pnlDsDoiTuong.BackColor = Color.White;
            this.pnlDsDoiTuong.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDsDoiTuong.Controls.Add(this.lblTimDoiTuong);
            this.pnlDsDoiTuong.Controls.Add(this.txtTimDoiTuong);
            this.pnlDsDoiTuong.Controls.Add(this.btnTaiLaiDoiTuong);
            this.pnlDsDoiTuong.Controls.Add(this.dgvDoiTuong);
            this.pnlDsDoiTuong.Controls.Add(this.pnlTrangDoiTuong);
            this.pnlDsDoiTuong.Location = new Point(8, 8);
            this.pnlDsDoiTuong.Name = "pnlDsDoiTuong";
            this.pnlDsDoiTuong.Size = new Size(654, 560);
            this.pnlDsDoiTuong.TabIndex = 0;

            this.lblTimDoiTuong.AutoSize = true;
            this.lblTimDoiTuong.Location = new Point(12, 15);
            this.lblTimDoiTuong.Name = "lblTimDoiTuong";
            this.lblTimDoiTuong.Size = new Size(70, 19);
            this.lblTimDoiTuong.Text = "Tìm kiếm:";

            this.txtTimDoiTuong.Location = new Point(90, 11);
            this.txtTimDoiTuong.Name = "txtTimDoiTuong";
            this.txtTimDoiTuong.Size = new Size(310, 25);
            this.txtTimDoiTuong.TabIndex = 0;
            this.txtTimDoiTuong.TextChanged += new System.EventHandler(this.TimKiem_TextChanged);

            this.btnTaiLaiDoiTuong.BackColor = Color.White;
            this.btnTaiLaiDoiTuong.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnTaiLaiDoiTuong.FlatStyle = FlatStyle.Flat;
            this.btnTaiLaiDoiTuong.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnTaiLaiDoiTuong.Location = new Point(412, 10);
            this.btnTaiLaiDoiTuong.Name = "btnTaiLaiDoiTuong";
            this.btnTaiLaiDoiTuong.Size = new Size(96, 28);
            this.btnTaiLaiDoiTuong.TabIndex = 1;
            this.btnTaiLaiDoiTuong.Text = "Tải lại";
            this.btnTaiLaiDoiTuong.UseVisualStyleBackColor = false;
            this.btnTaiLaiDoiTuong.Click += new System.EventHandler(this.btnTaiLai_Click);

            this.dgvDoiTuong.AllowUserToAddRows = false;
            this.dgvDoiTuong.AllowUserToDeleteRows = false;
            this.dgvDoiTuong.AllowUserToResizeRows = false;
            this.dgvDoiTuong.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 246);
            this.dgvDoiTuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoiTuong.BackgroundColor = Color.White;
            this.dgvDoiTuong.BorderStyle = BorderStyle.None;
            this.dgvDoiTuong.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.dgvDoiTuong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 228);
            this.dgvDoiTuong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvDoiTuong.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 56, 47);
            this.dgvDoiTuong.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvDoiTuong.ColumnHeadersHeight = 36;
            this.dgvDoiTuong.Columns.AddRange(new DataGridViewColumn[] { this.colDtMa, this.colDtTen });
            this.dgvDoiTuong.DefaultCellStyle.SelectionBackColor = Color.FromArgb(211, 228, 216);
            this.dgvDoiTuong.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 47, 40);
            this.dgvDoiTuong.EnableHeadersVisualStyles = false;
            this.dgvDoiTuong.GridColor = Color.FromArgb(229, 233, 226);
            this.dgvDoiTuong.Location = new Point(12, 46);
            this.dgvDoiTuong.MultiSelect = false;
            this.dgvDoiTuong.Name = "dgvDoiTuong";
            this.dgvDoiTuong.ReadOnly = true;
            this.dgvDoiTuong.RowHeadersVisible = false;
            this.dgvDoiTuong.RowTemplate.Height = 30;
            this.dgvDoiTuong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoiTuong.Size = new Size(628, 464);
            this.dgvDoiTuong.TabIndex = 2;
            this.dgvDoiTuong.SelectionChanged += new System.EventHandler(this.dgvDoiTuong_SelectionChanged);
            this.dgvDoiTuong.CurrentCellChanged += new System.EventHandler(this.dgvDoiTuong_SelectionChanged);

            this.colDtMa.FillWeight = 28F;
            this.colDtMa.HeaderText = "Mã ĐT";
            this.colDtMa.Name = "colDtMa";
            this.colDtMa.ReadOnly = true;
            this.colDtTen.FillWeight = 72F;
            this.colDtTen.HeaderText = "Tên đối tượng";
            this.colDtTen.Name = "colDtTen";
            this.colDtTen.ReadOnly = true;

            this.pnlTrangDoiTuong.Controls.Add(this.btnDtDau);
            this.pnlTrangDoiTuong.Controls.Add(this.btnDtTruoc);
            this.pnlTrangDoiTuong.Controls.Add(this.btnDtSau);
            this.pnlTrangDoiTuong.Controls.Add(this.btnDtCuoi);
            this.pnlTrangDoiTuong.Controls.Add(this.cboDtTrang);
            this.pnlTrangDoiTuong.Controls.Add(this.lblDtTrang);
            this.pnlTrangDoiTuong.Font = new Font("Segoe UI", 9F);
            this.pnlTrangDoiTuong.Location = new Point(12, 520);
            this.pnlTrangDoiTuong.Name = "pnlTrangDoiTuong";
            this.pnlTrangDoiTuong.Size = new Size(628, 26);
            this.pnlTrangDoiTuong.TabIndex = 3;

            this.btnDtDau.BackColor = Color.White;
            this.btnDtDau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnDtDau.FlatStyle = FlatStyle.Flat;
            this.btnDtDau.Location = new Point(0, 1);
            this.btnDtDau.Name = "btnDtDau";
            this.btnDtDau.Size = new Size(30, 24);
            this.btnDtDau.Text = "«";
            this.btnDtDau.UseVisualStyleBackColor = false;

            this.btnDtTruoc.BackColor = Color.White;
            this.btnDtTruoc.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnDtTruoc.FlatStyle = FlatStyle.Flat;
            this.btnDtTruoc.Location = new Point(34, 1);
            this.btnDtTruoc.Name = "btnDtTruoc";
            this.btnDtTruoc.Size = new Size(30, 24);
            this.btnDtTruoc.Text = "‹";
            this.btnDtTruoc.UseVisualStyleBackColor = false;

            this.btnDtSau.BackColor = Color.White;
            this.btnDtSau.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnDtSau.FlatStyle = FlatStyle.Flat;
            this.btnDtSau.Location = new Point(68, 1);
            this.btnDtSau.Name = "btnDtSau";
            this.btnDtSau.Size = new Size(30, 24);
            this.btnDtSau.Text = "›";
            this.btnDtSau.UseVisualStyleBackColor = false;

            this.btnDtCuoi.BackColor = Color.White;
            this.btnDtCuoi.FlatAppearance.BorderColor = Color.FromArgb(229, 233, 226);
            this.btnDtCuoi.FlatStyle = FlatStyle.Flat;
            this.btnDtCuoi.Location = new Point(102, 1);
            this.btnDtCuoi.Name = "btnDtCuoi";
            this.btnDtCuoi.Size = new Size(30, 24);
            this.btnDtCuoi.Text = "»";
            this.btnDtCuoi.UseVisualStyleBackColor = false;

            this.cboDtTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboDtTrang.Location = new Point(174, 1);
            this.cboDtTrang.Name = "cboDtTrang";
            this.cboDtTrang.Size = new Size(57, 24);
            this.cboDtTrang.Visible = false;

            this.lblDtTrang.AutoSize = false;
            this.lblDtTrang.ForeColor = Color.FromArgb(103, 115, 104);
            this.lblDtTrang.Location = new Point(140, 0);
            this.lblDtTrang.Name = "lblDtTrang";
            this.lblDtTrang.Size = new Size(480, 26);
            this.lblDtTrang.Text = "0/0 | 0 dòng";
            this.lblDtTrang.TextAlign = ContentAlignment.MiddleLeft;

            this.pnlThongTinDoiTuong.BackColor = Color.White;
            this.pnlThongTinDoiTuong.BorderStyle = BorderStyle.FixedSingle;
            this.pnlThongTinDoiTuong.Controls.Add(this.lblTtDoiTuong);
            this.pnlThongTinDoiTuong.Controls.Add(this.lblMaDoiTuong);
            this.pnlThongTinDoiTuong.Controls.Add(this.txtMaDoiTuong);
            this.pnlThongTinDoiTuong.Controls.Add(this.lblTenDoiTuong);
            this.pnlThongTinDoiTuong.Controls.Add(this.txtTenDoiTuong);
            this.pnlThongTinDoiTuong.Location = new Point(674, 8);
            this.pnlThongTinDoiTuong.Name = "pnlThongTinDoiTuong";
            this.pnlThongTinDoiTuong.Size = new Size(390, 560);
            this.pnlThongTinDoiTuong.TabIndex = 1;

            this.lblTtDoiTuong.AutoSize = true;
            this.lblTtDoiTuong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTtDoiTuong.ForeColor = Color.FromArgb(44, 88, 65);
            this.lblTtDoiTuong.Location = new Point(16, 14);
            this.lblTtDoiTuong.Name = "lblTtDoiTuong";
            this.lblTtDoiTuong.Size = new Size(156, 20);
            this.lblTtDoiTuong.Text = "Thông tin đối tượng";

            this.lblMaDoiTuong.AutoSize = true;
            this.lblMaDoiTuong.Location = new Point(16, 54);
            this.lblMaDoiTuong.Name = "lblMaDoiTuong";
            this.lblMaDoiTuong.Size = new Size(108, 19);
            this.lblMaDoiTuong.Text = "Mã đối tượng (*):";

            this.txtMaDoiTuong.Location = new Point(16, 78);
            this.txtMaDoiTuong.MaxLength = 10;
            this.txtMaDoiTuong.Name = "txtMaDoiTuong";
            this.txtMaDoiTuong.Size = new Size(354, 25);
            this.txtMaDoiTuong.TabIndex = 0;

            this.lblTenDoiTuong.AutoSize = true;
            this.lblTenDoiTuong.Location = new Point(16, 118);
            this.lblTenDoiTuong.Name = "lblTenDoiTuong";
            this.lblTenDoiTuong.Size = new Size(112, 19);
            this.lblTenDoiTuong.Text = "Tên đối tượng (*):";

            this.txtTenDoiTuong.Location = new Point(16, 142);
            this.txtTenDoiTuong.MaxLength = 100;
            this.txtTenDoiTuong.Name = "txtTenDoiTuong";
            this.txtTenDoiTuong.Size = new Size(354, 25);
            this.txtTenDoiTuong.TabIndex = 1;

            // =====================================================================
            // SHARED BOTTOM ACTION BUTTONS & STATUS
            // =====================================================================
            this.btnThem.BackColor = Color.FromArgb(44, 88, 65);
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnThem.ForeColor = Color.White;
            this.btnThem.Location = new Point(20, 697);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(106, 34);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.BackColor = Color.White;
            this.btnSua.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnSua.FlatStyle = FlatStyle.Flat;
            this.btnSua.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnSua.Location = new Point(138, 697);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(92, 34);
            this.btnSua.TabIndex = 2;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnLuu.BackColor = Color.FromArgb(44, 88, 65);
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = FlatStyle.Flat;
            this.btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLuu.ForeColor = Color.White;
            this.btnLuu.Location = new Point(242, 697);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(92, 34);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            this.btnHuy.BackColor = Color.White;
            this.btnHuy.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnHuy.FlatStyle = FlatStyle.Flat;
            this.btnHuy.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnHuy.Location = new Point(346, 697);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(92, 34);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            this.btnXoa.BackColor = Color.White;
            this.btnXoa.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnXoa.FlatStyle = FlatStyle.Flat;
            this.btnXoa.ForeColor = Color.FromArgb(165, 42, 42);
            this.btnXoa.Location = new Point(450, 697);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(92, 34);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new Font("Segoe UI", 9.5F);
            this.lblTrangThai.ForeColor = Color.FromArgb(95, 108, 99);
            this.lblTrangThai.Location = new Point(20, 738);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new Size(0, 17);

            // frmDanhMuc
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(240, 241, 235);
            this.ClientSize = new Size(1120, 760);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblDuongDan);
            this.Controls.Add(this.tabDanhMuc);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.lblTrangThai);
            this.Font = new Font("Segoe UI", 10F);
            this.Name = "frmDanhMuc";
            this.Text = "Danh mục hệ thống";

            this.tabDanhMuc.ResumeLayout(false);
            this.tpDonVi.ResumeLayout(false);
            this.pnlDsDonVi.ResumeLayout(false);
            this.pnlDsDonVi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonVi)).EndInit();
            this.pnlTrangDonVi.ResumeLayout(false);
            this.pnlThongTinDonVi.ResumeLayout(false);
            this.pnlThongTinDonVi.PerformLayout();
            this.tpKho.ResumeLayout(false);
            this.pnlDsKho.ResumeLayout(false);
            this.pnlDsKho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKho)).EndInit();
            this.pnlTrangKho.ResumeLayout(false);
            this.pnlThongTinKho.ResumeLayout(false);
            this.pnlThongTinKho.PerformLayout();
            this.tpNcc.ResumeLayout(false);
            this.pnlDsNcc.ResumeLayout(false);
            this.pnlDsNcc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNcc)).EndInit();
            this.pnlTrangNcc.ResumeLayout(false);
            this.pnlThongTinNcc.ResumeLayout(false);
            this.pnlThongTinNcc.PerformLayout();
            this.tpDoiTuong.ResumeLayout(false);
            this.pnlDsDoiTuong.ResumeLayout(false);
            this.pnlDsDoiTuong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoiTuong)).EndInit();
            this.pnlTrangDoiTuong.ResumeLayout(false);
            this.pnlThongTinDoiTuong.ResumeLayout(false);
            this.pnlThongTinDoiTuong.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
