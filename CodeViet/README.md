# CodeViet

Website học C# và Java bằng tiếng Việt dùng **ASP.NET MVC 5, .NET Framework 4.8, Entity Framework 6 và SQL Server Express**.

## Mở và chạy trong Visual Studio

1. Mở `CodeViet.sln` bằng Visual Studio 2022 có workload **ASP.NET and web development** và .NET Framework 4.8 Developer Pack.
2. Đảm bảo SQL Server Express đang chạy. Kết nối mặc định trong `Web.config` là `.\SQLEXPRESS`, xác thực Windows, CSDL `CodeVietMvc5`.
3. Đặt `CodeViet` làm Startup Project, chọn IIS Express rồi nhấn **F5** hoặc **Ctrl+F5**. Để chạy thử và chấm code, chạy thêm project `CodeViet.Judge` (chuột phải → **Debug → Start New Instance**, hoặc chọn **Multiple startup projects**).
Có thể chạy trực tiếp trong PowerShell bằng `powershell -ExecutionPolicy Bypass -File .\Start-CodeViet.ps1`. Script build cả solution, mở máy chấm trong cửa sổ riêng rồi chạy IIS Express trong terminal; thoát IIS Express thì máy chấm cũng dừng.

4. Địa chỉ cấu hình: **http://localhost:5085/**.

Lần chạy đầu ứng dụng tạo CSDL **riêng** `CodeVietMvc5` nếu chưa có, cùng 5 học phần, 22 chương, 44 bài học, 49 bài tập, 145 test và 2 tài khoản mẫu. Với CSDL của bản trước, bộ khởi tạo bổ sung bảng học phần, gắn 5 chương cũ vào C# cơ bản rồi thêm các học phần mở rộng. Bản Java bổ sung trường ngôn ngữ và thông tin nguồn tham khảo; các học phần cũ được gắn ngôn ngữ C#. Tài khoản, ID bài học/bài tập cũ, tiến độ và bài nộp được giữ lại. Việc thêm nội dung dùng slug học phần làm định danh, nên khởi động lại không tạo bản sao. Thư mục `packages/` không nằm trong Git; với bản clone mới, Visual Studio tự phục hồi các phiên bản khai báo trong `packages.config` khi build (hoặc chạy `nuget restore CodeViet.sln` trước khi dùng `Start-CodeViet.ps1`).

Nếu dùng tên SQL Server khác, sửa `Data Source` trong chuỗi kết nối. Không cần API bên ngoài hoặc kết nối Internet để dùng giao diện.

## Tài khoản mẫu cho bản chạy cục bộ

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị | admin@codeviet.local | Admin@123456 |
| Học viên | hocvien@codeviet.local | HocVien@123456 |

Các tài khoản này phục vụ demo cục bộ. Trước khi triển khai cho người dùng thật, hãy đổi mật khẩu của chúng tại `/Account/ChangePassword`.

## Các chức năng đã có

- Trang chủ, danh mục 5 học phần theo ngôn ngữ C# hoặc Java, trang giới thiệu và lộ trình riêng cho từng học phần; giao diện thích ứng với màn hình nhỏ.
- Đọc 44 bài học, xem code ví dụ, sao chép, điều hướng bài trước và bài sau trong cùng học phần.
- Đăng ký, đăng nhập, đăng xuất, đổi mật khẩu, phân quyền học viên và quản trị.
- Lưu bài học hoàn thành trong SQL Server, xem tiến độ từng học phần; không tạo bản ghi tiến độ trùng.
- Danh sách 49 bài tập, tìm theo tên và lọc theo học phần, chương.
- Soạn code với số dòng, Tab chèn khoảng trắng, Ctrl+S lưu nháp trên trình duyệt, khôi phục code mẫu.
- Lưu bài nộp và xem lại code; mỗi học viên chỉ xem lịch sử của chính mình.
- Chạy thử code với test mẫu và chấm bài nộp với mọi test, kể cả test ẩn, trong sandbox; xem kết quả từng test, điểm và lỗi biên dịch.
- Tìm học phần, bài học và bài tập từ ô tìm kiếm trên header; gõ có dấu hay không dấu đều được.
- Quản trị thêm/sửa/ẩn học phần, chương, bài học và bài tập; thêm/sửa test mẫu hoặc test ẩn.
- Quản lý người dùng tại `/Admin/Users`: tìm theo tên hoặc email, lọc theo vai trò và trạng thái, xem tiến độ và bài nộp (kể cả code) của từng người, khóa hoặc mở khóa tài khoản, đổi vai trò, đặt lại mật khẩu cho người quên (website tạo mật khẩu tạm chỉ hiện một lần). Tài khoản chỉ bị khóa chứ không xóa, để giữ lịch sử học. Quản trị viên không tự khóa hay tự hạ quyền mình, nên website luôn còn ít nhất một quản trị viên.
- Bài tập mới chỉ xuất bản sau khi có test. Test của bài đã có bài nộp được khóa để giữ ổn định.
- Mọi bài tập có dữ liệu đầu vào đều có test ẩn, nên code chỉ in sẵn kết quả mẫu không đạt.
- Xuất SQL tạo schema tại `/Admin/Schema` khi đăng nhập quản trị; bản SQL đã xuất nằm trong `Database/`.

## Phần chạy và chấm code

Code của học viên được chạy bởi **máy chấm riêng** trong `Judge/` (`CodeViet.Judge.exe`), không chạy trong tiến trình IIS và không gọi Judge0 hay API thực thi bên ngoài.

- **Chạy thử** đưa code vào bảng `CodeRuns`. Máy chấm chạy với các test mẫu; trang bài tập tự hiện đầu vào, kết quả đúng và kết quả code in ra. Kết quả chạy thử được giữ một giờ.
- **Lưu bài nộp** đưa bài vào hàng đợi (`Status = AwaitingJudge`). Máy chấm chạy với mọi test, ghi từng kết quả vào `SubmissionResults`, rồi cập nhật `Status`, `Score` (phần trăm test đạt) và `JudgeMessage` (lỗi biên dịch hoặc lỗi khi chạy test mẫu). Trang bài nộp chỉ hiện đầu vào, đầu ra của test mẫu; test ẩn chỉ hiện kết quả.
- Máy chấm làm xen kẽ một lượt chạy thử và một bài nộp, nên nhiều người chạy thử cùng lúc không làm bài nộp phải chờ mãi.
- Các trạng thái nằm trong `Models/JudgeStatus.cs`, dùng chung cho web và máy chấm: `Accepted`, `WrongAnswer`, `TimeLimitExceeded`, `MemoryLimitExceeded`, `OutputLimitExceeded`, `RuntimeError`, `CompilationError`, `SystemError`.

C# được biên dịch bằng Roslyn của Visual Studio 2022 với C# 7.3 cho .NET Framework 4.8; Java bằng `javac` của JDK trong `JAVA_HOME`. Máy chấm dùng `jlink` tạo một runtime Java chỉ gồm `java.base` trong `%LOCALAPPDATA%\CodeViet.Judge`, nên không phải đổi quyền thư mục JDK. Các đường dẫn đổi được trong `Judge/App.config`.

Mỗi lần chạy diễn ra trong một **AppContainer** của Windows và một **Job Object**:

- Không có mạng (kể cả localhost), không đọc hay ghi file ngoài thư mục bài chạy, không ghi registry. Thư mục riêng của container được xóa trước và sau mỗi lần chạy.
- Chỉ một tiến trình. Giới hạn thời gian theo bài tập (Java thêm 0,5 giây cho JVM), bộ nhớ theo bài tập cộng phần của runtime (.NET 64 MB, JVM 256 MB), output tối đa 64 KB.
- Chỉ stdin, stdout, stderr được truyền vào; dữ liệu vào ra dùng UTF-8.

Kiểm tra sandbox trên máy bằng `Judge\bin\CodeViet.Judge.exe --selftest`: lệnh chạy 26 chương trình, gồm các chương trình cố kết nối mạng, đọc file cấu hình của máy chấm, ghi file và registry, mở tiến trình, chạy vô hạn hoặc chiếm bộ nhớ.

Giới hạn: máy chấm chỉ chạy trên Windows 10/11 và chỉ nên chạy một máy chấm cùng lúc. AppContainer là lớp cách ly của hệ điều hành, không phải máy ảo; khi phục vụ người dùng thật, nên đặt máy chấm trên một máy hoặc container riêng.

## Cấu trúc mã nguồn

```text
Controllers/    Điều hướng và xử lý yêu cầu MVC
Models/         10 entity, DbContext, dữ liệu mẫu, nội dung học phần, view model, trạng thái chấm
Services/       Băm mật khẩu PBKDF2 SHA256, tìm kiếm và nâng cấp CSDL khi khởi động
Judge/          Máy chấm: hàng đợi, biên dịch, sandbox AppContainer và Job Object
Views/          Razor view cho từng chức năng
Content/        CSS và biểu tượng SVG
Scripts/        JavaScript cho menu, tab, editor, bản nháp
Database/       SQL schema được xuất từ Entity Framework
Tests/          Kiểm thử HTTP các luồng tài khoản và phân quyền
packages/       Thư viện MVC 5 và Entity Framework
```

Mọi form thay đổi dữ liệu có anti forgery token. Cookie đăng nhập chỉ xác định tài khoản và mật khẩu đang dùng; vai trò, trạng thái khóa và mật khẩu hiện tại được đọc từ CSDL ở mỗi request (đệm 30 giây, xóa ngay khi có thay đổi), nên khóa tài khoản, đổi vai trò hay đổi mật khẩu có hiệu lực ở lần tải trang tiếp theo. Sau khi đổi hoặc đặt lại mật khẩu, các phiên đang mở bằng mật khẩu cũ kết thúc. Đăng nhập và đổi mật khẩu dùng chung giới hạn 10 lần sai trong 10 phút. Nội dung bài học và code được xuất bằng Razor encoding; nội dung bài học hiện dùng văn bản thuần trong trường `ContentHtml`. Ngày giờ lưu UTC và hiển thị theo UTC+7. Giao diện được kiểm tra ở 1280px và 390px.

IIS chặn truy cập HTTP vào `Tests/`, `Database/`, `packages/`, `docs/` và `Judge/` để các fixture kiểm thử và dữ liệu nội bộ không trở thành tệp tải công khai.

## Kiểm thử

Khi ứng dụng và máy chấm đang chạy, dùng Python 3:

```powershell
python Tests/smoke.py
```

Script kiểm tra các trang, đăng ký, đăng nhập, chặn quyền quản trị của học viên, chống CSRF, lưu tiến độ, lưu code có ký tự HTML, quyền sở hữu bài nộp, tìm kiếm, chạy thử và chấm code (gồm cả việc sandbox chặn mạng, file, tiến trình và vòng lặp vô hạn), quản lý người dùng (đổi vai trò và khóa tài khoản có hiệu lực ngay, không thể tự khóa mình), đổi và đặt lại mật khẩu (phiên cũ kết thúc, mật khẩu cũ hết hiệu lực), các bài C# cơ bản (code đúng đạt mọi test, code chỉ in kết quả mẫu không đạt) và các view quản trị. Nó tạo tài khoản kiểm thử có tiền tố `qa-`; bản ghi của lần kiểm thử có thể được dọn bằng script `Tests/cleanup-smoke.ps1` với nonce được in cuối kết quả. Bản kiểm tra đã chạy được lưu trong `Tests/last-run.json`.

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

Bộ khởi tạo tùy chỉnh thực hiện nâng cấp schema và thêm nội dung trong transaction có khóa ứng dụng SQL Server. Nó không dùng `DropCreateDatabaseIfModelChanges`. Với CSDL đã có, metadata EF cũ không được dùng để tự xóa/tạo lại bảng; phiên bản schema do ứng dụng quản lý. Test ẩn của các bài C# cơ bản cũng được thêm khi khởi động; bài đã có bài nộp hoặc đã được sửa đề giữ nguyên bộ test. Nếu bạn thay đổi entity trong các giai đoạn sau, cần viết nâng cấp tương ứng hoặc thiết lập EF Migrations rõ ràng, không đổi initializer sang chế độ xóa CSDL.

## Tham khảo cấu trúc

- W3Schools C# Tutorial: https://www.w3schools.com/cs/index.php
- Microsoft MVC 5 và Entity Framework 6: https://learn.microsoft.com/aspnet/mvc/overview/getting-started/getting-started-with-ef-using-mvc/creating-an-entity-framework-data-model-for-an-asp-net-mvc-application

CodeViet dùng bố cục riêng và nội dung C#/Java tiếng Việt được viết cho project. Tài liệu SCJA có bản quyền năm 2010; các công nghệ Applet/MIDlet/Java EE trong sách được trình bày như bối cảnh lịch sử, không phải lộ trình công nghệ hiện tại.
