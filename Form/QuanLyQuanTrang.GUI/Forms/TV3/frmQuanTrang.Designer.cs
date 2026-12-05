using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanTrang.GUI
{
    partial class frmQuanTrang
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTieuDe;
        private Label lblDuongDan;

        private Panel pnlDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTaiLai;
        private DataGridView dgvQuanTrang;
        private DataGridViewTextBoxColumn colMaQuanTrang;
        private DataGridViewTextBoxColumn colTenQuanTrang;
        private DataGridViewTextBoxColumn colChungLoai;
        private DataGridViewTextBoxColumn colDonViTinh;
        private DataGridViewTextBoxColumn colCacCo;
        private Panel pnlTrangQuanTrang;
        private Button btnDau;
        private Button btnTruoc;
        private ComboBox cboTrang;
        private Button btnSau;
        private Button btnCuoi;
        private Label lblTrang;

        private Panel pnlThongTin;
        private Label lblThongTinTieuDe;
        private Label lblMa;
        private TextBox txtMa;
        private Label lblTen;
        private TextBox txtTen;
        private Label lblChungLoai;
        private TextBox txtChungLoai;
        private Label lblDvt;
        private TextBox txtDvt;
        private Label lblQuyUoc;

        private Panel pnlPhu;
        private Label lblPhuTieuDe;
        private Label lblGoiYCo;
        private CheckedListBox clbCo;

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
            this.pnlDanhSach = new Panel();
            this.lblTimKiem = new Label();
            this.txtTimKiem = new TextBox();
            this.btnTaiLai = new Button();
            this.dgvQuanTrang = new DataGridView();
            this.colMaQuanTrang = new DataGridViewTextBoxColumn();
            this.colTenQuanTrang = new DataGridViewTextBoxColumn();
            this.colChungLoai = new DataGridViewTextBoxColumn();
            this.colDonViTinh = new DataGridViewTextBoxColumn();
            this.colCacCo = new DataGridViewTextBoxColumn();
            this.pnlTrangQuanTrang = new Panel();
            this.btnDau = new Button();
            this.btnTruoc = new Button();
            this.cboTrang = new ComboBox();
            this.btnSau = new Button();
            this.btnCuoi = new Button();
            this.lblTrang = new Label();
            this.pnlThongTin = new Panel();
            this.lblThongTinTieuDe = new Label();
            this.lblMa = new Label();
            this.txtMa = new TextBox();
            this.lblTen = new Label();
            this.txtTen = new TextBox();
            this.lblChungLoai = new Label();
            this.txtChungLoai = new TextBox();
            this.lblDvt = new Label();
            this.txtDvt = new TextBox();
            this.lblQuyUoc = new Label();
            this.pnlPhu = new Panel();
            this.lblPhuTieuDe = new Label();
            this.lblGoiYCo = new Label();
            this.clbCo = new CheckedListBox();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnLuu = new Button();
            this.btnHuy = new Button();
            this.btnXoa = new Button();
            this.lblTrangThai = new Label();

            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuanTrang)).BeginInit();
            this.pnlTrangQuanTrang.SuspendLayout();
            this.pnlThongTin.SuspendLayout();
            this.pnlPhu.SuspendLayout();
            this.SuspendLayout();

            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblTieuDe.ForeColor = Color.FromArgb(28, 36, 30);
            this.lblTieuDe.Location = new Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new Size(290, 36);
            this.lblTieuDe.Text = "Danh mục quân trang";

            // lblDuongDan
            this.lblDuongDan.AutoSize = true;
            this.lblDuongDan.Font = new Font("Segoe UI", 9.5F);
            this.lblDuongDan.ForeColor = Color.FromArgb(95, 108, 99);
            this.lblDuongDan.Location = new Point(22, 50);
            this.lblDuongDan.Name = "lblDuongDan";
            this.lblDuongDan.Size = new Size(216, 17);
            this.lblDuongDan.Text = "Trang chủ  ›  Danh mục quân trang";

            // pnlDanhSach
            this.pnlDanhSach.BackColor = Color.White;
            this.pnlDanhSach.BorderStyle = BorderStyle.FixedSingle;
            this.pnlDanhSach.Controls.Add(this.lblTimKiem);
            this.pnlDanhSach.Controls.Add(this.txtTimKiem);
            this.pnlDanhSach.Controls.Add(this.btnTaiLai);
            this.pnlDanhSach.Controls.Add(this.dgvQuanTrang);
            this.pnlDanhSach.Controls.Add(this.pnlTrangQuanTrang);
            this.pnlDanhSach.Location = new Point(20, 78);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.Size = new Size(1080, 260);
            this.pnlDanhSach.TabIndex = 0;

            // lblTimKiem
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new Point(14, 15);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new Size(70, 19);
            this.lblTimKiem.Text = "Tìm kiếm:";

            // txtTimKiem
            this.txtTimKiem.Location = new Point(90, 11);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new Size(320, 25);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);

            // btnTaiLai
            this.btnTaiLai.BackColor = Color.White;
            this.btnTaiLai.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnTaiLai.FlatStyle = FlatStyle.Flat;
            this.btnTaiLai.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnTaiLai.Location = new Point(422, 10);
            this.btnTaiLai.Name = "btnTaiLai";
            this.btnTaiLai.Size = new Size(96, 28);
            this.btnTaiLai.TabIndex = 1;
            this.btnTaiLai.Text = "Tải lại";
            this.btnTaiLai.UseVisualStyleBackColor = false;
            this.btnTaiLai.Click += new System.EventHandler(this.btnTaiLai_Click);

            // dgvQuanTrang
            this.dgvQuanTrang.AllowUserToAddRows = false;
            this.dgvQuanTrang.AllowUserToDeleteRows = false;
            this.dgvQuanTrang.AllowUserToResizeRows = false;
            this.dgvQuanTrang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 246);
            this.dgvQuanTrang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuanTrang.BackgroundColor = Color.White;
            this.dgvQuanTrang.BorderStyle = BorderStyle.None;
            this.dgvQuanTrang.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            this.dgvQuanTrang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 232, 228);
            this.dgvQuanTrang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvQuanTrang.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 56, 47);
            this.dgvQuanTrang.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgvQuanTrang.ColumnHeadersHeight = 36;
            this.dgvQuanTrang.Columns.AddRange(new DataGridViewColumn[] {
                this.colMaQuanTrang,
                this.colTenQuanTrang,
                this.colChungLoai,
                this.colDonViTinh,
                this.colCacCo
            });
            this.dgvQuanTrang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(211, 228, 216);
            this.dgvQuanTrang.DefaultCellStyle.SelectionForeColor = Color.FromArgb(34, 47, 40);
            this.dgvQuanTrang.EnableHeadersVisualStyles = false;
            this.dgvQuanTrang.GridColor = Color.FromArgb(229, 233, 226);
            this.dgvQuanTrang.Location = new Point(14, 46);
            this.dgvQuanTrang.MultiSelect = false;
            this.dgvQuanTrang.Name = "dgvQuanTrang";
            this.dgvQuanTrang.ReadOnly = true;
            this.dgvQuanTrang.RowHeadersVisible = false;
            this.dgvQuanTrang.RowTemplate.Height = 30;
            this.dgvQuanTrang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuanTrang.Size = new Size(1050, 168);
            this.dgvQuanTrang.TabIndex = 2;
            this.dgvQuanTrang.SelectionChanged += new System.EventHandler(this.dgvQuanTrang_SelectionChanged);
            this.dgvQuanTrang.CurrentCellChanged += new System.EventHandler(this.dgvQuanTrang_SelectionChanged);

            this.colMaQuanTrang.FillWeight = 13F;
            this.colMaQuanTrang.HeaderText = "Mã QT";
            this.colMaQuanTrang.Name = "colMaQuanTrang";
            this.colMaQuanTrang.ReadOnly = true;

            this.colTenQuanTrang.FillWeight = 30F;
            this.colTenQuanTrang.HeaderText = "Tên quân trang";
            this.colTenQuanTrang.Name = "colTenQuanTrang";
            this.colTenQuanTrang.ReadOnly = true;

            this.colChungLoai.FillWeight = 20F;
            this.colChungLoai.HeaderText = "Chủng loại";
            this.colChungLoai.Name = "colChungLoai";
            this.colChungLoai.ReadOnly = true;

            this.colDonViTinh.FillWeight = 11F;
            this.colDonViTinh.HeaderText = "ĐVT";
            this.colDonViTinh.Name = "colDonViTinh";
            this.colDonViTinh.ReadOnly = true;

            this.colCacCo.FillWeight = 26F;
            this.colCacCo.HeaderText = "Các cỡ áp dụng";
            this.colCacCo.Name = "colCacCo";
            this.colCacCo.ReadOnly = true;

            // pnlTrangQuanTrang
            this.pnlTrangQuanTrang.Controls.Add(this.btnDau);
            this.pnlTrangQuanTrang.Controls.Add(this.btnTruoc);
            this.pnlTrangQuanTrang.Controls.Add(this.btnSau);
            this.pnlTrangQuanTrang.Controls.Add(this.btnCuoi);
            this.pnlTrangQuanTrang.Controls.Add(this.cboTrang);
            this.pnlTrangQuanTrang.Controls.Add(this.lblTrang);
            this.pnlTrangQuanTrang.Font = new Font("Segoe UI", 9F);
            this.pnlTrangQuanTrang.Location = new Point(14, 222);
            this.pnlTrangQuanTrang.Name = "pnlTrangQuanTrang";
            this.pnlTrangQuanTrang.Size = new Size(1050, 26);
            this.pnlTrangQuanTrang.TabIndex = 3;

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
            this.pnlThongTin.Controls.Add(this.lblMa);
            this.pnlThongTin.Controls.Add(this.txtMa);
            this.pnlThongTin.Controls.Add(this.lblTen);
            this.pnlThongTin.Controls.Add(this.txtTen);
            this.pnlThongTin.Controls.Add(this.lblChungLoai);
            this.pnlThongTin.Controls.Add(this.txtChungLoai);
            this.pnlThongTin.Controls.Add(this.lblDvt);
            this.pnlThongTin.Controls.Add(this.txtDvt);
            this.pnlThongTin.Controls.Add(this.lblQuyUoc);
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
            this.lblThongTinTieuDe.Size = new Size(168, 20);
            this.lblThongTinTieuDe.Text = "Thông tin quân trang";

            // lblMa
            this.lblMa.AutoSize = true;
            this.lblMa.Location = new Point(16, 54);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new Size(124, 19);
            this.lblMa.Text = "Mã quân trang (*):";

            // txtMa
            this.txtMa.Location = new Point(170, 50);
            this.txtMa.MaxLength = 10;
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new Size(346, 25);
            this.txtMa.TabIndex = 0;

            // lblTen
            this.lblTen.AutoSize = true;
            this.lblTen.Location = new Point(16, 96);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new Size(130, 19);
            this.lblTen.Text = "Tên quân trang (*):";

            // txtTen
            this.txtTen.Location = new Point(170, 92);
            this.txtTen.MaxLength = 150;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new Size(346, 25);
            this.txtTen.TabIndex = 1;

            // lblChungLoai
            this.lblChungLoai.AutoSize = true;
            this.lblChungLoai.Location = new Point(16, 138);
            this.lblChungLoai.Name = "lblChungLoai";
            this.lblChungLoai.Size = new Size(86, 19);
            this.lblChungLoai.Text = "Chủng loại:";

            // txtChungLoai
            this.txtChungLoai.Location = new Point(170, 134);
            this.txtChungLoai.MaxLength = 100;
            this.txtChungLoai.Name = "txtChungLoai";
            this.txtChungLoai.Size = new Size(346, 25);
            this.txtChungLoai.TabIndex = 2;

            // lblDvt
            this.lblDvt.AutoSize = true;
            this.lblDvt.Location = new Point(16, 180);
            this.lblDvt.Name = "lblDvt";
            this.lblDvt.Size = new Size(106, 19);
            this.lblDvt.Text = "Đơn vị tính (*):";

            // txtDvt
            this.txtDvt.Location = new Point(170, 176);
            this.txtDvt.MaxLength = 20;
            this.txtDvt.Name = "txtDvt";
            this.txtDvt.Size = new Size(346, 25);
            this.txtDvt.TabIndex = 3;

            // lblQuyUoc
            this.lblQuyUoc.BackColor = Color.FromArgb(247, 248, 244);
            this.lblQuyUoc.BorderStyle = BorderStyle.FixedSingle;
            this.lblQuyUoc.Font = new Font("Segoe UI", 9F);
            this.lblQuyUoc.ForeColor = Color.FromArgb(95, 108, 99);
            this.lblQuyUoc.Location = new Point(16, 222);
            this.lblQuyUoc.Name = "lblQuyUoc";
            this.lblQuyUoc.Padding = new Padding(10, 8, 10, 8);
            this.lblQuyUoc.Size = new Size(500, 94);
            this.lblQuyUoc.Text = "Quy ước kích cỡ:\r\n• Chọn KC00 nếu quân trang không phân cỡ (một kích cỡ duy nhất).\r\n• Không chọn đồng thời KC00 cùng các cỡ chi tiết khác.\r\n• Các trường có dấu (*) là bắt buộc nhập.";

            // pnlPhu
            this.pnlPhu.BackColor = Color.White;
            this.pnlPhu.BorderStyle = BorderStyle.FixedSingle;
            this.pnlPhu.Controls.Add(this.lblPhuTieuDe);
            this.pnlPhu.Controls.Add(this.lblGoiYCo);
            this.pnlPhu.Controls.Add(this.clbCo);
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
            this.lblPhuTieuDe.Size = new Size(148, 20);
            this.lblPhuTieuDe.Text = "Kích cỡ áp dụng (*)";

            // lblGoiYCo
            this.lblGoiYCo.AutoSize = true;
            this.lblGoiYCo.Font = new Font("Segoe UI", 9.5F);
            this.lblGoiYCo.ForeColor = Color.FromArgb(95, 108, 99);
            this.lblGoiYCo.Location = new Point(16, 40);
            this.lblGoiYCo.Name = "lblGoiYCo";
            this.lblGoiYCo.Size = new Size(320, 17);
            this.lblGoiYCo.Text = "Đánh dấu ít nhất một kích cỡ cho mặt hàng đang chọn:";

            // clbCo
            this.clbCo.BorderStyle = BorderStyle.FixedSingle;
            this.clbCo.CheckOnClick = true;
            this.clbCo.FormattingEnabled = true;
            this.clbCo.Location = new Point(16, 66);
            this.clbCo.Name = "clbCo";
            this.clbCo.Size = new Size(494, 248);
            this.clbCo.TabIndex = 0;

            // btnThem
            this.btnThem.BackColor = Color.FromArgb(44, 88, 65);
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnThem.ForeColor = Color.White;
            this.btnThem.Location = new Point(20, 697);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(106, 34);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // btnSua
            this.btnSua.BackColor = Color.White;
            this.btnSua.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnSua.FlatStyle = FlatStyle.Flat;
            this.btnSua.ForeColor = Color.FromArgb(35, 45, 38);
            this.btnSua.Location = new Point(138, 697);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(92, 34);
            this.btnSua.TabIndex = 4;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            // btnLuu
            this.btnLuu.BackColor = Color.FromArgb(44, 88, 65);
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = FlatStyle.Flat;
            this.btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLuu.ForeColor = Color.White;
            this.btnLuu.Location = new Point(242, 697);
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
            this.btnHuy.Location = new Point(346, 697);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(92, 34);
            this.btnHuy.TabIndex = 6;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            // btnXoa
            this.btnXoa.BackColor = Color.White;
            this.btnXoa.FlatAppearance.BorderColor = Color.FromArgb(196, 204, 196);
            this.btnXoa.FlatStyle = FlatStyle.Flat;
            this.btnXoa.ForeColor = Color.FromArgb(165, 42, 42);
            this.btnXoa.Location = new Point(450, 697);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(92, 34);
            this.btnXoa.TabIndex = 7;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // lblTrangThai
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Font = new Font("Segoe UI", 9.5F);
            this.lblTrangThai.ForeColor = Color.FromArgb(95, 108, 99);
            this.lblTrangThai.Location = new Point(20, 738);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new Size(0, 17);

            // frmQuanTrang
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(240, 241, 235);
            this.ClientSize = new Size(1120, 760);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblDuongDan);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlThongTin);
            this.Controls.Add(this.pnlPhu);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.lblTrangThai);
            this.Font = new Font("Segoe UI", 10F);
            this.Name = "frmQuanTrang";
            this.Text = "Danh mục quân trang";

            this.pnlDanhSach.ResumeLayout(false);
            this.pnlDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuanTrang)).EndInit();
            this.pnlTrangQuanTrang.ResumeLayout(false);
            this.pnlTrangQuanTrang.PerformLayout();
            this.pnlThongTin.ResumeLayout(false);
            this.pnlThongTin.PerformLayout();
            this.pnlPhu.ResumeLayout(false);
            this.pnlPhu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
