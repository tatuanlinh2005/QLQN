/* QuanLyQuanTrang24_MayDo - SQL Server 2016 SP1+ / SSMS
   Mo hinh 24 bang, 49 FK theo Bao cao 24 bang hoan thien.
   Khong DROP database, khong ghi de bang da co.
   Chay tren database moi. Cac quy tac workflow nhieu bang se duoc
   trien khai bang Stored Procedure, khong duoc ghi truc tiep tu WinForms.
   TuNgay va DenNgay deu bao gom (NULL = chua co ngay ket thuc).
*/
USE master;
GO
IF DB_ID(N'QuanLyQuanTrang24_MayDo') IS NULL
    EXEC(N'CREATE DATABASE QuanLyQuanTrang24_MayDo');
GO
USE QuanLyQuanTrang24_MayDo;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO
IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    THROW 50000, N'CSDL đã có bảng. Không ghi đè. Hãy dùng CSDL mới hoặc kiểm tra bản đã tạo.', 1;
BEGIN TRY
BEGIN TRANSACTION;

-- I. TO CHUC VA NGUOI DUNG (5 bang)
CREATE TABLE dbo.DonVi (
    MaDonVi varchar(10) NOT NULL,
    TenDonVi nvarchar(150) NOT NULL,
    MaDonViCha varchar(10) NULL,
    CapDonVi nvarchar(50) NOT NULL,
    CONSTRAINT PK_DonVi PRIMARY KEY (MaDonVi),
    CONSTRAINT FK_DonVi_Cha FOREIGN KEY (MaDonViCha) REFERENCES dbo.DonVi(MaDonVi),
    CONSTRAINT CK_DonVi_Cha CHECK (MaDonViCha IS NULL OR MaDonViCha <> MaDonVi)
);
CREATE TABLE dbo.DM_DoiTuong (
    MaDoiTuong varchar(10) NOT NULL,
    TenDoiTuong nvarchar(100) NOT NULL,
    CONSTRAINT PK_DM_DoiTuong PRIMARY KEY (MaDoiTuong),
    CONSTRAINT UQ_DM_DoiTuong_Ten UNIQUE (TenDoiTuong)
);
CREATE TABLE dbo.QuanNhan (
    MaQuanNhan varchar(10) NOT NULL,
    HoTen nvarchar(100) NOT NULL,
    NgaySinh date NULL,
    CapBac nvarchar(50) NULL,
    ChucVu nvarchar(100) NULL,
    MaDonVi varchar(10) NOT NULL,
    MaDoiTuong varchar(10) NOT NULL,
    TrangThai bit NOT NULL CONSTRAINT DF_QuanNhan_TrangThai DEFAULT (1),
    Vong1 decimal(5,1) NULL,
    Vong2 decimal(5,1) NULL,
    Vong3 decimal(5,1) NULL,
    RongVai decimal(5,1) NULL,
    ChieuDaiTay decimal(5,1) NULL,
    ChieuDaiChan decimal(5,1) NULL,
    ChieuDaiThanTren decimal(5,1) NULL,
    GhiChuMayDo nvarchar(255) NULL,
    NgayCapNhatMayDo date NULL,
    CONSTRAINT CK_QuanNhan_SoDo CHECK ((Vong1 IS NULL OR Vong1 > 0) AND (Vong2 IS NULL OR Vong2 > 0) AND (Vong3 IS NULL OR Vong3 > 0) AND (RongVai IS NULL OR RongVai > 0) AND (ChieuDaiTay IS NULL OR ChieuDaiTay > 0) AND (ChieuDaiChan IS NULL OR ChieuDaiChan > 0) AND (ChieuDaiThanTren IS NULL OR ChieuDaiThanTren > 0)),
    CONSTRAINT PK_QuanNhan PRIMARY KEY (MaQuanNhan),
    CONSTRAINT FK_QuanNhan_DonVi FOREIGN KEY (MaDonVi) REFERENCES dbo.DonVi(MaDonVi),
    CONSTRAINT FK_QuanNhan_DoiTuong FOREIGN KEY (MaDoiTuong) REFERENCES dbo.DM_DoiTuong(MaDoiTuong)
);
CREATE TABLE dbo.VaiTro (
    MaVaiTro varchar(10) NOT NULL,
    TenVaiTro nvarchar(100) NOT NULL,
    CONSTRAINT PK_VaiTro PRIMARY KEY (MaVaiTro),
    CONSTRAINT UQ_VaiTro_Ten UNIQUE (TenVaiTro)
);
CREATE TABLE dbo.NguoiDung (
    MaNguoiDung varchar(10) NOT NULL,
    TenDangNhap varchar(50) NOT NULL,
    MatKhauHash varchar(255) NOT NULL,
    HoTen nvarchar(100) NOT NULL,
    MaVaiTro varchar(10) NOT NULL,
    MaDonVi varchar(10) NOT NULL,
    TrangThai bit NOT NULL CONSTRAINT DF_NguoiDung_TrangThai DEFAULT (1),
    CONSTRAINT PK_NguoiDung PRIMARY KEY (MaNguoiDung),
    CONSTRAINT UQ_NguoiDung_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT FK_NguoiDung_VaiTro FOREIGN KEY (MaVaiTro) REFERENCES dbo.VaiTro(MaVaiTro),
    CONSTRAINT FK_NguoiDung_DonVi FOREIGN KEY (MaDonVi) REFERENCES dbo.DonVi(MaDonVi)
);

-- II. DANH MUC, KICH CO VA TIEU CHUAN (5 bang)
CREATE TABLE dbo.DM_QuanTrang (
    MaQuanTrang varchar(10) NOT NULL,
    TenQuanTrang nvarchar(150) NOT NULL,
    ChungLoai nvarchar(100) NULL,
    DonViTinh nvarchar(20) NOT NULL,
    CoKichCo bit NOT NULL,
    TrangThai bit NOT NULL CONSTRAINT DF_QuanTrang_TrangThai DEFAULT (1),
    CONSTRAINT PK_DM_QuanTrang PRIMARY KEY (MaQuanTrang)
);
CREATE TABLE dbo.DM_KichCo (
    MaKichCo varchar(10) NOT NULL,
    TenKichCo nvarchar(50) NOT NULL,
    CONSTRAINT PK_DM_KichCo PRIMARY KEY (MaKichCo)
);
CREATE TABLE dbo.QuanTrang_KichCo (
    MaQuanTrang varchar(10) NOT NULL,
    MaKichCo varchar(10) NOT NULL,
    CONSTRAINT PK_QuanTrang_KichCo PRIMARY KEY (MaQuanTrang, MaKichCo),
    CONSTRAINT FK_QTKC_QuanTrang FOREIGN KEY (MaQuanTrang) REFERENCES dbo.DM_QuanTrang(MaQuanTrang),
    CONSTRAINT FK_QTKC_KichCo FOREIGN KEY (MaKichCo) REFERENCES dbo.DM_KichCo(MaKichCo)
);
CREATE TABLE dbo.ThongSoQuanNhan (
    MaQuanNhan varchar(10) NOT NULL,
    MaQuanTrang varchar(10) NOT NULL,
    MaKichCo varchar(10) NOT NULL,
    CONSTRAINT CK_ThongSo_KhongMayDo CHECK (MaKichCo <> 'KC_MD'),
    CONSTRAINT PK_ThongSoQuanNhan PRIMARY KEY (MaQuanNhan, MaQuanTrang),
    CONSTRAINT FK_ThongSo_QuanNhan FOREIGN KEY (MaQuanNhan) REFERENCES dbo.QuanNhan(MaQuanNhan),
    CONSTRAINT FK_ThongSo_QTKC FOREIGN KEY (MaQuanTrang, MaKichCo) REFERENCES dbo.QuanTrang_KichCo(MaQuanTrang, MaKichCo)
);
CREATE TABLE dbo.TieuChuanCapPhat (
    MaTieuChuan varchar(10) NOT NULL,
    MaQuanTrang varchar(10) NOT NULL,
    MaDoiTuong varchar(10) NOT NULL,
    SoLuongDinhMuc int NOT NULL,
    NienHan int NOT NULL,
    TuNgay date NOT NULL,
    DenNgay date NULL,
    CONSTRAINT PK_TieuChuanCapPhat PRIMARY KEY (MaTieuChuan),
    CONSTRAINT FK_TieuChuan_QuanTrang FOREIGN KEY (MaQuanTrang) REFERENCES dbo.DM_QuanTrang(MaQuanTrang),
    CONSTRAINT FK_TieuChuan_DoiTuong FOREIGN KEY (MaDoiTuong) REFERENCES dbo.DM_DoiTuong(MaDoiTuong),
    CONSTRAINT UQ_TieuChuan_PhienBan UNIQUE (MaQuanTrang, MaDoiTuong, TuNgay),
    CONSTRAINT CK_TieuChuan_SoLuong CHECK (SoLuongDinhMuc > 0 AND NienHan > 0),
    CONSTRAINT CK_TieuChuan_HieuLuc CHECK (DenNgay IS NULL OR DenNgay >= TuNgay)
);

-- III. NHAP KHO VA TON KHO (5 bang)
CREATE TABLE dbo.NhaCungCap (
    MaNhaCungCap varchar(10) NOT NULL,
    TenNhaCungCap nvarchar(150) NOT NULL,
    SoDienThoai varchar(20) NULL,
    DiaChi nvarchar(255) NULL,
    CONSTRAINT PK_NhaCungCap PRIMARY KEY (MaNhaCungCap)
);
CREATE TABLE dbo.KhoHang (
    MaKho varchar(10) NOT NULL,
    TenKho nvarchar(100) NOT NULL,
    ViTri nvarchar(150) NULL,
    CONSTRAINT PK_KhoHang PRIMARY KEY (MaKho)
);
CREATE TABLE dbo.PhieuNhapKho (
    MaPhieuNhap varchar(15) NOT NULL,
    MaKho varchar(10) NOT NULL,
    MaNhaCungCap varchar(10) NOT NULL,
    NguoiLap varchar(10) NOT NULL,
    NguoiDuyet varchar(10) NULL,
    NguoiNhan varchar(10) NULL,
    NgayLap datetime2(0) NOT NULL CONSTRAINT DF_PhieuNhap_NgayLap DEFAULT (SYSDATETIME()),
    NgayDuyet datetime2(0) NULL,
    NgayNhap datetime2(0) NULL,
    LoaiNhap nvarchar(30) NOT NULL,
    TrangThai nvarchar(30) NOT NULL CONSTRAINT DF_PhieuNhap_TrangThai DEFAULT (N'Chờ duyệt'),
    MaDotCapPhat varchar(15) NULL,
    LyDoTuChoi nvarchar(500) NULL,
    CONSTRAINT CK_PhieuNhap_Dot CHECK ((LoaiNhap = N'Thường' AND MaDotCapPhat IS NULL) OR (LoaiNhap = N'May đo' AND MaDotCapPhat IS NOT NULL)),
    CONSTRAINT PK_PhieuNhapKho PRIMARY KEY (MaPhieuNhap),
    CONSTRAINT FK_PhieuNhap_Kho FOREIGN KEY (MaKho) REFERENCES dbo.KhoHang(MaKho),
    CONSTRAINT FK_PhieuNhap_NCC FOREIGN KEY (MaNhaCungCap) REFERENCES dbo.NhaCungCap(MaNhaCungCap),
    CONSTRAINT FK_PhieuNhap_NguoiLap FOREIGN KEY (NguoiLap) REFERENCES dbo.NguoiDung(MaNguoiDung),
    CONSTRAINT FK_PhieuNhap_NguoiDuyet FOREIGN KEY (NguoiDuyet) REFERENCES dbo.NguoiDung(MaNguoiDung),
    CONSTRAINT FK_PhieuNhap_NguoiNhan FOREIGN KEY (NguoiNhan) REFERENCES dbo.NguoiDung(MaNguoiDung),
    CONSTRAINT CK_PhieuNhap_Loai CHECK (LoaiNhap IN (N'Thường', N'May đo')),
    CONSTRAINT CK_PhieuNhap_TrangThai CHECK (
        (TrangThai = N'Chờ duyệt' AND NguoiDuyet IS NULL AND NgayDuyet IS NULL AND NguoiNhan IS NULL AND NgayNhap IS NULL)
        OR (TrangThai IN (N'Đã duyệt', N'Từ chối') AND NguoiDuyet IS NOT NULL AND NgayDuyet IS NOT NULL AND NguoiNhan IS NULL AND NgayNhap IS NULL)
        OR (TrangThai = N'Đã nhập kho' AND NguoiDuyet IS NOT NULL AND NgayDuyet IS NOT NULL AND NguoiNhan IS NOT NULL AND NgayNhap IS NOT NULL)
    ),
    CONSTRAINT CK_PhieuNhap_TuChoi CHECK ((TrangThai = N'Từ chối' AND LyDoTuChoi IS NOT NULL AND LEN(LTRIM(RTRIM(LyDoTuChoi))) > 0) OR (TrangThai <> N'Từ chối' AND LyDoTuChoi IS NULL)),
    CONSTRAINT CK_PhieuNhap_Nguoi CHECK (NguoiLap <> NguoiDuyet AND NguoiLap <> NguoiNhan AND NguoiDuyet <> NguoiNhan),
    CONSTRAINT CK_PhieuNhap_ThoiGian CHECK (NgayDuyet >= NgayLap AND NgayNhap >= NgayDuyet)
);
CREATE TABLE dbo.ChiTietPhieuNhap (
    MaPhieuNhap varchar(15) NOT NULL,
    MaQuanTrang varchar(10) NOT NULL,
    MaKichCo varchar(10) NOT NULL,
    SoLuong int NOT NULL,
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPhieuNhap, MaQuanTrang, MaKichCo),
    CONSTRAINT FK_CTPN_PhieuNhap FOREIGN KEY (MaPhieuNhap) REFERENCES dbo.PhieuNhapKho(MaPhieuNhap),
    CONSTRAINT FK_CTPN_QTKC FOREIGN KEY (MaQuanTrang, MaKichCo) REFERENCES dbo.QuanTrang_KichCo(MaQuanTrang, MaKichCo),
    CONSTRAINT CK_CTPN_SoLuong CHECK (SoLuong > 0)
);
CREATE TABLE dbo.TonKho (
    MaKho varchar(10) NOT NULL,
    MaQuanTrang varchar(10) NOT NULL,
    MaKichCo varchar(10) NOT NULL,
    SoLuong int NOT NULL CONSTRAINT DF_TonKho_SoLuong DEFAULT (0),
    CONSTRAINT PK_TonKho PRIMARY KEY (MaKho, MaQuanTrang, MaKichCo),
    CONSTRAINT FK_TonKho_Kho FOREIGN KEY (MaKho) REFERENCES dbo.KhoHang(MaKho),
    CONSTRAINT FK_TonKho_QTKC FOREIGN KEY (MaQuanTrang, MaKichCo) REFERENCES dbo.QuanTrang_KichCo(MaQuanTrang, MaKichCo),
    CONSTRAINT CK_TonKho_SoLuong CHECK (SoLuong >= 0)
);

-- IV. DOT CAP PHAT VA BAO CAO (5 bang)
CREATE TABLE dbo.DotCapPhat (
    MaDotCapPhat varchar(15) NOT NULL,
    TenDot nvarchar(150) NOT NULL,
    MaKho varchar(10) NOT NULL,
    NguoiTao varchar(10) NOT NULL,
    NgayTao datetime2(0) NOT NULL CONSTRAINT DF_Dot_NgayTao DEFAULT (SYSDATETIME()),
    NguoiDuyetKeHoach varchar(10) NULL,
    NgayDuyetKeHoach datetime2(0) NULL,
    HanTongHop date NOT NULL,
    NgayHenCapPhat date NOT NULL,
    LoaiDot nvarchar(30) NOT NULL,
    TrangThai nvarchar(30) NOT NULL CONSTRAINT DF_Dot_TrangThai DEFAULT (N'Chờ duyệt'),
    MaNhaCungCap varchar(10) NULL,
    NgayChotNhuCau datetime2(0) NULL,
    NgayGuiDanhSachMay datetime2(0) NULL,
    NgayBaoMayXong datetime2(0) NULL,
    LyDoTuChoi nvarchar(500) NULL,
    LyDoDong nvarchar(500) NULL,
    CONSTRAINT FK_Dot_NCC FOREIGN KEY (MaNhaCungCap) REFERENCES dbo.NhaCungCap(MaNhaCungCap),
    CONSTRAINT CK_Dot_NCC CHECK ((LoaiDot = N'Định kỳ' AND MaNhaCungCap IS NULL) OR (LoaiDot = N'May đo' AND MaNhaCungCap IS NOT NULL)),
    CONSTRAINT CK_Dot_Chot CHECK ((TrangThai IN (N'Chờ duyệt', N'Từ chối', N'Đang mở') AND NgayChotNhuCau IS NULL) OR (TrangThai IN (N'Đang may', N'Đã lập phiếu', N'Đã đóng') AND NgayChotNhuCau IS NOT NULL AND NgayChotNhuCau >= NgayDuyetKeHoach)),
    CONSTRAINT CK_Dot_GuiMay CHECK ((LoaiDot = N'May đo' OR NgayGuiDanhSachMay IS NULL) AND (TrangThai <> N'Đang may' OR LoaiDot = N'May đo') AND (NgayGuiDanhSachMay IS NULL OR (NgayChotNhuCau IS NOT NULL AND NgayGuiDanhSachMay >= NgayChotNhuCau)) AND (LoaiDot <> N'May đo' OR TrangThai <> N'Đã lập phiếu' OR NgayGuiDanhSachMay IS NOT NULL)),
    CONSTRAINT CK_Dot_BaoXong CHECK ((NgayBaoMayXong IS NULL OR (LoaiDot = N'May đo' AND NgayGuiDanhSachMay IS NOT NULL AND NgayBaoMayXong >= NgayGuiDanhSachMay)) AND (LoaiDot <> N'May đo' OR TrangThai <> N'Đã lập phiếu' OR NgayBaoMayXong IS NOT NULL)),
    CONSTRAINT CK_Dot_Dong CHECK ((TrangThai = N'Đã đóng' AND LyDoDong IS NOT NULL AND LEN(LTRIM(RTRIM(LyDoDong))) > 0) OR (TrangThai <> N'Đã đóng' AND LyDoDong IS NULL)),
    CONSTRAINT PK_DotCapPhat PRIMARY KEY (MaDotCapPhat),
    CONSTRAINT FK_Dot_Kho FOREIGN KEY (MaKho) REFERENCES dbo.KhoHang(MaKho),
    CONSTRAINT FK_Dot_NguoiTao FOREIGN KEY (NguoiTao) REFERENCES dbo.NguoiDung(MaNguoiDung),
    CONSTRAINT FK_Dot_NguoiDuyet FOREIGN KEY (NguoiDuyetKeHoach) REFERENCES dbo.NguoiDung(MaNguoiDung),
    CONSTRAINT CK_Dot_Loai CHECK (LoaiDot IN (N'Định kỳ', N'May đo')),
    CONSTRAINT CK_Dot_TrangThai CHECK (
        (TrangThai = N'Chờ duyệt' AND NguoiDuyetKeHoach IS NULL AND NgayDuyetKeHoach IS NULL)
        OR (TrangThai IN (N'Đang mở', N'Đang may', N'Đã lập phiếu', N'Đã đóng', N'Từ chối') AND NguoiDuyetKeHoach IS NOT NULL AND NgayDuyetKeHoach IS NOT NULL)
    ),
    CONSTRAINT CK_Dot_TuChoi CHECK ((TrangThai = N'Từ chối' AND LyDoTuChoi IS NOT NULL AND LEN(LTRIM(RTRIM(LyDoTuChoi))) > 0) OR (TrangThai <> N'Từ chối' AND LyDoTuChoi IS NULL)),
    CONSTRAINT CK_Dot_Nguoi CHECK (NguoiTao <> NguoiDuyetKeHoach),
    CONSTRAINT CK_Dot_ThoiGian CHECK (CAST(NgayTao AS date) <= HanTongHop AND HanTongHop <= NgayHenCapPhat AND NgayDuyetKeHoach >= NgayTao)
);
CREATE TABLE dbo.DotCapPhat_QuanTrang (
    MaDotCapPhat varchar(15) NOT NULL,
    MaQuanTrang varchar(10) NOT NULL,
    CONSTRAINT PK_DotCapPhat_QuanTrang PRIMARY KEY (MaDotCapPhat, MaQuanTrang),
    CONSTRAINT FK_DotQT_Dot FOREIGN KEY (MaDotCapPhat) REFERENCES dbo.DotCapPhat(MaDotCapPhat),
    CONSTRAINT FK_DotQT_QT FOREIGN KEY (MaQuanTrang) REFERENCES dbo.DM_QuanTrang(MaQuanTrang)
);
CREATE TABLE dbo.DotCapPhat_DonVi (
    MaDotCapPhat varchar(15) NOT NULL,
    MaDonVi varchar(10) NOT NULL,
    CONSTRAINT PK_DotCapPhat_DonVi PRIMARY KEY (MaDotCapPhat, MaDonVi),
    CONSTRAINT FK_DotDV_Dot FOREIGN KEY (MaDotCapPhat) REFERENCES dbo.DotCapPhat(MaDotCapPhat),
    CONSTRAINT FK_DotDV_DV FOREIGN KEY (MaDonVi) REFERENCES dbo.DonVi(MaDonVi)
);
CREATE TABLE dbo.BaoCaoCapPhatDonVi (
    MaBaoCao int IDENTITY(1,1) NOT NULL,
    MaDotCapPhat varchar(15) NOT NULL,
    MaDonVi varchar(10) NOT NULL,
    NguoiGui varchar(10) NULL,
    NgayGui datetime2(0) NULL,
    TrangThai nvarchar(30) NOT NULL CONSTRAINT DF_BaoCao_TrangThai DEFAULT (N'Đang lập'),
    LyDoTraLai nvarchar(500) NULL,
    CONSTRAINT PK_BaoCaoCapPhatDonVi PRIMARY KEY (MaBaoCao),
    CONSTRAINT UQ_BaoCao_DotDV UNIQUE (MaDotCapPhat, MaDonVi),
    CONSTRAINT FK_BaoCao_DotDV FOREIGN KEY (MaDotCapPhat, MaDonVi) REFERENCES dbo.DotCapPhat_DonVi(MaDotCapPhat, MaDonVi),
    CONSTRAINT FK_BaoCao_NguoiGui FOREIGN KEY (NguoiGui) REFERENCES dbo.NguoiDung(MaNguoiDung),
    CONSTRAINT CK_BaoCao_TrangThai CHECK (
        (TrangThai = N'Đang lập' AND NguoiGui IS NULL AND NgayGui IS NULL)
        OR (TrangThai IN (N'Đã gửi', N'Đã gộp vào phiếu') AND NguoiGui IS NOT NULL AND NgayGui IS NOT NULL)
    )
);
CREATE TABLE dbo.ChiTietBaoCaoCapPhat (
    MaBaoCao int NOT NULL,
    MaQuanTrang varchar(10) NOT NULL,
    MaQuanNhan varchar(10) NOT NULL,
    SoLuong int NOT NULL,
    CONSTRAINT PK_ChiTietBaoCaoCapPhat PRIMARY KEY (MaBaoCao, MaQuanTrang, MaQuanNhan),
    CONSTRAINT FK_CTBC_BaoCao FOREIGN KEY (MaBaoCao) REFERENCES dbo.BaoCaoCapPhatDonVi(MaBaoCao),
    CONSTRAINT FK_CTBC_QuanTrang FOREIGN KEY (MaQuanTrang) REFERENCES dbo.DM_QuanTrang(MaQuanTrang),
    CONSTRAINT FK_CTBC_QuanNhan FOREIGN KEY (MaQuanNhan) REFERENCES dbo.QuanNhan(MaQuanNhan),
    CONSTRAINT CK_CTBC_SoLuong CHECK (SoLuong > 0)
);

-- V. XUAT KHO VA LICH SU (4 bang)
CREATE TABLE dbo.PhieuXuatKho (
    MaPhieuXuat varchar(15) NOT NULL,
    MaKho varchar(10) NOT NULL,
    MaDotCapPhat varchar(15) NOT NULL,
    MaDonViNhan varchar(10) NULL,
    NgayLap datetime2(0) NOT NULL CONSTRAINT DF_PhieuXuat_NgayLap DEFAULT (SYSDATETIME()),
    NguoiLap varchar(10) NOT NULL,
    NguoiDuyet varchar(10) NULL,
    NgayDuyet datetime2(0) NULL,
    NguoiXuat varchar(10) NULL,
    NgayXuat datetime2(0) NULL,
    LoaiXuat nvarchar(30) NOT NULL CONSTRAINT DF_PhieuXuat_Loai DEFAULT (N'Cấp phát theo đợt'),
    TrangThai nvarchar(30) NOT NULL CONSTRAINT DF_PhieuXuat_TrangThai DEFAULT (N'Chờ duyệt'),
    LyDoTuChoi nvarchar(500) NULL,
    CONSTRAINT PK_PhieuXuatKho PRIMARY KEY (MaPhieuXuat),
    CONSTRAINT UQ_PhieuXuat_Dot UNIQUE (MaDotCapPhat),
    CONSTRAINT FK_PhieuXuat_Dot FOREIGN KEY (MaDotCapPhat) REFERENCES dbo.DotCapPhat(MaDotCapPhat),
    CONSTRAINT FK_PhieuXuat_Kho FOREIGN KEY (MaKho) REFERENCES dbo.KhoHang(MaKho),
    CONSTRAINT FK_PhieuXuat_DonVi FOREIGN KEY (MaDonViNhan) REFERENCES dbo.DonVi(MaDonVi),
    CONSTRAINT FK_PhieuXuat_NguoiLap FOREIGN KEY (NguoiLap) REFERENCES dbo.NguoiDung(MaNguoiDung),
    CONSTRAINT FK_PhieuXuat_NguoiDuyet FOREIGN KEY (NguoiDuyet) REFERENCES dbo.NguoiDung(MaNguoiDung),
    CONSTRAINT FK_PhieuXuat_NguoiXuat FOREIGN KEY (NguoiXuat) REFERENCES dbo.NguoiDung(MaNguoiDung),
    CONSTRAINT CK_PhieuXuat_Gop CHECK (MaDonViNhan IS NULL AND LoaiXuat = N'Cấp phát theo đợt'),
    CONSTRAINT CK_PhieuXuat_TrangThai CHECK (
        (TrangThai = N'Chờ duyệt' AND NguoiDuyet IS NULL AND NgayDuyet IS NULL AND NguoiXuat IS NULL AND NgayXuat IS NULL)
        OR (TrangThai IN (N'Đã duyệt', N'Từ chối') AND NguoiDuyet IS NOT NULL AND NgayDuyet IS NOT NULL AND NguoiXuat IS NULL AND NgayXuat IS NULL)
        OR (TrangThai = N'Đã xuất kho' AND NguoiDuyet IS NOT NULL AND NgayDuyet IS NOT NULL AND NguoiXuat IS NOT NULL AND NgayXuat IS NOT NULL)
    ),
    CONSTRAINT CK_PhieuXuat_TuChoi CHECK ((TrangThai = N'Từ chối' AND LyDoTuChoi IS NOT NULL AND LEN(LTRIM(RTRIM(LyDoTuChoi))) > 0) OR (TrangThai <> N'Từ chối' AND LyDoTuChoi IS NULL)),
    CONSTRAINT CK_PhieuXuat_Nguoi CHECK (NguoiLap <> NguoiDuyet AND NguoiLap <> NguoiXuat AND NguoiDuyet <> NguoiXuat),
    CONSTRAINT CK_PhieuXuat_ThoiGian CHECK (NgayDuyet >= NgayLap AND NgayXuat >= NgayDuyet)
);
CREATE TABLE dbo.ChiTietPhieuXuat (
    MaPhieuXuat varchar(15) NOT NULL,
    MaQuanTrang varchar(10) NOT NULL,
    SoLuong int NOT NULL,
    CONSTRAINT PK_ChiTietPhieuXuat PRIMARY KEY (MaPhieuXuat, MaQuanTrang),
    CONSTRAINT FK_CTPX_PhieuXuat FOREIGN KEY (MaPhieuXuat) REFERENCES dbo.PhieuXuatKho(MaPhieuXuat),
    CONSTRAINT FK_CTPX_QuanTrang FOREIGN KEY (MaQuanTrang) REFERENCES dbo.DM_QuanTrang(MaQuanTrang),
    CONSTRAINT CK_CTPX_SoLuong CHECK (SoLuong > 0)
);
CREATE TABLE dbo.ChiTietPhieuXuat_QuanNhan (
    MaPhieuXuat varchar(15) NOT NULL,
    MaQuanTrang varchar(10) NOT NULL,
    MaQuanNhan varchar(10) NOT NULL,
    MaDonViNhan varchar(10) NOT NULL,
    MaBaoCao int NOT NULL,
    MaKichCo varchar(10) NULL,
    SoLuong int NOT NULL,
    CONSTRAINT PK_ChiTietPhieuXuat_QuanNhan PRIMARY KEY (MaPhieuXuat, MaQuanTrang, MaQuanNhan),
    CONSTRAINT UQ_PhanBo_Nguon UNIQUE (MaBaoCao, MaQuanTrang, MaQuanNhan),
    CONSTRAINT FK_PhanBo_CTPX FOREIGN KEY (MaPhieuXuat, MaQuanTrang) REFERENCES dbo.ChiTietPhieuXuat(MaPhieuXuat, MaQuanTrang),
    CONSTRAINT FK_PhanBo_QuanNhan FOREIGN KEY (MaQuanNhan) REFERENCES dbo.QuanNhan(MaQuanNhan),
    CONSTRAINT FK_PhanBo_DonVi FOREIGN KEY (MaDonViNhan) REFERENCES dbo.DonVi(MaDonVi),
    CONSTRAINT FK_PhanBo_CTBC FOREIGN KEY (MaBaoCao, MaQuanTrang, MaQuanNhan) REFERENCES dbo.ChiTietBaoCaoCapPhat(MaBaoCao, MaQuanTrang, MaQuanNhan),
    CONSTRAINT FK_PhanBo_QTKC FOREIGN KEY (MaQuanTrang, MaKichCo) REFERENCES dbo.QuanTrang_KichCo(MaQuanTrang, MaKichCo),
    CONSTRAINT CK_PhanBo_SoLuong CHECK (SoLuong > 0)
);
CREATE TABLE dbo.CapPhatCaNhan (
    MaCapPhat bigint IDENTITY(1,1) NOT NULL,
    MaPhieuXuat varchar(15) NOT NULL,
    MaQuanTrang varchar(10) NOT NULL,
    MaQuanNhan varchar(10) NOT NULL,
    MaTieuChuan varchar(10) NOT NULL,
    NgayNhan date NOT NULL,
    HanSuDung date NOT NULL,
    TrangThaiSuDung nvarchar(30) NOT NULL CONSTRAINT DF_CapPhat_TrangThai DEFAULT (N'Đang dùng'),
    CONSTRAINT PK_CapPhatCaNhan PRIMARY KEY (MaCapPhat),
    CONSTRAINT UQ_CapPhat_PhanBo UNIQUE (MaPhieuXuat, MaQuanTrang, MaQuanNhan),
    CONSTRAINT FK_CapPhat_PhanBo FOREIGN KEY (MaPhieuXuat, MaQuanTrang, MaQuanNhan) REFERENCES dbo.ChiTietPhieuXuat_QuanNhan(MaPhieuXuat, MaQuanTrang, MaQuanNhan),
    CONSTRAINT FK_CapPhat_TieuChuan FOREIGN KEY (MaTieuChuan) REFERENCES dbo.TieuChuanCapPhat(MaTieuChuan),
    CONSTRAINT CK_CapPhat_Han CHECK (HanSuDung > NgayNhan),
    CONSTRAINT CK_CapPhat_TrangThai CHECK (TrangThaiSuDung IN (N'Đang dùng', N'Hết hạn', N'Đã thu hồi'))
);

-- FK khai bao sau vi DotCapPhat duoc tao sau PhieuNhapKho.
ALTER TABLE dbo.PhieuNhapKho ADD CONSTRAINT FK_PhieuNhap_Dot FOREIGN KEY (MaDotCapPhat) REFERENCES dbo.DotCapPhat(MaDotCapPhat);
CREATE UNIQUE INDEX UX_PhieuNhap_Dot ON dbo.PhieuNhapKho(MaDotCapPhat) WHERE MaDotCapPhat IS NOT NULL;

-- Chi muc theo cac huong truy van thuong dung; PK/UQ da co index rieng.
CREATE INDEX IX_DonVi_Cha ON dbo.DonVi(MaDonViCha);
CREATE INDEX IX_QuanNhan_DonVi ON dbo.QuanNhan(MaDonVi, TrangThai) INCLUDE (MaDoiTuong, HoTen);
CREATE INDEX IX_NguoiDung_DonVi ON dbo.NguoiDung(MaDonVi, MaVaiTro);
CREATE INDEX IX_BaoCao_Dot_TrangThai ON dbo.BaoCaoCapPhatDonVi(MaDotCapPhat, TrangThai) INCLUDE (MaDonVi, NgayGui);
CREATE INDEX IX_CTBC_QuanNhan_QT ON dbo.ChiTietBaoCaoCapPhat(MaQuanNhan, MaQuanTrang) INCLUDE (SoLuong);
CREATE INDEX IX_PhieuNhap_TrangThai ON dbo.PhieuNhapKho(TrangThai, NgayLap);
CREATE INDEX IX_PhieuXuat_TrangThai ON dbo.PhieuXuatKho(TrangThai, NgayLap);
CREATE INDEX IX_PhanBo_DonVi ON dbo.ChiTietPhieuXuat_QuanNhan(MaDonViNhan, MaQuanTrang) INCLUDE (SoLuong, MaKichCo);
CREATE INDEX IX_CapPhat_QuanNhan_QT_Han ON dbo.CapPhatCaNhan(MaQuanNhan, MaQuanTrang, HanSuDung) INCLUDE (NgayNhan, MaTieuChuan, TrangThaiSuDung);
CREATE INDEX IX_CapPhat_TieuChuan ON dbo.CapPhatCaNhan(MaTieuChuan, NgayNhan);

COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
