using System;
using System.Windows.Forms;
using QuanLyQuanTrang.DTO;
namespace QuanLyQuanTrang.GUI
{
    // Mục đích: Khởi động giao diện: đăng nhập, rồi mở khung chính theo vai trò. Người lập: TV4.
    internal static class Program
    {
        // Created by TV4 - 05/12/2026: Điểm vào chương trình; đăng xuất thì quay lại màn hình đăng nhập.
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                using (var dn = new frmDangNhap())
                    if (dn.ShowDialog() != DialogResult.OK) break;
                Application.Run(new frmMain());
                if (!PhienLamViec.YeuCauDangNhapLai) break;
            }
        }
    }
}
