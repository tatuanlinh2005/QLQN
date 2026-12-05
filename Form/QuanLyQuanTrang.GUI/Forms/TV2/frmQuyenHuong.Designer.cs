using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyQuanTrang.GUI
{
    partial class frmQuyenHuong
    {
        private IContainer components = null;
        private Label lblTieuDe;
        private Label lblMoTa;
        private Panel pnlLoc;
        private Label lblDonVi;
        private ComboBox cboDonVi;
        private Label lblQuanNhan;
        private ComboBox cboQuanNhan;
        private Label lblNgay;
        private DateTimePicker dtpNgay;
        private Panel pnlDanhSach;
        private DataGridView dgvQuyenHuong;
        private DataGridViewTextBoxColumn colQuyenHuong1;
        private DataGridViewTextBoxColumn colQuyenHuong2;
        private DataGridViewTextBoxColumn colQuyenHuong3;
        private DataGridViewTextBoxColumn colQuyenHuong4;
        private DataGridViewTextBoxColumn colQuyenHuong5;
        private DataGridViewTextBoxColumn colQuyenHuong6;
        private Panel pnlTrangQuyenHuong;
        private Button btnDauQuyenHuong;
        private Button btnTruocQuyenHuong;
        private Button btnSauQuyenHuong;
        private Button btnCuoiQuyenHuong;
        private Label lblDongQuyenHuong;
        private ComboBox cboSoDongQuyenHuong;
        private Label lblTrangQuyenHuong;
        private Button btnXuat;
        private Label lblTrangThai;
        // Created by TV2 - 05/12/2026: Giải phóng tài nguyên giao diện.
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        // Created by TV2 - 05/12/2026: Khởi tạo các điều khiển.
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lblDonVi = new System.Windows.Forms.Label();
            this.cboDonVi = new System.Windows.Forms.ComboBox();
            this.lblQuanNhan = new System.Windows.Forms.Label();
            this.cboQuanNhan = new System.Windows.Forms.ComboBox();
            this.lblNgay = new System.Windows.Forms.Label();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            this.dgvQuyenHuong = new System.Windows.Forms.DataGridView();
            this.colQuyenHuong1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuyenHuong2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuyenHuong3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuyenHuong4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuyenHuong5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuyenHuong6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTrangQuyenHuong = new System.Windows.Forms.Panel();
            this.btnDauQuyenHuong = new System.Windows.Forms.Button();
            this.btnTruocQuyenHuong = new System.Windows.Forms.Button();
            this.btnSauQuyenHuong = new System.Windows.Forms.Button();
            this.btnCuoiQuyenHuong = new System.Windows.Forms.Button();
            this.lblDongQuyenHuong = new System.Windows.Forms.Label();
            this.cboSoDongQuyenHuong = new System.Windows.Forms.ComboBox();
            this.lblTrangQuyenHuong = new System.Windows.Forms.Label();
            this.btnXuat = new System.Windows.Forms.Button();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuyenHuong)).BeginInit();
            this.pnlTrangQuyenHuong.SuspendLayout();
            // lblTieuDe
            this.lblTieuDe.Location = new System.Drawing.Point(20, 9);
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 34);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quyền hưởng còn lại";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            // lblMoTa
            this.lblMoTa.Location = new System.Drawing.Point(20, 44);
            this.lblMoTa.Size = new System.Drawing.Size(1080, 25);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Trang chủ  ›  Quyền hưởng  |  Định mức trừ số đã nhận còn hạn sử dụng tại ngày chọn";
            this.lblMoTa.AutoSize = false;
            this.lblMoTa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // pnlLoc
            this.pnlLoc.Location = new System.Drawing.Point(20, 78);
            this.pnlLoc.Size = new System.Drawing.Size(1080, 70);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.TabIndex = 2;
            this.pnlLoc.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblDonVi
            this.lblDonVi.Location = new System.Drawing.Point(14, 8);
            this.lblDonVi.Size = new System.Drawing.Size(300, 22);
            this.lblDonVi.Name = "lblDonVi";
            this.lblDonVi.TabIndex = 0;
            this.lblDonVi.Text = "Đơn &vị";
            this.lblDonVi.AutoSize = false;
            this.lblDonVi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDonVi.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblDonVi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // cboDonVi
            this.cboDonVi.Location = new System.Drawing.Point(14, 32);
            this.cboDonVi.Size = new System.Drawing.Size(300, 27);
            this.cboDonVi.Name = "cboDonVi";
            this.cboDonVi.TabIndex = 1;
            this.cboDonVi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // lblQuanNhan
            this.lblQuanNhan.Location = new System.Drawing.Point(330, 8);
            this.lblQuanNhan.Size = new System.Drawing.Size(360, 22);
            this.lblQuanNhan.Name = "lblQuanNhan";
            this.lblQuanNhan.TabIndex = 2;
            this.lblQuanNhan.Text = "&Quân nhân";
            this.lblQuanNhan.AutoSize = false;
            this.lblQuanNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblQuanNhan.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblQuanNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // cboQuanNhan
            this.cboQuanNhan.Location = new System.Drawing.Point(330, 32);
            this.cboQuanNhan.Size = new System.Drawing.Size(420, 27);
            this.cboQuanNhan.Name = "cboQuanNhan";
            this.cboQuanNhan.TabIndex = 3;
            this.cboQuanNhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // lblNgay
            this.lblNgay.Location = new System.Drawing.Point(766, 8);
            this.lblNgay.Size = new System.Drawing.Size(120, 22);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.TabIndex = 4;
            this.lblNgay.Text = "&Tại ngày";
            this.lblNgay.AutoSize = false;
            this.lblNgay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNgay.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // dtpNgay
            this.dtpNgay.Location = new System.Drawing.Point(766, 32);
            this.dtpNgay.Size = new System.Drawing.Size(140, 27);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.TabIndex = 5;
            this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgay.CustomFormat = "dd/MM/yyyy";
            this.pnlLoc.Controls.Add(this.lblDonVi);
            this.pnlLoc.Controls.Add(this.cboDonVi);
            this.pnlLoc.Controls.Add(this.lblQuanNhan);
            this.pnlLoc.Controls.Add(this.cboQuanNhan);
            this.pnlLoc.Controls.Add(this.lblNgay);
            this.pnlLoc.Controls.Add(this.dtpNgay);
            // pnlDanhSach
            this.pnlDanhSach.Location = new System.Drawing.Point(20, 158);
            this.pnlDanhSach.Size = new System.Drawing.Size(1080, 330);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.TabIndex = 3;
            this.pnlDanhSach.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDanhSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // dgvQuyenHuong
            this.dgvQuyenHuong.Location = new System.Drawing.Point(14, 12);
            this.dgvQuyenHuong.Size = new System.Drawing.Size(1050, 240);
            this.dgvQuyenHuong.Name = "dgvQuyenHuong";
            this.dgvQuyenHuong.TabIndex = 0;
            this.dgvQuyenHuong.ReadOnly = true;
            this.dgvQuyenHuong.AllowUserToAddRows = false;
            this.dgvQuyenHuong.AllowUserToDeleteRows = false;
            this.dgvQuyenHuong.AllowUserToResizeRows = false;
            this.dgvQuyenHuong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuyenHuong.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvQuyenHuong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvQuyenHuong.RowHeadersVisible = false;
            this.dgvQuyenHuong.MultiSelect = false;
            this.dgvQuyenHuong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuyenHuong.EnableHeadersVisualStyles = false;
            this.dgvQuyenHuong.ColumnHeadersHeight = 36;
            this.dgvQuyenHuong.ColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvQuyenHuong.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvQuyenHuong.RowTemplate.Height = 30;
            this.dgvQuyenHuong.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(225, 232, 228);
            this.dgvQuyenHuong.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.dgvQuyenHuong.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(211, 228, 216);
            this.dgvQuyenHuong.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.dgvQuyenHuong.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 249, 246);
            this.dgvQuyenHuong.GridColor = System.Drawing.Color.FromArgb(229, 233, 226);
            this.colQuyenHuong1.Name = "colQuyenHuong1";
            this.colQuyenHuong1.HeaderText = "Mã QT";
            this.colQuyenHuong1.FillWeight = 70F;
            this.colQuyenHuong1.MinimumWidth = 44;
            this.colQuyenHuong1.ReadOnly = true;
            this.colQuyenHuong2.Name = "colQuyenHuong2";
            this.colQuyenHuong2.HeaderText = "Quân trang";
            this.colQuyenHuong2.FillWeight = 200F;
            this.colQuyenHuong2.MinimumWidth = 44;
            this.colQuyenHuong2.ReadOnly = true;
            this.colQuyenHuong3.Name = "colQuyenHuong3";
            this.colQuyenHuong3.HeaderText = "ĐVT";
            this.colQuyenHuong3.FillWeight = 60F;
            this.colQuyenHuong3.MinimumWidth = 44;
            this.colQuyenHuong3.ReadOnly = true;
            this.colQuyenHuong4.Name = "colQuyenHuong4";
            this.colQuyenHuong4.HeaderText = "Định mức";
            this.colQuyenHuong4.FillWeight = 90F;
            this.colQuyenHuong4.MinimumWidth = 44;
            this.colQuyenHuong4.ReadOnly = true;
            this.colQuyenHuong4.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colQuyenHuong5.Name = "colQuyenHuong5";
            this.colQuyenHuong5.HeaderText = "Đã nhận còn hiệu lực";
            this.colQuyenHuong5.FillWeight = 140F;
            this.colQuyenHuong5.MinimumWidth = 44;
            this.colQuyenHuong5.ReadOnly = true;
            this.colQuyenHuong5.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colQuyenHuong6.Name = "colQuyenHuong6";
            this.colQuyenHuong6.HeaderText = "Còn được cấp";
            this.colQuyenHuong6.FillWeight = 110F;
            this.colQuyenHuong6.MinimumWidth = 44;
            this.colQuyenHuong6.ReadOnly = true;
            this.colQuyenHuong6.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.dgvQuyenHuong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colQuyenHuong1, this.colQuyenHuong2, this.colQuyenHuong3, this.colQuyenHuong4, this.colQuyenHuong5, this.colQuyenHuong6 });
            // pnlTrangQuyenHuong
            this.pnlTrangQuyenHuong.Location = new System.Drawing.Point(14, 256);
            this.pnlTrangQuyenHuong.Size = new System.Drawing.Size(1050, 26);
            this.pnlTrangQuyenHuong.Name = "pnlTrangQuyenHuong";
            this.pnlTrangQuyenHuong.TabIndex = 1;
            this.pnlTrangQuyenHuong.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.pnlTrangQuyenHuong.Font = new System.Drawing.Font("Segoe UI", 9F);
            // btnDauQuyenHuong
            this.btnDauQuyenHuong.Location = new System.Drawing.Point(0, 1);
            this.btnDauQuyenHuong.Size = new System.Drawing.Size(30, 24);
            this.btnDauQuyenHuong.Name = "btnDauQuyenHuong";
            this.btnDauQuyenHuong.TabIndex = 0;
            this.btnDauQuyenHuong.Text = "|<";
            this.btnDauQuyenHuong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDauQuyenHuong.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnDauQuyenHuong.BackColor = System.Drawing.Color.White;
            this.btnDauQuyenHuong.UseVisualStyleBackColor = false;
            this.btnDauQuyenHuong.Enabled = false;
            this.btnDauQuyenHuong.AccessibleName = "Trang đầu";
            // btnTruocQuyenHuong
            this.btnTruocQuyenHuong.Location = new System.Drawing.Point(33, 1);
            this.btnTruocQuyenHuong.Size = new System.Drawing.Size(30, 24);
            this.btnTruocQuyenHuong.Name = "btnTruocQuyenHuong";
            this.btnTruocQuyenHuong.TabIndex = 1;
            this.btnTruocQuyenHuong.Text = "<";
            this.btnTruocQuyenHuong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTruocQuyenHuong.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnTruocQuyenHuong.BackColor = System.Drawing.Color.White;
            this.btnTruocQuyenHuong.UseVisualStyleBackColor = false;
            this.btnTruocQuyenHuong.Enabled = false;
            this.btnTruocQuyenHuong.AccessibleName = "Trang trước";
            // btnSauQuyenHuong
            this.btnSauQuyenHuong.Location = new System.Drawing.Point(66, 1);
            this.btnSauQuyenHuong.Size = new System.Drawing.Size(30, 24);
            this.btnSauQuyenHuong.Name = "btnSauQuyenHuong";
            this.btnSauQuyenHuong.TabIndex = 2;
            this.btnSauQuyenHuong.Text = ">";
            this.btnSauQuyenHuong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSauQuyenHuong.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnSauQuyenHuong.BackColor = System.Drawing.Color.White;
            this.btnSauQuyenHuong.UseVisualStyleBackColor = false;
            this.btnSauQuyenHuong.Enabled = false;
            this.btnSauQuyenHuong.AccessibleName = "Trang sau";
            // btnCuoiQuyenHuong
            this.btnCuoiQuyenHuong.Location = new System.Drawing.Point(99, 1);
            this.btnCuoiQuyenHuong.Size = new System.Drawing.Size(30, 24);
            this.btnCuoiQuyenHuong.Name = "btnCuoiQuyenHuong";
            this.btnCuoiQuyenHuong.TabIndex = 3;
            this.btnCuoiQuyenHuong.Text = ">|";
            this.btnCuoiQuyenHuong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCuoiQuyenHuong.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnCuoiQuyenHuong.BackColor = System.Drawing.Color.White;
            this.btnCuoiQuyenHuong.UseVisualStyleBackColor = false;
            this.btnCuoiQuyenHuong.Enabled = false;
            this.btnCuoiQuyenHuong.AccessibleName = "Trang cuối";
            // lblDongQuyenHuong
            this.lblDongQuyenHuong.Location = new System.Drawing.Point(137, 3);
            this.lblDongQuyenHuong.Size = new System.Drawing.Size(35, 22);
            this.lblDongQuyenHuong.Name = "lblDongQuyenHuong";
            this.lblDongQuyenHuong.TabIndex = 4;
            this.lblDongQuyenHuong.Text = "Dòng";
            // cboSoDongQuyenHuong
            this.cboSoDongQuyenHuong.Location = new System.Drawing.Point(174, 1);
            this.cboSoDongQuyenHuong.Size = new System.Drawing.Size(57, 24);
            this.cboSoDongQuyenHuong.Name = "cboSoDongQuyenHuong";
            this.cboSoDongQuyenHuong.TabIndex = 5;
            this.cboSoDongQuyenHuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoDongQuyenHuong.Items.AddRange(new object[] { "5", "10", "20", "50", "100" });
            this.cboSoDongQuyenHuong.AccessibleName = "Số dòng mỗi trang";
            // lblTrangQuyenHuong
            this.lblTrangQuyenHuong.Location = new System.Drawing.Point(237, 3);
            this.lblTrangQuyenHuong.Size = new System.Drawing.Size(813, 22);
            this.lblTrangQuyenHuong.Name = "lblTrangQuyenHuong";
            this.lblTrangQuyenHuong.TabIndex = 6;
            this.lblTrangQuyenHuong.Text = "0/0 | 0 dòng";
            this.lblTrangQuyenHuong.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.pnlTrangQuyenHuong.Controls.Add(this.btnDauQuyenHuong);
            this.pnlTrangQuyenHuong.Controls.Add(this.btnTruocQuyenHuong);
            this.pnlTrangQuyenHuong.Controls.Add(this.btnSauQuyenHuong);
            this.pnlTrangQuyenHuong.Controls.Add(this.btnCuoiQuyenHuong);
            this.pnlTrangQuyenHuong.Controls.Add(this.lblDongQuyenHuong);
            this.pnlTrangQuyenHuong.Controls.Add(this.cboSoDongQuyenHuong);
            this.pnlTrangQuyenHuong.Controls.Add(this.lblTrangQuyenHuong);
            this.pnlDanhSach.Controls.Add(this.dgvQuyenHuong);
            this.pnlDanhSach.Controls.Add(this.pnlTrangQuyenHuong);
            // btnXuat
            this.btnXuat.Location = new System.Drawing.Point(20, 500);
            this.btnXuat.Size = new System.Drawing.Size(130, 34);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.TabIndex = 4;
            this.btnXuat.Text = "Xuất CSV";
            this.btnXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuat.BackColor = System.Drawing.Color.White;
            this.btnXuat.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnXuat.UseVisualStyleBackColor = false;
            this.btnXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXuat.FlatAppearance.BorderSize = 1;
            this.btnXuat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(44, 88, 65);
            // lblTrangThai
            this.lblTrangThai.Location = new System.Drawing.Point(20, 548);
            this.lblTrangThai.Size = new System.Drawing.Size(1080, 24);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.TabIndex = 5;
            this.lblTrangThai.Text = "";
            this.lblTrangThai.AutoSize = false;
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.btnXuat);
            this.Controls.Add(this.lblTrangThai);
            this.cboDonVi.SelectedIndexChanged += new System.EventHandler(this.CboDonViSelectedIndexChangedEventHandler);
            this.cboQuanNhan.SelectedIndexChanged += new System.EventHandler(this.LocEventHandler);
            this.dtpNgay.ValueChanged += new System.EventHandler(this.LocEventHandler);
            this.btnXuat.Click += new System.EventHandler(this.BtnXuatClickEventHandler);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.ClientSize = new System.Drawing.Size(1120, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmQuyenHuong";
            this.Text = "Quyền hưởng";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlLoc.ResumeLayout(false);
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuyenHuong)).EndInit();
            this.pnlTrangQuyenHuong.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
