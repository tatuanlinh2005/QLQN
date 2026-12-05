using System;
using System.Collections.Generic;

namespace QuanLyQuanTrang.DTO
{
    // Mục đích: Các lớp dữ liệu (DTO) dùng chung giữa GUI, BLL, DAL; tương ứng bảng trong CSDL.
    public class QuanTrang { public string Ma, Ten, Dvt; public string[] Co; public bool HoatDong = true; }
    public class QuanNhan { public string Ma, Ten, DonVi, DoiTuong, CapBac, ChucVu, GhiChuMay; public int[] SoDo; public decimal?[] SoDoChinhXac; public bool HoatDong = true; public DateTime? NgaySinh, NgayCapNhatSoDo; }
    public class Dot { public int SoBaoCaoDaGui; public bool DuocDong; public string Ma, Ten, Kho, Ncc, TrangThai, LyDo, NguoiTao, NguoiDuyet; public DateTime Han, Hen; public DateTime? Chot, GuiMay, BaoXong; public List<string> DonVi = new List<string>(), QuanTrang = new List<string>(); public string Loai { get { return String.IsNullOrEmpty(Ncc) ? "Định kỳ" : "May đo"; } } }
    public class BaoCao { public int Ma; public string Dot, DonVi, TrangThai, LyDo, NguoiGui; public DateTime? NgayGui; }
    public class NhuCau { public string Dot, Qn, Qt, DonVi; public int MaBaoCao, Sl; }
    public class DongNhap { public string Qt, Co; public int Sl; }
    public class PhieuNhap { public string Ma, Dot, Kho, Ncc, TrangThai, LyDo, NguoiLap, NguoiDuyet, NguoiThucHien; public DateTime Lap; public DateTime? Duyet, Nhap; public List<DongNhap> Dong = new List<DongNhap>(); public string Loai { get { return String.IsNullOrEmpty(Dot) ? "Thường" : "May đo"; } } }
    public class PhanBo { public string Qn, Qt, DonVi, Co; public int BaoCao, Sl; public DateTime? HetHanDaCap, NgayNhan; public string TrangThaiSuDung, MaTieuChuan; }
    public class PhieuXuat { public string Ma, Dot, Kho, TrangThai, LyDo, NguoiLap, NguoiDuyet, NguoiThucHien; public DateTime Lap; public DateTime? Duyet, Xuat; public List<PhanBo> Dong = new List<PhanBo>(); }
    public class LichSu { public PhieuXuat Phieu; public PhanBo Dong; public DateTime Nhan, HetHan; }
}
