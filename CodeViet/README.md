# CodeViet

Website học C# và Java bằng tiếng Việt dùng **ASP.NET MVC 5, .NET Framework 4.8, Entity Framework 6 và SQL Server Express**.

## Mở và chạy trong Visual Studio

1. Mở `CodeViet.sln` bằng Visual Studio 2022 có workload **ASP.NET and web development** và .NET Framework 4.8 Developer Pack.
2. Đảm bảo SQL Server Express đang chạy. Kết nối mặc định trong `Web.config` là `.\SQLEXPRESS`, xác thực Windows, CSDL `CodeVietMvc5`.
3. Đặt `CodeViet` làm Startup Project, chọn IIS Express rồi nhấn **F5** hoặc **Ctrl+F5**.
Có thể chạy trực tiếp trong PowerShell bằng `powershell -ExecutionPolicy Bypass -File .\Start-CodeViet.ps1`. Script build project rồi chạy IIS Express trong terminal.

4. Địa chỉ cấu hình: **http://localhost:5085/**.

Lần chạy đầu ứng dụng tạo CSDL **riêng** `CodeVietMvc5` nếu chưa có, cùng 5 học phần, 22 chương, 44 bài học, 49 bài tập, 119 test và 2 tài khoản mẫu. Với CSDL của bản trước, bộ khởi tạo bổ sung bảng học phần, gắn 5 chương cũ vào C# cơ bản rồi thêm các học phần mở rộng. Bản Java bổ sung trường ngôn ngữ và thông tin nguồn tham khảo; các học phần cũ được gắn ngôn ngữ C#. Tài khoản, ID bài học/bài tập cũ, tiến độ và bài nộp được giữ lại. Việc thêm nội dung dùng slug học phần làm định danh, nên khởi động lại không tạo bản sao. Thư mục `packages/` không nằm trong Git; với bản clone mới, Visual Studio tự phục hồi các phiên bản khai báo trong `packages.config` khi build (hoặc chạy `nuget restore CodeViet.sln` trước khi dùng `Start-CodeViet.ps1`).

Nếu dùng tên SQL Server khác, sửa `Data Source` trong chuỗi kết nối. Không cần API bên ngoài hoặc kết nối Internet để dùng giao diện.

## Tài khoản mẫu cho bản chạy cục bộ

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị | admin@codeviet.local | Admin@123456 |
| Học viên | hocvien@codeviet.local | HocVien@123456 |

Các tài khoản này phục vụ demo cục bộ. Đổi thông tin khởi tạo trước khi triển khai cho người dùng thật.

## Các chức năng đã có

- Trang chủ, danh mục 5 học phần theo ngôn ngữ C# hoặc Java, trang giới thiệu và lộ trình riêng cho từng học phần; giao diện thích ứng với màn hình nhỏ.
- Đọc 44 bài học, xem code ví dụ, sao chép, điều hướng bài trước và bài sau trong cùng học phần.
- Đăng ký, đăng nhập, đăng xuất, phân quyền học viên và quản trị.
- Lưu bài học hoàn thành trong SQL Server, xem tiến độ từng học phần; không tạo bản ghi tiến độ trùng.
- Danh sách 49 bài tập, tìm theo tên và lọc theo học phần, chương.
- Soạn code với số dòng, Tab chèn khoảng trắng, Ctrl+S lưu nháp trên trình duyệt, khôi phục code mẫu.
- Lưu bài nộp và xem lại code; mỗi học viên chỉ xem lịch sử của chính mình.
- Quản trị thêm/sửa/ẩn học phần, chương, bài học và bài tập; thêm/sửa test mẫu hoặc test ẩn.
- Bài tập mới chỉ xuất bản sau khi có test. Test của bài đã có bài nộp được khóa để giữ ổn định.
- Xuất SQL tạo schema tại `/Admin/Schema` khi đăng nhập quản trị; bản SQL đã xuất nằm trong `Database/`.

## Phần chạy và chấm code

**Phiên bản này chưa biên dịch hoặc thực thi C# hay Java do người dùng nhập.** Nút chạy thử bị vô hiệu hóa, bài nộp có trạng thái `AwaitingJudge`, điểm là `null`. Website không tạo kết quả chấm giả và không gọi Judge0 hoặc API thực thi bên ngoài.

Bước tiếp theo là bổ sung worker chấm trong môi trường cách ly, giới hạn tài nguyên, lưu `SubmissionResults` và cập nhật `Status`/`Score`. Dùng một worker riêng với sandbox phù hợp; không chạy code không tin cậy trong tiến trình IIS.

## Cấu trúc mã nguồn

```text
Controllers/    Điều hướng và xử lý yêu cầu MVC
Models/         9 entity, DbContext, dữ liệu mẫu, nội dung học phần, view model
Services/       Băm mật khẩu PBKDF2 SHA256 và nâng cấp CSDL khi khởi động
Views/          Razor view cho từng chức năng
Content/        CSS và biểu tượng SVG
Scripts/        JavaScript cho menu, tab, editor, bản nháp
Database/       SQL schema được xuất từ Entity Framework
Tests/          Kiểm thử HTTP các luồng tài khoản và phân quyền
packages/       Thư viện MVC 5 và Entity Framework
```

Mọi form thay đổi dữ liệu có anti forgery token. Nội dung bài học và code được xuất bằng Razor encoding; nội dung bài học hiện dùng văn bản thuần trong trường `ContentHtml`. Ngày giờ lưu UTC và hiển thị theo UTC+7. Giao diện được kiểm tra ở 1280px và 390px.

IIS chặn truy cập HTTP vào `Tests/`, `Database/`, `packages/` và `docs/` để các fixture kiểm thử và dữ liệu nội bộ không trở thành tệp tải công khai.

## Kiểm thử

Khi ứng dụng đang chạy, dùng Python 3:

```powershell
python Tests/smoke.py
```

Script kiểm tra các trang, đăng ký, đăng nhập, chặn quyền quản trị của học viên, chống CSRF, lưu tiến độ, lưu code có ký tự HTML, quyền sở hữu bài nộp và các view quản trị. Nó tạo tài khoản kiểm thử có tiền tố `qa-`; bản ghi của lần kiểm thử có thể được dọn bằng script `Tests/cleanup-smoke.ps1` với nonce được in cuối kết quả. Bản kiểm tra đã chạy được lưu trong `Tests/last-run.json`.

Script cũng kiểm tra danh mục học phần, bộ lọc bài tập, điều hướng không vượt sang học phần khác và tiến độ từng học phần độc lập. Có thể kiểm tra các ví dụ của 18 bài C# mở rộng và 16 bài Java bằng:

```powershell
powershell -File Tests/export-curriculum.ps1
python Tests/verify_curriculum.py
```

Đây là kiểm tra ngoại tuyến đối với ví dụ do nhóm biên soạn: biên dịch C# 7.3 bằng compiler của Visual Studio và Java bằng javac --release 8, rồi chạy với 102 bộ đầu vào/đầu ra (54 C# và 48 Java). Máy kiểm tra hiện dùng JDK 21.0.8 đi kèm Android Studio; ví dụ Java tương thích Java 8. Trên máy khác, truyền thư mục bin của JDK có hỗ trợ --release bằng tham số --jdk-bin. Script không thực thi bài nộp của học viên. Kết quả được ghi vào `Tests/last-curriculum-check.json`.

## Nội dung học phần

| Học phần | Bài học / bài tập | Chủ đề chính | Giáo trình tham khảo |
|---|---|---|---|
| C# cơ bản | 10 / 15 | Nhập xuất, biến, điều kiện, vòng lặp, mảng, chuỗi, hàm | The C# Yellow Book (8.1 Edition) |
| C# hướng đối tượng | 6 / 6 | Lớp, constructor, đóng gói, kế thừa, interface, ngoại lệ | The C# Player's Guide (4th Edition) |
| Cấu trúc dữ liệu và tư duy giải bài | 6 / 6 | Phân rã bài toán, List, Dictionary, HashSet, Stack, Queue | Fundamentals of Computer Programming with C# |
| Thuật toán và lập trình thi đấu | 6 / 6 | Tổng tiền tố, tìm kiếm nhị phân, tham lam, quy hoạch động, BFS, Euclid | Guide to Competitive Programming (1st Edition) |
| Java cơ bản và hướng đối tượng | 16 / 16 | JVM/JDK, cú pháp, chuỗi, điều kiện, mảng, hàm, lớp, quan hệ, kế thừa, interface, enum và UML | SCJA Sun Certified Java Associate Study Guide (2010) |

Nội dung tiếng Việt, ví dụ và bài tập được viết riêng cho CodeViet theo nhóm chủ đề; chưa đối chiếu toàn bộ chương của các ấn bản người dùng có. Giáo trình lập trình thi đấu dùng ví dụ C++; website diễn đạt lại kiến thức thuật toán bằng C# phù hợp .NET Framework 4.8. Chi tiết nguồn tham khảo và lộ trình nằm trong `docs/hoc-phan.md`; khóa Java và mapping chương/trang của SCJA.pdf nằm trong `docs/khoa-hoc-java.md`. Scanner và xử lý lỗi nhập liệu là phần thực hành bổ sung tự biên soạn. Khóa Java có lộ trình độc lập, không yêu cầu học C# trước. PDF gốc không được sao chép vào website hay gói mã nguồn.

## Nâng cấp CSDL

`powershell -File Tests/verify-bootstrap.ps1` kiểm tra cài mới trên một CSDL tạm có tên `CodeVietMvc5Qa` kèm mã ngẫu nhiên, sau đó chạy lại bộ khởi tạo và xác nhận dữ liệu học viên vẫn còn. Script tự dọn đúng CSDL tạm và thư mục kiểm thử của lần chạy.

Bộ khởi tạo tùy chỉnh thực hiện nâng cấp schema và thêm nội dung trong transaction có khóa ứng dụng SQL Server. Nó không dùng `DropCreateDatabaseIfModelChanges`. Với CSDL đã có, metadata EF cũ không được dùng để tự xóa/tạo lại bảng; phiên bản schema do ứng dụng quản lý. Nếu bạn thay đổi entity trong các giai đoạn sau, cần viết nâng cấp tương ứng hoặc thiết lập EF Migrations rõ ràng, không đổi initializer sang chế độ xóa CSDL.

## Tham khảo cấu trúc

- W3Schools C# Tutorial: https://www.w3schools.com/cs/index.php
- Microsoft MVC 5 và Entity Framework 6: https://learn.microsoft.com/aspnet/mvc/overview/getting-started/getting-started-with-ef-using-mvc/creating-an-entity-framework-data-model-for-an-asp-net-mvc-application

CodeViet dùng bố cục riêng và nội dung C#/Java tiếng Việt được viết cho project. Tài liệu SCJA có bản quyền năm 2010; các công nghệ Applet/MIDlet/Java EE trong sách được trình bày như bối cảnh lịch sử, không phải lộ trình công nghệ hiện tại.
