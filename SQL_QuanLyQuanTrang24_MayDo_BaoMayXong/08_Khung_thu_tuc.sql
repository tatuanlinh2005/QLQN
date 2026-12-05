/* 08_Khung_thu_tuc.sql - KHUNG thu tuc luu tru, ham, view theo thanh vien.
   Chay SAU 01-03 (co the sau 06). Chua chay thu tren SQL Server that.
   Chia viec: [TV1] Quan ly don vi, [TV2] Tro ly, [TV3] Truong ban + danh muc, [TV4] Thu kho.
   Ham/ham dung chung (fn_*) viet o tuan 1, ai cung goi duoc.
   Ma loi cua SP: 60001 tro len (trigger dung 50001-50020, ten SP: sp_<Bang>_<HanhDong>).
   Moi SP "chua viet" se THROW 60999 de khong ai nham tuong da xong.
   WinForms chi goi SP; khong ghi truc tiep vao bang (xem 01_Tao_CSDL).
   Vai tro: VT_QTV, VT_TLQN (tro ly), VT_TBQN (truong ban), VT_TK (thu kho), VT_HV.
   NienHan tinh theo THANG (DATEADD(month, NienHan, NgayNhan)). */
USE QuanLyQuanTrang24_MayDo;
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON;
GO

/* ===== DUNG CHUNG (tuan 1) ===== */
CREATE OR ALTER FUNCTION dbo.fn_TieuChuanHieuLuc (@MaQuanTrang varchar(10), @MaDoiTuong varchar(10), @Ngay date)
RETURNS TABLE AS RETURN
    SELECT TOP (1) t.MaTieuChuan, t.SoLuongDinhMuc, t.NienHan
    FROM dbo.TieuChuanCapPhat t
    WHERE t.MaQuanTrang = @MaQuanTrang AND t.MaDoiTuong = @MaDoiTuong
      AND t.TuNgay <= @Ngay AND (t.DenNgay IS NULL OR t.DenNgay >= @Ngay)   -- gom ca TuNgay va DenNgay
    ORDER BY t.TuNgay DESC;
GO
CREATE OR ALTER FUNCTION dbo.fn_QuyenHuongConLai (@MaQuanNhan varchar(10), @MaQuanTrang varchar(10), @Ngay date)
RETURNS int AS
BEGIN
    DECLARE @DinhMuc int, @DaCap int;
    SELECT @DinhMuc = t.SoLuongDinhMuc
    FROM dbo.QuanNhan q CROSS APPLY dbo.fn_TieuChuanHieuLuc(@MaQuanTrang, q.MaDoiTuong, @Ngay) t
    WHERE q.MaQuanNhan = @MaQuanNhan;
    SELECT @DaCap = COALESCE(SUM(a.SoLuong), 0)
    FROM dbo.CapPhatCaNhan h
    JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat = h.MaPhieuXuat AND a.MaQuanTrang = h.MaQuanTrang AND a.MaQuanNhan = h.MaQuanNhan
    WHERE h.MaQuanNhan = @MaQuanNhan AND h.MaQuanTrang = @MaQuanTrang
      AND h.TrangThaiSuDung = N'Đang dùng' AND h.HanSuDung > @Ngay;
    RETURN CASE WHEN COALESCE(@DinhMuc, 0) > @DaCap THEN @DinhMuc - @DaCap ELSE 0 END;
END;
GO
-- Sau khi tao: doi chieu voi truy van muc 7 cua 07_Kiem_tra_du_lieu (ConDuocCap) de chac chan khop.
CREATE OR ALTER FUNCTION dbo.fn_TonKhaDung (@MaKho varchar(10), @MaQuanTrang varchar(10), @MaKichCo varchar(10))
RETURNS int AS
BEGIN
    RETURN COALESCE((SELECT SoLuong FROM dbo.TonKho WHERE MaKho = @MaKho AND MaQuanTrang = @MaQuanTrang AND MaKichCo = @MaKichCo), 0);
END;
GO
IF TYPE_ID(N'dbo.tt_ChiTietNhap') IS NULL
    CREATE TYPE dbo.tt_ChiTietNhap AS TABLE (MaQuanTrang varchar(10) NOT NULL, MaKichCo varchar(10) NOT NULL, SoLuong int NOT NULL, PRIMARY KEY (MaQuanTrang, MaKichCo));
GO

/* ===== [TV2] TRO LY ===== */
-- Form: frmGuiDanhSachMay_BaoXong (nut "Ghi nhan nha cung cap bao may xong"). DA VIET DAY DU.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_GhiBaoMayXong
    @MaDotCapPhat varchar(15), @NguoiThucHien varchar(10), @NgayBao datetime2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;
    SET @NgayBao = COALESCE(@NgayBao, SYSDATETIME());
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WHERE MaNguoiDung = @NguoiThucHien AND MaVaiTro = 'VT_TLQN' AND TrangThai = 1)
            THROW 60001, N'Chỉ Trợ lý đang hoạt động mới ghi nhận báo may xong.', 1;
        UPDATE dbo.DotCapPhat SET NgayBaoMayXong = @NgayBao
        WHERE MaDotCapPhat = @MaDotCapPhat AND LoaiDot = N'May đo' AND TrangThai = N'Đang may' AND NgayBaoMayXong IS NULL;
        IF @@ROWCOUNT = 0
            THROW 60002, N'Đợt không tồn tại, không phải đợt may đo đang may, hoặc đã ghi báo xong.', 1;
        COMMIT TRANSACTION;   -- neu @NgayBao < NgayGuiDanhSachMay: CHECK CK_Dot_BaoXong (loi 547) tu choi.
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION; THROW;
    END CATCH;
END;
GO
-- Form: frmDotCapPhat. Tao dot (Cho duyet) + DotCapPhat_QuanTrang + DotCapPhat_DonVi.
-- @DsQuanTrang, @DsDonVi: chuoi ma cach nhau dau phay (dung STRING_SPLIT). Kiem tra: nguoi tao la VT_TLQN; may dat can NCC.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_Tao
    @MaDotCapPhat varchar(15), @TenDot nvarchar(150), @MaKho varchar(10), @NguoiTao varchar(10),
    @HanTongHop date, @NgayHenCapPhat date, @LoaiDot nvarchar(30), @MaNhaCungCap varchar(10) = NULL,
    @DsQuanTrang nvarchar(max), @DsDonVi nvarchar(max)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_Dot_Tao', 1; END;
GO
-- Form: frmTongHopNhuCau. Gia han han tong hop: chi khi dot 'Dang mo'; han moi >= han cu, <= NgayHenCapPhat.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_GiaHanTongHop @MaDotCapPhat varchar(15), @HanMoi date, @NguoiThucHien varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_Dot_GiaHanTongHop', 1; END;
GO
-- Form: frmTongHopNhuCau. Tra bao cao ve don vi: 'Da gui' -> 'Dang lap' (xoa NguoiGui, NgayGui), bat buoc LyDoTraLai.
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_TraLai @MaBaoCao int, @LyDo nvarchar(500), @NguoiThucHien varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_BaoCao_TraLai', 1; END;
GO
-- Form: frmTongHopNhuCau. Chi DOC: nhu cau theo (quan trang, co) tu cac bao cao 'Da gui'; ket hop fn_TonKhaDung (dot dinh ky).
CREATE OR ALTER PROCEDURE dbo.sp_Dot_TongHopNhuCau @MaDotCapPhat varchar(15)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_Dot_TongHopNhuCau', 1; END;
GO
-- Form: frmGuiDanhSachMay_BaoXong. Dot may do 'Dang mo' -> 'Dang may': set NgayChotNhuCau, NgayGuiDanhSachMay = now. Can >= 1 bao cao 'Da gui'.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_GuiDanhSachMay @MaDotCapPhat varchar(15), @NguoiThucHien varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_Dot_GuiDanhSachMay', 1; END;
GO
-- Form: frmLapPhieuNhap. Phieu nhap 'Cho duyet'. May do: dot phai 'Dang may' va co NgayBaoMayXong (trigger 50007 bao ve them).
CREATE OR ALTER PROCEDURE dbo.sp_PhieuNhap_Lap
    @MaPhieuNhap varchar(15), @MaKho varchar(10), @MaNhaCungCap varchar(10), @NguoiLap varchar(10),
    @LoaiNhap nvarchar(30), @MaDotCapPhat varchar(15) = NULL, @ChiTiet dbo.tt_ChiTietNhap READONLY
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_PhieuNhap_Lap', 1; END;
GO
-- Form: frmLapPhieuXuat (nang nhat). Gop cac bao cao 'Da gui' cua dot -> ChiTietPhieuXuat + ChiTietPhieuXuat_QuanNhan (CURSOR duyet bao cao/dong),
-- MaKichCo: dinh ky lay tu ThongSoQuanNhan, may do dung 'KC_MD'. Bao cao -> 'Da gop vao phieu'; dot -> 'Da lap phieu' (set NgayChotNhuCau neu dinh ky).
-- Kiem tra: dinh ky du ton fn_TonKhaDung; may do xuat <= nhap cua chinh dot; moi dong con quyen huong fn_QuyenHuongConLai.
CREATE OR ALTER PROCEDURE dbo.sp_PhieuXuat_Lap @MaPhieuXuat varchar(15), @MaDotCapPhat varchar(15), @NguoiLap varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_PhieuXuat_Lap', 1; END;
GO

/* ===== [TV1] QUAN LY DON VI ===== */
-- Form: frmSoDoMayDo. Cap nhat 9 cot so do, NgayCapNhatMayDo = hom nay (trigger trg_QuanNhan_KhoaHoSo co the khoa ho so).
CREATE OR ALTER PROCEDURE dbo.sp_QuanNhan_CapNhatSoDo
    @MaQuanNhan varchar(10), @Vong1 decimal(5,1), @Vong2 decimal(5,1), @Vong3 decimal(5,1), @RongVai decimal(5,1),
    @ChieuDaiTay decimal(5,1), @ChieuDaiChan decimal(5,1), @ChieuDaiThanTren decimal(5,1), @GhiChuMayDo nvarchar(255) = NULL
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV1]: sp_QuanNhan_CapNhatSoDo', 1; END;
GO
-- Form: frmThongSoKichCo. MERGE (quan nhan, quan trang) -> co; khong cho KC_MD (CK_ThongSo_KhongMayDo).
CREATE OR ALTER PROCEDURE dbo.sp_ThongSo_Luu @MaQuanNhan varchar(10), @MaQuanTrang varchar(10), @MaKichCo varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV1]: sp_ThongSo_Luu', 1; END;
GO
-- Form: frmLapBaoCao. Mo bao cao cua (dot, don vi) o trang thai 'Dang lap' neu chua co; dot phai 'Dang mo' va don vi thuoc dot.
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_Mo @MaDotCapPhat varchar(15), @MaDonVi varchar(10), @MaBaoCao int OUTPUT
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV1]: sp_BaoCao_Mo', 1; END;
GO
-- Form: frmLapBaoCao. Them/sua dong. Kiem tra: bao cao 'Dang lap'; quan nhan thuoc don vi; quan trang thuoc dot;
-- SoLuong <= fn_QuyenHuongConLai; dot dinh ky can ThongSo; dot may do can du 7 so do.
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_LuuDong @MaBaoCao int, @MaQuanNhan varchar(10), @MaQuanTrang varchar(10), @SoLuong int
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV1]: sp_BaoCao_LuuDong', 1; END;
GO
-- Form: frmBaoCaoCuaDonVi. 'Dang lap' -> 'Da gui' (NguoiGui, NgayGui), can >= 1 dong, truoc HanTongHop.
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_Gui @MaBaoCao int, @NguoiGui varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV1]: sp_BaoCao_Gui', 1; END;
GO
CREATE OR ALTER VIEW dbo.vw_BaoCaoTienDo AS
    SELECT v.MaDotCapPhat, v.MaDonVi, COALESCE(b.TrangThai, N'Chưa lập') AS TrangThai, b.NgayGui, COUNT(c.MaQuanNhan) AS SoDong
    FROM dbo.DotCapPhat_DonVi v
    LEFT JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaDotCapPhat = v.MaDotCapPhat AND b.MaDonVi = v.MaDonVi
    LEFT JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao = b.MaBaoCao
    GROUP BY v.MaDotCapPhat, v.MaDonVi, b.TrangThai, b.NgayGui;
GO

/* ===== [TV3] TRUONG BAN + DANH MUC ===== */
-- Form: frmDangNhap. SP chi tra hash; C# kiem tra bcrypt (BCrypt.Net), khong so sanh mat khau trong SQL.
CREATE OR ALTER PROCEDURE dbo.sp_DangNhap_Lay @TenDangNhap varchar(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaNguoiDung, MatKhauHash, HoTen, MaVaiTro, MaDonVi FROM dbo.NguoiDung WHERE TenDangNhap = @TenDangNhap AND TrangThai = 1;
END;
GO
-- Form: frmDuyet. Duyet / tu choi (bat buoc LyDo khi tu choi). Nguoi duyet phai la VT_TBQN va khac nguoi tao.
-- Dot: 'Cho duyet' -> 'Dang mo' | 'Tu choi'. Phieu: 'Cho duyet' -> 'Da duyet' | 'Tu choi'.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_Duyet @MaDotCapPhat varchar(15), @NguoiDuyet varchar(10), @DongY bit, @LyDo nvarchar(500) = NULL
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV3]: sp_Dot_Duyet', 1; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_PhieuNhap_Duyet @MaPhieuNhap varchar(15), @NguoiDuyet varchar(10), @DongY bit, @LyDo nvarchar(500) = NULL
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV3]: sp_PhieuNhap_Duyet', 1; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_PhieuXuat_Duyet @MaPhieuXuat varchar(15), @NguoiDuyet varchar(10), @DongY bit, @LyDo nvarchar(500) = NULL
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV3]: sp_PhieuXuat_Duyet', 1; END;
GO
-- Form: frmThongKeCapPhat. Thong ke so luong da xuat theo don vi, quan trang trong khoang ngay (co @MaDonVi NULL = tat ca; goc cay don vi dung CTE de quy).
CREATE OR ALTER PROCEDURE dbo.sp_ThongKeCapPhat @TuNgay date, @DenNgay date, @MaDonVi varchar(10) = NULL
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV3]: sp_ThongKeCapPhat', 1; END;
GO

/* ===== [TV4] THU KHO ===== */
-- Form: frmNhapKho. 'Da duyet' -> 'Da nhap kho' (NguoiNhan, NgayNhap); cong TonKho (MERGE theo kho, quan trang, co).
-- May do: co la KC_MD (tron chung giua cac dot, xem so nhap rieng cua dot bang ChiTietPhieuNhap).
CREATE OR ALTER PROCEDURE dbo.sp_PhieuNhap_NhanHang @MaPhieuNhap varchar(15), @NguoiNhan varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV4]: sp_PhieuNhap_NhanHang', 1; END;
GO
-- Form: frmXuatKho. 'Da duyet' -> 'Da xuat kho'; tru TonKho theo phan bo (khoa UPDLOCK, tranh am);
-- ghi CapPhatCaNhan: NgayNhan = ngay xuat, HanSuDung = DATEADD(month, NienHan, NgayNhan), MaTieuChuan = fn_TieuChuanHieuLuc(NgayNhan).
-- May do: tong xuat tung mat hang <= tong nhap cua phieu nhap cung dot.
CREATE OR ALTER PROCEDURE dbo.sp_PhieuXuat_XuatKho @MaPhieuXuat varchar(15), @NguoiXuat varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV4]: sp_PhieuXuat_XuatKho', 1; END;
GO
-- Form: frmDongDot. 'Da lap phieu' -> 'Da dong' khi phieu xuat 'Da xuat kho'. LyDoDong bat buoc (CK_Dot_Dong): mac dinh N'Hoàn thành';
-- dot may do: doi chieu tong nhap va tong xuat tung mat hang, lech thi ghi ro so lech vao LyDoDong.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_Dong @MaDotCapPhat varchar(15), @NguoiThucHien varchar(10), @LyDo nvarchar(500) = NULL
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV4]: sp_Dot_Dong', 1; END;
GO
CREATE OR ALTER VIEW dbo.vw_TonKho AS
    SELECT k.MaKho, k.TenKho, q.MaQuanTrang, q.TenQuanTrang, t.MaKichCo, t.SoLuong
    FROM dbo.TonKho t JOIN dbo.KhoHang k ON k.MaKho = t.MaKho JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang = t.MaQuanTrang;
GO
-- Form: frmLichSuCapPhat. Lich su cap phat cua tung quan nhan (con han / het han).
CREATE OR ALTER VIEW dbo.vw_LichSuCapPhat AS
    SELECT h.MaQuanNhan, n.HoTen, n.MaDonVi, h.MaQuanTrang, q.TenQuanTrang, a.SoLuong, h.NgayNhan, h.HanSuDung, h.TrangThaiSuDung
    FROM dbo.CapPhatCaNhan h
    JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat = h.MaPhieuXuat AND a.MaQuanTrang = h.MaQuanTrang AND a.MaQuanNhan = h.MaQuanNhan
    JOIN dbo.QuanNhan n ON n.MaQuanNhan = h.MaQuanNhan
    JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang = h.MaQuanTrang;
GO
PRINT N'Đã tạo khung thủ tục. Các SP còn TODO sẽ báo lỗi 60999 cho tới khi viết xong.';
