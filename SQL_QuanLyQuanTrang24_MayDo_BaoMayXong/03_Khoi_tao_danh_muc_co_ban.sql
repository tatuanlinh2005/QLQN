/* Chi khoi tao 5 vai tro co dinh va hai ma kich co quy uoc KC00, KC_MD.
   Khong tao tai khoan, mat khau mac dinh, dinh muc hay so lieu quan trang gia.
   Ma vai tro theo do an goc (VT_HV = Quan ly don vi, khong phai hoc vien tu dang ky).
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
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT INTO dbo.VaiTro (MaVaiTro, TenVaiTro)
    SELECT v.MaVaiTro, v.TenVaiTro
    FROM (VALUES
        ('VT_QTV', N'Quản trị viên'),
        ('VT_TLQN', N'Trợ lý quân nhu'),
        ('VT_TBQN', N'Trưởng ban Quân nhu'),
        ('VT_TK', N'Thủ kho'),
        ('VT_HV', N'Quản lý đơn vị')
    ) AS v(MaVaiTro, TenVaiTro)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.VaiTro AS t WHERE t.MaVaiTro = v.MaVaiTro);

    IF NOT EXISTS (SELECT 1 FROM dbo.DM_KichCo WHERE MaKichCo = 'KC00')
        INSERT INTO dbo.DM_KichCo (MaKichCo, TenKichCo) VALUES ('KC00', N'Không áp dụng');
    IF NOT EXISTS (SELECT 1 FROM dbo.DM_KichCo WHERE MaKichCo = 'KC_MD')
        INSERT INTO dbo.DM_KichCo (MaKichCo, TenKichCo) VALUES ('KC_MD', N'May đo cá nhân');
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
SELECT MaVaiTro, TenVaiTro FROM dbo.VaiTro ORDER BY MaVaiTro;
SELECT MaKichCo, TenKichCo FROM dbo.DM_KichCo WHERE MaKichCo IN ('KC00', 'KC_MD');
GO
