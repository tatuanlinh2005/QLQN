/* Chay sau 01. SQL Server 2016 SP1+.
   Rang buoc lien dong / lien bang co the kiem tra doc lap voi workflow.
   Cac giao dich lap, gui, duyet, nhap, xuat van can Stored Procedure.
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
CREATE OR ALTER TRIGGER dbo.trg_DonVi_KhongChuTrinh
ON dbo.DonVi
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(MaDonViCha) AND NOT UPDATE(MaDonVi) RETURN;

    DECLARE @SoDonVi bigint, @CoChuTrinh bit = 0;
    SELECT @SoDonVi = COUNT_BIG(MaDonVi)
    FROM dbo.DonVi WITH (UPDLOCK, HOLDLOCK);

    ;WITH CayCha AS (
        SELECT MaDonVi AS MaGoc, MaDonViCha, CAST(0 AS bigint) AS DoSau
        FROM inserted
        UNION ALL
        SELECT c.MaGoc, d.MaDonViCha, c.DoSau + 1
        FROM CayCha AS c
        JOIN dbo.DonVi AS d ON d.MaDonVi = c.MaDonViCha
        WHERE c.DoSau < @SoDonVi AND c.MaDonViCha <> c.MaGoc
    )
    SELECT @CoChuTrinh = 1
    FROM CayCha
    WHERE MaDonViCha = MaGoc
    OPTION (MAXRECURSION 0);

    IF @CoChuTrinh = 1
        THROW 50001, N'Cơ cấu đơn vị không được tạo chu trình.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_TieuChuan_KiemTraHieuLuc
ON dbo.TieuChuanCapPhat
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    -- Khoang hieu luc [TuNgay, DenNgay]; NULL la vo thoi han.
    -- Khoa pham vi chi muc de tranh hai phien ban chong lan khi ghi dong thoi.
    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        JOIN dbo.TieuChuanCapPhat AS t WITH (UPDLOCK, HOLDLOCK)
            ON t.MaQuanTrang = i.MaQuanTrang
           AND t.MaDoiTuong = i.MaDoiTuong
           AND t.MaTieuChuan <> i.MaTieuChuan
        WHERE (i.DenNgay IS NULL OR t.TuNgay <= i.DenNgay)
          AND (t.DenNgay IS NULL OR i.TuNgay <= t.DenNgay)
    )
        THROW 50002, N'Các phiên bản tiêu chuẩn của cùng mặt hàng và đối tượng không được chồng lấn.', 1;

    -- Tieu chuan da duoc tham chieu: khong sua dinh muc, nien han, doi tuong,
    -- mat hang, ngay bat dau; duoc ket thuc hieu luc neu khong anh huong lich su.
    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        JOIN deleted AS d ON d.MaTieuChuan = i.MaTieuChuan
        JOIN dbo.CapPhatCaNhan AS cp ON cp.MaTieuChuan = i.MaTieuChuan
        WHERE i.MaQuanTrang <> d.MaQuanTrang
           OR i.MaDoiTuong <> d.MaDoiTuong
           OR i.SoLuongDinhMuc <> d.SoLuongDinhMuc
           OR i.NienHan <> d.NienHan
           OR i.TuNgay <> d.TuNgay
           OR (i.DenNgay IS NOT NULL AND cp.NgayNhan > i.DenNgay)
    )
        THROW 50003, N'Không được thay đổi căn cứ tiêu chuẩn đã sử dụng trong lịch sử cấp phát.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_QuanTrang_KichCo_QuyUoc
ON dbo.QuanTrang_KichCo
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        JOIN dbo.DM_QuanTrang AS qt ON qt.MaQuanTrang = i.MaQuanTrang
        WHERE (qt.CoKichCo = 0 AND i.MaKichCo <> 'KC00')
           OR (qt.CoKichCo = 1 AND i.MaKichCo = 'KC00')
    )
        THROW 50004, N'Mặt hàng không có kích cỡ chỉ dùng KC00; mặt hàng có kích cỡ không dùng KC00.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_DM_QuanTrang_QuyUocKichCo
ON dbo.DM_QuanTrang
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(CoKichCo) RETURN;
    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        JOIN dbo.QuanTrang_KichCo AS kc ON kc.MaQuanTrang = i.MaQuanTrang
        WHERE (i.CoKichCo = 0 AND kc.MaKichCo <> 'KC00')
           OR (i.CoKichCo = 1 AND kc.MaKichCo = 'KC00')
    )
        THROW 50005, N'Không thể đổi cách quản lý kích cỡ khi còn cặp mặt hàng - kích cỡ không phù hợp.', 1;
END;
GO
-- Kiem tra ngu canh phieu nhap, bao ve phieu da thuc hien.
CREATE OR ALTER TRIGGER dbo.trg_PhieuNhap_NguCanh
ON dbo.PhieuNhapKho
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted WHERE TrangThai = N'Đã nhập kho')
        THROW 50006, N'Phiếu đã nhập kho không được sửa hoặc xóa.', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=i.MaDotCapPhat
        WHERE i.LoaiNhap=N'May đo' AND (d.LoaiDot<>N'May đo' OR d.MaKho<>i.MaKho
            OR d.MaNhaCungCap IS NULL OR d.MaNhaCungCap<>i.MaNhaCungCap
            OR d.NgayGuiDanhSachMay IS NULL OR i.NgayLap<d.NgayGuiDanhSachMay
            OR d.NgayBaoMayXong IS NULL OR i.NgayLap<d.NgayBaoMayXong
            OR d.TrangThai NOT IN (N'Đang may',N'Đã lập phiếu',N'Đã đóng'))
    ) THROW 50007, N'Phiếu nhập may đo không khớp đợt, kho, nhà cung cấp; hoặc đợt chưa có thông báo may xong, hoặc phiếu lập trước ngày báo xong.', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.ChiTietPhieuNhap c ON c.MaPhieuNhap=i.MaPhieuNhap
        WHERE (i.LoaiNhap=N'May đo' AND c.MaKichCo<>'KC_MD') OR (i.LoaiNhap=N'Thường' AND c.MaKichCo='KC_MD')
    ) THROW 50008, N'Mã kích cỡ không phù hợp loại phiếu nhập.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_ChiTietPhieuNhap_QuyUoc
ON dbo.ChiTietPhieuNhap
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM (SELECT MaPhieuNhap FROM inserted UNION SELECT MaPhieuNhap FROM deleted) x
        JOIN dbo.PhieuNhapKho p WITH (UPDLOCK,HOLDLOCK) ON p.MaPhieuNhap=x.MaPhieuNhap
        WHERE p.TrangThai IN (N'Đã duyệt',N'Đã nhập kho')
    ) THROW 50009, N'Không sửa chi tiết phiếu nhập đã duyệt hoặc đã nhập.', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.PhieuNhapKho p ON p.MaPhieuNhap=i.MaPhieuNhap
        WHERE (p.LoaiNhap=N'May đo' AND i.MaKichCo<>'KC_MD') OR (p.LoaiNhap=N'Thường' AND i.MaKichCo='KC_MD')
    ) THROW 50010, N'Mã kích cỡ không phù hợp loại nhập.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_PhieuXuat_NguCanh
ON dbo.PhieuXuatKho
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted WHERE TrangThai=N'Đã xuất kho')
        THROW 50011, N'Phiếu đã xuất kho không được sửa hoặc xóa.', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=i.MaDotCapPhat
        WHERE i.MaKho<>d.MaKho OR (d.LoaiDot=N'May đo' AND (d.NgayGuiDanhSachMay IS NULL OR d.NgayBaoMayXong IS NULL OR i.NgayLap<d.NgayBaoMayXong))
    ) THROW 50012, N'Phiếu xuất phải đúng kho của đợt; may đo phải đã gửi danh sách và đã có thông báo may xong.', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=i.MaDotCapPhat
        WHERE i.TrangThai=N'Đã xuất kho' AND d.LoaiDot=N'May đo' AND NOT EXISTS (
            SELECT 1 FROM dbo.PhieuNhapKho p WHERE p.MaDotCapPhat=d.MaDotCapPhat AND p.TrangThai=N'Đã nhập kho'
        )
    ) THROW 50013, N'Chưa nhập hàng may đo của chính đợt.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_ChiTietBaoCao_NguCanh
ON dbo.ChiTietBaoCaoCapPhat
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM (SELECT MaBaoCao FROM inserted UNION SELECT MaBaoCao FROM deleted) x
        JOIN dbo.BaoCaoCapPhatDonVi b WITH (UPDLOCK,HOLDLOCK) ON b.MaBaoCao=x.MaBaoCao
        JOIN dbo.DotCapPhat d WITH (UPDLOCK,HOLDLOCK) ON d.MaDotCapPhat=b.MaDotCapPhat
        WHERE b.TrangThai<>N'Đang lập' OR d.TrangThai<>N'Đang mở' OR d.NgayChotNhuCau IS NOT NULL
    ) THROW 50014, N'Chỉ sửa chi tiết báo cáo đang lập của đợt đang mở chưa chốt.', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaBaoCao=i.MaBaoCao
        JOIN dbo.QuanNhan q ON q.MaQuanNhan=i.MaQuanNhan
        WHERE q.MaDonVi<>b.MaDonVi OR q.TrangThai=0 OR NOT EXISTS (
            SELECT 1 FROM dbo.DotCapPhat_QuanTrang x WHERE x.MaDotCapPhat=b.MaDotCapPhat AND x.MaQuanTrang=i.MaQuanTrang
        )
    ) THROW 50015, N'Quân nhân hoặc mặt hàng không thuộc phạm vi báo cáo.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_PhanBo_NguCanh
ON dbo.ChiTietPhieuXuat_QuanNhan
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM (SELECT MaPhieuXuat FROM inserted UNION SELECT MaPhieuXuat FROM deleted) x
        JOIN dbo.PhieuXuatKho p WITH (UPDLOCK,HOLDLOCK) ON p.MaPhieuXuat=x.MaPhieuXuat
        WHERE p.TrangThai=N'Đã xuất kho'
    ) THROW 50016, N'Không sửa phân bổ đã xuất.', 1;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN dbo.PhieuXuatKho p ON p.MaPhieuXuat=i.MaPhieuXuat
        JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=p.MaDotCapPhat
        JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaBaoCao=i.MaBaoCao
        JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao=i.MaBaoCao AND c.MaQuanTrang=i.MaQuanTrang AND c.MaQuanNhan=i.MaQuanNhan
        WHERE b.MaDotCapPhat<>p.MaDotCapPhat OR b.MaDonVi<>i.MaDonViNhan OR c.SoLuong<>i.SoLuong
           OR b.TrangThai NOT IN (N'Đã gửi',N'Đã gộp vào phiếu')
           OR NOT EXISTS (SELECT 1 FROM dbo.DotCapPhat_QuanTrang x WHERE x.MaDotCapPhat=p.MaDotCapPhat AND x.MaQuanTrang=i.MaQuanTrang)
           OR (i.MaKichCo IS NOT NULL AND ((d.LoaiDot=N'May đo' AND i.MaKichCo<>'KC_MD') OR (d.LoaiDot=N'Định kỳ' AND i.MaKichCo='KC_MD')))
    ) THROW 50017, N'Phân bổ không khớp báo cáo nguồn, đợt, đơn vị, số lượng hoặc loại kích cỡ.', 1;
    -- Khi da duyet, chi cho phep UPDATE MaKichCo de chot co trong giao dich xuat.
    IF EXISTS (
        SELECT 1 FROM (SELECT MaPhieuXuat FROM inserted UNION SELECT MaPhieuXuat FROM deleted) x
        JOIN dbo.PhieuXuatKho p ON p.MaPhieuXuat=x.MaPhieuXuat WHERE p.TrangThai=N'Đã duyệt'
    ) AND (
        EXISTS (SELECT MaPhieuXuat,MaQuanTrang,MaQuanNhan,MaDonViNhan,MaBaoCao,SoLuong FROM inserted EXCEPT SELECT MaPhieuXuat,MaQuanTrang,MaQuanNhan,MaDonViNhan,MaBaoCao,SoLuong FROM deleted)
        OR EXISTS (SELECT MaPhieuXuat,MaQuanTrang,MaQuanNhan,MaDonViNhan,MaBaoCao,SoLuong FROM deleted EXCEPT SELECT MaPhieuXuat,MaQuanTrang,MaQuanNhan,MaDonViNhan,MaBaoCao,SoLuong FROM inserted)
    ) THROW 50018, N'Không đổi nguồn hoặc lượng phân bổ đã duyệt.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_ChiTietPhieuXuat_BaoVe
ON dbo.ChiTietPhieuXuat
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM (SELECT MaPhieuXuat FROM inserted UNION SELECT MaPhieuXuat FROM deleted) x
        JOIN dbo.PhieuXuatKho p WITH (UPDLOCK,HOLDLOCK) ON p.MaPhieuXuat=x.MaPhieuXuat
        WHERE p.TrangThai IN (N'Đã duyệt',N'Đã xuất kho')
    ) THROW 50019, N'Không sửa chi tiết phiếu xuất đã duyệt hoặc đã xuất.', 1;
END;
GO
CREATE OR ALTER TRIGGER dbo.trg_QuanNhan_KhoaHoSo
ON dbo.QuanNhan
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i JOIN deleted old ON old.MaQuanNhan=i.MaQuanNhan
        JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaQuanNhan=i.MaQuanNhan
        JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaBaoCao=c.MaBaoCao
        JOIN dbo.DotCapPhat d WITH (UPDLOCK,HOLDLOCK) ON d.MaDotCapPhat=b.MaDotCapPhat
        WHERE d.NgayChotNhuCau IS NOT NULL AND d.TrangThai<>N'Đã đóng'
          AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu')
          AND (i.MaDonVi<>old.MaDonVi OR i.MaDoiTuong<>old.MaDoiTuong OR i.TrangThai<>old.TrangThai
            OR (d.LoaiDot=N'May đo' AND EXISTS (
                SELECT i.Vong1,i.Vong2,i.Vong3,i.RongVai,i.ChieuDaiTay,i.ChieuDaiChan,i.ChieuDaiThanTren,i.GhiChuMayDo,i.NgayCapNhatMayDo
                EXCEPT SELECT old.Vong1,old.Vong2,old.Vong3,old.RongVai,old.ChieuDaiTay,old.ChieuDaiChan,old.ChieuDaiThanTren,old.GhiChuMayDo,old.NgayCapNhatMayDo
            )))
    ) THROW 50020, N'Hồ sơ hoặc số đo đang được khóa bởi đợt đã chốt chưa đóng.', 1;
END;
GO
