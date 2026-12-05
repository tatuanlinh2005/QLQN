/* Kiem thu rang buoc nen (khong phai test workflow).
   Chay tren CSDL demo moi, sau 01-04. Moi ca dung transaction va rollback.
   Khong tao du lieu mau nghiep vu ben vung; NOT_A_LOGIN_HASH chi la placeholder test.
   SQL Server chua duoc thuc thi trong moi truong tao file.
*/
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
IF @@TRANCOUNT <> 0 THROW 50110, N'Chạy kiểm thử ngoài giao dịch đang mở.', 1;
IF EXISTS (SELECT 1 FROM dbo.DonVi) OR EXISTS (SELECT 1 FROM dbo.DM_QuanTrang) OR EXISTS (SELECT 1 FROM dbo.NguoiDung)
    THROW 50111, N'Chỉ chạy file kiểm thử này trên CSDL mới chưa có dữ liệu nghiệp vụ.', 1;
DECLARE @KetQua TABLE (STT int, KichBan nvarchar(150), KetQua nvarchar(20), MaLoi int NULL, ThongBao nvarchar(4000) NULL);

-- 1. Số đo âm
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
    UPDATE dbo.QuanNhan SET Vong1=-1 WHERE MaQuanNhan='TESTQN';
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (1,N'Số đo âm',N'FAIL',NULL,N'Lẽ ra phải từ chối.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (1,N'Số đo âm',CASE WHEN ERROR_NUMBER()=547 THEN N'PASS' ELSE N'FAIL' END,ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 2. Tiêu chuẩn giao nhau tại ngày biên
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
    INSERT dbo.TieuChuanCapPhat(MaTieuChuan,MaQuanTrang,MaDoiTuong,SoLuongDinhMuc,NienHan,TuNgay,DenNgay) VALUES ('TESTTC1','TESTQT','TESTDT',1,12,'20260101','20260131');
    INSERT dbo.TieuChuanCapPhat(MaTieuChuan,MaQuanTrang,MaDoiTuong,SoLuongDinhMuc,NienHan,TuNgay,DenNgay) VALUES ('TESTTC2','TESTQT','TESTDT',1,12,'20260131',NULL);
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (2,N'Tiêu chuẩn giao nhau tại ngày biên',N'FAIL',NULL,N'Lẽ ra phải từ chối.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (2,N'Tiêu chuẩn giao nhau tại ngày biên',CASE WHEN ERROR_NUMBER()=50002 THEN N'PASS' ELSE N'FAIL' END,ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 3. Không dùng KC_MD trong kích cỡ cá nhân thường
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
    INSERT dbo.ThongSoQuanNhan(MaQuanNhan,MaQuanTrang,MaKichCo) VALUES ('TESTQN','TESTQT','KC_MD');
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (3,N'Không dùng KC_MD trong kích cỡ cá nhân thường',N'FAIL',NULL,N'Lẽ ra phải từ chối.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (3,N'Không dùng KC_MD trong kích cỡ cá nhân thường',CASE WHEN ERROR_NUMBER()=547 THEN N'PASS' ELSE N'FAIL' END,ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 4. Đợt may đo thiếu nhà cung cấp
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
    INSERT dbo.DotCapPhat(MaDotCapPhat,TenDot,MaKho,NguoiTao,HanTongHop,NgayHenCapPhat,LoaiDot)
    VALUES ('TESTDCP',N'Đợt kiểm thử','TESTKH','TESTTL','99991230','99991231',N'May đo');
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (4,N'Đợt may đo thiếu nhà cung cấp',N'FAIL',NULL,N'Lẽ ra phải từ chối.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (4,N'Đợt may đo thiếu nhà cung cấp',CASE WHEN ERROR_NUMBER()=547 THEN N'PASS' ELSE N'FAIL' END,ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 5. Phiếu nhập may đo sai nhà cung cấp
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
        INSERT dbo.DotCapPhat(MaDotCapPhat,TenDot,MaKho,NguoiTao,NgayTao,NguoiDuyetKeHoach,NgayDuyetKeHoach,HanTongHop,NgayHenCapPhat,LoaiDot,TrangThai,MaNhaCungCap,NgayChotNhuCau,NgayGuiDanhSachMay,NgayBaoMayXong)
    VALUES ('TESTDCP',N'Đợt kiểm thử','TESTKH','TESTTL','20260101','TESTTB','20260102','20260110','20260120',N'May đo',N'Đang may','TESTNCC','20260110','20260111','20260111');
    INSERT dbo.PhieuNhapKho(MaPhieuNhap,MaKho,MaNhaCungCap,NguoiLap,NgayLap,LoaiNhap,MaDotCapPhat)
    VALUES ('TESTPN','TESTKH','TESTNCC2','TESTTL','20260112',N'May đo','TESTDCP');
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (5,N'Phiếu nhập may đo sai nhà cung cấp',N'FAIL',NULL,N'Lẽ ra phải từ chối.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (5,N'Phiếu nhập may đo sai nhà cung cấp',CASE WHEN ERROR_NUMBER()=50007 THEN N'PASS' ELSE N'FAIL' END,ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 6. Hai phiếu nhập cho cùng đợt may đo
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
        INSERT dbo.DotCapPhat(MaDotCapPhat,TenDot,MaKho,NguoiTao,NgayTao,NguoiDuyetKeHoach,NgayDuyetKeHoach,HanTongHop,NgayHenCapPhat,LoaiDot,TrangThai,MaNhaCungCap,NgayChotNhuCau,NgayGuiDanhSachMay,NgayBaoMayXong)
    VALUES ('TESTDCP',N'Đợt kiểm thử','TESTKH','TESTTL','20260101','TESTTB','20260102','20260110','20260120',N'May đo',N'Đang may','TESTNCC','20260110','20260111','20260111');
    INSERT dbo.PhieuNhapKho(MaPhieuNhap,MaKho,MaNhaCungCap,NguoiLap,NgayLap,LoaiNhap,MaDotCapPhat)
    VALUES ('TESTPN','TESTKH','TESTNCC','TESTTL','20260112',N'May đo','TESTDCP');
    INSERT dbo.PhieuNhapKho(MaPhieuNhap,MaKho,MaNhaCungCap,NguoiLap,NgayLap,LoaiNhap,MaDotCapPhat)
    VALUES ('TESTPN2','TESTKH','TESTNCC','TESTTL','20260112',N'May đo','TESTDCP');
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (6,N'Hai phiếu nhập cho cùng đợt may đo',N'FAIL',NULL,N'Lẽ ra phải từ chối.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (6,N'Hai phiếu nhập cho cùng đợt may đo',CASE WHEN ERROR_NUMBER()=2601 THEN N'PASS' ELSE N'FAIL' END,ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 7. Nhập thường không dùng KC_MD
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
    INSERT dbo.PhieuNhapKho(MaPhieuNhap,MaKho,MaNhaCungCap,NguoiLap,LoaiNhap) VALUES ('TESTPN','TESTKH','TESTNCC','TESTTL',N'Thường');
    INSERT dbo.ChiTietPhieuNhap(MaPhieuNhap,MaQuanTrang,MaKichCo,SoLuong) VALUES ('TESTPN','TESTQT','KC_MD',1);
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (7,N'Nhập thường không dùng KC_MD',N'FAIL',NULL,N'Lẽ ra phải từ chối.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (7,N'Nhập thường không dùng KC_MD',CASE WHEN ERROR_NUMBER()=50010 THEN N'PASS' ELSE N'FAIL' END,ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 8. Hai phiếu nhập thường không bị giới hạn bởi NULL
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
    INSERT dbo.PhieuNhapKho(MaPhieuNhap,MaKho,MaNhaCungCap,NguoiLap,LoaiNhap) VALUES ('TESTPN','TESTKH','TESTNCC','TESTTL',N'Thường'),('TESTPN2','TESTKH','TESTNCC','TESTTL',N'Thường');
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (8,N'Hai phiếu nhập thường không bị giới hạn bởi NULL',N'PASS',NULL,N'Thao tác hợp lệ.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (8,N'Hai phiếu nhập thường không bị giới hạn bởi NULL',N'FAIL',ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 9. Hai tiêu chuẩn liền kề không chồng lấn
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
    INSERT dbo.TieuChuanCapPhat(MaTieuChuan,MaQuanTrang,MaDoiTuong,SoLuongDinhMuc,NienHan,TuNgay,DenNgay) VALUES ('TESTTC1','TESTQT','TESTDT',1,12,'20260101','20260131'),('TESTTC2','TESTQT','TESTDT',1,12,'20260201',NULL);
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (9,N'Hai tiêu chuẩn liền kề không chồng lấn',N'PASS',NULL,N'Thao tác hợp lệ.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (9,N'Hai tiêu chuẩn liền kề không chồng lấn',N'FAIL',ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 10. Phiếu nhập may đo khi đợt chưa có thông báo may xong
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
        INSERT dbo.DotCapPhat(MaDotCapPhat,TenDot,MaKho,NguoiTao,NgayTao,NguoiDuyetKeHoach,NgayDuyetKeHoach,HanTongHop,NgayHenCapPhat,LoaiDot,TrangThai,MaNhaCungCap,NgayChotNhuCau,NgayGuiDanhSachMay)
    VALUES ('TESTDCP',N'Đợt kiểm thử','TESTKH','TESTTL','20260101','TESTTB','20260102','20260110','20260120',N'May đo',N'Đang may','TESTNCC','20260110','20260111');
    INSERT dbo.PhieuNhapKho(MaPhieuNhap,MaKho,MaNhaCungCap,NguoiLap,NgayLap,LoaiNhap,MaDotCapPhat)
    VALUES ('TESTPN','TESTKH','TESTNCC','TESTTL','20260112',N'May đo','TESTDCP');
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (10,N'Phiếu nhập may đo khi đợt chưa có thông báo may xong',N'FAIL',NULL,N'Lẽ ra phải từ chối.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (10,N'Phiếu nhập may đo khi đợt chưa có thông báo may xong',CASE WHEN ERROR_NUMBER()=50007 THEN N'PASS' ELSE N'FAIL' END,ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

-- 11. Ngày báo xong trước ngày gửi danh sách may
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.DonVi(MaDonVi,TenDonVi,CapDonVi) VALUES ('TESTDV',N'Đơn vị kiểm thử',N'Đơn vị');
    INSERT dbo.DM_DoiTuong(MaDoiTuong,TenDoiTuong) VALUES ('TESTDT',N'Đối tượng kiểm thử');
    INSERT dbo.QuanNhan(MaQuanNhan,HoTen,MaDonVi,MaDoiTuong,Vong1) VALUES ('TESTQN',N'Quân nhân kiểm thử','TESTDV','TESTDT',90);
    INSERT dbo.NguoiDung(MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi) VALUES
        ('TESTTL','test_tl','NOT_A_LOGIN_HASH',N'Trợ lý kiểm thử','VT_TLQN','TESTDV'),
        ('TESTTB','test_tb','NOT_A_LOGIN_HASH',N'Trưởng ban kiểm thử','VT_TBQN','TESTDV');
    INSERT dbo.DM_QuanTrang(MaQuanTrang,TenQuanTrang,DonViTinh,CoKichCo) VALUES ('TESTQT',N'Áo kiểm thử',N'Cái',1);
    INSERT dbo.QuanTrang_KichCo(MaQuanTrang,MaKichCo) VALUES ('TESTQT','KC_MD');
    INSERT dbo.KhoHang(MaKho,TenKho) VALUES ('TESTKH',N'Kho kiểm thử');
    INSERT dbo.NhaCungCap(MaNhaCungCap,TenNhaCungCap) VALUES ('TESTNCC',N'NCC kiểm thử 1'),('TESTNCC2',N'NCC kiểm thử 2');
        INSERT dbo.DotCapPhat(MaDotCapPhat,TenDot,MaKho,NguoiTao,NgayTao,NguoiDuyetKeHoach,NgayDuyetKeHoach,HanTongHop,NgayHenCapPhat,LoaiDot,TrangThai,MaNhaCungCap,NgayChotNhuCau,NgayGuiDanhSachMay,NgayBaoMayXong)
    VALUES ('TESTDCP',N'Đợt kiểm thử','TESTKH','TESTTL','20260101','TESTTB','20260102','20260110','20260120',N'May đo',N'Đang may','TESTNCC','20260110','20260111','20260110');
    ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (11,N'Ngày báo xong trước ngày gửi danh sách may',N'FAIL',NULL,N'Lẽ ra phải từ chối.');
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    INSERT @KetQua VALUES (11,N'Ngày báo xong trước ngày gửi danh sách may',CASE WHEN ERROR_NUMBER()=547 THEN N'PASS' ELSE N'FAIL' END,ERROR_NUMBER(),ERROR_MESSAGE());
END CATCH;

SELECT STT,KichBan,KetQua,MaLoi,ThongBao FROM @KetQua ORDER BY STT;
IF EXISTS (SELECT 1 FROM @KetQua WHERE KetQua=N'FAIL') THROW 50112,N'Có ca kiểm thử chưa đạt.',1;
GO
