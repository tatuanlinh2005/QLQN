QUẢN LÝ QUÂN TRANG — WINFORMS 3 LỚP (GUI – BLL – DAL) + DTO
===========================================================
C# / .NET Framework 4.8 / Visual Studio 2022. Mở QuanLyQuanTrang.sln, Build, F5.

SƠ ĐỒ
  GUI  (QuanLyQuanTrang.GUI)  Form kéo thả, chỉ gọi BLL. Không có SqlClient, không biết DuLieuMau.
   │   Forms/TV1  Forms/TV2  Forms/TV3  Forms/TV4  Forms/Chung
  BLL  (QuanLyQuanTrang.BLL)  Kiểm tra vai trò, kiểm tra đầu vào, điều phối. BLL/TV1..TV4 + BLL/Chung (BllCoSo: đọc và luật hiển thị).
   │
  DAL  (QuanLyQuanTrang.DAL)  Truy cập dữ liệu. DAL/TV1..TV4: mỗi phương thức ghi có hai nhánh:
   │                          Demo (bộ nhớ) hoặc Sql (gọi stored procedure rồi nạp lại dữ liệu).
   │   Chung: CauHinh, SqlHelper, MatKhau.  Demo: DuLieuMau (dữ liệu mẫu + luật mô phỏng SP).  Sql: NapTuSql (đọc bảng).
  DTO  (QuanLyQuanTrang.DTO)  Lớp dữ liệu dùng chung (Dot, PhieuNhap, ...), hằng trạng thái, PhienLamViec, VaiTro.
Quy tắc: GUI → BLL → DAL → (bộ nhớ | SQL Server). Mọi lớp dùng DTO. GUI chỉ tham chiếu BLL và DTO.

CHUYỂN GIỮA DEMO VÀ SQL
  Tệp QuanLyQuanTrang.GUI/App.config:  NguonDuLieu = Demo | Sql   và chuỗi kết nối "QuanLyQuanTrang".
  Demo: không cần SQL Server, 9 tài khoản mẫu, mật khẩu Demo@12345 (xem frmDangNhap).
  Sql : đọc toàn bộ bảng vào bộ nhớ khi mở app; mỗi thao tác ghi gọi SP rồi đọc lại. Ngày nghiệp vụ = ngày hôm nay (không chỉnh ngày demo).

NỐI SQL (THỨ 2) — LÀM THEO THỨ TỰ
  1. SSMS: chạy thư mục SQL/ theo thứ tự 01, 02, 03, 04, 05, 06 (dữ liệu giả lập), 07, 08, 09, 10, 11. Dừng nếu có lỗi.
  2. GUI.csproj: bỏ chú thích khối PackageReference BCrypt.Net-Next, Restore NuGet (cần để kiểm tra mật khẩu bcrypt của sp_DangNhap_Lay).
  3. App.config: sửa Data Source, đổi NguonDuLieu sang Sql. Tài khoản của file 06: quantri, troly, truongban, thukho, c01…; mật khẩu Demo@12345.
  4. Mỗi người chạy form của mình (xem PHAN_CONG_THEO_THANH_VIEN.txt). Thủ tục còn là khung sẽ báo "TODO [TVn]: tên_sp" — viết thủ tục đó trong SSMS rồi chạy lại.
  Thủ tục viết xong: sp_DangNhap_Lay, sp_PhieuNhap_NhanHang, sp_PhieuXuat_XuatKho, sp_Dot_Dong, sp_Dot_GhiBaoMayXong. Chưa chạy thử trên SQL Server thật.

KIỂM TRA ĐÃ LÀM
  Biên dịch 4 project bằng mono mcs; 37 kiểm thử logic và kịch bản bấm nút trên giao diện (Xvfb) ở chế độ Demo đều đạt; dựng được mọi form cho 5 vai trò.
  Chế độ Sql: mới kiểm tra biên dịch và thông báo lỗi khi không có máy chủ. CHƯA chạy với SQL Server thật; ánh xạ cột trong DAL/Sql/NapTuSql.cs theo 01_Tao_CSDL_24_bang.sql.

GIỚI HẠN HIỆN TẠI
  - Luật tính hiển thị (KiemTraLapXuat, CoDuKien, ...) còn nằm trong DAL/Demo/DuLieuMau.cs và tính trên bản dữ liệu đã nạp; SP vẫn kiểm tra lại khi ghi. Giai đoạn sau chuyển dần sang BLL/SP.
  - Số đo lưu kiểu số nguyên (cột SQL là decimal(5,1), nạp vào làm tròn).
  - frmThongKeCapPhat tính từ dữ liệu đã nạp, chưa gọi sp_ThongKeCapPhat.
  - Sau mỗi lần ghi, dữ liệu được nạp lại nên đối tượng đang chọn trên form là bản cũ; form tải lại danh sách theo mã.
  - Đóng đợt có hai chỗ: frmDongDot (Thủ kho) và nút Đóng đợt của Trợ lý trong frmDotCapPhat (cả hai gọi sp_Dot_Dong): nhóm cần thống nhất ai đóng.
  - Thêm đơn vị trong frmDanhMuc chưa làm cho SQL (bảng DonVi bắt buộc CapDonVi, MaDonViCha).

==== CHẾ ĐỘ SQL (đang bật sẵn trong App.config) ====
1. SSMS: chạy lần lượt SQL/01, 02, 03, 04, 08, 09, 11 (bỏ qua 05, 06, 07, 10 nếu muốn DB sạch), rồi SQL/12_Lam_sach_du_lieu_de_test.sql.
   File 12 xóa dữ liệu nghiệp vụ, giữ VaiTro, DonVi, DM_DoiTuong, tài khoản; nếu chưa có tài khoản thì tự tạo.
2. Sửa Data Source trong QuanLyQuanTrang.GUI\App.config cho đúng máy SQL (mặc định "." = máy này, Windows Authentication).
3. Đăng nhập tạm: DangNhapTam=true, chỉ cần đúng tên đăng nhập: quantri, troly, truongban, thukho, c01, c02, c03, k01, v01.
   Mật khẩu thật là Demo@12345 (cần NuGet BCrypt.Net-Next, đặt DangNhapTam=false).
4. Muốn quay lại dữ liệu mẫu trong bộ nhớ: đổi NguonDuLieu thành Demo.
