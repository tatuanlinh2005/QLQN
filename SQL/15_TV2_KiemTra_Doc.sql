-- Chỉ kiểm tra đọc; không thay đổi dữ liệu nghiệp vụ.
USE QuanLyQuanTrang24_MayDo;
GO
DECLARE @Nguoi varchar(10), @QN varchar(10), @Dot varchar(15), @Ngay date=CONVERT(date,SYSDATETIME());
SELECT TOP (1) @Nguoi=MaNguoiDung FROM dbo.NguoiDung WHERE MaVaiTro='VT_TLQN' AND TrangThai=1 ORDER BY MaNguoiDung;
SELECT TOP (1) @QN=MaQuanNhan FROM dbo.QuanNhan WHERE TrangThai=1 ORDER BY MaQuanNhan;
SELECT TOP (1) @Dot=MaDotCapPhat FROM dbo.DotCapPhat ORDER BY MaDotCapPhat;
IF @Nguoi IS NULL PRINT N'Chưa có tài khoản Trợ lý quân nhu đang hoạt động.';
ELSE BEGIN
 EXEC dbo.sp_TV2_Dot_DanhSach @Nguoi;
 EXEC dbo.sp_TV2_DonViLapDot @Nguoi;
 IF @QN IS NOT NULL EXEC dbo.sp_TV2_QuyenHuong @QN,@Ngay,@Nguoi;
 EXEC dbo.sp_TV2_LichSu @Nguoi;
 IF @Dot IS NOT NULL EXEC dbo.sp_Dot_TongHopNhuCau @Dot;
END;
-- Kiểm tra chứng từ xuất và phân bổ không khớp (kỳ vọng 0 dòng).
SELECT c.MaPhieuXuat,c.MaQuanTrang,c.SoLuong AS SoLuongPhieu,COALESCE(SUM(a.SoLuong),0) AS SoLuongPhanBo
FROM dbo.ChiTietPhieuXuat c LEFT JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat=c.MaPhieuXuat AND a.MaQuanTrang=c.MaQuanTrang
GROUP BY c.MaPhieuXuat,c.MaQuanTrang,c.SoLuong HAVING c.SoLuong<>COALESCE(SUM(a.SoLuong),0);
GO
