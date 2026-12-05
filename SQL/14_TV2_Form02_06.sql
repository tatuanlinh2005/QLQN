/* TV2: hoàn thiện nghiệp vụ. Chạy sau 08,09,11,13. Không xóa dữ liệu. */
USE QuanLyQuanTrang24_MayDo;
GO
CREATE OR ALTER FUNCTION dbo.fn_QuyenHuongConLai (@MaQuanNhan varchar(10), @MaQuanTrang varchar(10), @Ngay date)
RETURNS int AS
BEGIN
    DECLARE @DinhMuc int, @DaCap int;
    SELECT @DinhMuc=t.SoLuongDinhMuc FROM dbo.QuanNhan q
    CROSS APPLY dbo.fn_TieuChuanHieuLuc(@MaQuanTrang,q.MaDoiTuong,@Ngay) t
    WHERE q.MaQuanNhan=@MaQuanNhan;
    SELECT @DaCap=COALESCE(SUM(a.SoLuong),0) FROM dbo.CapPhatCaNhan h
    JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat=h.MaPhieuXuat AND a.MaQuanTrang=h.MaQuanTrang AND a.MaQuanNhan=h.MaQuanNhan
    JOIN dbo.PhieuXuatKho p ON p.MaPhieuXuat=h.MaPhieuXuat AND p.TrangThai=N'Đã xuất kho'
    WHERE h.MaQuanNhan=@MaQuanNhan AND h.MaQuanTrang=@MaQuanTrang AND h.NgayNhan<=@Ngay AND h.HanSuDung>@Ngay AND h.TrangThaiSuDung<>N'Đã thu hồi';
    RETURN CASE WHEN ISNULL(@DinhMuc,0)>@DaCap THEN @DinhMuc-@DaCap ELSE 0 END;
END;
GO
-- Dùng chung cho các giao dịch TV2. Khóa trong transaction của SP gọi.
CREATE OR ALTER PROCEDURE dbo.sp_TV2_KiemQuyen @Nguoi varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung=@Nguoi AND MaVaiTro='VT_TLQN' AND TrangThai=1)
        THROW 60601,N'Chỉ Trợ lý quân nhu đang hoạt động được thực hiện.',1;
END;
GO
-- Nguồn xác định duy nhất theo MaBaoCao, không suy đơn vị từ hồ sơ hiện tại.
CREATE OR ALTER VIEW dbo.vw_TV2_NguonNhuCau AS
SELECT b.MaDotCapPhat,b.MaBaoCao,b.MaDonVi,b.TrangThai AS TrangThaiBaoCao,c.MaQuanNhan,c.MaQuanTrang,c.SoLuong
FROM dbo.BaoCaoCapPhatDonVi b JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao=b.MaBaoCao
WHERE b.TrangThai IN(N'Đã gửi',N'Đã gộp vào phiếu');
GO
-- Cần transaction của SP gọi. Khóa nguồn/đợt cho tới commit. App lock tuần tự hóa các lần chốt TV2.
CREATE OR ALTER PROCEDURE dbo.sp_TV2_KiemNguon @MaDotCapPhat varchar(15), @ChotMoi bit
AS
BEGIN
    SET NOCOUNT ON;
    IF @@TRANCOUNT=0 THROW 60602,N'Kiểm tra nguồn phải trong giao dịch.',1;
    DECLARE @Lock int, @Loai nvarchar(30), @TT nvarchar(30), @Han date, @Chot datetime2(0), @Ngay date=CONVERT(date,SYSDATETIME());
    EXEC @Lock=sys.sp_getapplock @Resource=N'QLQT_TV2_CHOT', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
    IF @Lock<0 THROW 60603,N'Đang có giao dịch chốt khác, hãy thử lại.',1;
    SELECT @Loai=LoaiDot,@TT=TrangThai,@Han=HanTongHop,@Chot=NgayChotNhuCau FROM dbo.DotCapPhat WITH(UPDLOCK,HOLDLOCK) WHERE MaDotCapPhat=@MaDotCapPhat;
    IF @TT IS NULL THROW 60604,N'Không tìm thấy đợt.',1;
    -- Giữ khóa tất cả báo cáo (kể cả báo cáo rỗng) và phạm vi liên quan.
    DECLARE @n bigint;
    SELECT @n=COUNT_BIG(*) FROM dbo.BaoCaoCapPhatDonVi WITH(UPDLOCK,HOLDLOCK) WHERE MaDotCapPhat=@MaDotCapPhat;
    SELECT @n=COUNT_BIG(*) FROM dbo.DotCapPhat_DonVi WITH(UPDLOCK,HOLDLOCK) WHERE MaDotCapPhat=@MaDotCapPhat;
    IF @ChotMoi=1
    BEGIN
        IF @TT<>N'Đang mở' OR @Chot IS NOT NULL THROW 60605,N'Đợt không còn mở để chốt.',1;
        IF @Ngay<=@Han AND EXISTS(SELECT 1 FROM dbo.DotCapPhat_DonVi v WHERE v.MaDotCapPhat=@MaDotCapPhat AND NOT EXISTS(SELECT 1 FROM dbo.BaoCaoCapPhatDonVi b WHERE b.MaDotCapPhat=v.MaDotCapPhat AND b.MaDonVi=v.MaDonVi AND b.TrangThai=N'Đã gửi'))
            THROW 60606,N'Chưa đủ báo cáo và chưa hết hạn tổng hợp.',1;
    END
    ELSE IF @Chot IS NULL THROW 60607,N'Nhu cầu chưa được chốt.',1;
    IF NOT EXISTS(SELECT 1 FROM dbo.vw_TV2_NguonNhuCau WHERE MaDotCapPhat=@MaDotCapPhat) THROW 60608,N'Không có nhu cầu dương.',1;
    IF EXISTS(SELECT MaQuanNhan,MaQuanTrang FROM dbo.vw_TV2_NguonNhuCau WHERE MaDotCapPhat=@MaDotCapPhat GROUP BY MaQuanNhan,MaQuanTrang HAVING COUNT(*)>1) THROW 60609,N'Trùng quân nhân và mặt hàng trong nguồn.',1;
    IF EXISTS(SELECT 1 FROM dbo.vw_TV2_NguonNhuCau n JOIN dbo.QuanNhan q WITH(UPDLOCK,HOLDLOCK) ON q.MaQuanNhan=n.MaQuanNhan JOIN dbo.DM_QuanTrang t ON t.MaQuanTrang=n.MaQuanTrang
       WHERE n.MaDotCapPhat=@MaDotCapPhat AND (q.TrangThai=0 OR q.MaDonVi<>n.MaDonVi OR t.TrangThai=0 OR n.SoLuong<=0 OR NOT EXISTS(SELECT 1 FROM dbo.DotCapPhat_QuanTrang v WHERE v.MaDotCapPhat=n.MaDotCapPhat AND v.MaQuanTrang=n.MaQuanTrang)))
       THROW 60610,N'Nguồn sai phạm vi hoặc hồ sơ không hoạt động.',1;
    IF EXISTS(SELECT 1 FROM dbo.vw_TV2_NguonNhuCau n WHERE n.MaDotCapPhat=@MaDotCapPhat AND n.SoLuong>dbo.fn_QuyenHuongConLai(n.MaQuanNhan,n.MaQuanTrang,@Ngay)) THROW 60611,N'Nhu cầu vượt quyền hưởng hiện tại.',1;
    IF EXISTS(SELECT 1 FROM dbo.vw_TV2_NguonNhuCau n JOIN dbo.vw_TV2_NguonNhuCau m ON m.MaQuanNhan=n.MaQuanNhan AND m.MaQuanTrang=n.MaQuanTrang AND m.MaDotCapPhat<>n.MaDotCapPhat
       JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=m.MaDotCapPhat
       WHERE n.MaDotCapPhat=@MaDotCapPhat AND d.NgayChotNhuCau IS NOT NULL AND d.TrangThai<>N'Đã đóng' AND NOT EXISTS(SELECT 1 FROM dbo.PhieuXuatKho p WHERE p.MaDotCapPhat=d.MaDotCapPhat AND p.TrangThai=N'Đã xuất kho')) THROW 60612,N'Trùng nhu cầu đang chốt ở đợt khác.',1;
    IF @Loai=N'May đo' AND EXISTS(SELECT 1 FROM dbo.vw_TV2_NguonNhuCau n JOIN dbo.QuanNhan q ON q.MaQuanNhan=n.MaQuanNhan WHERE n.MaDotCapPhat=@MaDotCapPhat AND (ISNULL(q.Vong1,0)<=0 OR ISNULL(q.Vong2,0)<=0 OR ISNULL(q.Vong3,0)<=0 OR ISNULL(q.RongVai,0)<=0 OR ISNULL(q.ChieuDaiTay,0)<=0 OR ISNULL(q.ChieuDaiChan,0)<=0 OR ISNULL(q.ChieuDaiThanTren,0)<=0 OR NOT EXISTS(SELECT 1 FROM dbo.QuanTrang_KichCo c WHERE c.MaQuanTrang=n.MaQuanTrang AND c.MaKichCo='KC_MD'))) THROW 60613,N'Thiếu số đo hoặc mặt hàng không hỗ trợ may đo.',1;
    IF @Loai=N'Định kỳ' AND EXISTS(SELECT 1 FROM dbo.vw_TV2_NguonNhuCau n JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang=n.MaQuanTrang WHERE n.MaDotCapPhat=@MaDotCapPhat AND q.CoKichCo=1 AND NOT EXISTS(SELECT 1 FROM dbo.ThongSoQuanNhan s WHERE s.MaQuanNhan=n.MaQuanNhan AND s.MaQuanTrang=n.MaQuanTrang AND s.MaKichCo NOT IN('KC_MD','KC00'))) THROW 60614,N'Quân nhân chưa khai kích cỡ hợp lệ.',1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_TraLai @MaBaoCao int,@LyDo nvarchar(500),@NguoiThucHien varchar(10)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        EXEC dbo.sp_TV2_KiemQuyen @NguoiThucHien;
        IF NULLIF(LTRIM(RTRIM(@LyDo)),N'') IS NULL THROW 60615,N'Phải ghi lý do trả báo cáo.',1;
        DECLARE @Dot varchar(15); SELECT @Dot=MaDotCapPhat FROM dbo.BaoCaoCapPhatDonVi WHERE MaBaoCao=@MaBaoCao;
        IF NOT EXISTS(SELECT 1 FROM dbo.DotCapPhat WITH(UPDLOCK,HOLDLOCK) WHERE MaDotCapPhat=@Dot AND TrangThai=N'Đang mở' AND NgayChotNhuCau IS NULL) THROW 60616,N'Đợt không còn mở để trả báo cáo.',1;
        UPDATE dbo.BaoCaoCapPhatDonVi SET TrangThai=N'Đang lập',NguoiGui=NULL,NgayGui=NULL,LyDoTraLai=LTRIM(RTRIM(@LyDo)) WHERE MaBaoCao=@MaBaoCao AND TrangThai=N'Đã gửi';
        IF @@ROWCOUNT<>1 THROW 60617,N'Chỉ trả báo cáo đã gửi.',1;
        COMMIT;
    END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Dot_ChotNhuCau @MaDotCapPhat varchar(15),@NguoiThucHien varchar(10)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        EXEC dbo.sp_TV2_KiemQuyen @NguoiThucHien;
        EXEC dbo.sp_TV2_KiemNguon @MaDotCapPhat,1;
        UPDATE dbo.DotCapPhat SET TrangThai=N'Đang may',NgayChotNhuCau=SYSDATETIME() WHERE MaDotCapPhat=@MaDotCapPhat AND LoaiDot=N'May đo' AND TrangThai=N'Đang mở';
        IF @@ROWCOUNT<>1 THROW 60618,N'Chỉ chốt riêng đợt may đo đang mở.',1;
        COMMIT;
    END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Dot_GuiDanhSachMay @MaDotCapPhat varchar(15),@NguoiThucHien varchar(10)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        EXEC dbo.sp_TV2_KiemQuyen @NguoiThucHien;
        UPDATE dbo.DotCapPhat SET NgayGuiDanhSachMay=SYSDATETIME() WHERE MaDotCapPhat=@MaDotCapPhat AND LoaiDot=N'May đo' AND TrangThai=N'Đang may' AND NgayChotNhuCau IS NOT NULL AND NgayGuiDanhSachMay IS NULL;
        IF @@ROWCOUNT<>1 THROW 60619,N'Đợt chưa chốt hoặc đã gửi danh sách.',1;
        COMMIT;
    END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Dot_GhiBaoMayXong @MaDotCapPhat varchar(15),@NguoiThucHien varchar(10),@NgayBao datetime2(0)=NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @NgayBao=COALESCE(@NgayBao,SYSDATETIME());
    BEGIN TRY
        BEGIN TRAN;
        EXEC dbo.sp_TV2_KiemQuyen @NguoiThucHien;
        IF @NgayBao>CONVERT(datetime2(0),SYSDATETIME()) THROW 60620,N'Không ghi nhận thông báo trong tương lai.',1;
        UPDATE dbo.DotCapPhat SET NgayBaoMayXong=@NgayBao WHERE MaDotCapPhat=@MaDotCapPhat AND LoaiDot=N'May đo' AND TrangThai=N'Đang may' AND NgayGuiDanhSachMay IS NOT NULL AND NgayGuiDanhSachMay<=@NgayBao AND NgayBaoMayXong IS NULL;
        IF @@ROWCOUNT<>1 THROW 60621,N'Đợt chưa gửi danh sách hoặc đã ghi báo may xong.',1;
        COMMIT;
    END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO
-- Chức năng bổ sung: truy vấn tổng hợp theo mặt hàng/cỡ. Không khóa nhu cầu.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_TongHopNhuCau @MaDotCapPhat varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
    ;WITH N AS (SELECT n.MaQuanTrang,CASE WHEN d.LoaiDot=N'May đo' THEN 'KC_MD' WHEN q.CoKichCo=0 THEN 'KC00' ELSE s.MaKichCo END AS MaKichCo,SUM(CONVERT(bigint,n.SoLuong)) AS NhuCau
    FROM dbo.vw_TV2_NguonNhuCau n JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=n.MaDotCapPhat JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang=n.MaQuanTrang LEFT JOIN dbo.ThongSoQuanNhan s ON s.MaQuanNhan=n.MaQuanNhan AND s.MaQuanTrang=n.MaQuanTrang
    WHERE n.MaDotCapPhat=@MaDotCapPhat GROUP BY n.MaQuanTrang,CASE WHEN d.LoaiDot=N'May đo' THEN 'KC_MD' WHEN q.CoKichCo=0 THEN 'KC00' ELSE s.MaKichCo END)
    SELECT N.MaQuanTrang,q.TenQuanTrang,N.MaKichCo,N.NhuCau,ISNULL(t.SoLuong,0) AS TonKho FROM N JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang=N.MaQuanTrang JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=@MaDotCapPhat LEFT JOIN dbo.TonKho t ON t.MaKho=d.MaKho AND t.MaQuanTrang=N.MaQuanTrang AND t.MaKichCo=N.MaKichCo ORDER BY N.MaQuanTrang,N.MaKichCo;
END;
GO
-- Gia hạn có SP riêng; chưa có nút GUI vì ngoài 5 nhóm chức năng đã chốt.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_GiaHanTongHop @MaDotCapPhat varchar(15),@HanMoi date,@NguoiThucHien varchar(10)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        EXEC dbo.sp_TV2_KiemQuyen @NguoiThucHien;
        UPDATE dbo.DotCapPhat SET HanTongHop=@HanMoi WHERE MaDotCapPhat=@MaDotCapPhat AND TrangThai=N'Đang mở' AND NgayChotNhuCau IS NULL AND @HanMoi>HanTongHop AND @HanMoi>=CONVERT(date,SYSDATETIME()) AND @HanMoi<=NgayHenCapPhat;
        IF @@ROWCOUNT<>1 THROW 60622,N'Hạn mới không phù hợp hoặc đợt đã chốt.',1;
        COMMIT;
    END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO
-- Kiểm tra chi tiết nhập trong giao dịch. May đo phải khớp chính xác nguồn đã chốt.
CREATE OR ALTER PROCEDURE dbo.sp_TV2_KiemNhap @MaKho varchar(10),@MaNhaCungCap varchar(10),@LoaiNhap nvarchar(30),@MaDotCapPhat varchar(15),@ChiTiet dbo.tt_ChiTietNhap READONLY
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM dbo.KhoHang WHERE MaKho=@MaKho) OR NOT EXISTS(SELECT 1 FROM dbo.NhaCungCap WHERE MaNhaCungCap=@MaNhaCungCap) THROW 60623,N'Kho hoặc nhà cung cấp không tồn tại.',1;
    IF NOT EXISTS(SELECT 1 FROM @ChiTiet) OR EXISTS(SELECT 1 FROM @ChiTiet c WHERE c.SoLuong<=0 OR NOT EXISTS(SELECT 1 FROM dbo.QuanTrang_KichCo k JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang=k.MaQuanTrang WHERE k.MaQuanTrang=c.MaQuanTrang AND k.MaKichCo=c.MaKichCo AND q.TrangThai=1)) THROW 60624,N'Chi tiết nhập rỗng hoặc không hợp lệ.',1;
    IF @LoaiNhap=N'Thường'
    BEGIN
        IF @MaDotCapPhat IS NOT NULL OR EXISTS(SELECT 1 FROM @ChiTiet WHERE MaKichCo='KC_MD') THROW 60625,N'Nhập thường không gắn đợt và không dùng KC_MD.',1;
    END
    ELSE IF @LoaiNhap=N'May đo'
    BEGIN
        IF NOT EXISTS(SELECT 1 FROM dbo.DotCapPhat WITH(UPDLOCK,HOLDLOCK) WHERE MaDotCapPhat=@MaDotCapPhat AND LoaiDot=N'May đo' AND TrangThai IN(N'Đang may',N'Đã lập phiếu') AND MaKho=@MaKho AND MaNhaCungCap=@MaNhaCungCap AND NgayChotNhuCau IS NOT NULL AND NgayGuiDanhSachMay IS NOT NULL AND NgayBaoMayXong<=CONVERT(datetime2(0),SYSDATETIME())) THROW 60626,N'Đợt may chưa đủ căn cứ hoặc sai kho/NCC.',1;
        DECLARE @Nguon TABLE(MaQuanTrang varchar(10) PRIMARY KEY,SoLuong bigint);
        INSERT @Nguon SELECT MaQuanTrang,SUM(CONVERT(bigint,SoLuong)) FROM dbo.vw_TV2_NguonNhuCau WHERE MaDotCapPhat=@MaDotCapPhat GROUP BY MaQuanTrang;
        IF NOT EXISTS(SELECT 1 FROM @Nguon) OR EXISTS(SELECT 1 FROM @ChiTiet WHERE MaKichCo<>'KC_MD') OR EXISTS(SELECT MaQuanTrang,SoLuong FROM @Nguon EXCEPT SELECT MaQuanTrang,SoLuong FROM @ChiTiet) OR EXISTS(SELECT MaQuanTrang,SoLuong FROM @ChiTiet EXCEPT SELECT MaQuanTrang,SoLuong FROM @Nguon) THROW 60627,N'Chi tiết may đo không khớp nguồn chốt.',1;
    END
    ELSE THROW 60628,N'Loại nhập không hợp lệ.',1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_PhieuNhap_Lap @MaPhieuNhap varchar(15),@MaKho varchar(10),@MaNhaCungCap varchar(10),@NguoiLap varchar(10),@LoaiNhap nvarchar(30),@MaDotCapPhat varchar(15)=NULL,@ChiTiet dbo.tt_ChiTietNhap READONLY
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        EXEC dbo.sp_TV2_KiemQuyen @NguoiLap;
        IF NULLIF(LTRIM(RTRIM(@MaPhieuNhap)),'') IS NULL THROW 60629,N'Mã phiếu nhập bắt buộc.',1;
        EXEC dbo.sp_TV2_KiemNhap @MaKho,@MaNhaCungCap,@LoaiNhap,@MaDotCapPhat,@ChiTiet;
        IF EXISTS(SELECT 1 FROM dbo.PhieuNhapKho WITH(UPDLOCK,HOLDLOCK) WHERE MaPhieuNhap=@MaPhieuNhap OR (@MaDotCapPhat IS NOT NULL AND MaDotCapPhat=@MaDotCapPhat)) THROW 60630,N'Mã phiếu trùng hoặc đợt đã có phiếu nhập.',1;
        INSERT dbo.PhieuNhapKho(MaPhieuNhap,MaKho,MaNhaCungCap,NguoiLap,LoaiNhap,MaDotCapPhat) VALUES(@MaPhieuNhap,@MaKho,@MaNhaCungCap,@NguoiLap,@LoaiNhap,@MaDotCapPhat);
        INSERT dbo.ChiTietPhieuNhap(MaPhieuNhap,MaQuanTrang,MaKichCo,SoLuong) SELECT @MaPhieuNhap,MaQuanTrang,MaKichCo,SoLuong FROM @ChiTiet;
        COMMIT;
    END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_PhieuNhap_Sua @MaPhieuNhap varchar(15),@NguoiThucHien varchar(10),@ChiTiet dbo.tt_ChiTietNhap READONLY,@MaKho varchar(10)=NULL,@MaNhaCungCap varchar(10)=NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        EXEC dbo.sp_TV2_KiemQuyen @NguoiThucHien;
        DECLARE @Loai nvarchar(30),@Dot varchar(15),@KhoCu varchar(10),@NccCu varchar(10);
        SELECT @Loai=LoaiNhap,@Dot=MaDotCapPhat,@KhoCu=MaKho,@NccCu=MaNhaCungCap FROM dbo.PhieuNhapKho WITH(UPDLOCK,HOLDLOCK) WHERE MaPhieuNhap=@MaPhieuNhap AND TrangThai=N'Từ chối';
        IF @Loai IS NULL THROW 60631,N'Chỉ sửa phiếu nhập bị từ chối.',1;
        SET @MaKho=COALESCE(@MaKho,@KhoCu); SET @MaNhaCungCap=COALESCE(@MaNhaCungCap,@NccCu);
        EXEC dbo.sp_TV2_KiemNhap @MaKho,@MaNhaCungCap,@Loai,@Dot,@ChiTiet;
        DELETE dbo.ChiTietPhieuNhap WHERE MaPhieuNhap=@MaPhieuNhap;
        UPDATE dbo.PhieuNhapKho SET MaKho=@MaKho,MaNhaCungCap=@MaNhaCungCap,NguoiLap=@NguoiThucHien,NgayLap=SYSDATETIME(),TrangThai=N'Chờ duyệt',NguoiDuyet=NULL,NgayDuyet=NULL,LyDoTuChoi=NULL WHERE MaPhieuNhap=@MaPhieuNhap;
        INSERT dbo.ChiTietPhieuNhap(MaPhieuNhap,MaQuanTrang,MaKichCo,SoLuong) SELECT @MaPhieuNhap,MaQuanTrang,MaKichCo,SoLuong FROM @ChiTiet;
        COMMIT;
    END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_PhieuXuat_Lap @MaPhieuXuat varchar(15),@MaDotCapPhat varchar(15),@NguoiLap varchar(10)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        EXEC dbo.sp_TV2_KiemQuyen @NguoiLap;
        IF NULLIF(LTRIM(RTRIM(@MaPhieuXuat)),'') IS NULL THROW 60632,N'Mã phiếu xuất bắt buộc.',1;
        -- Khóa chung trước khi khóa riêng đợt, nhất quán với chốt may.
        DECLARE @Lock int;
        EXEC @Lock=sys.sp_getapplock @Resource=N'QLQT_TV2_CHOT',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
        IF @Lock<0 THROW 60603,N'Đang có giao dịch chốt khác, hãy thử lại.',1;
        DECLARE @Loai nvarchar(30),@Kho varchar(10),@ChotMoi bit;
        SELECT @Loai=LoaiDot,@Kho=MaKho FROM dbo.DotCapPhat WITH(UPDLOCK,HOLDLOCK) WHERE MaDotCapPhat=@MaDotCapPhat;
        IF @Loai IS NULL THROW 60604,N'Không tìm thấy đợt.',1;
        IF EXISTS(SELECT 1 FROM dbo.PhieuXuatKho WITH(UPDLOCK,HOLDLOCK) WHERE MaPhieuXuat=@MaPhieuXuat OR MaDotCapPhat=@MaDotCapPhat) THROW 60633,N'Mã phiếu trùng hoặc đợt đã có phiếu xuất.',1;
        SET @ChotMoi=CASE WHEN @Loai=N'Định kỳ' THEN 1 ELSE 0 END;
        IF @Loai=N'May đo' AND NOT EXISTS(SELECT 1 FROM dbo.DotCapPhat WHERE MaDotCapPhat=@MaDotCapPhat AND TrangThai=N'Đang may' AND NgayGuiDanhSachMay IS NOT NULL AND NgayBaoMayXong<=CONVERT(datetime2(0),SYSDATETIME())) THROW 60634,N'Đợt may chưa đủ điều kiện lập phiếu.',1;
        EXEC dbo.sp_TV2_KiemNguon @MaDotCapPhat,@ChotMoi;
        SELECT MaBaoCao,MaDonVi,MaQuanNhan,MaQuanTrang,SoLuong INTO #Nguon FROM dbo.vw_TV2_NguonNhuCau WHERE MaDotCapPhat=@MaDotCapPhat;
        INSERT dbo.PhieuXuatKho(MaPhieuXuat,MaKho,MaDotCapPhat,NguoiLap) VALUES(@MaPhieuXuat,@Kho,@MaDotCapPhat,@NguoiLap);
        INSERT dbo.ChiTietPhieuXuat(MaPhieuXuat,MaQuanTrang,SoLuong) SELECT @MaPhieuXuat,MaQuanTrang,SUM(SoLuong) FROM #Nguon GROUP BY MaQuanTrang;
        INSERT dbo.ChiTietPhieuXuat_QuanNhan(MaPhieuXuat,MaQuanTrang,MaQuanNhan,MaDonViNhan,MaBaoCao,MaKichCo,SoLuong) SELECT @MaPhieuXuat,MaQuanTrang,MaQuanNhan,MaDonVi,MaBaoCao,NULL,SoLuong FROM #Nguon;
        UPDATE dbo.BaoCaoCapPhatDonVi SET TrangThai=N'Đã gộp vào phiếu' WHERE MaDotCapPhat=@MaDotCapPhat AND TrangThai=N'Đã gửi';
        UPDATE dbo.DotCapPhat SET TrangThai=N'Đã lập phiếu',NgayChotNhuCau=COALESCE(NgayChotNhuCau,SYSDATETIME()) WHERE MaDotCapPhat=@MaDotCapPhat;
        COMMIT;
    END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_PhieuXuat_TrinhLai @MaPhieuXuat varchar(15),@NguoiThucHien varchar(10)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRAN;
        EXEC dbo.sp_TV2_KiemQuyen @NguoiThucHien;
        DECLARE @Dot varchar(15); SELECT @Dot=MaDotCapPhat FROM dbo.PhieuXuatKho WITH(UPDLOCK,HOLDLOCK) WHERE MaPhieuXuat=@MaPhieuXuat AND TrangThai=N'Từ chối';
        IF @Dot IS NULL OR NOT EXISTS(SELECT 1 FROM dbo.DotCapPhat WITH(UPDLOCK,HOLDLOCK) WHERE MaDotCapPhat=@Dot AND TrangThai=N'Đã lập phiếu' AND NgayChotNhuCau IS NOT NULL) THROW 60635,N'Phiếu hoặc đợt không đủ điều kiện trình lại.',1;
        IF EXISTS(SELECT 1 FROM dbo.BaoCaoCapPhatDonVi WHERE MaDotCapPhat=@Dot AND TrangThai=N'Đã gửi') OR NOT EXISTS(SELECT 1 FROM dbo.vw_TV2_NguonNhuCau WHERE MaDotCapPhat=@Dot) THROW 60636,N'Nguồn đã khóa không hợp lệ.',1;
        -- Tái tạo từ đúng nguồn đã gộp, không cho thay đổi nhu cầu.
        DELETE dbo.ChiTietPhieuXuat_QuanNhan WHERE MaPhieuXuat=@MaPhieuXuat;
        DELETE dbo.ChiTietPhieuXuat WHERE MaPhieuXuat=@MaPhieuXuat;
        UPDATE dbo.PhieuXuatKho SET TrangThai=N'Chờ duyệt',NguoiLap=@NguoiThucHien,NgayLap=SYSDATETIME(),NguoiDuyet=NULL,NgayDuyet=NULL,LyDoTuChoi=NULL WHERE MaPhieuXuat=@MaPhieuXuat;
        INSERT dbo.ChiTietPhieuXuat(MaPhieuXuat,MaQuanTrang,SoLuong) SELECT @MaPhieuXuat,MaQuanTrang,SUM(SoLuong) FROM dbo.vw_TV2_NguonNhuCau WHERE MaDotCapPhat=@Dot GROUP BY MaQuanTrang;
        INSERT dbo.ChiTietPhieuXuat_QuanNhan(MaPhieuXuat,MaQuanTrang,MaQuanNhan,MaDonViNhan,MaBaoCao,MaKichCo,SoLuong) SELECT @MaPhieuXuat,MaQuanTrang,MaQuanNhan,MaDonVi,MaBaoCao,NULL,SoLuong FROM dbo.vw_TV2_NguonNhuCau WHERE MaDotCapPhat=@Dot;
        COMMIT;
    END TRY BEGIN CATCH IF XACT_STATE()<>0 ROLLBACK; THROW; END CATCH
END;
GO
-- Quyền hưởng: số còn hạn tính độc lập với định mức (không lấy định mức - quyền hưởng).
CREATE OR ALTER PROCEDURE dbo.sp_TV2_QuyenHuong @MaQuanNhan varchar(10),@Ngay date,@NguoiThucHien varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM dbo.NguoiDung nd JOIN dbo.QuanNhan q ON q.MaQuanNhan=@MaQuanNhan WHERE nd.MaNguoiDung=@NguoiThucHien AND nd.TrangThai=1 AND (nd.MaVaiTro='VT_TLQN' OR (nd.MaVaiTro='VT_HV' AND nd.MaDonVi=q.MaDonVi))) THROW 60637,N'Không có quyền tra cứu quân nhân này.',1;
    SELECT t.MaQuanTrang,t.TenQuanTrang,t.DonViTinh,ISNULL(tc.SoLuongDinhMuc,0) AS DinhMuc,ISNULL(h.SoConHan,0) AS SoConHan,dbo.fn_QuyenHuongConLai(@MaQuanNhan,t.MaQuanTrang,@Ngay) AS ConDuocCap
    FROM dbo.DM_QuanTrang t CROSS JOIN dbo.QuanNhan q
    OUTER APPLY dbo.fn_TieuChuanHieuLuc(t.MaQuanTrang,q.MaDoiTuong,@Ngay) tc
    OUTER APPLY(SELECT SUM(a.SoLuong) AS SoConHan FROM dbo.CapPhatCaNhan c JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat=c.MaPhieuXuat AND a.MaQuanTrang=c.MaQuanTrang AND a.MaQuanNhan=c.MaQuanNhan JOIN dbo.PhieuXuatKho p ON p.MaPhieuXuat=c.MaPhieuXuat AND p.TrangThai=N'Đã xuất kho' WHERE c.MaQuanNhan=q.MaQuanNhan AND c.MaQuanTrang=t.MaQuanTrang AND c.NgayNhan<=@Ngay AND c.HanSuDung>@Ngay AND c.TrangThaiSuDung<>N'Đã thu hồi') h
    WHERE q.MaQuanNhan=@MaQuanNhan AND t.TrangThai=1 ORDER BY t.MaQuanTrang;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_TV2_LichSu @NguoiThucHien varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung=@NguoiThucHien AND TrangThai=1 AND MaVaiTro IN('VT_TLQN','VT_TBQN','VT_TK')) THROW 60638,N'Không có quyền tra cứu lịch sử.',1;
    SELECT p.MaPhieuXuat,h.MaQuanNhan,q.HoTen,a.MaDonViNhan,t.TenQuanTrang,a.MaKichCo,k.TenKichCo,a.SoLuong,h.NgayNhan,h.HanSuDung,h.MaTieuChuan,h.TrangThaiSuDung,h.MaQuanTrang
    FROM dbo.CapPhatCaNhan h JOIN dbo.PhieuXuatKho p ON p.MaPhieuXuat=h.MaPhieuXuat AND p.TrangThai=N'Đã xuất kho'
    JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat=h.MaPhieuXuat AND a.MaQuanTrang=h.MaQuanTrang AND a.MaQuanNhan=h.MaQuanNhan
    JOIN dbo.QuanNhan q ON q.MaQuanNhan=h.MaQuanNhan JOIN dbo.DM_QuanTrang t ON t.MaQuanTrang=h.MaQuanTrang LEFT JOIN dbo.DM_KichCo k ON k.MaKichCo=a.MaKichCo
    ORDER BY h.NgayNhan DESC,h.MaQuanNhan,h.MaQuanTrang;
END;
GO
