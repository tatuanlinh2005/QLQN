using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyQuanTrang.GUI
{
    partial class frmBaoCaoCuaDonVi
    {
        private IContainer components = null;
        private Label lblTieuDe;
        private Label lblMoTa;
        private Panel pnlDanhSach;
        private Label lblDanhSach;
        private DataGridView dgvDot;
        private DataGridViewTextBoxColumn colDot1;
        private DataGridViewTextBoxColumn colDot2;
        private DataGridViewTextBoxColumn colDot3;
        private DataGridViewTextBoxColumn colDot4;
        private DataGridViewTextBoxColumn colDot5;
        private DataGridViewTextBoxColumn colDot6;
        private DataGridViewTextBoxColumn colDot7;
        private Panel pnlTrangDot;
        private Button btnDauDot;
        private Button btnTruocDot;
        private Button btnSauDot;
        private Button btnCuoiDot;
        private Label lblDongDot;
        private ComboBox cboSoDongDot;
        private Label lblTrangDot;
        private Panel pnlThongTin;
        private Label lblLyDoTra;
        private TextBox txtLyDoTra;
        private Button btnLapBaoCao;
        private Button btnGui;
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
            this.pnlDanhSach = new System.Windows.Forms.Panel();
            this.lblDanhSach = new System.Windows.Forms.Label();
            this.dgvDot = new System.Windows.Forms.DataGridView();
            this.colDot1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDot2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDot3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDot4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDot5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDot6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDot7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTrangDot = new System.Windows.Forms.Panel();
            this.btnDauDot = new System.Windows.Forms.Button();
            this.btnTruocDot = new System.Windows.Forms.Button();
            this.btnSauDot = new System.Windows.Forms.Button();
            this.btnCuoiDot = new System.Windows.Forms.Button();
            this.lblDongDot = new System.Windows.Forms.Label();
            this.cboSoDongDot = new System.Windows.Forms.ComboBox();
            this.lblTrangDot = new System.Windows.Forms.Label();
            this.pnlThongTin = new System.Windows.Forms.Panel();
            this.lblLyDoTra = new System.Windows.Forms.Label();
            this.txtLyDoTra = new System.Windows.Forms.TextBox();
            this.btnLapBaoCao = new System.Windows.Forms.Button();
            this.btnGui = new System.Windows.Forms.Button();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDot)).BeginInit();
            this.pnlTrangDot.SuspendLayout();
            this.pnlThongTin.SuspendLayout();
            // lblTieuDe
            this.lblTieuDe.Location = new System.Drawing.Point(20, 9);
            this.lblTieuDe.Size = new System.Drawing.Size(1080, 34);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Báo cáo của đơn vị";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            // lblMoTa
            this.lblMoTa.Location = new System.Drawing.Point(20, 44);
            this.lblMoTa.Size = new System.Drawing.Size(1080, 25);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Trang chủ  ›  Báo cáo của đơn vị  |  Theo dõi và gửi báo cáo nhu cầu";
            this.lblMoTa.AutoSize = false;
            this.lblMoTa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // pnlDanhSach
            this.pnlDanhSach.Location = new System.Drawing.Point(20, 78);
            this.pnlDanhSach.Size = new System.Drawing.Size(1080, 330);
            this.pnlDanhSach.Name = "pnlDanhSach";
            this.pnlDanhSach.TabIndex = 2;
            this.pnlDanhSach.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlDanhSach.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblDanhSach
            this.lblDanhSach.Location = new System.Drawing.Point(14, 6);
            this.lblDanhSach.Size = new System.Drawing.Size(700, 28);
            this.lblDanhSach.Name = "lblDanhSach";
            this.lblDanhSach.TabIndex = 0;
            this.lblDanhSach.Text = "Các đợt của đơn vị và trạng thái báo cáo";
            this.lblDanhSach.AutoSize = false;
            this.lblDanhSach.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDanhSach.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.lblDanhSach.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            // dgvDot
            this.dgvDot.Location = new System.Drawing.Point(14, 44);
            this.dgvDot.Size = new System.Drawing.Size(1050, 230);
            this.dgvDot.Name = "dgvDot";
            this.dgvDot.TabIndex = 1;
            this.dgvDot.ReadOnly = true;
            this.dgvDot.AllowUserToAddRows = false;
            this.dgvDot.AllowUserToDeleteRows = false;
            this.dgvDot.AllowUserToResizeRows = false;
            this.dgvDot.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDot.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dgvDot.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDot.RowHeadersVisible = false;
            this.dgvDot.MultiSelect = false;
            this.dgvDot.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDot.EnableHeadersVisualStyles = false;
            this.dgvDot.ColumnHeadersHeight = 36;
            this.dgvDot.ColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDot.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvDot.RowTemplate.Height = 30;
            this.dgvDot.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(225, 232, 228);
            this.dgvDot.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.dgvDot.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(211, 228, 216);
            this.dgvDot.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.dgvDot.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(247, 249, 246);
            this.dgvDot.GridColor = System.Drawing.Color.FromArgb(229, 233, 226);
            this.colDot1.Name = "colDot1";
            this.colDot1.HeaderText = "Mã đợt";
            this.colDot1.FillWeight = 80F;
            this.colDot1.MinimumWidth = 44;
            this.colDot1.ReadOnly = true;
            this.colDot2.Name = "colDot2";
            this.colDot2.HeaderText = "Tên đợt";
            this.colDot2.FillWeight = 240F;
            this.colDot2.MinimumWidth = 44;
            this.colDot2.ReadOnly = true;
            this.colDot3.Name = "colDot3";
            this.colDot3.HeaderText = "Loại";
            this.colDot3.FillWeight = 80F;
            this.colDot3.MinimumWidth = 44;
            this.colDot3.ReadOnly = true;
            this.colDot4.Name = "colDot4";
            this.colDot4.HeaderText = "Hạn tổng hợp";
            this.colDot4.FillWeight = 100F;
            this.colDot4.MinimumWidth = 44;
            this.colDot4.ReadOnly = true;
            this.colDot5.Name = "colDot5";
            this.colDot5.HeaderText = "Trạng thái báo cáo";
            this.colDot5.FillWeight = 140F;
            this.colDot5.MinimumWidth = 44;
            this.colDot5.ReadOnly = true;
            this.colDot6.Name = "colDot6";
            this.colDot6.HeaderText = "Số dòng";
            this.colDot6.FillWeight = 70F;
            this.colDot6.MinimumWidth = 44;
            this.colDot6.ReadOnly = true;
            this.colDot6.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDot7.Name = "colDot7";
            this.colDot7.HeaderText = "Tổng SL";
            this.colDot7.FillWeight = 70F;
            this.colDot7.MinimumWidth = 44;
            this.colDot7.ReadOnly = true;
            this.colDot7.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.dgvDot.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colDot1, this.colDot2, this.colDot3, this.colDot4, this.colDot5, this.colDot6, this.colDot7 });
            // pnlTrangDot
            this.pnlTrangDot.Location = new System.Drawing.Point(14, 278);
            this.pnlTrangDot.Size = new System.Drawing.Size(1050, 26);
            this.pnlTrangDot.Name = "pnlTrangDot";
            this.pnlTrangDot.TabIndex = 2;
            this.pnlTrangDot.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.pnlTrangDot.Font = new System.Drawing.Font("Segoe UI", 9F);
            // btnDauDot
            this.btnDauDot.Location = new System.Drawing.Point(0, 1);
            this.btnDauDot.Size = new System.Drawing.Size(30, 24);
            this.btnDauDot.Name = "btnDauDot";
            this.btnDauDot.TabIndex = 0;
            this.btnDauDot.Text = "|<";
            this.btnDauDot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDauDot.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnDauDot.BackColor = System.Drawing.Color.White;
            this.btnDauDot.UseVisualStyleBackColor = false;
            this.btnDauDot.Enabled = false;
            this.btnDauDot.AccessibleName = "Trang đầu";
            // btnTruocDot
            this.btnTruocDot.Location = new System.Drawing.Point(33, 1);
            this.btnTruocDot.Size = new System.Drawing.Size(30, 24);
            this.btnTruocDot.Name = "btnTruocDot";
            this.btnTruocDot.TabIndex = 1;
            this.btnTruocDot.Text = "<";
            this.btnTruocDot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTruocDot.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnTruocDot.BackColor = System.Drawing.Color.White;
            this.btnTruocDot.UseVisualStyleBackColor = false;
            this.btnTruocDot.Enabled = false;
            this.btnTruocDot.AccessibleName = "Trang trước";
            // btnSauDot
            this.btnSauDot.Location = new System.Drawing.Point(66, 1);
            this.btnSauDot.Size = new System.Drawing.Size(30, 24);
            this.btnSauDot.Name = "btnSauDot";
            this.btnSauDot.TabIndex = 2;
            this.btnSauDot.Text = ">";
            this.btnSauDot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSauDot.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnSauDot.BackColor = System.Drawing.Color.White;
            this.btnSauDot.UseVisualStyleBackColor = false;
            this.btnSauDot.Enabled = false;
            this.btnSauDot.AccessibleName = "Trang sau";
            // btnCuoiDot
            this.btnCuoiDot.Location = new System.Drawing.Point(99, 1);
            this.btnCuoiDot.Size = new System.Drawing.Size(30, 24);
            this.btnCuoiDot.Name = "btnCuoiDot";
            this.btnCuoiDot.TabIndex = 3;
            this.btnCuoiDot.Text = ">|";
            this.btnCuoiDot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCuoiDot.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnCuoiDot.BackColor = System.Drawing.Color.White;
            this.btnCuoiDot.UseVisualStyleBackColor = false;
            this.btnCuoiDot.Enabled = false;
            this.btnCuoiDot.AccessibleName = "Trang cuối";
            // lblDongDot
            this.lblDongDot.Location = new System.Drawing.Point(137, 3);
            this.lblDongDot.Size = new System.Drawing.Size(35, 22);
            this.lblDongDot.Name = "lblDongDot";
            this.lblDongDot.TabIndex = 4;
            this.lblDongDot.Text = "Dòng";
            // cboSoDongDot
            this.cboSoDongDot.Location = new System.Drawing.Point(174, 1);
            this.cboSoDongDot.Size = new System.Drawing.Size(57, 24);
            this.cboSoDongDot.Name = "cboSoDongDot";
            this.cboSoDongDot.TabIndex = 5;
            this.cboSoDongDot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoDongDot.Items.AddRange(new object[] { "5", "10", "20", "50", "100" });
            this.cboSoDongDot.AccessibleName = "Số dòng mỗi trang";
            // lblTrangDot
            this.lblTrangDot.Location = new System.Drawing.Point(237, 3);
            this.lblTrangDot.Size = new System.Drawing.Size(813, 22);
            this.lblTrangDot.Name = "lblTrangDot";
            this.lblTrangDot.TabIndex = 6;
            this.lblTrangDot.Text = "0/0 | 0 dòng";
            this.lblTrangDot.ForeColor = System.Drawing.Color.FromArgb(35, 56, 47);
            this.pnlTrangDot.Controls.Add(this.btnDauDot);
            this.pnlTrangDot.Controls.Add(this.btnTruocDot);
            this.pnlTrangDot.Controls.Add(this.btnSauDot);
            this.pnlTrangDot.Controls.Add(this.btnCuoiDot);
            this.pnlTrangDot.Controls.Add(this.lblDongDot);
            this.pnlTrangDot.Controls.Add(this.cboSoDongDot);
            this.pnlTrangDot.Controls.Add(this.lblTrangDot);
            this.pnlDanhSach.Controls.Add(this.lblDanhSach);
            this.pnlDanhSach.Controls.Add(this.dgvDot);
            this.pnlDanhSach.Controls.Add(this.pnlTrangDot);
            // pnlThongTin
            this.pnlThongTin.Location = new System.Drawing.Point(20, 418);
            this.pnlThongTin.Size = new System.Drawing.Size(1080, 130);
            this.pnlThongTin.Name = "pnlThongTin";
            this.pnlThongTin.TabIndex = 3;
            this.pnlThongTin.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlThongTin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblLyDoTra
            this.lblLyDoTra.Location = new System.Drawing.Point(14, 8);
            this.lblLyDoTra.Size = new System.Drawing.Size(400, 22);
            this.lblLyDoTra.Name = "lblLyDoTra";
            this.lblLyDoTra.TabIndex = 0;
            this.lblLyDoTra.Text = "Lý do trả lại (nếu có)";
            this.lblLyDoTra.AutoSize = false;
            this.lblLyDoTra.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLyDoTra.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblLyDoTra.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // txtLyDoTra
            this.txtLyDoTra.Location = new System.Drawing.Point(14, 34);
            this.txtLyDoTra.Size = new System.Drawing.Size(1050, 80);
            this.txtLyDoTra.Name = "txtLyDoTra";
            this.txtLyDoTra.TabIndex = 1;
            this.txtLyDoTra.Multiline = true;
            this.txtLyDoTra.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLyDoTra.ReadOnly = true;
            this.txtLyDoTra.BackColor = System.Drawing.Color.FromArgb(247, 249, 246);
            this.pnlThongTin.Controls.Add(this.lblLyDoTra);
            this.pnlThongTin.Controls.Add(this.txtLyDoTra);
            // btnLapBaoCao
            this.btnLapBaoCao.Location = new System.Drawing.Point(20, 560);
            this.btnLapBaoCao.Size = new System.Drawing.Size(170, 34);
            this.btnLapBaoCao.Name = "btnLapBaoCao";
            this.btnLapBaoCao.TabIndex = 4;
            this.btnLapBaoCao.Text = "Lập / sửa báo cáo";
            this.btnLapBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapBaoCao.BackColor = System.Drawing.Color.White;
            this.btnLapBaoCao.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnLapBaoCao.UseVisualStyleBackColor = false;
            this.btnLapBaoCao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLapBaoCao.FlatAppearance.BorderSize = 1;
            this.btnLapBaoCao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(44, 88, 65);
            // btnGui
            this.btnGui.Location = new System.Drawing.Point(202, 560);
            this.btnGui.Size = new System.Drawing.Size(150, 34);
            this.btnGui.Name = "btnGui";
            this.btnGui.TabIndex = 5;
            this.btnGui.Text = "Gửi báo cáo";
            this.btnGui.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGui.BackColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnGui.ForeColor = System.Drawing.Color.White;
            this.btnGui.UseVisualStyleBackColor = false;
            this.btnGui.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGui.FlatAppearance.BorderSize = 0;
            // lblTrangThai
            this.lblTrangThai.Location = new System.Drawing.Point(20, 612);
            this.lblTrangThai.Size = new System.Drawing.Size(1080, 24);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.TabIndex = 6;
            this.lblTrangThai.Text = "";
            this.lblTrangThai.AutoSize = false;
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.pnlDanhSach);
            this.Controls.Add(this.pnlThongTin);
            this.Controls.Add(this.btnLapBaoCao);
            this.Controls.Add(this.btnGui);
            this.Controls.Add(this.lblTrangThai);
            this.dgvDot.SelectionChanged += new System.EventHandler(this.DgvDotSelectionChangedEventHandler);
            this.btnLapBaoCao.Click += new System.EventHandler(this.BtnLapBaoCaoClickEventHandler);
            this.btnGui.Click += new System.EventHandler(this.BtnGuiClickEventHandler);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.ClientSize = new System.Drawing.Size(1120, 760);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmBaoCaoCuaDonVi";
            this.Text = "Báo cáo của đơn vị";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDot)).EndInit();
            this.pnlTrangDot.ResumeLayout(false);
            this.pnlThongTin.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
