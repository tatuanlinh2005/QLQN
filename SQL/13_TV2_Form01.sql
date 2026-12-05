/* TV2 - Form 01. Chạy sau 01-03, 08, 09, 11 của nhóm. Không tạo lại bảng. */
USE QuanLyQuanTrang24_MayDo;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
-- Đơn vị trực tiếp có quân nhân đang hoạt động và cán bộ quản lý có thể gửi báo cáo.
CREATE OR ALTER VIEW dbo.vw_TV2_DonViLapDot
AS
SELECT dv.MaDonVi, dv.TenDonVi
FROM dbo.DonVi AS dv
WHERE EXISTS (SELECT 1 FROM dbo.QuanNhan AS q WHERE q.MaDonVi=dv.MaDonVi AND q.TrangThai=1)
  AND EXISTS (SELECT 1 FROM dbo.NguoiDung AS u WHERE u.MaDonVi=dv.MaDonVi AND u.MaVaiTro='VT_HV' AND u.TrangThai=1);
GO
CREATE OR ALTER PROCEDURE dbo.sp_TV2_DonViLapDot @NguoiThucHien varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung=@NguoiThucHien AND MaVaiTro='VT_TLQN' AND TrangThai=1)
        THROW 60501,N'Chỉ Trợ lý quân nhu đang hoạt động được sử dụng.',1;
    SELECT MaDonVi,TenDonVi FROM dbo.vw_TV2_DonViLapDot ORDER BY MaDonVi;
END;
GO
-- Một dòng/đợt. Danh sách mã phạm vi dạng CSV theo hợp đồng DAL hiện tại.
CREATE OR ALTER PROCEDURE dbo.sp_TV2_Dot_DanhSach @NguoiThucHien varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung=@NguoiThucHien AND MaVaiTro='VT_TLQN' AND TrangThai=1)
        THROW 60501,N'Chỉ Trợ lý quân nhu đang hoạt động được sử dụng.',1;
    SELECT d.MaDotCapPhat,d.TenDot,d.MaKho,d.MaNhaCungCap,d.TrangThai,d.NguoiTao,d.NguoiDuyetKeHoach,
           d.HanTongHop,d.NgayHenCapPhat,d.NgayChotNhuCau,d.NgayGuiDanhSachMay,d.NgayBaoMayXong,
           COALESCE(d.LyDoTuChoi,d.LyDoDong,N'') AS LyDo,
           ISNULL(STUFF((SELECT ','+v.MaQuanTrang FROM dbo.DotCapPhat_QuanTrang v WHERE v.MaDotCapPhat=d.MaDotCapPhat ORDER BY v.MaQuanTrang FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,''),'') AS DsQuanTrang,
           ISNULL(STUFF((SELECT ','+v.MaDonVi FROM dbo.DotCapPhat_DonVi v WHERE v.MaDotCapPhat=d.MaDotCapPhat ORDER BY v.MaDonVi FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,''),'') AS DsDonVi,
           bc.SoDaGui,
           CONVERT(bit,CASE WHEN d.TrangThai=N'Đã lập phiếu' AND EXISTS
             (SELECT 1 FROM dbo.PhieuXuatKho x WHERE x.MaDotCapPhat=d.MaDotCapPhat AND x.TrangThai=N'Đã xuất kho')
             AND (d.LoaiDot=N'Định kỳ' OR EXISTS (SELECT 1 FROM dbo.PhieuNhapKho n WHERE n.MaDotCapPhat=d.MaDotCapPhat AND n.TrangThai=N'Đã nhập kho' AND n.MaKho=d.MaKho AND n.MaNhaCungCap=d.MaNhaCungCap)) THEN 1
             WHEN d.TrangThai=N'Đang mở' AND d.NgayChotNhuCau IS NULL
             AND (bc.SoDaGui=dv.SoDonVi OR CONVERT(date,SYSDATETIME())>d.HanTongHop)
             AND NOT EXISTS (SELECT 1 FROM dbo.PhieuXuatKho x WHERE x.MaDotCapPhat=d.MaDotCapPhat)
             AND NOT EXISTS (SELECT 1 FROM dbo.PhieuNhapKho n WHERE n.MaDotCapPhat=d.MaDotCapPhat)
             AND NOT EXISTS (SELECT 1 FROM dbo.BaoCaoCapPhatDonVi b JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao=b.MaBaoCao WHERE b.MaDotCapPhat=d.MaDotCapPhat AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu')) THEN 1 ELSE 0 END) AS CoTheDong
    FROM dbo.DotCapPhat d
    CROSS APPLY (SELECT COUNT(*) AS SoDaGui FROM dbo.BaoCaoCapPhatDonVi b WHERE b.MaDotCapPhat=d.MaDotCapPhat AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu')) bc
    CROSS APPLY (SELECT COUNT(*) AS SoDonVi FROM dbo.DotCapPhat_DonVi v WHERE v.MaDotCapPhat=d.MaDotCapPhat) dv
    ORDER BY d.MaDotCapPhat;
END;
GO
-- Lõi dùng chung tạo và trình lại. Không đổi loại đợt khi trình lại.
CREATE OR ALTER PROCEDURE dbo.sp_TV2_Dot_Luu
    @MaDotCapPhat varchar(15), @TenDot nvarchar(150), @MaKho varchar(10), @NguoiThucHien varchar(10),
    @HanTongHop date, @NgayHenCapPhat date, @LoaiDot nvarchar(30), @MaNhaCungCap varchar(10),
    @DsQuanTrang nvarchar(max), @DsDonVi nvarchar(max), @Them bit
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @MaDotCapPhat=LTRIM(RTRIM(@MaDotCapPhat)); SET @TenDot=LTRIM(RTRIM(@TenDot));
    SET @MaNhaCungCap=NULLIF(LTRIM(RTRIM(@MaNhaCungCap)),'');
    IF NULLIF(@MaDotCapPhat,'') IS NULL OR NULLIF(@TenDot,N'') IS NULL OR @Them IS NULL
        THROW 60502,N'Mã và tên đợt là bắt buộc.',1;
    IF @HanTongHop IS NULL OR @NgayHenCapPhat IS NULL OR @HanTongHop<CONVERT(date,SYSDATETIME()) OR @NgayHenCapPhat<@HanTongHop
        THROW 60503,N'Hạn tổng hợp không được trong quá khứ; ngày hẹn không trước hạn.',1;
    IF NULLIF(LTRIM(RTRIM(@DsQuanTrang)),N'') IS NULL OR NULLIF(LTRIM(RTRIM(@DsDonVi)),N'') IS NULL
        THROW 60504,N'Phải chọn ít nhất một quân trang và một đơn vị.',1;
    IF EXISTS (SELECT 1 FROM STRING_SPLIT(@DsQuanTrang,',') WHERE LEN(LTRIM(RTRIM(value))) NOT BETWEEN 1 AND 10)
       OR EXISTS (SELECT 1 FROM STRING_SPLIT(@DsDonVi,',') WHERE LEN(LTRIM(RTRIM(value))) NOT BETWEEN 1 AND 10)
        THROW 60505,N'Danh sách mã phạm vi không hợp lệ.',1;
    DECLARE @QT TABLE (Ma varchar(10) PRIMARY KEY);
    DECLARE @DV TABLE (Ma varchar(10) PRIMARY KEY);
    INSERT @QT SELECT DISTINCT CONVERT(varchar(10),LTRIM(RTRIM(value))) FROM STRING_SPLIT(@DsQuanTrang,',');
    INSERT @DV SELECT DISTINCT CONVERT(varchar(10),LTRIM(RTRIM(value))) FROM STRING_SPLIT(@DsDonVi,',');
    IF NOT EXISTS (SELECT 1 FROM @QT) OR NOT EXISTS (SELECT 1 FROM @DV)
        THROW 60504,N'Phạm vi không được rỗng.',1;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WITH (HOLDLOCK) WHERE MaNguoiDung=@NguoiThucHien AND MaVaiTro='VT_TLQN' AND TrangThai=1)
            THROW 60501,N'Chỉ Trợ lý quân nhu đang hoạt động được sử dụng.',1;
        DECLARE @TT nvarchar(30),@LoaiCu nvarchar(30);
        SELECT @TT=TrangThai,@LoaiCu=LoaiDot FROM dbo.DotCapPhat WITH (UPDLOCK,HOLDLOCK) WHERE MaDotCapPhat=@MaDotCapPhat;
        IF @Them=1 AND @TT IS NOT NULL THROW 60506,N'Mã đợt đã tồn tại.',1;
        IF @Them=0
        BEGIN
            IF @TT IS NULL OR @TT<>N'Từ chối' THROW 60507,N'Chỉ trình lại kế hoạch bị từ chối.',1;
            SET @LoaiDot=@LoaiCu;
            IF EXISTS (SELECT 1 FROM dbo.BaoCaoCapPhatDonVi WITH (UPDLOCK,HOLDLOCK) WHERE MaDotCapPhat=@MaDotCapPhat)
                OR EXISTS (SELECT 1 FROM dbo.PhieuNhapKho WHERE MaDotCapPhat=@MaDotCapPhat)
                OR EXISTS (SELECT 1 FROM dbo.PhieuXuatKho WHERE MaDotCapPhat=@MaDotCapPhat)
                THROW 60508,N'Đợt đã phát sinh nghiệp vụ; không được thay phạm vi.',1;
        END;
        IF @LoaiDot IS NULL OR @LoaiDot NOT IN (N'Định kỳ',N'May đo')
            OR (@LoaiDot=N'Định kỳ' AND @MaNhaCungCap IS NOT NULL)
            OR (@LoaiDot=N'May đo' AND @MaNhaCungCap IS NULL)
            THROW 60509,N'Loại đợt và nhà cung cấp không phù hợp.',1;
        IF NOT EXISTS (SELECT 1 FROM dbo.KhoHang WHERE MaKho=@MaKho)
            OR (@MaNhaCungCap IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.NhaCungCap WHERE MaNhaCungCap=@MaNhaCungCap))
            THROW 60510,N'Kho hoặc nhà cung cấp không tồn tại.',1;
        IF EXISTS (SELECT 1 FROM @QT s WHERE NOT EXISTS (SELECT 1 FROM dbo.DM_QuanTrang q WHERE q.MaQuanTrang=s.Ma AND q.TrangThai=1)
            OR (@LoaiDot=N'May đo' AND NOT EXISTS (SELECT 1 FROM dbo.QuanTrang_KichCo k WHERE k.MaQuanTrang=s.Ma AND k.MaKichCo='KC_MD')))
            THROW 60511,N'Có quân trang không hoạt động hoặc không hỗ trợ may đo.',1;
        IF EXISTS (SELECT 1 FROM @DV s WHERE NOT EXISTS (SELECT 1 FROM dbo.vw_TV2_DonViLapDot v WHERE v.MaDonVi=s.Ma))
            THROW 60512,N'Có đơn vị không có quân nhân hoặc cán bộ quản lý đang hoạt động.',1;
        IF @Them=1
            INSERT dbo.DotCapPhat(MaDotCapPhat,TenDot,MaKho,NguoiTao,HanTongHop,NgayHenCapPhat,LoaiDot,MaNhaCungCap,TrangThai)
            VALUES(@MaDotCapPhat,@TenDot,@MaKho,@NguoiThucHien,@HanTongHop,@NgayHenCapPhat,@LoaiDot,@MaNhaCungCap,N'Chờ duyệt');
        ELSE
        BEGIN
            UPDATE dbo.DotCapPhat SET TenDot=@TenDot,MaKho=@MaKho,MaNhaCungCap=@MaNhaCungCap,
                HanTongHop=@HanTongHop,NgayHenCapPhat=@NgayHenCapPhat,TrangThai=N'Chờ duyệt',
                NguoiDuyetKeHoach=NULL,NgayDuyetKeHoach=NULL,LyDoTuChoi=NULL
            WHERE MaDotCapPhat=@MaDotCapPhat;
            DELETE dbo.DotCapPhat_QuanTrang WHERE MaDotCapPhat=@MaDotCapPhat;
            DELETE dbo.DotCapPhat_DonVi WHERE MaDotCapPhat=@MaDotCapPhat;
        END;
        INSERT dbo.DotCapPhat_QuanTrang(MaDotCapPhat,MaQuanTrang) SELECT @MaDotCapPhat,Ma FROM @QT;
        INSERT dbo.DotCapPhat_DonVi(MaDotCapPhat,MaDonVi) SELECT @MaDotCapPhat,Ma FROM @DV;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
-- Giữ đúng hợp đồng tham số của TV2DAL và script 08/11.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_Tao
    @MaDotCapPhat varchar(15), @TenDot nvarchar(150), @MaKho varchar(10), @NguoiTao varchar(10),
    @HanTongHop date, @NgayHenCapPhat date, @LoaiDot nvarchar(30), @MaNhaCungCap varchar(10)=NULL,
    @DsQuanTrang nvarchar(max), @DsDonVi nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.sp_TV2_Dot_Luu @MaDotCapPhat,@TenDot,@MaKho,@NguoiTao,@HanTongHop,@NgayHenCapPhat,@LoaiDot,@MaNhaCungCap,@DsQuanTrang,@DsDonVi,1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Dot_Sua
    @MaDotCapPhat varchar(15), @TenDot nvarchar(150), @MaKho varchar(10), @NguoiThucHien varchar(10),
    @HanTongHop date, @NgayHenCapPhat date, @MaNhaCungCap varchar(10)=NULL,@DsQuanTrang nvarchar(max),@DsDonVi nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.sp_TV2_Dot_Luu @MaDotCapPhat,@TenDot,@MaKho,@NguoiThucHien,@HanTongHop,@NgayHenCapPhat,NULL,@MaNhaCungCap,@DsQuanTrang,@DsDonVi,0;
END;
GO
-- Giữ nguyên SP đóng đợt của TV4; tạo bản TLQN theo cùng quy tắc hiện tại.
CREATE OR ALTER PROCEDURE dbo.sp_TV2_Dot_Dong @MaDotCapPhat varchar(15), @NguoiThucHien varchar(10), @LyDo nvarchar(500) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    DECLARE @TT nvarchar(30), @Loai nvarchar(30), @Kho varchar(10), @Ncc varchar(10), @Han date, @Lech nvarchar(400), @Ly nvarchar(500);
    DECLARE @LyGoc nvarchar(500) = NULLIF(LTRIM(RTRIM(@LyDo)), N'');
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @NguoiThucHien AND MaVaiTro = 'VT_TLQN' AND TrangThai = 1)
            THROW 60421, N'Chỉ Trợ lý quân nhu đang hoạt động mới đóng đợt.', 1;
        SELECT @TT = TrangThai, @Loai = LoaiDot, @Kho = MaKho, @Ncc = MaNhaCungCap, @Han = HanTongHop
        FROM dbo.DotCapPhat WITH (UPDLOCK, HOLDLOCK) WHERE MaDotCapPhat = @MaDotCapPhat;
        IF @TT IS NULL THROW 60422, N'Đợt cấp phát không tồn tại.', 1;

        IF @TT = N'Đã lập phiếu'
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM dbo.PhieuXuatKho WHERE MaDotCapPhat = @MaDotCapPhat AND TrangThai = N'Đã xuất kho')
                THROW 60423, N'Chưa thể đóng: phiếu xuất của đợt chưa xuất kho.', 1;
            IF @Loai = N'May đo'
            BEGIN
                IF NOT EXISTS (SELECT 1 FROM dbo.PhieuNhapKho WHERE MaDotCapPhat = @MaDotCapPhat AND TrangThai = N'Đã nhập kho' AND MaKho = @Kho AND MaNhaCungCap = @Ncc)
                    THROW 60424, N'Chưa thể đóng: đợt may đo chưa có phiếu nhập đã nhập kho đúng kho và nhà cung cấp.', 1;
                ;WITH N AS (
                    SELECT ct.MaQuanTrang, SUM(ct.SoLuong) AS SL
                    FROM dbo.PhieuNhapKho pn JOIN dbo.ChiTietPhieuNhap ct ON ct.MaPhieuNhap = pn.MaPhieuNhap
                    WHERE pn.MaDotCapPhat = @MaDotCapPhat AND pn.TrangThai = N'Đã nhập kho' AND ct.MaKichCo = 'KC_MD' GROUP BY ct.MaQuanTrang
                ), X AS (
                    SELECT a.MaQuanTrang, SUM(a.SoLuong) AS SL
                    FROM dbo.PhieuXuatKho px JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat = px.MaPhieuXuat
                    WHERE px.MaDotCapPhat = @MaDotCapPhat AND px.TrangThai = N'Đã xuất kho' AND a.MaKichCo = 'KC_MD' GROUP BY a.MaQuanTrang
                )
                SELECT @Lech = STUFF((SELECT N'; ' + COALESCE(N.MaQuanTrang, X.MaQuanTrang) + N': nhập ' + CONVERT(nvarchar(12), COALESCE(N.SL, 0)) + N', xuất ' + CONVERT(nvarchar(12), COALESCE(X.SL, 0))
                                      FROM N FULL JOIN X ON N.MaQuanTrang = X.MaQuanTrang WHERE COALESCE(N.SL, 0) <> COALESCE(X.SL, 0)
                                      ORDER BY COALESCE(N.MaQuanTrang, X.MaQuanTrang) FOR XML PATH(N'')), 1, 2, N'');
            END;
            IF @Lech IS NOT NULL
            BEGIN
                IF @LyGoc IS NULL
                    THROW 60425, N'Đợt may đo có chênh lệch nhập – xuất: phải nhập lý do chênh lệch trước khi đóng đợt.', 1;
                SET @Ly = LEFT(N'Chênh lệch nhập – xuất (' + @Lech + N'). Lý do: ' + @LyGoc, 500);
            END
            ELSE SET @Ly = COALESCE(@LyGoc, N'Hoàn thành cấp phát theo chứng từ.');
            UPDATE dbo.DotCapPhat SET TrangThai = N'Đã đóng', LyDoDong = @Ly WHERE MaDotCapPhat = @MaDotCapPhat AND TrangThai = N'Đã lập phiếu';
            IF @@ROWCOUNT = 0 THROW 60430, N'Đợt vừa được người khác xử lý.', 1;
        END
        ELSE IF @TT = N'Đang mở'
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.PhieuXuatKho WHERE MaDotCapPhat = @MaDotCapPhat)
               OR EXISTS (SELECT 1 FROM dbo.PhieuNhapKho WHERE MaDotCapPhat = @MaDotCapPhat)
                THROW 60426, N'Đợt đã có phiếu, không đóng theo diện không phát sinh nhu cầu.', 1;
            IF EXISTS (SELECT 1 FROM dbo.BaoCaoCapPhatDonVi b JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao = b.MaBaoCao
                       WHERE b.MaDotCapPhat = @MaDotCapPhat AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu'))
                THROW 60427, N'Đợt còn nhu cầu hợp lệ trong báo cáo đã gửi: phải lập phiếu xuất, không đóng thẳng.', 1;
            IF (SELECT COUNT(*) FROM dbo.DotCapPhat_DonVi v JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaDotCapPhat = v.MaDotCapPhat AND b.MaDonVi = v.MaDonVi
                WHERE v.MaDotCapPhat = @MaDotCapPhat AND b.TrangThai IN (N'Đã gửi', N'Đã gộp vào phiếu'))
               < (SELECT COUNT(*) FROM dbo.DotCapPhat_DonVi WHERE MaDotCapPhat = @MaDotCapPhat)
               AND CONVERT(date, SYSDATETIME()) <= @Han
                THROW 60428, N'Chưa thể đóng: còn đơn vị chưa gửi báo cáo và chưa quá hạn tổng hợp.', 1;
            UPDATE dbo.DotCapPhat SET TrangThai = N'Đã đóng', NgayChotNhuCau = SYSDATETIME(), LyDoDong = COALESCE(@LyGoc, N'Không phát sinh nhu cầu hợp lệ.')
            WHERE MaDotCapPhat = @MaDotCapPhat AND TrangThai = N'Đang mở';
            IF @@ROWCOUNT = 0 THROW 60430, N'Đợt vừa được người khác xử lý.', 1;
        END
        ELSE THROW 60429, N'Chỉ đóng đợt đã lập phiếu (phiếu xuất đã xuất kho) hoặc đợt đang mở không phát sinh nhu cầu.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION; THROW;
    END CATCH;
END;
GO
