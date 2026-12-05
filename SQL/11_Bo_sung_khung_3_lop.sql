/* 11 - Khung thu tuc bo sung cho ban WinForms 3 lop (DAL goi dung ten/tham so duoi day).
   Chay SAU 08 va 09. Moi SP "chua viet" THROW 60999 nhu file 08 de khong ai nham tuong da xong.
   CHUA chay thu tren SQL Server that. */
USE QuanLyQuanTrang24_MayDo;
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON;
GO
-- [TV1] frmLapBaoCao: xoa mot dong cua bao cao dang lap (bao cao phai 'Dang lap', don vi chi xoa dong cua minh).
CREATE OR ALTER PROCEDURE dbo.sp_BaoCao_XoaDong @MaBaoCao int, @MaQuanNhan varchar(10), @MaQuanTrang varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV1]: sp_BaoCao_XoaDong', 1; END;
GO
-- [TV2] frmDotCapPhat: sua ke hoach dot bi 'Tu choi' va trinh lai (dot ve 'Cho duyet'), cap nhat DotCapPhat_QuanTrang / DotCapPhat_DonVi.
CREATE OR ALTER PROCEDURE dbo.sp_Dot_Sua
    @MaDotCapPhat varchar(15), @TenDot nvarchar(150), @MaKho varchar(10), @NguoiThucHien varchar(10),
    @HanTongHop date, @NgayHenCapPhat date, @MaNhaCungCap varchar(10) = NULL, @DsQuanTrang nvarchar(max), @DsDonVi nvarchar(max)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_Dot_Sua', 1; END;
GO
-- [TV2] frmTongHopNhuCau: chot nhu cau dot may do (set NgayChotNhuCau, dot 'Dang mo' -> 'Dang may'). Can thong nhat voi sp_Dot_GuiDanhSachMay (file 08 dang gop chot + gui).
CREATE OR ALTER PROCEDURE dbo.sp_Dot_ChotNhuCau @MaDotCapPhat varchar(15), @NguoiThucHien varchar(10)
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_Dot_ChotNhuCau', 1; END;
GO
-- [TV2] frmLapPhieuNhap: sua va trinh lai phieu nhap bi 'Tu choi' (thay chi tiet, ve 'Cho duyet').
CREATE OR ALTER PROCEDURE dbo.sp_PhieuNhap_Sua @MaPhieuNhap varchar(15), @NguoiThucHien varchar(10), @ChiTiet dbo.tt_ChiTietNhap READONLY
AS BEGIN SET NOCOUNT ON; THROW 60999, N'TODO [TV2]: sp_PhieuNhap_Sua', 1; END;
GO
