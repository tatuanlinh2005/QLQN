using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyQuanTrang.GUI
{
    partial class frmQuanTrang
    {
        private IContainer components = null;
        private Label lblTieuDe;
        private Label lblMoTa;
        private Panel pnlDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private DataGridView dgvQuanTrang;
        private DataGridViewTextBoxColumn colQuanTrang1;
        private DataGridViewTextBoxColumn colQuanTrang2;
        private DataGridViewTextBoxColumn colQuanTrang3;
        private DataGridViewTextBoxColumn colQuanTrang4;
        private Panel pnlTrangQuanTrang;
        private Button btnDauQuanTrang;
        private Button btnTruocQuanTrang;
        private Button btnSauQuanTrang;
        private Button btnCuoiQuanTrang;
        private Label lblDongQuanTrang;
        private ComboBox cboSoDongQuanTrang;
        private Label lblTrangQuanTrang;
        private Panel pnlThongTin;
        private Label lblChiTiet;
        private Label lblMa;
        private TextBox txtMa;
        private Label lblTen;
        private TextBox txtTen;
        private Label lblDvt;
        private TextBox txtDvt;
        private Label lblCo;
        private CheckedListBox clbCo;
        private Button btnMoi;
        private Button btnLuu;
        private Button btnXoa;
        private Label lblTrangThai;
        // Created by TV3 - 05/12/2026: Giải phóng tài nguyên giao diện.
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        // Created by TV3 - 05/12/2026: Khởi tạo các điều khiển.
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.dgvQuanTrang = new System.Windows.Forms.DataGridView();
            this.colQuanTrang1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuanTrang2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuanTrang3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuanTrang4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTrangQuanTrang = new System.Windows.Forms.Panel();
            this.btnDauQuanTrang = new System.Windows.Forms.Button();
            this.btnTruocQuanTrang = new System.Windows.Forms.Button();
            this.btnSauQuanTrang = new System.Windows.Forms.Button();
            this.btnCuoiQuanTrang = new System.Windows.Forms.Button();
            this.lblDongQuanTrang = new System.Windows.Forms.Label();
            this.cboSoDongQuanTrang = new System.Windows.Forms.ComboBox();
            this.lblTrangQuanTrang = new System.Windows.Forms.Label();
            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.lblChiTiet = new System.Windows.Forms.Label();
            this.lblMa = new System.Windows.Forms.Label();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.lblDvt = new System.Windows.Forms.Label();
            this.txtDvt = new System.Windows.Forms.TextBox();
            this.lblCo = new System.Windows.Forms.Label();
            this.clbCo = new System.Windows.Forms.CheckedListBox();
            this.btnMoi = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuanTrang)).BeginInit();
            this.pnlTrangQuanTrang.SuspendLayout();
            this.pnlThongTin.SuspendLayout();
            // lblTieuDe
            this.lblTieuDe.Location = new System.Drawing.Point(20, 9);
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 34);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Danh mục quân trang";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            // lblMoTa
            this.lblMoTa.Location = new System.Drawing.Point(20, 44);
            this.lblMoTa.Size = new System.Drawing.Size(1080, 25);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Trang chủ  ›  Quân trang  |  Quản trị: thêm, sửa, xóa quân trang và các cỡ";
            this.lblMoTa.AutoSize = false;
            this.lblMoTa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // pnlDanhSach
            this.pnlDanhSach.Location = new System.Drawing.Point(20, 78);
            this.pnlDanhSach.Size = new System.Drawing.Size(640, 620);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.TabIndex = 2;
            this.pnlDanhSach.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDanhSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblTimKiem
            this.lblTimKiem.Location = new System.Drawing.Point(14, 8);
            this.lblTimKiem.Size = new System.Drawing.Size(300, 22);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm mã / tên quân trang";
            this.lblTimKiem.AutoSize = false;
            this.lblTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // txtTimKiem
            this.txtTimKiem.Location = new System.Drawing.Point(14, 32);
            this.txtTimKiem.Size = new System.Drawing.Size(305, 27);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.TabIndex = 1;
            // dgvQuanTrang
            this.dgvQuanTrang.Location = new System.Drawing.Point(14, 66);
            this.dgvQuanTrang.Size = new System.Drawing.Size(610, 500);
            this.dgvQuanTrang.Name = "dgvQuanTrang";
            this.dgvQuanTrang.TabIndex = 2;
            this.dgvQuanTrang.ReadOnly = true;
            this.dgvQuanTrang.AllowUserToAddRows = false;
            this.dgvQuanTrang.AllowUserToDeleteRows = false;
            this.dgvQuanTrang.AllowUserToResizeRows = false;
            this.dgvQuanTrang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuanTrang.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvQuanTrang.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvQuanTrang.RowHeadersVisible = false;
            this.dgvQuanTrang.MultiSelect = false;
            this.dgvQuanTrang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuanTrang.EnableHeadersVisualStyles = false;
            this.dgvQuanTrang.ColumnHeadersHeight = 36;
            this.dgvQuanTrang.ColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvQuanTrang.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvQuanTrang.RowTemplate.Height = 30;
            this.dgvQuanTrang.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(225, 232, 228);
            this.dgvQuanTrang.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.dgvQuanTrang.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(211, 228, 216);
            this.dgvQuanTrang.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.dgvQuanTrang.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 249, 246);
            this.dgvQuanTrang.GridColor = System.Drawing.Color.FromArgb(229, 233, 226);
            this.colQuanTrang1.Name = "colQuanTrang1";
            this.colQuanTrang1.HeaderText = "Mã QT";
            this.colQuanTrang1.FillWeight = 70F;
            this.colQuanTrang1.MinimumWidth = 44;
            this.colQuanTrang1.ReadOnly = true;
            this.colQuanTrang2.Name = "colQuanTrang2";
            this.colQuanTrang2.HeaderText = "Tên quân trang";
            this.colQuanTrang2.FillWeight = 170F;
            this.colQuanTrang2.MinimumWidth = 44;
            this.colQuanTrang2.ReadOnly = true;
            this.colQuanTrang3.Name = "colQuanTrang3";
            this.colQuanTrang3.HeaderText = "ĐVT";
            this.colQuanTrang3.FillWeight = 60F;
            this.colQuanTrang3.MinimumWidth = 44;
            this.colQuanTrang3.ReadOnly = true;
            this.colQuanTrang4.Name = "colQuanTrang4";
            this.colQuanTrang4.HeaderText = "Các cỡ";
            this.colQuanTrang4.FillWeight = 250F;
            this.colQuanTrang4.MinimumWidth = 44;
            this.colQuanTrang4.ReadOnly = true;
            this.dgvQuanTrang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colQuanTrang1, this.colQuanTrang2, this.colQuanTrang3, this.colQuanTrang4 });
            // pnlTrangQuanTrang
            this.pnlTrangQuanTrang.Location = new System.Drawing.Point(14, 570);
            this.pnlTrangQuanTrang.Size = new System.Drawing.Size(610, 26);
            this.pnlTrangQuanTrang.Name = "pnlTrangQuanTrang";
            this.pnlTrangQuanTrang.TabIndex = 3;
            this.pnlTrangQuanTrang.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.pnlTrangQuanTrang.Font = new System.Drawing.Font("Segoe UI", 9F);
            // btnDauQuanTrang
            this.btnDauQuanTrang.Location = new System.Drawing.Point(0, 1);
            this.btnDauQuanTrang.Size = new System.Drawing.Size(30, 24);
            this.btnDauQuanTrang.Name = "btnDauQuanTrang";
            this.btnDauQuanTrang.TabIndex = 0;
            this.btnDauQuanTrang.Text = "|<";
            this.btnDauQuanTrang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDauQuanTrang.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnDauQuanTrang.BackColor = System.Drawing.Color.White;
            this.btnDauQuanTrang.UseVisualStyleBackColor = false;
            this.btnDauQuanTrang.Enabled = false;
            this.btnDauQuanTrang.AccessibleName = "Trang đầu";
            // btnTruocQuanTrang
            this.btnTruocQuanTrang.Location = new System.Drawing.Point(33, 1);
            this.btnTruocQuanTrang.Size = new System.Drawing.Size(30, 24);
            this.btnTruocQuanTrang.Name = "btnTruocQuanTrang";
            this.btnTruocQuanTrang.TabIndex = 1;
            this.btnTruocQuanTrang.Text = "<";
            this.btnTruocQuanTrang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTruocQuanTrang.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnTruocQuanTrang.BackColor = System.Drawing.Color.White;
            this.btnTruocQuanTrang.UseVisualStyleBackColor = false;
            this.btnTruocQuanTrang.Enabled = false;
            this.btnTruocQuanTrang.AccessibleName = "Trang trước";
            // btnSauQuanTrang
            this.btnSauQuanTrang.Location = new System.Drawing.Point(66, 1);
            this.btnSauQuanTrang.Size = new System.Drawing.Size(30, 24);
            this.btnSauQuanTrang.Name = "btnSauQuanTrang";
            this.btnSauQuanTrang.TabIndex = 2;
            this.btnSauQuanTrang.Text = ">";
            this.btnSauQuanTrang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSauQuanTrang.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnSauQuanTrang.BackColor = System.Drawing.Color.White;
            this.btnSauQuanTrang.UseVisualStyleBackColor = false;
            this.btnSauQuanTrang.Enabled = false;
            this.btnSauQuanTrang.AccessibleName = "Trang sau";
            // btnCuoiQuanTrang
            this.btnCuoiQuanTrang.Location = new System.Drawing.Point(99, 1);
            this.btnCuoiQuanTrang.Size = new System.Drawing.Size(30, 24);
            this.btnCuoiQuanTrang.Name = "btnCuoiQuanTrang";
            this.btnCuoiQuanTrang.TabIndex = 3;
            this.btnCuoiQuanTrang.Text = ">|";
            this.btnCuoiQuanTrang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCuoiQuanTrang.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnCuoiQuanTrang.BackColor = System.Drawing.Color.White;
            this.btnCuoiQuanTrang.UseVisualStyleBackColor = false;
            this.btnCuoiQuanTrang.Enabled = false;
            this.btnCuoiQuanTrang.AccessibleName = "Trang cuối";
            // lblDongQuanTrang
            this.lblDongQuanTrang.Location = new System.Drawing.Point(137, 3);
            this.lblDongQuanTrang.Size = new System.Drawing.Size(35, 22);
            this.lblDongQuanTrang.Name = "lblDongQuanTrang";
            this.lblDongQuanTrang.TabIndex = 4;
            this.lblDongQuanTrang.Text = "Dòng";
            // cboSoDongQuanTrang
            this.cboSoDongQuanTrang.Location = new System.Drawing.Point(174, 1);
            this.cboSoDongQuanTrang.Size = new System.Drawing.Size(57, 24);
            this.cboSoDongQuanTrang.Name = "cboSoDongQuanTrang";
            this.cboSoDongQuanTrang.TabIndex = 5;
            this.cboSoDongQuanTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoDongQuanTrang.Items.AddRange(new object[] { "5", "10", "20", "50", "100" });
            this.cboSoDongQuanTrang.AccessibleName = "Số dòng mỗi trang";
            // lblTrangQuanTrang
            this.lblTrangQuanTrang.Location = new System.Drawing.Point(237, 3);
            this.lblTrangQuanTrang.Size = new System.Drawing.Size(373, 22);
            this.lblTrangQuanTrang.Name = "lblTrangQuanTrang";
            this.lblTrangQuanTrang.TabIndex = 6;
            this.lblTrangQuanTrang.Text = "0/0 | 0 dòng";
            this.lblTrangQuanTrang.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.pnlTrangQuanTrang.Controls.Add(this.btnDauQuanTrang);
            this.pnlTrangQuanTrang.Controls.Add(this.btnTruocQuanTrang);
            this.pnlTrangQuanTrang.Controls.Add(this.btnSauQuanTrang);
            this.pnlTrangQuanTrang.Controls.Add(this.btnCuoiQuanTrang);
            this.pnlTrangQuanTrang.Controls.Add(this.lblDongQuanTrang);
            this.pnlTrangQuanTrang.Controls.Add(this.cboSoDongQuanTrang);
            this.pnlTrangQuanTrang.Controls.Add(this.lblTrangQuanTrang);
            this.pnlDanhSach.Controls.Add(this.lblTimKiem);
            this.pnlDanhSach.Controls.Add(this.txtTimKiem);
            this.pnlDanhSach.Controls.Add(this.dgvQuanTrang);
            this.pnlDanhSach.Controls.Add(this.pnlTrangQuanTrang);
            // pnlThongTin
            this.pnlThongTin.Location = new System.Drawing.Point(676, 78);
            this.pnlThongTin.Size = new System.Drawing.Size(424, 620);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.TabIndex = 3;
            this.pnlThongTin.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlThongTin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblChiTiet
            this.lblChiTiet.Location = new System.Drawing.Point(14, 8);
            this.lblChiTiet.Size = new System.Drawing.Size(380, 28);
            this.lblChiTiet.Name = "lblChiTiet";
            this.lblChiTiet.TabIndex = 0;
            this.lblChiTiet.Text = "Thông tin quân trang";
            this.lblChiTiet.AutoSize = false;
            this.lblChiTiet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChiTiet.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.lblChiTiet.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            // lblMa
            this.lblMa.Location = new System.Drawing.Point(14, 44);
            this.lblMa.Size = new System.Drawing.Size(120, 22);
            this.lblMa.Name = "lblMa";
            this.lblMa.TabIndex = 1;
            this.lblMa.Text = "&Mã (*)";
            this.lblMa.AutoSize = false;
            this.lblMa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMa.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblMa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // txtMa
            this.txtMa.Location = new System.Drawing.Point(14, 68);
            this.txtMa.Size = new System.Drawing.Size(120, 27);
            this.txtMa.Name = "txtMa";
            this.txtMa.TabIndex = 2;
            this.txtMa.MaxLength = 10;
            // lblTen
            this.lblTen.Location = new System.Drawing.Point(148, 44);
            this.lblTen.Size = new System.Drawing.Size(262, 22);
            this.lblTen.Name = "lblTen";
            this.lblTen.TabIndex = 3;
            this.lblTen.Text = "&Tên (*)";
            this.lblTen.AutoSize = false;
            this.lblTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblTen.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // txtTen
            this.txtTen.Location = new System.Drawing.Point(148, 68);
            this.txtTen.Size = new System.Drawing.Size(262, 27);
            this.txtTen.Name = "txtTen";
            this.txtTen.TabIndex = 4;
            this.txtTen.MaxLength = 100;
            // lblDvt
            this.lblDvt.Location = new System.Drawing.Point(14, 108);
            this.lblDvt.Size = new System.Drawing.Size(200, 22);
            this.lblDvt.Name = "lblDvt";
            this.lblDvt.TabIndex = 5;
            this.lblDvt.Text = "&Đơn vị tính (*)";
            this.lblDvt.AutoSize = false;
            this.lblDvt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDvt.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblDvt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // txtDvt
            this.txtDvt.Location = new System.Drawing.Point(14, 132);
            this.txtDvt.Size = new System.Drawing.Size(200, 27);
            this.txtDvt.Name = "txtDvt";
            this.txtDvt.TabIndex = 6;
            this.txtDvt.MaxLength = 20;
            // lblCo
            this.lblCo.Location = new System.Drawing.Point(14, 172);
            this.lblCo.Size = new System.Drawing.Size(300, 22);
            this.lblCo.Name = "lblCo";
            this.lblCo.TabIndex = 7;
            this.lblCo.Text = "Các cỡ áp dụng (*)";
            this.lblCo.AutoSize = false;
            this.lblCo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCo.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblCo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // clbCo
            this.clbCo.Location = new System.Drawing.Point(14, 196);
            this.clbCo.Size = new System.Drawing.Size(396, 330);
            this.clbCo.Name = "clbCo";
            this.clbCo.TabIndex = 8;
            this.clbCo.CheckOnClick = true;
            this.clbCo.IntegralHeight = false;
            this.clbCo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // btnMoi
            this.btnMoi.Location = new System.Drawing.Point(14, 540);
            this.btnMoi.Size = new System.Drawing.Size(120, 34);
            this.btnMoi.Name = "btnMoi";
            this.btnMoi.TabIndex = 9;
            this.btnMoi.Text = "Thêm mới";
            this.btnMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoi.BackColor = System.Drawing.Color.White;
            this.btnMoi.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnMoi.UseVisualStyleBackColor = false;
            this.btnMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoi.FlatAppearance.BorderSize = 1;
            this.btnMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(44, 88, 65);
            // btnLuu
            this.btnLuu.Location = new System.Drawing.Point(146, 540);
            this.btnLuu.Size = new System.Drawing.Size(120, 34);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.TabIndex = 10;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            // btnXoa
            this.btnXoa.Location = new System.Drawing.Point(278, 540);
            this.btnXoa.Size = new System.Drawing.Size(120, 34);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.TabIndex = 11;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.pnlThongTin.Controls.Add(this.lblChiTiet);
            this.pnlThongTin.Controls.Add(this.lblMa);
            this.pnlThongTin.Controls.Add(this.txtMa);
            this.pnlThongTin.Controls.Add(this.lblTen);
            this.pnlThongTin.Controls.Add(this.txtTen);
            this.pnlThongTin.Controls.Add(this.lblDvt);
            this.pnlThongTin.Controls.Add(this.txtDvt);
            this.pnlThongTin.Controls.Add(this.lblCo);
            this.pnlThongTin.Controls.Add(this.clbCo);
            this.pnlThongTin.Controls.Add(this.btnMoi);
            this.pnlThongTin.Controls.Add(this.btnLuu);
            this.pnlThongTin.Controls.Add(this.btnXoa);
            // lblTrangThai
            this.lblTrangThai.Location = new System.Drawing.Point(20, 708);
            this.lblTrangThai.Size = new System.Drawing.Size(1080, 24);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.TabIndex = 4;
            this.lblTrangThai.Text = "";
            this.lblTrangThai.AutoSize = false;
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlThongTin);
            this.Controls.Add(this.lblTrangThai);
            this.txtTimKiem.TextChanged += new System.EventHandler(this.LocEventHandler);
            this.dgvQuanTrang.SelectionChanged += new System.EventHandler(this.DgvQuanTrangSelectionChangedEventHandler);
            this.btnMoi.Click += new System.EventHandler(this.BtnMoiClickEventHandler);
            this.btnLuu.Click += new System.EventHandler(this.BtnLuuClickEventHandler);
            this.btnXoa.Click += new System.EventHandler(this.BtnXoaClickEventHandler);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.ClientSize = new System.Drawing.Size(1120, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmQuanTrang";
            this.Text = "Quân trang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuanTrang)).EndInit();
            this.pnlTrangQuanTrang.ResumeLayout(false);
            this.pnlThongTin.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
