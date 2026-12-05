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
-- 1. Doi chieu so luong bang, FK, PK va trigger.
SELECT
    (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) AS SoBang,
    (SELECT COUNT(*) FROM sys.foreign_keys WHERE is_ms_shipped = 0) AS SoKhoaNgoai,
    (SELECT COUNT(*) FROM sys.key_constraints WHERE type = 'PK' AND is_ms_shipped = 0) AS SoKhoaChinh,
    (SELECT COUNT(*) FROM sys.triggers WHERE parent_class = 1 AND is_ms_shipped = 0 AND is_disabled = 0) AS SoTriggerHoatDong;
-- Ky vong: 24 | 49 | 24 | 11 (sau khi chay 02).

-- 2. Danh sach bang.
SELECT SCHEMA_NAME(t.schema_id) AS TenSchema, t.name AS TenBang
FROM sys.tables AS t
WHERE t.is_ms_shipped = 0
ORDER BY t.name;

-- 3. Chi tiet khoa ngoai; khoa ghep co nhieu dong nhung chi tinh 1 FK.
SELECT fk.name AS TenFK, OBJECT_NAME(fk.parent_object_id) AS BangCon,
       COL_NAME(fkc.parent_object_id, fkc.parent_column_id) AS CotCon,
       OBJECT_NAME(fk.referenced_object_id) AS BangCha,
       COL_NAME(fkc.referenced_object_id, fkc.referenced_column_id) AS CotCha,
       fkc.constraint_column_id AS ThuTuCot, fk.is_disabled, fk.is_not_trusted
FROM sys.foreign_keys AS fk
JOIN sys.foreign_key_columns AS fkc ON fkc.constraint_object_id = fk.object_id
WHERE fk.is_ms_shipped = 0
ORDER BY BangCon, TenFK, ThuTuCot;

-- 4. Rang buoc CHECK.
SELECT OBJECT_NAME(parent_object_id) AS TenBang, name AS TenRangBuoc,
       definition AS DieuKien, is_disabled, is_not_trusted
FROM sys.check_constraints
WHERE is_ms_shipped = 0
ORDER BY TenBang, TenRangBuoc;

-- 5. Kiem tra cac rang buoc da khai bao; khong thay the kiem thu workflow.
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO

-- 6. Kiem tra so luong va chi muc UNIQUE loc.
IF (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0) <> 24
 OR (SELECT COUNT(*) FROM sys.foreign_keys WHERE is_ms_shipped=0) <> 49
 OR (SELECT COUNT(*) FROM sys.key_constraints WHERE type='PK' AND is_ms_shipped=0) <> 24
 OR (SELECT COUNT(*) FROM sys.triggers WHERE parent_class=1 AND is_ms_shipped=0 AND is_disabled=0) <> 11
 THROW 50100, N'Cấu trúc không đúng 24 bảng, 49 FK, 24 PK, 11 trigger.', 1;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.PhieuNhapKho') AND name=N'UX_PhieuNhap_Dot' AND is_unique=1 AND has_filter=1 AND is_disabled=0)
 THROW 50101, N'Thiếu chỉ mục duy nhất lọc cho phiếu nhập may đo.',1;
IF (SELECT COUNT(*) FROM dbo.VaiTro WHERE MaVaiTro IN ('VT_QTV','VT_TLQN','VT_TBQN','VT_TK','VT_HV')) <> 5
 OR (SELECT COUNT(*) FROM dbo.DM_KichCo WHERE MaKichCo IN ('KC00','KC_MD')) <> 2
 THROW 50102, N'Chưa khởi tạo đủ danh mục nền.',1;
PRINT N'Đã kiểm tra số lượng cấu trúc và danh mục nền.';
GO
