/* 07 - Các truy vấn chỉ đọc; đối chiếu với dữ liệu gốc vừa nạp.
   Sau khi thực hiện nghiệp vụ, số đếm sẽ thay đổi; các kiểm tra lịch sử dùng giả định chưa chuyển đơn vị/đối tượng.
*/
USE QuanLyQuanTrang24_MayDo;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
-- 1. Quân số từng đơn vị và đối tượng
SELECT d.MaDonVi,d.TenDonVi,COUNT(q.MaQuanNhan) SoQuanNhan FROM dbo.DonVi d LEFT JOIN dbo.QuanNhan q ON q.MaDonVi=d.MaDonVi GROUP BY d.MaDonVi,d.TenDonVi ORDER BY d.MaDonVi;
SELECT t.MaDoiTuong,t.TenDoiTuong,COUNT(q.MaQuanNhan) SoQuanNhan FROM dbo.DM_DoiTuong t LEFT JOIN dbo.QuanNhan q ON q.MaDoiTuong=t.MaDoiTuong GROUP BY t.MaDoiTuong,t.TenDoiTuong;
-- 2. Số đếm 24 bảng
SELECT N'DonVi' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(7 AS bigint) AS DuKien FROM dbo.DonVi
UNION ALL
SELECT N'QuanNhan' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(175 AS bigint) AS DuKien FROM dbo.QuanNhan
UNION ALL
SELECT N'VaiTro' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(5 AS bigint) AS DuKien FROM dbo.VaiTro
UNION ALL
SELECT N'NguoiDung' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(9 AS bigint) AS DuKien FROM dbo.NguoiDung
UNION ALL
SELECT N'DM_DoiTuong' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(3 AS bigint) AS DuKien FROM dbo.DM_DoiTuong
UNION ALL
SELECT N'DM_QuanTrang' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(6 AS bigint) AS DuKien FROM dbo.DM_QuanTrang
UNION ALL
SELECT N'DM_KichCo' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(14 AS bigint) AS DuKien FROM dbo.DM_KichCo
UNION ALL
SELECT N'QuanTrang_KichCo' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(23 AS bigint) AS DuKien FROM dbo.QuanTrang_KichCo
UNION ALL
SELECT N'ThongSoQuanNhan' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(1050 AS bigint) AS DuKien FROM dbo.ThongSoQuanNhan
UNION ALL
SELECT N'TieuChuanCapPhat' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(19 AS bigint) AS DuKien FROM dbo.TieuChuanCapPhat
UNION ALL
SELECT N'NhaCungCap' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(2 AS bigint) AS DuKien FROM dbo.NhaCungCap
UNION ALL
SELECT N'KhoHang' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(2 AS bigint) AS DuKien FROM dbo.KhoHang
UNION ALL
SELECT N'PhieuNhapKho' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(9 AS bigint) AS DuKien FROM dbo.PhieuNhapKho
UNION ALL
SELECT N'ChiTietPhieuNhap' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(51 AS bigint) AS DuKien FROM dbo.ChiTietPhieuNhap
UNION ALL
SELECT N'TonKho' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(46 AS bigint) AS DuKien FROM dbo.TonKho
UNION ALL
SELECT N'DotCapPhat' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(15 AS bigint) AS DuKien FROM dbo.DotCapPhat
UNION ALL
SELECT N'DotCapPhat_QuanTrang' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(19 AS bigint) AS DuKien FROM dbo.DotCapPhat_QuanTrang
UNION ALL
SELECT N'DotCapPhat_DonVi' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(33 AS bigint) AS DuKien FROM dbo.DotCapPhat_DonVi
UNION ALL
SELECT N'BaoCaoCapPhatDonVi' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(30 AS bigint) AS DuKien FROM dbo.BaoCaoCapPhatDonVi
UNION ALL
SELECT N'ChiTietBaoCaoCapPhat' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(860 AS bigint) AS DuKien FROM dbo.ChiTietBaoCaoCapPhat
UNION ALL
SELECT N'PhieuXuatKho' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(9 AS bigint) AS DuKien FROM dbo.PhieuXuatKho
UNION ALL
SELECT N'ChiTietPhieuXuat' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(11 AS bigint) AS DuKien FROM dbo.ChiTietPhieuXuat
UNION ALL
SELECT N'ChiTietPhieuXuat_QuanNhan' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(382 AS bigint) AS DuKien FROM dbo.ChiTietPhieuXuat_QuanNhan
UNION ALL
SELECT N'CapPhatCaNhan' AS TenBang,COUNT_BIG(1) AS ThucTe,CAST(227 AS bigint) AS DuKien FROM dbo.CapPhatCaNhan;
-- 3. Tổng quan các đợt
SELECT d.MaDotCapPhat,d.TenDot,d.LoaiDot,d.TrangThai,d.MaKho,d.MaNhaCungCap,d.HanTongHop,d.NgayChotNhuCau,d.NgayGuiDanhSachMay,d.NgayBaoMayXong,d.LyDoTuChoi,d.LyDoDong,p.MaPhieuNhap,p.TrangThai AS TTNhap,x.MaPhieuXuat,x.TrangThai AS TTXuat FROM dbo.DotCapPhat d LEFT JOIN dbo.PhieuNhapKho p ON p.MaDotCapPhat=d.MaDotCapPhat LEFT JOIN dbo.PhieuXuatKho x ON x.MaDotCapPhat=d.MaDotCapPhat ORDER BY d.MaDotCapPhat;
-- 4. Tiến độ và tổng nhu cầu DCP003
SELECT v.MaDonVi,b.MaBaoCao,COALESCE(b.TrangThai,N'Chưa lập') AS TrangThai,b.NgayGui,COUNT(c.MaQuanNhan) AS SoDong FROM dbo.DotCapPhat_DonVi v LEFT JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaDotCapPhat=v.MaDotCapPhat AND b.MaDonVi=v.MaDonVi LEFT JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao=b.MaBaoCao WHERE v.MaDotCapPhat='DCP003' GROUP BY v.MaDonVi,b.MaBaoCao,b.TrangThai,b.NgayGui ORDER BY v.MaDonVi;
SELECT b.MaDonVi,c.MaQuanTrang,q.TenQuanTrang,q.DonViTinh,SUM(c.SoLuong) NhuCau FROM dbo.BaoCaoCapPhatDonVi b JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao=b.MaBaoCao JOIN dbo.DM_QuanTrang q ON q.MaQuanTrang=c.MaQuanTrang WHERE b.MaDotCapPhat='DCP003' AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu') GROUP BY b.MaDonVi,c.MaQuanTrang,q.TenQuanTrang,q.DonViTinh ORDER BY b.MaDonVi,c.MaQuanTrang;
;WITH N AS (SELECT c.MaQuanTrang,s.MaKichCo,SUM(c.SoLuong) NhuCau FROM dbo.BaoCaoCapPhatDonVi b JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao=b.MaBaoCao JOIN dbo.ThongSoQuanNhan s ON s.MaQuanNhan=c.MaQuanNhan AND s.MaQuanTrang=c.MaQuanTrang WHERE b.MaDotCapPhat='DCP003' AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu') GROUP BY c.MaQuanTrang,s.MaKichCo)
SELECT n.MaQuanTrang,n.MaKichCo,n.NhuCau,COALESCE(k.SoLuong,0) Ton,CASE WHEN n.NhuCau>COALESCE(k.SoLuong,0) THEN n.NhuCau-COALESCE(k.SoLuong,0) ELSE 0 END Thieu FROM N n LEFT JOIN dbo.TonKho k ON k.MaKho='KH01' AND k.MaQuanTrang=n.MaQuanTrang AND k.MaKichCo=n.MaKichCo ORDER BY n.MaQuanTrang,n.MaKichCo;
-- 5. Danh sách may đo từ nguồn đang khóa (DCP007)
SELECT b.MaDotCapPhat,b.MaDonVi,q.MaQuanNhan,q.HoTen,c.MaQuanTrang,c.SoLuong,q.Vong1,q.Vong2,q.Vong3,q.RongVai,q.ChieuDaiTay,q.ChieuDaiChan,q.ChieuDaiThanTren,q.NgayCapNhatMayDo FROM dbo.BaoCaoCapPhatDonVi b JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao=b.MaBaoCao JOIN dbo.QuanNhan q ON q.MaQuanNhan=c.MaQuanNhan WHERE b.MaDotCapPhat='DCP007' AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu') ORDER BY b.MaDonVi,q.MaQuanNhan;
-- 6. Chứng từ nhập/xuất, lý do từ chối và kho
SELECT MaPhieuNhap,MaDotCapPhat,MaKho,MaNhaCungCap,LoaiNhap,TrangThai,LyDoTuChoi FROM dbo.PhieuNhapKho ORDER BY MaPhieuNhap;
SELECT MaPhieuXuat,MaDotCapPhat,MaKho,TrangThai,LyDoTuChoi FROM dbo.PhieuXuatKho ORDER BY MaPhieuXuat;
SELECT MaKho,MaQuanTrang,MaKichCo,SoLuong FROM dbo.TonKho ORDER BY MaKho,MaQuanTrang,MaKichCo;
-- 7. Lịch sử cấp phát và quyền hưởng còn lại tại ngày chạy
DECLARE @t date=CONVERT(date,GETDATE());
SELECT q.MaDonVi,q.MaQuanNhan,t.MaQuanTrang,t.SoLuongDinhMuc,COALESCE(h.SL,0) ConHan,CASE WHEN t.SoLuongDinhMuc>COALESCE(h.SL,0) THEN t.SoLuongDinhMuc-COALESCE(h.SL,0) ELSE 0 END ConDuocCap FROM dbo.QuanNhan q JOIN dbo.TieuChuanCapPhat t ON t.MaDoiTuong=q.MaDoiTuong AND t.TuNgay<=@t AND (t.DenNgay IS NULL OR t.DenNgay>=@t) OUTER APPLY (SELECT SUM(a.SoLuong) SL FROM dbo.CapPhatCaNhan c JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat=c.MaPhieuXuat AND a.MaQuanTrang=c.MaQuanTrang AND a.MaQuanNhan=c.MaQuanNhan WHERE c.MaQuanNhan=q.MaQuanNhan AND c.MaQuanTrang=t.MaQuanTrang AND c.NgayNhan<=@t AND c.HanSuDung>@t AND c.TrangThaiSuDung<>N'Đã thu hồi') h ORDER BY q.MaDonVi,q.MaQuanNhan,t.MaQuanTrang;
-- 8. Đối chiếu bất biến: kết quả cuối mong đợi 0 dòng trên bộ dữ liệu ban đầu.
CREATE TABLE #Loi (NoiDung nvarchar(200),Ma nvarchar(100));
INSERT #Loi SELECT N'Tổng chi tiết xuất khác phân bổ',c.MaPhieuXuat+':'+c.MaQuanTrang FROM dbo.ChiTietPhieuXuat c OUTER APPLY (SELECT SUM(a.SoLuong) SL FROM dbo.ChiTietPhieuXuat_QuanNhan a WHERE a.MaPhieuXuat=c.MaPhieuXuat AND a.MaQuanTrang=c.MaQuanTrang) x WHERE c.SoLuong<>COALESCE(x.SL,0);
INSERT #Loi SELECT N'Nguồn báo cáo không khớp phân bổ',a.MaPhieuXuat+':'+a.MaQuanNhan FROM dbo.ChiTietPhieuXuat_QuanNhan a JOIN dbo.PhieuXuatKho p ON p.MaPhieuXuat=a.MaPhieuXuat JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaBaoCao=a.MaBaoCao JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao=a.MaBaoCao AND c.MaQuanTrang=a.MaQuanTrang AND c.MaQuanNhan=a.MaQuanNhan WHERE b.MaDotCapPhat<>p.MaDotCapPhat OR a.MaDonViNhan<>b.MaDonVi OR a.SoLuong<>c.SoLuong OR b.TrangThai<>N'Đã gộp vào phiếu';
INSERT #Loi SELECT N'Báo cáo đã gộp thiếu phân bổ',CONVERT(varchar(15),b.MaBaoCao)+':'+c.MaQuanNhan FROM dbo.BaoCaoCapPhatDonVi b JOIN dbo.ChiTietBaoCaoCapPhat c ON c.MaBaoCao=b.MaBaoCao LEFT JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaBaoCao=c.MaBaoCao AND a.MaQuanTrang=c.MaQuanTrang AND a.MaQuanNhan=c.MaQuanNhan WHERE b.TrangThai=N'Đã gộp vào phiếu' AND a.MaPhieuXuat IS NULL;
INSERT #Loi SELECT N'Lịch sử hoặc kích cỡ không khớp trạng thái xuất',a.MaPhieuXuat+':'+a.MaQuanNhan FROM dbo.ChiTietPhieuXuat_QuanNhan a JOIN dbo.PhieuXuatKho p ON p.MaPhieuXuat=a.MaPhieuXuat LEFT JOIN dbo.CapPhatCaNhan h ON h.MaPhieuXuat=a.MaPhieuXuat AND h.MaQuanTrang=a.MaQuanTrang AND h.MaQuanNhan=a.MaQuanNhan WHERE (p.TrangThai=N'Đã xuất kho' AND (a.MaKichCo IS NULL OR h.MaCapPhat IS NULL)) OR (p.TrangThai<>N'Đã xuất kho' AND (h.MaCapPhat IS NOT NULL OR a.MaKichCo IS NOT NULL));
INSERT #Loi SELECT N'Sai phiên bản tiêu chuẩn hoặc hạn sử dụng',CONVERT(varchar(20),h.MaCapPhat) FROM dbo.CapPhatCaNhan h JOIN dbo.TieuChuanCapPhat t ON t.MaTieuChuan=h.MaTieuChuan JOIN dbo.QuanNhan q ON q.MaQuanNhan=h.MaQuanNhan JOIN dbo.PhieuXuatKho p ON p.MaPhieuXuat=h.MaPhieuXuat WHERE t.MaQuanTrang<>h.MaQuanTrang OR t.MaDoiTuong<>q.MaDoiTuong OR h.NgayNhan<>CONVERT(date,p.NgayXuat) OR h.NgayNhan<t.TuNgay OR (t.DenNgay IS NOT NULL AND h.NgayNhan>t.DenNgay) OR h.HanSuDung<>DATEADD(month,t.NienHan,h.NgayNhan);
;WITH V AS (SELECT p.MaKho,c.MaQuanTrang,c.MaKichCo,c.SoLuong SL FROM dbo.PhieuNhapKho p JOIN dbo.ChiTietPhieuNhap c ON c.MaPhieuNhap=p.MaPhieuNhap WHERE p.TrangThai=N'Đã nhập kho' UNION ALL SELECT p.MaKho,a.MaQuanTrang,a.MaKichCo,-a.SoLuong FROM dbo.PhieuXuatKho p JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat=p.MaPhieuXuat WHERE p.TrangThai=N'Đã xuất kho'), T AS (SELECT MaKho,MaQuanTrang,MaKichCo,SUM(SL) SL FROM V GROUP BY MaKho,MaQuanTrang,MaKichCo)
INSERT #Loi SELECT N'Tồn kho khác chứng từ',COALESCE(k.MaKho,t.MaKho)+':'+COALESCE(k.MaQuanTrang,t.MaQuanTrang)+':'+COALESCE(k.MaKichCo,t.MaKichCo) FROM dbo.TonKho k FULL OUTER JOIN T t ON t.MaKho=k.MaKho AND t.MaQuanTrang=k.MaQuanTrang AND t.MaKichCo=k.MaKichCo WHERE COALESCE(k.SoLuong,0)<>COALESCE(t.SL,0) OR k.MaKho IS NULL;
INSERT #Loi SELECT N'Phiếu nhập may đo sai nguồn hoặc số lượng',p.MaPhieuNhap+':'+c.MaQuanTrang FROM dbo.PhieuNhapKho p JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=p.MaDotCapPhat JOIN dbo.ChiTietPhieuNhap c ON c.MaPhieuNhap=p.MaPhieuNhap OUTER APPLY (SELECT SUM(x.SoLuong) SL FROM dbo.BaoCaoCapPhatDonVi b JOIN dbo.ChiTietBaoCaoCapPhat x ON x.MaBaoCao=b.MaBaoCao WHERE b.MaDotCapPhat=d.MaDotCapPhat AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu') AND x.MaQuanTrang=c.MaQuanTrang) z WHERE p.LoaiNhap=N'May đo' AND (p.MaKho<>d.MaKho OR p.MaNhaCungCap<>d.MaNhaCungCap OR c.MaKichCo<>'KC_MD' OR c.SoLuong<>COALESCE(z.SL,0));
INSERT #Loi SELECT N'Cấp trùng nguồn đang chốt',c.MaQuanNhan+':'+c.MaQuanTrang FROM dbo.ChiTietBaoCaoCapPhat c JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaBaoCao=c.MaBaoCao JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=b.MaDotCapPhat LEFT JOIN dbo.PhieuXuatKho p ON p.MaDotCapPhat=d.MaDotCapPhat WHERE d.NgayChotNhuCau IS NOT NULL AND d.TrangThai<>N'Đã đóng' AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu') AND (p.MaPhieuXuat IS NULL OR p.TrangThai<>N'Đã xuất kho') GROUP BY c.MaQuanNhan,c.MaQuanTrang HAVING COUNT(DISTINCT d.MaDotCapPhat)>1;
INSERT #Loi SELECT N'Lịch sử vượt định mức tại ngày cấp',CONVERT(varchar(20),h.MaCapPhat) FROM dbo.CapPhatCaNhan h JOIN dbo.TieuChuanCapPhat t ON t.MaTieuChuan=h.MaTieuChuan OUTER APPLY (SELECT SUM(a.SoLuong) SL FROM dbo.CapPhatCaNhan z JOIN dbo.ChiTietPhieuXuat_QuanNhan a ON a.MaPhieuXuat=z.MaPhieuXuat AND a.MaQuanTrang=z.MaQuanTrang AND a.MaQuanNhan=z.MaQuanNhan WHERE z.MaQuanNhan=h.MaQuanNhan AND z.MaQuanTrang=h.MaQuanTrang AND z.NgayNhan<=h.NgayNhan AND z.HanSuDung>h.NgayNhan AND z.TrangThaiSuDung<>N'Đã thu hồi') x WHERE x.SL>t.SoLuongDinhMuc;
INSERT #Loi SELECT N'Số đo còn thiếu của nguồn may đo',c.MaQuanNhan FROM dbo.ChiTietBaoCaoCapPhat c JOIN dbo.BaoCaoCapPhatDonVi b ON b.MaBaoCao=c.MaBaoCao JOIN dbo.DotCapPhat d ON d.MaDotCapPhat=b.MaDotCapPhat JOIN dbo.QuanNhan q ON q.MaQuanNhan=c.MaQuanNhan WHERE d.LoaiDot=N'May đo' AND d.NgayChotNhuCau IS NOT NULL AND b.TrangThai IN (N'Đã gửi',N'Đã gộp vào phiếu') AND (q.Vong1 IS NULL OR q.Vong2 IS NULL OR q.Vong3 IS NULL OR q.RongVai IS NULL OR q.ChieuDaiTay IS NULL OR q.ChieuDaiChan IS NULL OR q.ChieuDaiThanTren IS NULL OR q.NgayCapNhatMayDo IS NULL);
INSERT #Loi SELECT N'Đợt may đo đã có phiếu nhập nhưng chưa ghi nhận báo xong',d.MaDotCapPhat FROM dbo.DotCapPhat d JOIN dbo.PhieuNhapKho p ON p.MaDotCapPhat=d.MaDotCapPhat WHERE d.NgayBaoMayXong IS NULL OR p.NgayLap<d.NgayBaoMayXong;
SELECT NoiDung,Ma FROM #Loi ORDER BY NoiDung,Ma;
SELECT COUNT(1) AS SoLoi FROM #Loi;
DROP TABLE #Loi;
GO
