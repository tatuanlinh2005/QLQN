QUẢN LÝ QUÂN TRANG – BẢN SQL SERVER ONLY – TV2
=================================================
Nền: WinForms_QuanLyQuanTrang_3Lop (2).zip của nhóm. .NET Framework 4.8.
Giữ 4 project GUI/BLL/DAL/DTO, 24 bảng, giao diện Designer và phân trang 10 dòng.

1. CÁCH CHẠY
- Giải nén vào thư mục mới, không ghi đè nhánh Git đang làm dở. Sao lưu database.
- Nếu DB QuanLyQuanTrang24_MayDo đã có đúng cấu trúc 01–03, 08, 09, 11 của ZIP gốc, chạy SQL/13_TV2_Form01.sql rồi SQL/14_TV2_Form02_06.sql trong SSMS. Không chạy lại 01, 06 hay 12 trên DB đang dùng.
- Nếu DB mới, chạy 01, 02, 03, 08, 09, 11, 13, 14 theo thứ tự. 06 là bộ dữ liệu thử, chỉ dùng trên DB kiểm thử riêng; không phải dữ liệu tự sinh từ C#. Đọc hướng dẫn SQL gốc trước khi sử dụng các script 04–07, 10, 12. Không chạy 08/11 sau 13/14 vì sẽ ghi đè SP đã hoàn thiện.
- Mở QuanLyQuanTrang.sln bằng VS2022, workload .NET desktop development và .NET Framework 4.8 Targeting Pack.
- Sửa connectionString trong QuanLyQuanTrang.GUI/App.config cho đúng máy SQL, ví dụ Data Source=.\SQLEXPRESS. Giữ Initial Catalog=QuanLyQuanTrang24_MayDo nếu tên database không đổi.
- Cài NuGet BCrypt.Net-Next cho project GUI để đăng nhập mật khẩu BCrypt. DangNhapTam mặc định false; nếu nhóm sử dụng tạm true chỉ được dùng trên môi trường thử cô lập, không phải bảo mật thật.
- Set as Startup Project QuanLyQuanTrang.GUI; Clean / Rebuild Solution; F5. Đăng nhập tài khoản có vai trò VT_TLQN trong SQL.

2. PHẦN DỮ LIỆU MẪU ĐÃ LOẠI BỎ
- DAL/Demo/DuLieuMau.cs, DuLieuBoSung.cs; DAL/Data chứa TSV; các khai báo Compile/EmbeddedResource tương ứng trong DAL.csproj.
- Nhánh if (!CauHinh.DungSql), lựa chọn NguonDuLieu trong App.config, các hàm ghi vào dữ liệu giả ở DAL TV1–4.
- Nút gửi báo cáo mô phỏng; sửa ngày nghiệp vụ giả; công thức sinh cỡ/định mức/lịch sử giả; các lựa chọn mặc định theo mã dữ liệu mẫu trong TV2.
- Thay bằng DAL/Sql/KhoDuLieuSql.cs, KhoDuLieuSql.TraCuu.cs và NapTuSql.cs: nạp snapshot dữ liệu thật, không tự sinh. Snapshot được tải khi mở/làm mới Form TV2 và sau các giao dịch. Một lần tải dùng transaction Serializable; với database lớn nên chuyển sang truy vấn riêng từng màn hình.
- SQL 06/07/12 vẫn là file kiểm thử tùy chọn; không được gọi tự động khi chạy GUI.

3. PHẦN TV2
Form 01 frmDotCapPhat: SQL 13, tạo/sửa/trình lại cùng mã, đọc danh sách trực tiếp, lọc đơn vị hợp lệ, đóng đợt TLQN có lý do; giữ SP đóng đợt của TV4 để tránh phá hợp đồng nhóm.
Form 02 frmTongHopNhuCau: giữ MaBaoCao và đơn vị báo cáo; đọc cỡ thực từ SQL; trả báo cáo, chốt may, xác nhận gửi NCC, báo may xong; danh sách số đo đọc decimal; bỏ nút demo. Tổng hợp giao diện trên snapshot thật. SP sp_Dot_TongHopNhuCau và sp_Dot_GiaHanTongHop đã viết nhưng chưa nối nút riêng vào GUI.
Form 03 frmLapPhieuNhap: DTO độc lập; TVP; SQL kiểm tra đúng nguồn may, tạo/trình lại; nhập thường có thể sửa kho/NCC, không tăng tồn khi lập.
Form 04 frmLapPhieuXuat: lập phiếu, tổng hợp, phân bổ từ MaBaoCao, chốt nguồn trong transaction; trình lại cùng mã bằng SP; chưa trừ tồn, MaKichCo NULL khi lập.
Nhóm 05: frmQuyenHuong + frmLichSuCapPhat: query SP riêng; định mức và số còn hạn tính độc lập; lịch sử lấy ngày nhận, hạn sử dụng, trạng thái và tiêu chuẩn thực từ SQL.
Thống kê TV3 giữ nguyên quyền menu của nhóm, không tạo Form thứ 7.

4. GIỚI HẠN VÀ KIỂM THỬ
- Bản này chưa Build trên Windows hoặc chạy SSMS; kiểm tra tĩnh không thay thế kiểm thử thực tế. Các thay đổi riêng trên nhánh TV3/TV2 ở máy bạn không có trong ZIP gốc.
- Chỉ hoàn thiện SQL nghiệp vụ TV2; các TODO của TV1/TV3/TV4 trong SQL 08/11 vẫn cần thành viên phụ trách hoàn thiện. Thay đổi DAL các vai trò khác chỉ để bỏ đường Demo; không bảo đảm toàn bộ nghiệp vụ các vai trò đó đã chạy được.
- Quyền đóng đợt hiện còn SP riêng cho TV4; nhóm cần quyết định vai trò duy nhất nếu muốn giới hạn.
- Kiểm tra quyền trong SP theo mã người thực hiện do ứng dụng truyền; để bảo mật thực tế cần phân quyền DB/đăng nhập xác thực đáng tin cậy, không dùng SQL quyền rộng cho mọi máy.
- Kiểm thử cả giao dịch đồng thời, quyền hưởng khi xuất kho (TV4), rollback và dữ liệu mới từ các vai trò khác.
- SQL/15_TV2_KiemTra_Doc.sql chỉ đọc (không tạo/xóa dữ liệu). Chạy sau 13/14. Các kịch bản cụ thể ở KIEM_THU_TV2.txt.
