using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyQuanTrang.GUI
{
    partial class frmTonKho
    {
        private IContainer components = null;
        private Label lblTieuDe;
        private Label lblMoTa;
        private Panel pnlLoc;
        private Label lblLocKho;
        private ComboBox cboLocKho;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private CheckBox chkChiCoTon;
        private Panel pnlDanhSach;
        private DataGridView dgvTonKho;
        private DataGridViewTextBoxColumn colTonKho1;
        private DataGridViewTextBoxColumn colTonKho2;
        private DataGridViewTextBoxColumn colTonKho3;
        private DataGridViewTextBoxColumn colTonKho4;
        private DataGridViewTextBoxColumn colTonKho5;
        private DataGridViewTextBoxColumn colTonKho6;
        private DataGridViewTextBoxColumn colTonKho7;
        private DataGridViewTextBoxColumn colTonKho8;
        private Panel pnlTrangTonKho;
        private Button btnDauTonKho;
        private Button btnTruocTonKho;
        private Button btnSauTonKho;
        private Button btnCuoiTonKho;
        private Label lblDongTonKho;
        private ComboBox cboSoDongTonKho;
        private Label lblTrangTonKho;
        private Button btnXuat;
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
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lblLocKho = new System.Windows.Forms.Label();
            this.cboLocKho = new System.Windows.Forms.ComboBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.chkChiCoTon = new System.Windows.Forms.CheckBox();
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            this.dgvTonKho = new System.Windows.Forms.DataGridView();
            this.colTonKho1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTonKho2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTonKho3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTonKho4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTonKho5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTonKho6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTonKho7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTonKho8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTrangTonKho = new System.Windows.Forms.Panel();
            this.btnDauTonKho = new System.Windows.Forms.Button();
            this.btnTruocTonKho = new System.Windows.Forms.Button();
            this.btnSauTonKho = new System.Windows.Forms.Button();
            this.btnCuoiTonKho = new System.Windows.Forms.Button();
            this.lblDongTonKho = new System.Windows.Forms.Label();
            this.cboSoDongTonKho = new System.Windows.Forms.ComboBox();
            this.lblTrangTonKho = new System.Windows.Forms.Label();
            this.btnXuat = new System.Windows.Forms.Button();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).BeginInit();
            this.pnlTrangTonKho.SuspendLayout();
            // lblTieuDe
            this.lblTieuDe.Location = new System.Drawing.Point(20, 9);
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 34);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Tồn kho";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            // lblMoTa
            this.lblMoTa.Location = new System.Drawing.Point(20, 44);
            this.lblMoTa.Size = new System.Drawing.Size(1080, 25);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Trang chủ  ›  Tồn kho  |  Tồn theo kho, quân trang và cỡ (chỉ đọc)";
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
            // lblLocKho
            this.lblLocKho.Location = new System.Drawing.Point(14, 8);
            this.lblLocKho.Size = new System.Drawing.Size(200, 22);
            this.lblLocKho.Name = "lblLocKho";
            this.lblLocKho.TabIndex = 0;
            this.lblLocKho.Text = "Kho";
            this.lblLocKho.AutoSize = false;
            this.lblLocKho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLocKho.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblLocKho.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // cboLocKho
            this.cboLocKho.Location = new System.Drawing.Point(14, 32);
            this.cboLocKho.Size = new System.Drawing.Size(280, 27);
            this.cboLocKho.Name = "cboLocKho";
            this.cboLocKho.TabIndex = 1;
            this.cboLocKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // lblTimKiem
            this.lblTimKiem.Location = new System.Drawing.Point(310, 8);
            this.lblTimKiem.Size = new System.Drawing.Size(300, 22);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 2;
            this.lblTimKiem.Text = "Tìm quân trang";
            this.lblTimKiem.AutoSize = false;
            this.lblTimKiem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTimKiem.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // txtTimKiem
            this.txtTimKiem.Location = new System.Drawing.Point(310, 32);
            this.txtTimKiem.Size = new System.Drawing.Size(300, 27);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.TabIndex = 3;
            // chkChiCoTon
            this.chkChiCoTon.Location = new System.Drawing.Point(630, 34);
            this.chkChiCoTon.Size = new System.Drawing.Size(330, 24);
            this.chkChiCoTon.Name = "chkChiCoTon";
            this.chkChiCoTon.TabIndex = 4;
            this.chkChiCoTon.Text = "Chỉ dòng có tồn hoặc đang giữ chỗ";
            this.chkChiCoTon.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.pnlLoc.Controls.Add(this.lblLocKho);
            this.pnlLoc.Controls.Add(this.cboLocKho);
            this.pnlLoc.Controls.Add(this.lblTimKiem);
            this.pnlLoc.Controls.Add(this.txtTimKiem);
            this.pnlLoc.Controls.Add(this.chkChiCoTon);
            // pnlDanhSach
            this.pnlDanhSach.Location = new System.Drawing.Point(20, 158);
            this.pnlDanhSach.Size = new System.Drawing.Size(1080, 460);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.TabIndex = 3;
            this.pnlDanhSach.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDanhSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // dgvTonKho
            this.dgvTonKho.Location = new System.Drawing.Point(14, 12);
            this.dgvTonKho.Size = new System.Drawing.Size(1050, 370);
            this.dgvTonKho.Name = "dgvTonKho";
            this.dgvTonKho.TabIndex = 0;
            this.dgvTonKho.ReadOnly = true;
            this.dgvTonKho.AllowUserToAddRows = false;
            this.dgvTonKho.AllowUserToDeleteRows = false;
            this.dgvTonKho.AllowUserToResizeRows = false;
            this.dgvTonKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTonKho.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvTonKho.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTonKho.RowHeadersVisible = false;
            this.dgvTonKho.MultiSelect = false;
            this.dgvTonKho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTonKho.EnableHeadersVisualStyles = false;
            this.dgvTonKho.ColumnHeadersHeight = 36;
            this.dgvTonKho.ColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTonKho.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvTonKho.RowTemplate.Height = 30;
            this.dgvTonKho.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(225, 232, 228);
            this.dgvTonKho.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.dgvTonKho.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(211, 228, 216);
            this.dgvTonKho.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.dgvTonKho.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 249, 246);
            this.dgvTonKho.GridColor = System.Drawing.Color.FromArgb(229, 233, 226);
            this.colTonKho1.Name = "colTonKho1";
            this.colTonKho1.HeaderText = "Kho";
            this.colTonKho1.FillWeight = 60F;
            this.colTonKho1.MinimumWidth = 44;
            this.colTonKho1.ReadOnly = true;
            this.colTonKho2.Name = "colTonKho2";
            this.colTonKho2.HeaderText = "Mã QT";
            this.colTonKho2.FillWeight = 60F;
            this.colTonKho2.MinimumWidth = 44;
            this.colTonKho2.ReadOnly = true;
            this.colTonKho3.Name = "colTonKho3";
            this.colTonKho3.HeaderText = "Quân trang";
            this.colTonKho3.FillWeight = 180F;
            this.colTonKho3.MinimumWidth = 44;
            this.colTonKho3.ReadOnly = true;
            this.colTonKho4.Name = "colTonKho4";
            this.colTonKho4.HeaderText = "Cỡ";
            this.colTonKho4.FillWeight = 80F;
            this.colTonKho4.MinimumWidth = 44;
            this.colTonKho4.ReadOnly = true;
            this.colTonKho5.Name = "colTonKho5";
            this.colTonKho5.HeaderText = "Tồn";
            this.colTonKho5.FillWeight = 70F;
            this.colTonKho5.MinimumWidth = 44;
            this.colTonKho5.ReadOnly = true;
            this.colTonKho5.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTonKho6.Name = "colTonKho6";
            this.colTonKho6.HeaderText = "Đã giữ chỗ";
            this.colTonKho6.FillWeight = 90F;
            this.colTonKho6.MinimumWidth = 44;
            this.colTonKho6.ReadOnly = true;
            this.colTonKho6.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTonKho7.Name = "colTonKho7";
            this.colTonKho7.HeaderText = "Tồn khả dụng";
            this.colTonKho7.FillWeight = 100F;
            this.colTonKho7.MinimumWidth = 44;
            this.colTonKho7.ReadOnly = true;
            this.colTonKho7.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colTonKho8.Name = "colTonKho8";
            this.colTonKho8.HeaderText = "Ghi chú";
            this.colTonKho8.FillWeight = 200F;
            this.colTonKho8.MinimumWidth = 44;
            this.colTonKho8.ReadOnly = true;
            this.dgvTonKho.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colTonKho1, this.colTonKho2, this.colTonKho3, this.colTonKho4, this.colTonKho5, this.colTonKho6, this.colTonKho7, this.colTonKho8 });
            // pnlTrangTonKho
            this.pnlTrangTonKho.Location = new System.Drawing.Point(14, 386);
            this.pnlTrangTonKho.Size = new System.Drawing.Size(1050, 26);
            this.pnlTrangTonKho.Name = "pnlTrangTonKho";
            this.pnlTrangTonKho.TabIndex = 1;
            this.pnlTrangTonKho.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.pnlTrangTonKho.Font = new System.Drawing.Font("Segoe UI", 9F);
            // btnDauTonKho
            this.btnDauTonKho.Location = new System.Drawing.Point(0, 1);
            this.btnDauTonKho.Size = new System.Drawing.Size(30, 24);
            this.btnDauTonKho.Name = "btnDauTonKho";
            this.btnDauTonKho.TabIndex = 0;
            this.btnDauTonKho.Text = "|<";
            this.btnDauTonKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDauTonKho.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnDauTonKho.BackColor = System.Drawing.Color.White;
            this.btnDauTonKho.UseVisualStyleBackColor = false;
            this.btnDauTonKho.Enabled = false;
            this.btnDauTonKho.AccessibleName = "Trang đầu";
            // btnTruocTonKho
            this.btnTruocTonKho.Location = new System.Drawing.Point(33, 1);
            this.btnTruocTonKho.Size = new System.Drawing.Size(30, 24);
            this.btnTruocTonKho.Name = "btnTruocTonKho";
            this.btnTruocTonKho.TabIndex = 1;
            this.btnTruocTonKho.Text = "<";
            this.btnTruocTonKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTruocTonKho.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnTruocTonKho.BackColor = System.Drawing.Color.White;
            this.btnTruocTonKho.UseVisualStyleBackColor = false;
            this.btnTruocTonKho.Enabled = false;
            this.btnTruocTonKho.AccessibleName = "Trang trước";
            // btnSauTonKho
            this.btnSauTonKho.Location = new System.Drawing.Point(66, 1);
            this.btnSauTonKho.Size = new System.Drawing.Size(30, 24);
            this.btnSauTonKho.Name = "btnSauTonKho";
            this.btnSauTonKho.TabIndex = 2;
            this.btnSauTonKho.Text = ">";
            this.btnSauTonKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSauTonKho.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnSauTonKho.BackColor = System.Drawing.Color.White;
            this.btnSauTonKho.UseVisualStyleBackColor = false;
            this.btnSauTonKho.Enabled = false;
            this.btnSauTonKho.AccessibleName = "Trang sau";
            // btnCuoiTonKho
            this.btnCuoiTonKho.Location = new System.Drawing.Point(99, 1);
            this.btnCuoiTonKho.Size = new System.Drawing.Size(30, 24);
            this.btnCuoiTonKho.Name = "btnCuoiTonKho";
            this.btnCuoiTonKho.TabIndex = 3;
            this.btnCuoiTonKho.Text = ">|";
            this.btnCuoiTonKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCuoiTonKho.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnCuoiTonKho.BackColor = System.Drawing.Color.White;
            this.btnCuoiTonKho.UseVisualStyleBackColor = false;
            this.btnCuoiTonKho.Enabled = false;
            this.btnCuoiTonKho.AccessibleName = "Trang cuối";
            // lblDongTonKho
            this.lblDongTonKho.Location = new System.Drawing.Point(137, 3);
            this.lblDongTonKho.Size = new System.Drawing.Size(35, 22);
            this.lblDongTonKho.Name = "lblDongTonKho";
            this.lblDongTonKho.TabIndex = 4;
            this.lblDongTonKho.Text = "Dòng";
            // cboSoDongTonKho
            this.cboSoDongTonKho.Location = new System.Drawing.Point(174, 1);
            this.cboSoDongTonKho.Size = new System.Drawing.Size(57, 24);
            this.cboSoDongTonKho.Name = "cboSoDongTonKho";
            this.cboSoDongTonKho.TabIndex = 5;
            this.cboSoDongTonKho.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoDongTonKho.Items.AddRange(new object[] { "5", "10", "20", "50", "100" });
            this.cboSoDongTonKho.AccessibleName = "Số dòng mỗi trang";
            // lblTrangTonKho
            this.lblTrangTonKho.Location = new System.Drawing.Point(237, 3);
            this.lblTrangTonKho.Size = new System.Drawing.Size(813, 22);
            this.lblTrangTonKho.Name = "lblTrangTonKho";
            this.lblTrangTonKho.TabIndex = 6;
            this.lblTrangTonKho.Text = "0/0 | 0 dòng";
            this.lblTrangTonKho.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.pnlTrangTonKho.Controls.Add(this.btnDauTonKho);
            this.pnlTrangTonKho.Controls.Add(this.btnTruocTonKho);
            this.pnlTrangTonKho.Controls.Add(this.btnSauTonKho);
            this.pnlTrangTonKho.Controls.Add(this.btnCuoiTonKho);
            this.pnlTrangTonKho.Controls.Add(this.lblDongTonKho);
            this.pnlTrangTonKho.Controls.Add(this.cboSoDongTonKho);
            this.pnlTrangTonKho.Controls.Add(this.lblTrangTonKho);
            this.pnlDanhSach.Controls.Add(this.dgvTonKho);
            this.pnlDanhSach.Controls.Add(this.pnlTrangTonKho);
            // btnXuat
            this.btnXuat.Location = new System.Drawing.Point(20, 630);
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
            this.lblTrangThai.Location = new System.Drawing.Point(20, 678);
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
            this.cboLocKho.SelectedIndexChanged += new System.EventHandler(this.LocEventHandler);
            this.txtTimKiem.TextChanged += new System.EventHandler(this.LocEventHandler);
            this.chkChiCoTon.CheckedChanged += new System.EventHandler(this.LocEventHandler);
            this.btnXuat.Click += new System.EventHandler(this.BtnXuatClickEventHandler);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.ClientSize = new System.Drawing.Size(1120, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmTonKho";
            this.Text = "Tồn kho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlLoc.ResumeLayout(false);
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();
            this.pnlTrangTonKho.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
