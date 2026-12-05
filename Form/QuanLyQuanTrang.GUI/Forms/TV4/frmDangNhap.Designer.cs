using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyQuanTrang.GUI
{
    partial class frmDangNhap
    {
        private IContainer components = null;
        private Label lblTieuDe;
        private Label lblMoTa;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;
        private Label lblThongBao;
        private Button btnDangNhap;
        private Button btnThoat;
        private Label lblGoiY;
        // Created by TV4 - 05/12/2026: Giải phóng tài nguyên giao diện.
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        // Created by TV4 - 05/12/2026: Khởi tạo các điều khiển.
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.lblThongBao = new System.Windows.Forms.Label();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // lblTieuDe
            this.lblTieuDe.Location = new System.Drawing.Point(24, 18);
            this.lblTieuDe.Size = new System.Drawing.Size(400, 34);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Đăng nhập";
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            // lblMoTa
            this.lblMoTa.Location = new System.Drawing.Point(24, 54);
            this.lblMoTa.Size = new System.Drawing.Size(400, 25);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Hệ thống quản lý quân trang";
            this.lblMoTa.AutoSize = false;
            this.lblMoTa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // lblTenDangNhap
            this.lblTenDangNhap.Location = new System.Drawing.Point(24, 96);
            this.lblTenDangNhap.Size = new System.Drawing.Size(400, 22);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.TabIndex = 2;
            this.lblTenDangNhap.Text = "&Tên đăng nhập (*)";
            this.lblTenDangNhap.AutoSize = false;
            this.lblTenDangNhap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // txtTenDangNhap
            this.txtTenDangNhap.Location = new System.Drawing.Point(24, 120);
            this.txtTenDangNhap.Size = new System.Drawing.Size(400, 27);
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.TabIndex = 3;
            this.txtTenDangNhap.MaxLength = 50;
            // lblMatKhau
            this.lblMatKhau.Location = new System.Drawing.Point(24, 160);
            this.lblMatKhau.Size = new System.Drawing.Size(400, 22);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.TabIndex = 4;
            this.lblMatKhau.Text = "&Mật khẩu (*)";
            this.lblMatKhau.AutoSize = false;
            this.lblMatKhau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            // txtMatKhau
            this.txtMatKhau.Location = new System.Drawing.Point(24, 184);
            this.txtMatKhau.Size = new System.Drawing.Size(400, 27);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.TabIndex = 5;
            this.txtMatKhau.MaxLength = 100;
            this.txtMatKhau.UseSystemPasswordChar = true;
            // chkHienMatKhau
            this.chkHienMatKhau.Location = new System.Drawing.Point(24, 218);
            this.chkHienMatKhau.Size = new System.Drawing.Size(200, 24);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.TabIndex = 6;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.ForeColor = System.Drawing.Color.FromArgb(34, 47, 40);
            // lblThongBao
            this.lblThongBao.Location = new System.Drawing.Point(24, 248);
            this.lblThongBao.Size = new System.Drawing.Size(400, 24);
            this.lblThongBao.Name = "lblThongBao";
            this.lblThongBao.TabIndex = 7;
            this.lblThongBao.Text = "";
            this.lblThongBao.AutoSize = false;
            this.lblThongBao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThongBao.ForeColor = System.Drawing.Color.FromArgb(160, 55, 45);
            this.lblThongBao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            // btnDangNhap
            this.btnDangNhap.Location = new System.Drawing.Point(24, 282);
            this.btnDangNhap.Size = new System.Drawing.Size(196, 38);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.TabIndex = 8;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.BackColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangNhap.FlatAppearance.BorderSize = 0;
            // btnThoat
            this.btnThoat.Location = new System.Drawing.Point(228, 282);
            this.btnThoat.Size = new System.Drawing.Size(196, 38);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.TabIndex = 9;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.BackColor = System.Drawing.Color.White;
            this.btnThoat.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThoat.FlatAppearance.BorderSize = 1;
            this.btnThoat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(44, 88, 65);
            // lblGoiY
            this.lblGoiY.Location = new System.Drawing.Point(24, 332);
            this.lblGoiY.Size = new System.Drawing.Size(400, 44);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.TabIndex = 10;
            this.lblGoiY.Text = "Tài khoản mẫu: quantri, troly, truongban, thukho, c01, c02, c03, k01, v01. Mật khẩu mẫu: Demo@12345.";
            this.lblGoiY.AutoSize = false;
            this.lblGoiY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGoiY.ForeColor = System.Drawing.Color.FromArgb(103, 115, 104);
            this.lblGoiY.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.lblTenDangNhap);
            this.Controls.Add(this.txtTenDangNhap);
            this.Controls.Add(this.lblMatKhau);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.chkHienMatKhau);
            this.Controls.Add(this.lblThongBao);
            this.Controls.Add(this.btnDangNhap);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.lblGoiY);
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.ChkHienMatKhauCheckedChangedEventHandler);
            this.btnDangNhap.Click += new System.EventHandler(this.BtnDangNhapClickEventHandler);
            this.btnThoat.Click += new System.EventHandler(this.BtnThoatClickEventHandler);
            this.AcceptButton = this.btnDangNhap;
            this.CancelButton = this.btnThoat;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(240, 241, 235);
            this.ClientSize = new System.Drawing.Size(450, 392);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmDangNhap";
            this.Text = "Đăng nhập";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
