/* 10 - Kiem thu thu tuc Thu kho (file 09). Chay sau 01..09. Moi ca nam trong giao dich va ROLLBACK: khong de lai thay doi.
   Ket qua: bang cuoi cung, cot KetQua = PASS / FAIL / BO QUA (khong co du lieu phu hop trong du lieu mau).
   Nguoi dung mau: ND02 tro ly, ND03 truong ban, ND04 thu kho. CHUA chay thu tren SQL Server that. */
USE QuanLyQuanTrang24_MayDo;
GO
SET NOCOUNT ON; SET XACT_ABORT ON;
DECLARE @KQ TABLE (STT int, TenCa nvarchar(200), KetQua nvarchar(10), MaLoi int NULL, ChiTiet nvarchar(600) NULL);
DECLARE @pn varchar(15), @px varchar(15), @dot varchar(15), @kho varchar(10), @truoc bigint, @sau bigint, @cong bigint, @n int, @n2 int, @tt nvarchar(30), @ly nvarchar(500);

/* ---- NHAN HANG ---- */
-- 1. Tro ly khong duoc nhan hang (60401)
SELECT TOP 1 @pn = MaPhieuNhap FROM dbo.PhieuNhapKho WHERE TrangThai = N'Đã duyệt';
IF @pn IS NULL INSERT @KQ VALUES (1, N'Trợ lý nhận hàng bị từ chối', N'BO QUA', NULL, N'Không có phiếu nhập đã duyệt');
ELSE BEGIN TRY
    BEGIN TRAN; EXEC dbo.sp_PhieuNhap_NhanHang @MaPhieuNhap = @pn, @NguoiNhan = 'ND02'; ROLLBACK;
    INSERT @KQ VALUES (1, N'Trợ lý nhận hàng bị từ chối', N'FAIL', NULL, N'Lẽ ra phải lỗi 60401');
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (1, N'Trợ lý nhận hàng bị từ chối', CASE WHEN ERROR_NUMBER() = 60401 THEN N'PASS' ELSE N'FAIL' END, ERROR_NUMBER(), ERROR_MESSAGE());
END CATCH;

-- 2. Phieu da nhap kho khong nhan lai (60403)
SET @pn = NULL; SELECT TOP 1 @pn = MaPhieuNhap FROM dbo.PhieuNhapKho WHERE TrangThai = N'Đã nhập kho';
IF @pn IS NULL INSERT @KQ VALUES (2, N'Nhận lại phiếu đã nhập kho', N'BO QUA', NULL, N'Không có phiếu đã nhập kho');
ELSE BEGIN TRY
    BEGIN TRAN; EXEC dbo.sp_PhieuNhap_NhanHang @MaPhieuNhap = @pn, @NguoiNhan = 'ND04'; ROLLBACK;
    INSERT @KQ VALUES (2, N'Nhận lại phiếu đã nhập kho', N'FAIL', NULL, N'Lẽ ra phải lỗi 60403');
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (2, N'Nhận lại phiếu đã nhập kho', CASE WHEN ERROR_NUMBER() = 60403 THEN N'PASS' ELSE N'FAIL' END, ERROR_NUMBER(), ERROR_MESSAGE());
END CATCH;

-- 3. Nhan hang thanh cong: ton kho tang dung tong chi tiet, phieu sang 'Da nhap kho'
SET @pn = NULL; SELECT TOP 1 @pn = MaPhieuNhap, @kho = MaKho FROM dbo.PhieuNhapKho WHERE TrangThai = N'Đã duyệt';
IF @pn IS NULL INSERT @KQ VALUES (3, N'Nhận hàng thành công cộng đúng tồn', N'BO QUA', NULL, N'Không có phiếu nhập đã duyệt');
ELSE BEGIN TRY
    BEGIN TRAN;
    SELECT @truoc = COALESCE(SUM(SoLuong), 0) FROM dbo.TonKho WHERE MaKho = @kho;
    SELECT @cong = SUM(SoLuong) FROM dbo.ChiTietPhieuNhap WHERE MaPhieuNhap = @pn;
    EXEC dbo.sp_PhieuNhap_NhanHang @MaPhieuNhap = @pn, @NguoiNhan = 'ND04';
    SELECT @sau = COALESCE(SUM(SoLuong), 0) FROM dbo.TonKho WHERE MaKho = @kho;
    SELECT @tt = TrangThai FROM dbo.PhieuNhapKho WHERE MaPhieuNhap = @pn;
    ROLLBACK;
    INSERT @KQ VALUES (3, N'Nhận hàng thành công cộng đúng tồn', CASE WHEN @sau - @truoc = @cong AND @tt = N'Đã nhập kho' THEN N'PASS' ELSE N'FAIL' END, NULL,
        @pn + N': tồn kho ' + @kho + N' ' + CONVERT(nvarchar(20), @truoc) + N' -> ' + CONVERT(nvarchar(20), @sau) + N', cộng ' + CONVERT(nvarchar(20), @cong) + N', trạng thái ' + @tt);
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (3, N'Nhận hàng thành công cộng đúng tồn', N'FAIL', ERROR_NUMBER(), ERROR_MESSAGE());
END CATCH;

/* ---- XUAT KHO ---- */
-- 4. Tro ly khong duoc xuat kho (60411)
SET @px = NULL; SELECT TOP 1 @px = MaPhieuXuat FROM dbo.PhieuXuatKho WHERE TrangThai = N'Đã duyệt';
IF @px IS NULL INSERT @KQ VALUES (4, N'Trợ lý xuất kho bị từ chối', N'BO QUA', NULL, N'Không có phiếu xuất đã duyệt');
ELSE BEGIN TRY
    BEGIN TRAN; EXEC dbo.sp_PhieuXuat_XuatKho @MaPhieuXuat = @px, @NguoiXuat = 'ND02'; ROLLBACK;
    INSERT @KQ VALUES (4, N'Trợ lý xuất kho bị từ chối', N'FAIL', NULL, N'Lẽ ra phải lỗi 60411');
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (4, N'Trợ lý xuất kho bị từ chối', CASE WHEN ERROR_NUMBER() = 60411 THEN N'PASS' ELSE N'FAIL' END, ERROR_NUMBER(), ERROR_MESSAGE());
END CATCH;

-- 5. Phieu chua duyet khong xuat duoc (60413)
SET @px = NULL; SELECT TOP 1 @px = MaPhieuXuat FROM dbo.PhieuXuatKho WHERE TrangThai = N'Chờ duyệt';
IF @px IS NULL INSERT @KQ VALUES (5, N'Xuất phiếu chưa duyệt', N'BO QUA', NULL, N'Không có phiếu xuất chờ duyệt');
ELSE BEGIN TRY
    BEGIN TRAN; EXEC dbo.sp_PhieuXuat_XuatKho @MaPhieuXuat = @px, @NguoiXuat = 'ND04'; ROLLBACK;
    INSERT @KQ VALUES (5, N'Xuất phiếu chưa duyệt', N'FAIL', NULL, N'Lẽ ra phải lỗi 60413');
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (5, N'Xuất phiếu chưa duyệt', CASE WHEN ERROR_NUMBER() = 60413 THEN N'PASS' ELSE N'FAIL' END, ERROR_NUMBER(), ERROR_MESSAGE());
END CATCH;

-- 6. Ton kho bang 0 thi xuat bi tu choi va hoan tac (60417; 60416 neu thieu thong so co)
SET @px = NULL; SELECT TOP 1 @px = MaPhieuXuat, @kho = MaKho FROM dbo.PhieuXuatKho WHERE TrangThai = N'Đã duyệt';
IF @px IS NULL INSERT @KQ VALUES (6, N'Xuất khi tồn không đủ', N'BO QUA', NULL, N'Không có phiếu xuất đã duyệt');
ELSE BEGIN TRY
    BEGIN TRAN;
    UPDATE dbo.TonKho SET SoLuong = 0 WHERE MaKho = @kho;
    EXEC dbo.sp_PhieuXuat_XuatKho @MaPhieuXuat = @px, @NguoiXuat = 'ND04';
    ROLLBACK;
    INSERT @KQ VALUES (6, N'Xuất khi tồn không đủ', N'FAIL', NULL, N'Lẽ ra phải lỗi 60417');
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (6, N'Xuất khi tồn không đủ', CASE WHEN ERROR_NUMBER() IN (60416, 60417) THEN N'PASS' ELSE N'FAIL' END, ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 500));
END CATCH;

-- 7. Xuat thanh cong khi ton du: nap ton du roi xuat; kiem tra tru ton, trang thai, so dong lich su cap phat
SET @px = NULL; SELECT TOP 1 @px = MaPhieuXuat, @kho = MaKho FROM dbo.PhieuXuatKho WHERE TrangThai = N'Đã duyệt' AND MaPhieuXuat IN (SELECT MaPhieuXuat FROM dbo.PhieuXuatKho p JOIN dbo.DotCapPhat d ON d.MaDotCapPhat = p.MaDotCapPhat WHERE d.LoaiDot = N'Định kỳ');
IF @px IS NULL INSERT @KQ VALUES (7, N'Xuất thành công trừ tồn và ghi lịch sử', N'BO QUA', NULL, N'Không có phiếu xuất định kỳ đã duyệt');
ELSE BEGIN TRY
    BEGIN TRAN;
    UPDATE dbo.TonKho SET SoLuong = SoLuong + 100000 WHERE MaKho = @kho;      -- chi trong giao dich nay, se ROLLBACK
    SELECT @truoc = SUM(SoLuong) FROM dbo.TonKho WHERE MaKho = @kho;
    SELECT @cong = SUM(SoLuong) FROM dbo.ChiTietPhieuXuat_QuanNhan WHERE MaPhieuXuat = @px;
    SELECT @n = COUNT(*) FROM dbo.ChiTietPhieuXuat_QuanNhan WHERE MaPhieuXuat = @px;
    EXEC dbo.sp_PhieuXuat_XuatKho @MaPhieuXuat = @px, @NguoiXuat = 'ND04';
    SELECT @sau = SUM(SoLuong) FROM dbo.TonKho WHERE MaKho = @kho;
    SELECT @n2 = COUNT(*) FROM dbo.CapPhatCaNhan WHERE MaPhieuXuat = @px;
    SELECT @tt = TrangThai FROM dbo.PhieuXuatKho WHERE MaPhieuXuat = @px;
    ROLLBACK;
    INSERT @KQ VALUES (7, N'Xuất thành công trừ tồn và ghi lịch sử', CASE WHEN @truoc - @sau = @cong AND @n2 = @n AND @tt = N'Đã xuất kho' THEN N'PASS' ELSE N'FAIL' END, NULL,
        @px + N': tồn giảm ' + CONVERT(nvarchar(20), @truoc - @sau) + N'/' + CONVERT(nvarchar(20), @cong) + N', lịch sử ' + CONVERT(nvarchar(20), @n2) + N'/' + CONVERT(nvarchar(20), @n) + N', trạng thái ' + @tt);
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (7, N'Xuất thành công trừ tồn và ghi lịch sử', N'FAIL', ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 500));
END CATCH;

/* ---- DONG DOT ---- */
-- 8. Tro ly khong duoc dong dot (60421)
SET @dot = NULL; SELECT TOP 1 @dot = MaDotCapPhat FROM dbo.DotCapPhat WHERE TrangThai = N'Đã lập phiếu';
IF @dot IS NULL INSERT @KQ VALUES (8, N'Trợ lý đóng đợt bị từ chối', N'BO QUA', NULL, N'Không có đợt đã lập phiếu');
ELSE BEGIN TRY
    BEGIN TRAN; EXEC dbo.sp_Dot_Dong @MaDotCapPhat = @dot, @NguoiThucHien = 'ND02'; ROLLBACK;
    INSERT @KQ VALUES (8, N'Trợ lý đóng đợt bị từ chối', N'FAIL', NULL, N'Lẽ ra phải lỗi 60421');
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (8, N'Trợ lý đóng đợt bị từ chối', CASE WHEN ERROR_NUMBER() = 60421 THEN N'PASS' ELSE N'FAIL' END, ERROR_NUMBER(), ERROR_MESSAGE());
END CATCH;

-- 9. Dot cho duyet khong dong duoc (60429)
SET @dot = NULL; SELECT TOP 1 @dot = MaDotCapPhat FROM dbo.DotCapPhat WHERE TrangThai = N'Chờ duyệt';
IF @dot IS NULL INSERT @KQ VALUES (9, N'Đóng đợt chờ duyệt', N'BO QUA', NULL, N'Không có đợt chờ duyệt');
ELSE BEGIN TRY
    BEGIN TRAN; EXEC dbo.sp_Dot_Dong @MaDotCapPhat = @dot, @NguoiThucHien = 'ND04'; ROLLBACK;
    INSERT @KQ VALUES (9, N'Đóng đợt chờ duyệt', N'FAIL', NULL, N'Lẽ ra phải lỗi 60429');
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (9, N'Đóng đợt chờ duyệt', CASE WHEN ERROR_NUMBER() = 60429 THEN N'PASS' ELSE N'FAIL' END, ERROR_NUMBER(), ERROR_MESSAGE());
END CATCH;

-- 10. Dot da lap phieu nhung phieu xuat chua xuat kho khong dong duoc (60423)
SET @dot = NULL;
SELECT TOP 1 @dot = d.MaDotCapPhat FROM dbo.DotCapPhat d
WHERE d.TrangThai = N'Đã lập phiếu' AND NOT EXISTS (SELECT 1 FROM dbo.PhieuXuatKho x WHERE x.MaDotCapPhat = d.MaDotCapPhat AND x.TrangThai = N'Đã xuất kho');
IF @dot IS NULL INSERT @KQ VALUES (10, N'Đóng đợt khi chưa xuất kho', N'BO QUA', NULL, N'Không có đợt đã lập phiếu chưa xuất kho');
ELSE BEGIN TRY
    BEGIN TRAN; EXEC dbo.sp_Dot_Dong @MaDotCapPhat = @dot, @NguoiThucHien = 'ND04'; ROLLBACK;
    INSERT @KQ VALUES (10, N'Đóng đợt khi chưa xuất kho', N'FAIL', NULL, N'Lẽ ra phải lỗi 60423');
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (10, N'Đóng đợt khi chưa xuất kho', CASE WHEN ERROR_NUMBER() = 60423 THEN N'PASS' ELSE N'FAIL' END, ERROR_NUMBER(), ERROR_MESSAGE());
END CATCH;

-- 11. Dong dot thanh cong: dot da lap phieu, phieu xuat da xuat (may do: da nhap kho). Lech nhap-xuat thi 60425 cung la ket qua dung.
SET @dot = NULL;
SELECT TOP 1 @dot = d.MaDotCapPhat FROM dbo.DotCapPhat d
WHERE d.TrangThai = N'Đã lập phiếu' AND EXISTS (SELECT 1 FROM dbo.PhieuXuatKho x WHERE x.MaDotCapPhat = d.MaDotCapPhat AND x.TrangThai = N'Đã xuất kho')
ORDER BY d.LoaiDot DESC;
IF @dot IS NULL INSERT @KQ VALUES (11, N'Đóng đợt đủ điều kiện', N'BO QUA', NULL, N'Không có đợt đủ điều kiện đóng trong dữ liệu mẫu');
ELSE BEGIN TRY
    BEGIN TRAN; EXEC dbo.sp_Dot_Dong @MaDotCapPhat = @dot, @NguoiThucHien = 'ND04';
    SELECT @tt = TrangThai, @ly = LyDoDong FROM dbo.DotCapPhat WHERE MaDotCapPhat = @dot; ROLLBACK;
    INSERT @KQ VALUES (11, N'Đóng đợt đủ điều kiện', CASE WHEN @tt = N'Đã đóng' AND LEN(@ly) > 0 THEN N'PASS' ELSE N'FAIL' END, NULL, @dot + N': ' + @tt + N' | ' + @ly);
END TRY BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    INSERT @KQ VALUES (11, N'Đóng đợt đủ điều kiện', CASE WHEN ERROR_NUMBER() = 60425 THEN N'PASS' ELSE N'FAIL' END, ERROR_NUMBER(), LEFT(ERROR_MESSAGE(), 500));
END CATCH;

SELECT STT, TenCa, KetQua, MaLoi, ChiTiet FROM @KQ ORDER BY STT;
SELECT SUM(CASE WHEN KetQua = N'PASS' THEN 1 ELSE 0 END) AS SoPass, SUM(CASE WHEN KetQua = N'FAIL' THEN 1 ELSE 0 END) AS SoFail, SUM(CASE WHEN KetQua = N'BO QUA' THEN 1 ELSE 0 END) AS SoBoQua FROM @KQ;
IF EXISTS (SELECT 1 FROM @KQ WHERE KetQua = N'FAIL') THROW 50199, N'Có ca kiểm thử Thủ kho thất bại, xem bảng kết quả.', 1;
GO
