using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyQuanTrang.GUI
{
    partial class frmThongSoKichCo
    {
        private IContainer components = null;
        private Label lblTieuDe;
        private Label lblMoTa;
        private Panel pnlChon;
        private Label lblQuanNhan;
        private ComboBox cboQuanNhan;
        private Panel pnlDanhSach;
        private DataGridView dgvThongSo;
        private DataGridViewTextBoxColumn colThongSo1;
        private DataGridViewTextBoxColumn colThongSo2;
        private DataGridViewTextBoxColumn colThongSo3;
        private DataGridViewTextBoxColumn colThongSo4;
        private DataGridViewTextBoxColumn colThongSo5;
        private Panel pnlTrangThongSo;
        private Button btnDauThongSo;
        private Button btnTruocThongSo;
        private Button btnSauThongSo;
        private Button btnCuoiThongSo;
        private Label lblDongThongSo;
        private ComboBox cboSoDongThongSo;
        private Label lblTrangThongSo;
        private Panel pnlSua;
        private Label lblQuanTrang;
        private TextBox txtQuanTrang;
        private Label lblKichCo;
        private ComboBox cboKichCo;
        private Button btnLuu;
        private Label lblGhiChu;
        private Label lblTrangThai;
        // Created by TV1 - 05/12/2026: Giải phóng tài nguyên giao diện.
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        // Created by TV1 - 05/12/2026: Khởi tạo các điều khiển.
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.pnlChon = new System.Windows.Forms.Panel();
            this.lblQuanNhan = new System.Windows.Forms.Label();
            this.cboQuanNhan = new System.Windows.Forms.ComboBox();
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            this.dgvThongSo = new System.Windows.Forms.DataGridView();
            this.colThongSo1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThongSo2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThongSo3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThongSo4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThongSo5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTrangThongSo = new System.Windows.Forms.Panel();
            this.btnDauThongSo = new System.Windows.Forms.Button();
            this.btnTruocThongSo = new System.Windows.Forms.Button();
            this.btnSauThongSo = new System.Windows.Forms.Button();
            this.btnCuoiThongSo = new System.Windows.Forms.Button();
            this.lblDongThongSo = new System.Windows.Forms.Label();
            this.cboSoDongThongSo = new System.Windows.Forms.ComboBox();
            this.lblTrangThongSo = new System.Windows.Forms.Label();
            this.pnlSua = new System.Windows.Forms.Panel();
            this.lblQuanTrang = new System.Windows.Forms.Label();
            this.txtQuanTrang = new System.Windows.Forms.TextBox();
            this.lblKichCo = new System.Windows.Forms.Label();
            this.cboKichCo = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.pnlChon.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongSo)).BeginInit();
            this.pnlTrangThongSo.SuspendLayout();
            this.pnlSua.SuspendLayout();
            // lblTieuDe
            this.lblTieuDe.Location = new System.Drawing.Point(20, 9);
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 34);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thông số kích cỡ";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            // lblMoTa
            this.lblMoTa.Location = new System.Drawing.Point(20, 44);
            this.lblMoTa.Size = new System.Drawing.Size(1080, 25);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Trang chủ  ›  Thông số kích cỡ  |  Khai kích cỡ từng quân trang cho từng quân nhân";
            this.lblMoTa.AutoSize = false;
            this.lblMoTa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // pnlChon
            this.pnlChon.Location = new System.Drawing.Point(20, 78);
            this.pnlChon.Size = new System.Drawing.Size(1080, 70);
            this.pnlChon.Name = "pnlChon";
            this.pnlChon.TabIndex = 2;
            this.pnlChon.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlChon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblQuanNhan
            this.lblQuanNhan.Location = new System.Drawing.Point(14, 8);
            this.lblQuanNhan.Size = new System.Drawing.Size(300, 22);
            this.lblQuanNhan.Name = "lblQuanNhan";
            this.lblQuanNhan.TabIndex = 0;
            this.lblQuanNhan.Text = "&Quân nhân";
            this.lblQuanNhan.AutoSize = false;
            this.lblQuanNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblQuanNhan.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblQuanNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // cboQuanNhan
            this.cboQuanNhan.Location = new System.Drawing.Point(14, 32);
            this.cboQuanNhan.Size = new System.Drawing.Size(500, 27);
            this.cboQuanNhan.Name = "cboQuanNhan";
            this.cboQuanNhan.TabIndex = 1;
            this.cboQuanNhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.pnlChon.Controls.Add(this.lblQuanNhan);
            this.pnlChon.Controls.Add(this.cboQuanNhan);
            // pnlDanhSach
            this.pnlDanhSach.Location = new System.Drawing.Point(20, 158);
            this.pnlDanhSach.Size = new System.Drawing.Size(1080, 300);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.TabIndex = 3;
            this.pnlDanhSach.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDanhSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // dgvThongSo
            this.dgvThongSo.Location = new System.Drawing.Point(14, 12);
            this.dgvThongSo.Size = new System.Drawing.Size(1050, 240);
            this.dgvThongSo.Name = "dgvThongSo";
            this.dgvThongSo.TabIndex = 0;
            this.dgvThongSo.ReadOnly = true;
            this.dgvThongSo.AllowUserToAddRows = false;
            this.dgvThongSo.AllowUserToDeleteRows = false;
            this.dgvThongSo.AllowUserToResizeRows = false;
            this.dgvThongSo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThongSo.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvThongSo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvThongSo.RowHeadersVisible = false;
            this.dgvThongSo.MultiSelect = false;
            this.dgvThongSo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThongSo.EnableHeadersVisualStyles = false;
            this.dgvThongSo.ColumnHeadersHeight = 36;
            this.dgvThongSo.ColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvThongSo.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvThongSo.RowTemplate.Height = 30;
            this.dgvThongSo.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(225, 232, 228);
            this.dgvThongSo.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.dgvThongSo.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(211, 228, 216);
            this.dgvThongSo.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.dgvThongSo.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 249, 246);
            this.dgvThongSo.GridColor = System.Drawing.Color.FromArgb(229, 233, 226);
            this.colThongSo1.Name = "colThongSo1";
            this.colThongSo1.HeaderText = "Mã QT";
            this.colThongSo1.FillWeight = 70F;
            this.colThongSo1.MinimumWidth = 44;
            this.colThongSo1.ReadOnly = true;
            this.colThongSo2.Name = "colThongSo2";
            this.colThongSo2.HeaderText = "Quân trang";
            this.colThongSo2.FillWeight = 180F;
            this.colThongSo2.MinimumWidth = 44;
            this.colThongSo2.ReadOnly = true;
            this.colThongSo3.Name = "colThongSo3";
            this.colThongSo3.HeaderText = "ĐVT";
            this.colThongSo3.FillWeight = 60F;
            this.colThongSo3.MinimumWidth = 44;
            this.colThongSo3.ReadOnly = true;
            this.colThongSo4.Name = "colThongSo4";
            this.colThongSo4.HeaderText = "Các cỡ hợp lệ";
            this.colThongSo4.FillWeight = 260F;
            this.colThongSo4.MinimumWidth = 44;
            this.colThongSo4.ReadOnly = true;
            this.colThongSo5.Name = "colThongSo5";
            this.colThongSo5.HeaderText = "Cỡ đã khai";
            this.colThongSo5.FillWeight = 130F;
            this.colThongSo5.MinimumWidth = 44;
            this.colThongSo5.ReadOnly = true;
            this.dgvThongSo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colThongSo1, this.colThongSo2, this.colThongSo3, this.colThongSo4, this.colThongSo5 });
            // pnlTrangThongSo
            this.pnlTrangThongSo.Location = new System.Drawing.Point(14, 256);
            this.pnlTrangThongSo.Size = new System.Drawing.Size(1050, 26);
            this.pnlTrangThongSo.Name = "pnlTrangThongSo";
            this.pnlTrangThongSo.TabIndex = 1;
            this.pnlTrangThongSo.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.pnlTrangThongSo.Font = new System.Drawing.Font("Segoe UI", 9F);
            // btnDauThongSo
            this.btnDauThongSo.Location = new System.Drawing.Point(0, 1);
            this.btnDauThongSo.Size = new System.Drawing.Size(30, 24);
            this.btnDauThongSo.Name = "btnDauThongSo";
            this.btnDauThongSo.TabIndex = 0;
            this.btnDauThongSo.Text = "|<";
            this.btnDauThongSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDauThongSo.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnDauThongSo.BackColor = System.Drawing.Color.White;
            this.btnDauThongSo.UseVisualStyleBackColor = false;
            this.btnDauThongSo.Enabled = false;
            this.btnDauThongSo.AccessibleName = "Trang đầu";
            // btnTruocThongSo
            this.btnTruocThongSo.Location = new System.Drawing.Point(33, 1);
            this.btnTruocThongSo.Size = new System.Drawing.Size(30, 24);
            this.btnTruocThongSo.Name = "btnTruocThongSo";
            this.btnTruocThongSo.TabIndex = 1;
            this.btnTruocThongSo.Text = "<";
            this.btnTruocThongSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTruocThongSo.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnTruocThongSo.BackColor = System.Drawing.Color.White;
            this.btnTruocThongSo.UseVisualStyleBackColor = false;
            this.btnTruocThongSo.Enabled = false;
            this.btnTruocThongSo.AccessibleName = "Trang trước";
            // btnSauThongSo
            this.btnSauThongSo.Location = new System.Drawing.Point(66, 1);
            this.btnSauThongSo.Size = new System.Drawing.Size(30, 24);
            this.btnSauThongSo.Name = "btnSauThongSo";
            this.btnSauThongSo.TabIndex = 2;
            this.btnSauThongSo.Text = ">";
            this.btnSauThongSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSauThongSo.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnSauThongSo.BackColor = System.Drawing.Color.White;
            this.btnSauThongSo.UseVisualStyleBackColor = false;
            this.btnSauThongSo.Enabled = false;
            this.btnSauThongSo.AccessibleName = "Trang sau";
            // btnCuoiThongSo
            this.btnCuoiThongSo.Location = new System.Drawing.Point(99, 1);
            this.btnCuoiThongSo.Size = new System.Drawing.Size(30, 24);
            this.btnCuoiThongSo.Name = "btnCuoiThongSo";
            this.btnCuoiThongSo.TabIndex = 3;
            this.btnCuoiThongSo.Text = ">|";
            this.btnCuoiThongSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCuoiThongSo.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnCuoiThongSo.BackColor = System.Drawing.Color.White;
            this.btnCuoiThongSo.UseVisualStyleBackColor = false;
            this.btnCuoiThongSo.Enabled = false;
            this.btnCuoiThongSo.AccessibleName = "Trang cuối";
            // lblDongThongSo
            this.lblDongThongSo.Location = new System.Drawing.Point(137, 3);
            this.lblDongThongSo.Size = new System.Drawing.Size(35, 22);
            this.lblDongThongSo.Name = "lblDongThongSo";
            this.lblDongThongSo.TabIndex = 4;
            this.lblDongThongSo.Text = "Dòng";
            // cboSoDongThongSo
            this.cboSoDongThongSo.Location = new System.Drawing.Point(174, 1);
            this.cboSoDongThongSo.Size = new System.Drawing.Size(57, 24);
            this.cboSoDongThongSo.Name = "cboSoDongThongSo";
            this.cboSoDongThongSo.TabIndex = 5;
            this.cboSoDongThongSo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoDongThongSo.Items.AddRange(new object[] { "5", "10", "20", "50", "100" });
            this.cboSoDongThongSo.AccessibleName = "Số dòng mỗi trang";
            // lblTrangThongSo
            this.lblTrangThongSo.Location = new System.Drawing.Point(237, 3);
            this.lblTrangThongSo.Size = new System.Drawing.Size(813, 22);
            this.lblTrangThongSo.Name = "lblTrangThongSo";
            this.lblTrangThongSo.TabIndex = 6;
            this.lblTrangThongSo.Text = "0/0 | 0 dòng";
            this.lblTrangThongSo.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.pnlTrangThongSo.Controls.Add(this.btnDauThongSo);
            this.pnlTrangThongSo.Controls.Add(this.btnTruocThongSo);
            this.pnlTrangThongSo.Controls.Add(this.btnSauThongSo);
            this.pnlTrangThongSo.Controls.Add(this.btnCuoiThongSo);
            this.pnlTrangThongSo.Controls.Add(this.lblDongThongSo);
            this.pnlTrangThongSo.Controls.Add(this.cboSoDongThongSo);
            this.pnlTrangThongSo.Controls.Add(this.lblTrangThongSo);
            this.pnlDanhSach.Controls.Add(this.dgvThongSo);
            this.pnlDanhSach.Controls.Add(this.pnlTrangThongSo);
            // pnlSua
            this.pnlSua.Location = new System.Drawing.Point(20, 468);
            this.pnlSua.Size = new System.Drawing.Size(1080, 120);
            this.pnlSua.Name = "pnlSua";
            this.pnlSua.TabIndex = 4;
            this.pnlSua.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlSua.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblQuanTrang
            this.lblQuanTrang.Location = new System.Drawing.Point(14, 10);
            this.lblQuanTrang.Size = new System.Drawing.Size(300, 22);
            this.lblQuanTrang.Name = "lblQuanTrang";
            this.lblQuanTrang.TabIndex = 0;
            this.lblQuanTrang.Text = "Quân trang đang chọn";
            this.lblQuanTrang.AutoSize = false;
            this.lblQuanTrang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblQuanTrang.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblQuanTrang.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // txtQuanTrang
            this.txtQuanTrang.Location = new System.Drawing.Point(14, 34);
            this.txtQuanTrang.Size = new System.Drawing.Size(300, 27);
            this.txtQuanTrang.Name = "txtQuanTrang";
            this.txtQuanTrang.TabIndex = 1;
            this.txtQuanTrang.ReadOnly = true;
            this.txtQuanTrang.BackColor = System.Drawing.Color.FromArgb(247, 249, 246);
            // lblKichCo
            this.lblKichCo.Location = new System.Drawing.Point(330, 10);
            this.lblKichCo.Size = new System.Drawing.Size(200, 22);
            this.lblKichCo.Name = "lblKichCo";
            this.lblKichCo.TabIndex = 2;
            this.lblKichCo.Text = "&Kích cỡ (*)";
            this.lblKichCo.AutoSize = false;
            this.lblKichCo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKichCo.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblKichCo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // cboKichCo
            this.cboKichCo.Location = new System.Drawing.Point(330, 34);
            this.cboKichCo.Size = new System.Drawing.Size(200, 27);
            this.cboKichCo.Name = "cboKichCo";
            this.cboKichCo.TabIndex = 3;
            this.cboKichCo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // btnLuu
            this.btnLuu.Location = new System.Drawing.Point(550, 30);
            this.btnLuu.Size = new System.Drawing.Size(130, 34);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.TabIndex = 4;
            this.btnLuu.Text = "Lưu dòng";
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            // lblGhiChu
            this.lblGhiChu.Location = new System.Drawing.Point(14, 76);
            this.lblGhiChu.Size = new System.Drawing.Size(1050, 22);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.TabIndex = 5;
            this.lblGhiChu.Text = "Chỉ chọn được các cỡ thuộc danh mục cỡ của quân trang đó. Quân trang không chia cỡ không có dòng ở đây.";
            this.lblGhiChu.AutoSize = false;
            this.lblGhiChu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.pnlSua.Controls.Add(this.lblQuanTrang);
            this.pnlSua.Controls.Add(this.txtQuanTrang);
            this.pnlSua.Controls.Add(this.lblKichCo);
            this.pnlSua.Controls.Add(this.cboKichCo);
            this.pnlSua.Controls.Add(this.btnLuu);
            this.pnlSua.Controls.Add(this.lblGhiChu);
            // lblTrangThai
            this.lblTrangThai.Location = new System.Drawing.Point(20, 600);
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
            this.Controls.Add(this.pnlChon);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlSua);
            this.Controls.Add(this.lblTrangThai);
            this.cboQuanNhan.SelectedIndexChanged += new System.EventHandler(this.CboQuanNhanSelectedIndexChangedEventHandler);
            this.dgvThongSo.SelectionChanged += new System.EventHandler(this.DgvThongSoSelectionChangedEventHandler);
            this.btnLuu.Click += new System.EventHandler(this.BtnLuuClickEventHandler);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.ClientSize = new System.Drawing.Size(1120, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmThongSoKichCo";
            this.Text = "Thông số kích cỡ";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlChon.ResumeLayout(false);
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongSo)).EndInit();
            this.pnlTrangThongSo.ResumeLayout(false);
            this.pnlSua.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
