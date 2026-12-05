/* 12 - Lam sach du lieu de test voi ung dung WinForms (chay SAU 01-11).
   XOA toan bo du lieu nghiep vu: quan nhan, thong so, quan trang, kich co, tieu chuan, nha cung cap, kho,
   dot cap phat, bao cao, phieu nhap/xuat, ton kho, lich su cap phat.
   GIU LAI (de dang nhap va de them du lieu qua form):
     VaiTro, DonVi, DM_DoiTuong, NguoiDung (tai khoan), DM_KichCo chi con KC00 va KC_MD.
   Neu chua co tai khoan (chua chay 06) thi tu tao 9 tai khoan va cay don vi nhu file 06 (mat khau Demo@12345).
   Chay lai bao nhieu lan cung duoc. Chua chay thu tren SQL Server that. */
USE QuanLyQuanTrang24_MayDo;
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON; SET ARITHABORT ON; SET NUMERIC_ROUNDABORT OFF;
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    -- 1. Tat trigger va khoa ngoai tam thoi de xoa theo bat ky thu tu nao.
    DECLARE @t sysname, @sql nvarchar(max);
    DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo');
    OPEN c; FETCH NEXT FROM c INTO @t;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = N'ALTER TABLE dbo.' + QUOTENAME(@t) + N' DISABLE TRIGGER ALL; ALTER TABLE dbo.' + QUOTENAME(@t) + N' NOCHECK CONSTRAINT ALL;';
        EXEC (@sql);
        FETCH NEXT FROM c INTO @t;
    END
    CLOSE c; DEALLOCATE c;

    -- 2. Xoa du lieu nghiep vu (khong dong vao VaiTro, DonVi, DM_DoiTuong, NguoiDung).
    DECLARE c2 CURSOR LOCAL FAST_FORWARD FOR
        SELECT name FROM sys.tables
        WHERE schema_id = SCHEMA_ID('dbo') AND name NOT IN ('VaiTro','DonVi','DM_DoiTuong','NguoiDung','DM_KichCo');
    OPEN c2; FETCH NEXT FROM c2 INTO @t;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = N'DELETE FROM dbo.' + QUOTENAME(@t) + N';';
        EXEC (@sql);
        FETCH NEXT FROM c2 INTO @t;
    END
    CLOSE c2; DEALLOCATE c2;
    DELETE FROM dbo.DM_KichCo WHERE MaKichCo NOT IN ('KC00','KC_MD');

    -- 3. Dat lai bo dem tu tang (MaBaoCao, MaCapPhat...).
    DECLARE c3 CURSOR LOCAL FAST_FORWARD FOR
        SELECT OBJECT_NAME(object_id) FROM sys.identity_columns WHERE OBJECT_SCHEMA_NAME(object_id) = 'dbo' AND last_value IS NOT NULL;
    OPEN c3; FETCH NEXT FROM c3 INTO @t;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = N'DBCC CHECKIDENT (''dbo.' + @t + N''', RESEED, 0) WITH NO_INFOMSGS;';
        EXEC (@sql);
        FETCH NEXT FROM c3 INTO @t;
    END
    CLOSE c3; DEALLOCATE c3;

    -- 4. Bat lai khoa ngoai (kiem tra lai du lieu con lai) va trigger.
    DECLARE c4 CURSOR LOCAL FAST_FORWARD FOR SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID('dbo');
    OPEN c4; FETCH NEXT FROM c4 INTO @t;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @sql = N'ALTER TABLE dbo.' + QUOTENAME(@t) + N' WITH CHECK CHECK CONSTRAINT ALL; ALTER TABLE dbo.' + QUOTENAME(@t) + N' ENABLE TRIGGER ALL;';
        EXEC (@sql);
        FETCH NEXT FROM c4 INTO @t;
    END
    CLOSE c4; DEALLOCATE c4;

    -- 5. Bao dam co san danh muc nen va tai khoan (chi them neu thieu).
    INSERT INTO dbo.VaiTro (MaVaiTro, TenVaiTro)
    SELECT v.a, v.b FROM (VALUES ('VT_QTV',N'Quản trị viên'),('VT_TLQN',N'Trợ lý quân nhu'),('VT_TBQN',N'Trưởng ban Quân nhu'),('VT_TK',N'Thủ kho'),('VT_HV',N'Quản lý đơn vị')) v(a,b)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.VaiTro x WHERE x.MaVaiTro = v.a);
    IF NOT EXISTS (SELECT 1 FROM dbo.DM_KichCo WHERE MaKichCo='KC00') INSERT dbo.DM_KichCo (MaKichCo,TenKichCo) VALUES ('KC00',N'Không áp dụng');
    IF NOT EXISTS (SELECT 1 FROM dbo.DM_KichCo WHERE MaKichCo='KC_MD') INSERT dbo.DM_KichCo (MaKichCo,TenKichCo) VALUES ('KC_MD',N'May đo cá nhân');

    IF NOT EXISTS (SELECT 1 FROM dbo.DonVi WHERE MaDonVi='HV') INSERT dbo.DonVi (MaDonVi,TenDonVi,MaDonViCha,CapDonVi) VALUES ('HV',N'Học viện mô phỏng',NULL,N'Học viện');
    INSERT dbo.DonVi (MaDonVi,TenDonVi,MaDonViCha,CapDonVi)
    SELECT v.a,v.b,v.c,v.d FROM (VALUES ('D01',N'Tiểu đoàn mẫu 1','HV',N'Tiểu đoàn'),('K01',N'Khoa mẫu A','HV',N'Khoa'),('V01',N'Viện mẫu B','HV',N'Viện')) v(a,b,c,d)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.DonVi x WHERE x.MaDonVi=v.a);
    INSERT dbo.DonVi (MaDonVi,TenDonVi,MaDonViCha,CapDonVi)
    SELECT v.a,v.b,v.c,v.d FROM (VALUES ('C01',N'Đại đội mẫu 1','D01',N'Đại đội'),('C02',N'Đại đội mẫu 2','D01',N'Đại đội'),('C03',N'Đại đội mẫu 3','D01',N'Đại đội')) v(a,b,c,d)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.DonVi x WHERE x.MaDonVi=v.a);
    INSERT dbo.DM_DoiTuong (MaDoiTuong,TenDoiTuong)
    SELECT v.a,v.b FROM (VALUES ('DT01',N'Học viên'),('DT02',N'Sĩ quan'),('DT03',N'Quân nhân chuyên nghiệp')) v(a,b)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.DM_DoiTuong x WHERE x.MaDoiTuong=v.a);
    INSERT dbo.NguoiDung (MaNguoiDung,TenDangNhap,MatKhauHash,HoTen,MaVaiTro,MaDonVi)
    SELECT v.a,v.b,v.c,v.d,v.e,v.f FROM (VALUES
        ('ND01','quantri','$2y$10$WSl87L885A4GqQXnSBjEsOY73MLrFDTYA64UEE5ojQEfmdf4rgPqq',N'Quản trị mẫu','VT_QTV','HV'),
        ('ND02','troly','$2y$10$uqupaX5lR.CPxFtc5R4ZTeOfkYBBlTkvm95q9nQvCqKISxOxaazqi',N'Trợ lý mẫu','VT_TLQN','HV'),
        ('ND03','truongban','$2y$10$nmw6J/idXVRb5lIy0f/bCOpYJFcTSVfURexs2MDFyHe8WAPXGzvUC',N'Trưởng ban mẫu','VT_TBQN','HV'),
        ('ND04','thukho','$2y$10$1bLhG8gDaneR68N9kC/q2uqQnjOyXRoSG2CJgIUGuh4it4Ri8C73.',N'Thủ kho mẫu','VT_TK','HV'),
        ('ND05','c01','$2y$10$rhYzYENnDfnaLQwxPQqnk.F92ngQKHCbdF7prSuOodegtdo1pNr5e',N'Cán bộ mẫu C01','VT_HV','C01'),
        ('ND06','c02','$2y$10$A3DbIRQc2E54AQuRMA.DD.rnnd2yTqgzIGkiJotSwqBMfaX6S1MPK',N'Cán bộ mẫu C02','VT_HV','C02'),
        ('ND07','c03','$2y$10$pN255DALofgopwVPOrNPS./hoTDTK79wDwl9zD9iJlGZ9CQq8AHWa',N'Cán bộ mẫu C03','VT_HV','C03'),
        ('ND08','k01','$2y$10$ijWS4FERKUxLh0ekg25jEOeCkEOtvpBl0mK5IOUktV3HH.zKB782a',N'Cán bộ mẫu K01','VT_HV','K01'),
        ('ND09','v01','$2y$10$e2xs5Zh78kmLcdfbQr0tQu5GxJJmTm1g397Xxfg0ktZpiDoaiTAYC',N'Cán bộ mẫu V01','VT_HV','V01')
    ) v(a,b,c,d,e,f)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.NguoiDung x WHERE x.MaNguoiDung=v.a OR x.TenDangNhap=v.b);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
-- Kiem tra ket qua: cac bang nghiep vu phai bang 0, tai khoan con du.
SELECT N'NguoiDung' AS Bang, COUNT(*) AS SoDong FROM dbo.NguoiDung
UNION ALL SELECT N'DonVi', COUNT(*) FROM dbo.DonVi
UNION ALL SELECT N'DM_KichCo', COUNT(*) FROM dbo.DM_KichCo
UNION ALL SELECT N'QuanNhan', COUNT(*) FROM dbo.QuanNhan
UNION ALL SELECT N'DM_QuanTrang', COUNT(*) FROM dbo.DM_QuanTrang
UNION ALL SELECT N'DotCapPhat', COUNT(*) FROM dbo.DotCapPhat
UNION ALL SELECT N'PhieuNhapKho', COUNT(*) FROM dbo.PhieuNhapKho
UNION ALL SELECT N'PhieuXuatKho', COUNT(*) FROM dbo.PhieuXuatKho
UNION ALL SELECT N'TonKho', COUNT(*) FROM dbo.TonKho;
GO
