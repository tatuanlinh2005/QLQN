using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
namespace QuanLyQuanTrang.GUI
{
    partial class frmLyDo
    {
        private IContainer components = null;
        private Label lblTieuDe;
        private Label lblLyDo;
        private TextBox txtLyDo;
        private Button btnDongY;
        private Button btnHuy;
        // Created by TV2 - 05/12/2026: Giải phóng tài nguyên.
        protected override void Dispose(bool disposing) { if(disposing && components != null) components.Dispose(); base.Dispose(disposing); }
        #region Windows Form Designer generated code
        // Created by TV2 - 05/12/2026: Khởi tạo hộp thoại lý do.
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblLyDo = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.btnDongY = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblTieuDe.Location = new System.Drawing.Point(16, 10);
            this.lblTieuDe.Size = new System.Drawing.Size(520, 36);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Trả lại báo cáo nhu cầu";
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.lblLyDo.Location = new System.Drawing.Point(16, 58);
            this.lblLyDo.Size = new System.Drawing.Size(520, 24);
            this.lblLyDo.Name = "lblLyDo";
            this.lblLyDo.TabIndex = 1;
            this.lblLyDo.Text = "&Lý do trả lại (*)";
            this.txtLyDo.Location = new System.Drawing.Point(16, 86);
            this.txtLyDo.Size = new System.Drawing.Size(520, 140);
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.TabIndex = 2;
            this.txtLyDo.Multiline = true;
            this.txtLyDo.MaxLength = 500;
            this.txtLyDo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.btnDongY.Location = new System.Drawing.Point(296, 240);
            this.btnDongY.Size = new System.Drawing.Size(112, 34);
            this.btnDongY.Name = "btnDongY";
            this.btnDongY.TabIndex = 3;
            this.btnDongY.Text = "Trả lại";
            this.btnDongY.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDongY.FlatAppearance.BorderSize = 0;
            this.btnDongY.BackColor = System.Drawing.Color.FromArgb(44, 88, 65);
            this.btnDongY.ForeColor = System.Drawing.Color.White;
            this.btnDongY.UseVisualStyleBackColor = false;
            this.btnDongY.Click += new System.EventHandler(this.BtnDongYClickEventHandler);
            this.btnHuy.Location = new System.Drawing.Point(420, 240);
            this.btnHuy.Size = new System.Drawing.Size(116, 34);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblLyDo);
            this.Controls.Add(this.txtLyDo);
            this.Controls.Add(this.btnDongY);
            this.Controls.Add(this.btnHuy);
            this.AcceptButton = this.btnDongY;
            this.CancelButton = this.btnHuy;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(240,241,235);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClientSize = new System.Drawing.Size(552, 290);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.AutoScroll = true;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "frmLyDo";
            this.Text = "Lý do trả lại";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
