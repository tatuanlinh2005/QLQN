/* 09 - Thu tuc cua Thu kho (TV4): nhan hang, xuat kho, dong dot + view/SP doc cho form.
   Chay sau 01..08 (CREATE OR ALTER, chay lai khong loi). CHUA chay thu tren SQL Server that: chay file 10 de kiem thu.
   Ma loi 60401..60439 danh rieng cho Thu kho. Moi SP ghi chay trong 1 giao dich, loi thi hoan tac toan bo.
   Nguoi thuc hien phai la VT_TK dang hoat dong va khac nguoi lap, nguoi duyet phieu (khop CK_PhieuNhap_Nguoi / CK_PhieuXuat_Nguoi). */
USE QuanLyQuanTrang24_MayDo;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- View doc cho form (khong ghi) ---------- */
CREATE OR ALTER VIEW dbo.vw_PhieuNhapThuKho AS
    SELECT p.MaPhieuNhap, p.MaKho, p.MaNhaCungCap, p.LoaiNhap, p.MaDotCapPhat, p.TrangThai, p.NgayLap, p.NgayDuyet, p.NgayNhap,
           COALESCE(SUM(c.SoLuong), 0) AS TongSoLuong
    FROM dbo.PhieuNhapKho p
    LEFT JOIN dbo.ChiTietPhieuNhap c ON c.MaPhieuNhap = p.MaPhieuNhap
    GROUP BY p.MaPhieuNhap, p.MaKho, p.MaNhaCungCap, p.LoaiNhap, p.MaDotCapPhat, p.TrangThai, p.NgayLap, p.NgayDuyet, p.NgayNhap;
GO
CREATE OR ALTER VIEW dbo.vw_PhieuXuatThuKho AS
    SELECT p.MaPhieuXuat, p.MaKho, p.MaDotCapPhat, d.TenDot, d.LoaiDot, p.TrangThai, p.NgayLap, p.NgayDuyet, p.NgayXuat,
           COALESCE(SUM(c.SoLuong), 0) AS TongSoLuong
    FROM dbo.PhieuXuatKho p
    JOIN dbo.DotCapPhat d ON d.MaDotCapPhat = p.MaDotCapPhat
    LEFT JOIN dbo.ChiTietPhieuXuat c ON c.MaPhieuXuat = p.MaPhieuXuat
    GROUP BY p.MaPhieuXuat, p.MaKho, p.MaDotCapPhat, d.TenDot, d.LoaiDot, p.TrangThai, p.NgayLap, p.NgayDuyet, p.NgayXuat;
GO
-- Dot de frmDongDot liet ke: da lap phieu hoac dang mo; cot DaXuat / DaNhap giup form bat tat nut Dong dot.
CREATE OR ALTER VIEW dbo.vw_DotThuKho AS
    SELECT d.MaDotCapPhat, d.TenDot, d.LoaiDot, d.MaKho, d.MaNhaCungCap, d.TrangThai, d.HanTongHop, d.NgayChotNhuCau, d.NgayBaoMayXong, d.LyDoDong,
           CASE WHEN EXISTS (SELECT 1 FROM dbo.PhieuXuatKho x WHERE x.MaDotCapPhat = d.MaDotCapPhat AND x.TrangThai = N'Đã xuất kho') THEN 1 ELSE 0 END AS DaXuat,
           CASE WHEN EXISTS (SELECT 1 FROM dbo.PhieuNhapKho n WHERE n.MaDotCapPhat = d.MaDotCapPhat AND n.TrangThai = N'Đã nhập kho') THEN 1 ELSE 0 END AS DaNhap
    FROM dbo.DotCapPhat d;
GO

/* ---------- frmXuatKho: xem can xuat so voi ton (khong ghi) ---------- */
-- Kich co du kien: may do = KC_MD; mat hang khong co co = KC00; con lai lay tu ThongSoQuanNhan. Phieu da xuat thi lay co da chot.
CREATE OR ALTER PROCEDURE dbo.sp_PhieuXuat_XemTon @MaPhieuXuat varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Kho varchar(10), @Loai nvarchar(30);
    SELECT @Kho = p.MaKho, @Loai = d.LoaiDot FROM dbo.PhieuXuatKho p JOIN dbo.DotCapPhat d ON d.MaDotCapPhat = p.MaDotCapPhat WHERE p.MaPhieuXuat = @MaPhieuXuat;
    IF @Kho IS NULL THROW 60431, N'Phiếu xuất không tồn tại.', 1;
    ;WITH C AS (
        SELECT a.MaQuanTrang,
               COALESCE(a.MaKichCo, CASE WHEN @Loai = N'May đo' THEN 'KC_MD' ELSE COALESCE(ts.MaKichCo, CASE WHEN q.CoKichCo = 0 THEN 'KC00' END) END) AS MaKichCo,
               a.SoLuong
        FROM dbo.ChiTietPhieuXuat_QuanNhan a
        JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang = a.MaQuanTrang
        LEFT JOIN dbo.ThongSoQuanNhan ts ON ts.MaQuanNhan = a.MaQuanNhan AND ts.MaQuanTrang = a.MaQuanTrang
        WHERE a.MaPhieuXuat = @MaPhieuXuat
    )
    SELECT c.MaQuanTrang, q.TenQuanTrang, c.MaKichCo, SUM(c.SoLuong) AS CanXuat, COALESCE(t.SoLuong, 0) AS Ton,
           CASE WHEN SUM(c.SoLuong) > COALESCE(t.SoLuong, 0) THEN SUM(c.SoLuong) - COALESCE(t.SoLuong, 0) ELSE 0 END AS Thieu
    FROM C c
    JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang = c.MaQuanTrang
    LEFT JOIN dbo.TonKho t ON t.MaKho = @Kho AND t.MaQuanTrang = c.MaQuanTrang AND t.MaKichCo = c.MaKichCo
    GROUP BY c.MaQuanTrang, q.TenQuanTrang, c.MaKichCo, t.SoLuong
    ORDER BY c.MaQuanTrang, c.MaKichCo;
END;
GO

/* ---------- frmDongDot: doi chieu may do (khong ghi) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_Dot_DoiChieuMayDo @MaDotCapPhat varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.DotCapPhat WHERE MaDotCapPhat = @MaDotCapPhat AND LoaiDot = N'May đo')
        THROW 60432, N'Chỉ đợt may đo mới có đối chiếu nhập – xuất.', 1;
    ;WITH N AS (
        SELECT ct.MaQuanTrang, SUM(ct.SoLuong) AS SL
        FROM dbo.PhieuNhapKho pn JOIN dbo.ChiTietPhieuNhap ct ON ct.MaPhieuNhap = pn.MaPhieuNhap
        WHERE pn.MaDotCapPhat = @MaDotCapPhat AND pn.TrangThai = N'Đã nhập kho' AND ct.MaKichCo = 'KC_MD'
        GROUP BY ct.MaQuanTrang
    ), X AS (
        SELECT a.MaQuanTrang, SUM(a.SoLuong) AS SL
        FROM dbo.PhieuXuatKho px JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat = px.MaPhieuXuat
        WHERE px.MaDotCapPhat = @MaDotCapPhat AND px.TrangThai = N'Đã xuất kho' AND a.MaKichCo = 'KC_MD'
        GROUP BY a.MaQuanTrang
    )
    SELECT COALESCE(N.MaQuanTrang, X.MaQuanTrang) AS MaQuanTrang, COALESCE(N.SL, 0) AS DaNhap, COALESCE(X.SL, 0) AS DaXuat,
           COALESCE(N.SL, 0) - COALESCE(X.SL, 0) AS ChenhLech
    FROM N FULL JOIN X ON N.MaQuanTrang = X.MaQuanTrang
    ORDER BY 1;
END;
GO

/* ---------- frmNhapKho ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_PhieuNhap_NhanHang @MaPhieuNhap varchar(15), @NguoiNhan varchar(10)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Kho varchar(10), @NguoiLap varchar(10), @NguoiDuyet varchar(10), @TT nvarchar(30);
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @NguoiNhan AND MaVaiTro = 'VT_TK' AND TrangThai = 1)
            THROW 60401, N'Chỉ Thủ kho đang hoạt động mới nhận hàng vào kho.', 1;
        SELECT @Kho = MaKho, @NguoiLap = NguoiLap, @NguoiDuyet = NguoiDuyet, @TT = TrangThai
        FROM dbo.PhieuNhapKho WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieuNhap = @MaPhieuNhap;
        IF @Kho IS NULL THROW 60402, N'Phiếu nhập không tồn tại.', 1;
        IF @TT <> N'Đã duyệt' THROW 60403, N'Chỉ nhận hàng theo phiếu nhập đã duyệt và chưa nhập kho.', 1;
        IF @NguoiNhan IN (@NguoiLap, @NguoiDuyet) THROW 60404, N'Người nhận hàng phải khác người lập và người duyệt phiếu.', 1;
        IF NOT EXISTS (SELECT 1 FROM dbo.ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap)
            THROW 60405, N'Phiếu nhập không có dòng chi tiết.', 1;

        -- Cong ton theo (kho, mat hang, co); may do cong vao o KC_MD cua kho.
        MERGE dbo.TonKho WITH (HOLDLOCK) AS t
        USING (SELECT @Kho AS MaKho, MaQuanTrang, MaKichCo, SUM(SoLuong) AS SoLuong
               FROM dbo.ChiTietPhieuNhap WHERE MaPhieuNhap = @MaPhieuNhap GROUP BY MaQuanTrang, MaKichCo) AS s
          ON t.MaKho = s.MaKho AND t.MaQuanTrang = s.MaQuanTrang AND t.MaKichCo = s.MaKichCo
        WHEN MATCHED THEN UPDATE SET SoLuong = t.SoLuong + s.SoLuong
        WHEN NOT MATCHED THEN INSERT (MaKho, MaQuanTrang, MaKichCo, SoLuong) VALUES (s.MaKho, s.MaQuanTrang, s.MaKichCo, s.SoLuong);

        UPDATE dbo.PhieuNhapKho SET TrangThai = N'Đã nhập kho', NguoiNhan = @NguoiNhan, NgayNhap = SYSDATETIME()
        WHERE MaPhieuNhap = @MaPhieuNhap AND TrangThai = N'Đã duyệt';
        IF @@ROWCOUNT = 0 THROW 60406, N'Phiếu nhập vừa được người khác xử lý.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION; THROW;
    END CATCH;
END;
GO

/* ---------- frmXuatKho ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_PhieuXuat_XuatKho @MaPhieuXuat varchar(15), @NguoiXuat varchar(10)
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @Kho varchar(10), @Dot varchar(15), @NguoiLap varchar(10), @NguoiDuyet varchar(10), @TT nvarchar(30), @Loai nvarchar(30);
    DECLARE @Ngay datetime2(0) = SYSDATETIME(), @Thieu nvarchar(1000), @SoPhanBo int, @SoCapPhat int;
    DECLARE @NgayDate date = CONVERT(date, @Ngay);
    DECLARE @Can TABLE (MaQuanTrang varchar(10) NOT NULL, MaKichCo varchar(10) NOT NULL, SoLuong int NOT NULL, PRIMARY KEY (MaQuanTrang, MaKichCo));
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @NguoiXuat AND MaVaiTro = 'VT_TK' AND TrangThai = 1)
            THROW 60411, N'Chỉ Thủ kho đang hoạt động mới xuất kho.', 1;
        SELECT @Kho = p.MaKho, @Dot = p.MaDotCapPhat, @NguoiLap = p.NguoiLap, @NguoiDuyet = p.NguoiDuyet, @TT = p.TrangThai, @Loai = d.LoaiDot
        FROM dbo.PhieuXuatKho p WITH (UPDLOCK, HOLDLOCK) JOIN dbo.DotCapPhat d ON d.MaDotCapPhat = p.MaDotCapPhat
        WHERE p.MaPhieuXuat = @MaPhieuXuat;
        IF @Kho IS NULL THROW 60412, N'Phiếu xuất không tồn tại.', 1;
        IF @TT <> N'Đã duyệt' THROW 60413, N'Chỉ xuất kho theo phiếu xuất đã duyệt và chưa xuất.', 1;
        IF @NguoiXuat IN (@NguoiLap, @NguoiDuyet) THROW 60414, N'Người xuất kho phải khác người lập và người duyệt phiếu.', 1;
        SELECT @SoPhanBo = COUNT(*) FROM dbo.ChiTietPhieuXuat_QuanNhan WHERE MaPhieuXuat = @MaPhieuXuat;
        IF @SoPhanBo = 0 THROW 60415, N'Phiếu xuất không có dòng phân bổ.', 1;

        -- 1. Chot kich co tai buoc xuat (trigger chi cho sua MaKichCo khi phieu da duyet).
        UPDATE a SET MaKichCo = CASE WHEN @Loai = N'May đo' THEN 'KC_MD'
                                     ELSE COALESCE(ts.MaKichCo, CASE WHEN q.CoKichCo = 0 THEN 'KC00' END) END
        FROM dbo.ChiTietPhieuXuat_QuanNhan a
        JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang = a.MaQuanTrang
        LEFT JOIN dbo.ThongSoQuanNhan ts ON ts.MaQuanNhan = a.MaQuanNhan AND ts.MaQuanTrang = a.MaQuanTrang
        WHERE a.MaPhieuXuat = @MaPhieuXuat;
        IF EXISTS (SELECT 1 FROM dbo.ChiTietPhieuXuat_QuanNhan WHERE MaPhieuXuat = @MaPhieuXuat AND MaKichCo IS NULL)
            THROW 60416, N'Còn quân nhân chưa có thông số kích cỡ cho mặt hàng trong phiếu; đơn vị phải bổ sung thông số trước khi xuất.', 1;

        -- 2. Khoa va kiem tra ton theo (mat hang, co). Thieu thi bao ro tung dong va hoan tac, khong xuat mot phan.
        INSERT @Can SELECT MaQuanTrang, MaKichCo, SUM(SoLuong) FROM dbo.ChiTietPhieuXuat_QuanNhan WHERE MaPhieuXuat = @MaPhieuXuat GROUP BY MaQuanTrang, MaKichCo;
        SET @Thieu = STUFF((SELECT N'; ' + c.MaQuanTrang + N'/' + c.MaKichCo + N' cần ' + CONVERT(nvarchar(12), c.SoLuong) + N', có ' + CONVERT(nvarchar(12), COALESCE(t.SoLuong, 0))
                            FROM @Can c LEFT JOIN dbo.TonKho t WITH (UPDLOCK, HOLDLOCK) ON t.MaKho = @Kho AND t.MaQuanTrang = c.MaQuanTrang AND t.MaKichCo = c.MaKichCo
                            WHERE COALESCE(t.SoLuong, 0) < c.SoLuong ORDER BY c.MaQuanTrang, c.MaKichCo FOR XML PATH(N'')), 1, 2, N'');
        IF @Thieu IS NOT NULL
        BEGIN
            SET @Thieu = LEFT(N'Tồn kho không đủ: ' + @Thieu, 2000);
            THROW 60417, @Thieu, 1;
        END;
        -- May do: moi mat hang xuat toi da bang so da nhap cua chinh dot (ton KC_MD la ton chung giua cac dot).
        IF @Loai = N'May đo'
        BEGIN
            SET @Thieu = STUFF((SELECT N'; ' + c.MaQuanTrang + N' cần ' + CONVERT(nvarchar(12), c.SoLuong) + N', đã nhập của đợt ' + CONVERT(nvarchar(12), COALESCE(n.SL, 0))
                                FROM @Can c
                                OUTER APPLY (SELECT SUM(ct.SoLuong) AS SL FROM dbo.PhieuNhapKho pn JOIN dbo.ChiTietPhieuNhap ct ON ct.MaPhieuNhap = pn.MaPhieuNhap
                                             WHERE pn.MaDotCapPhat = @Dot AND pn.TrangThai = N'Đã nhập kho' AND ct.MaQuanTrang = c.MaQuanTrang AND ct.MaKichCo = 'KC_MD') n
                                WHERE c.SoLuong > COALESCE(n.SL, 0) ORDER BY c.MaQuanTrang FOR XML PATH(N'')), 1, 2, N'');
            IF @Thieu IS NOT NULL
            BEGIN
                SET @Thieu = LEFT(N'Xuất vượt số hàng may đã nhập của đợt: ' + @Thieu, 2000);
                THROW 60418, @Thieu, 1;
            END;
        END;

        -- 3. Tru ton.
        UPDATE t SET SoLuong = t.SoLuong - c.SoLuong
        FROM dbo.TonKho t JOIN @Can c ON t.MaKho = @Kho AND t.MaQuanTrang = c.MaQuanTrang AND t.MaKichCo = c.MaKichCo;

        -- 4. Chuyen phieu sang Da xuat kho.
        UPDATE dbo.PhieuXuatKho SET TrangThai = N'Đã xuất kho', NguoiXuat = @NguoiXuat, NgayXuat = @Ngay
        WHERE MaPhieuXuat = @MaPhieuXuat AND TrangThai = N'Đã duyệt';
        IF @@ROWCOUNT = 0 THROW 60419, N'Phiếu xuất vừa được người khác xử lý.', 1;

        -- 5. Ghi lich su cap phat: NgayNhan = ngay xuat, HanSuDung = NgayNhan + NienHan thang, tieu chuan hieu luc tai ngay xuat.
        INSERT dbo.CapPhatCaNhan (MaPhieuXuat, MaQuanTrang, MaQuanNhan, MaTieuChuan, NgayNhan, HanSuDung, TrangThaiSuDung)
        SELECT a.MaPhieuXuat, a.MaQuanTrang, a.MaQuanNhan, t.MaTieuChuan, @NgayDate, DATEADD(month, t.NienHan, @NgayDate), N'Đang dùng'
        FROM dbo.ChiTietPhieuXuat_QuanNhan a
        JOIN dbo.QuanNhan q ON q.MaQuanNhan = a.MaQuanNhan
        CROSS APPLY dbo.fn_TieuChuanHieuLuc(a.MaQuanTrang, q.MaDoiTuong, @NgayDate) t
        WHERE a.MaPhieuXuat = @MaPhieuXuat;
        SET @SoCapPhat = @@ROWCOUNT;
        IF @SoCapPhat <> @SoPhanBo
            THROW 60420, N'Có quân nhân chưa có tiêu chuẩn cấp phát hiệu lực tại ngày xuất; không thể ghi lịch sử cấp phát.', 1;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION; THROW;
    END CATCH;
END;
GO

/* ---------- frmDongDot ---------- */
-- Dong dot trong 2 truong hop (giong demo Tro ly):
--  (a) 'Da lap phieu' va phieu xuat 'Da xuat kho' (may do: them phieu nhap 'Da nhap kho' dung kho, NCC). May do: doi chieu nhap - xuat tung mat hang;
--      lech thi @LyDo bat buoc va so lech duoc ghi vao LyDoDong.
--  (b) 'Dang mo' khong phat sinh nhu cau: chua co phieu, khong con bao cao 'Da gui', du bao cao tat ca don vi hoac qua han tong hop.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_Dong @MaDotCapPhat varchar(15), @NguoiThucHien varchar(10), @LyDo nvarchar(500) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    DECLARE @TT nvarchar(30), @Loai nvarchar(30), @Kho varchar(10), @Ncc varchar(10), @Han date, @Lech nvarchar(400), @Ly nvarchar(500);
    DECLARE @LyGoc nvarchar(500) = NULLIF(LTRIM(RTRIM(@LyDo)), N'');
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @NguoiThucHien AND MaVaiTro = 'VT_TK' AND TrangThai = 1)
            THROW 60421, N'Chỉ Thủ kho đang hoạt động mới đóng đợt.', 1;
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
                       WHERE b.MaDotCapPhat = @MaDotCapPhat AND b.TrangThai = N'Đã gửi')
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
PRINT N'Đã tạo thủ tục Thủ kho: sp_PhieuNhap_NhanHang, sp_PhieuXuat_XuatKho, sp_Dot_Dong và các view/SP đọc cho form.';
