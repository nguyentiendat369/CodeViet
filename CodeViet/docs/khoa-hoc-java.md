# Khóa Java cơ bản và hướng đối tượng

## Xác nhận tài liệu

File **SCJA.pdf** do người dùng cung cấp đúng là sách về Java: **SCJA Sun Certified Java Associate Study Guide (Exam CX-310-019)**, tác giả **Robert Liguori và Edward Finegan**, nhà xuất bản **McGraw-Hill**, copyright **2010**. Tên sách được xác minh ở trang nhan đề PDF 2, năm và nhà xuất bản ở PDF 3; mục lục nằm ở PDF 8–16. File có 497 trang PDF. Không gán số edition khi trang nhan đề và bản quyền chưa xác nhận.

Sách trình bày nền tảng ngôn ngữ Java, hướng đối tượng, UML và tổng quan nền tảng Java trong bối cảnh thời Java SE 5/6. Đây là tài liệu ôn chứng chỉ SCJA cũ; khóa trên CodeViet dùng nó để đối chiếu khái niệm, không mô tả chứng chỉ hoặc các công nghệ cũ trong sách như lựa chọn hiện tại.

Khóa mới **Java cơ bản và hướng đối tượng** dùng slug `java-co-ban`, ngôn ngữ **Java**, mức **Nhập môn đến cơ bản**. Không cần học C# trước. Website vẫn được xây bằng **ASP.NET MVC 5 trên .NET Framework**; nội dung khóa Java là các chương trình Console độc lập.

## Nội dung đã bổ sung

**8 chương, 16 bài học, 16 bài tập và 48 bộ kiểm thử**. Mỗi bài học có mục tiêu, giải thích, câu hỏi tự kiểm tra, chương trình `public class Main` đầy đủ và đối chiếu trang sách. Mỗi bài tập có một mẫu công khai và hai bộ kiểm thử ẩn, cùng định dạng đầu vào/đầu ra và giới hạn dữ liệu.

| Chương | Bài học | Bài tập |
| --- | --- | --- |
| 1. Khởi đầu với Java | JDK, JVM và chương trình đầu tiên | Lời chào Java |
| 1. Khởi đầu với Java | Package, import và nhập dữ liệu | Đọc hai số và tính tổng |
| 2. Dữ liệu, toán tử và chuỗi | Kiểu nguyên thủy và toán tử số học | Thương nguyên và số dư |
| 2. Dữ liệu, toán tử và chuỗi | String và so sánh nội dung | Hai dòng có giống nhau không? |
| 3. Điều khiển luồng thực thi | Điều kiện if và lựa chọn switch | Nhãn ngày trong tuần |
| 3. Điều khiển luồng thực thi | Vòng lặp và biến tích lũy | Tổng từ 1 đến n bằng vòng lặp |
| 4. Mảng và phương thức | Mảng, chỉ số và duyệt phần tử | Số lớn nhất trong mảng Java |
| 4. Mảng và phương thức | Phương thức, tham số và phạm vi biến | Hàm tính tổng chữ số |
| 5. Lớp, đối tượng và đóng gói | Lớp và trạng thái của đối tượng | Sản phẩm và thành tiền trong Java |
| 5. Lớp, đối tượng và đóng gói | Constructor, private và getter | Hồ sơ học viên được đóng gói |
| 6. Quan hệ đối tượng và kế thừa | Composition và quan hệ có một | Đơn hàng có một dòng sản phẩm |
| 6. Quan hệ đối tượng và kế thừa | Kế thừa, abstract và ghi đè | Chu vi qua lớp abstract |
| 7. Interface và xử lý đầu vào | Interface và đa hình theo hành vi | Tính học phí qua interface |
| 7. Interface và xử lý đầu vào | Bổ sung: xử lý lỗi chuyển chuỗi thành số | Đọc int an toàn và nhân đôi |
| 8. Enum, UML và tổng kết | Enum và tập trạng thái hữu hạn | Đọc trạng thái đơn hàng bằng enum |
| 8. Enum, UML và tổng kết | Từ UML đến mô hình đăng ký khóa học | Phiếu đăng ký và tổng thời lượng |

Kết quả đầu ra của các ví dụ và bộ kiểm thử dùng chữ ASCII để dễ đối chiếu trong terminal. Nội dung bài học bằng tiếng Việt. Bài tập về mô hình đối tượng có tiêu chí thiết kế như dùng lớp, đóng gói hoặc interface; so sánh đầu ra không tự xác nhận được những tiêu chí này, nên cần xem mã nguồn khi đánh giá.

## Đối chiếu sách và phần tự biên soạn

Các bài học, chương trình, đề bài và dữ liệu kiểm thử được tự biên soạn. Khóa không sao chép câu hỏi thi, ví dụ dài, nguyên chương hoặc bản dịch toàn bộ sách. File PDF của người dùng không được đưa vào website hay gói mã nguồn phân phối.

Ở phần chính, **trang in + 35 = trang vật lý PDF**. Quy đổi này không áp dụng các trang đầu dùng số La Mã.

| Chủ đề đối chiếu | Chương sách | Trang in | Trang vật lý PDF |
| --- | ---: | --- | --- |
| Package, import | 1 | 4–9 | 39–44 |
| javac, java, bytecode, classpath | 1 | 19–26 | 54–61 |
| if, else, switch | 2 | 46–54 | 81–89 |
| for, while, do-while | 2 | 54–58 | 89–93 |
| Toán tử | 3 | 82–94 | 117–129 |
| Chuỗi | 3 | 95–108 | 130–143 |
| Kiểu nguyên thủy và tham chiếu đối tượng | 4 | 130–147 | 165–182 |
| Lớp, new, constructor | 4 | 134–138 | 169–173 |
| Mảng và enum | 4 | 138–139 | 173–174 |
| Phạm vi biến và phương thức | 5 | 162–174 | 197–209 |
| Association, composition | 6 | 188–200 | 223–235 |
| Kế thừa, override, abstract, interface | 7 | 216–224 | 251–259 |
| Đóng gói và mức truy cập | 7 | 225–230 | 260–265 |
| Đa hình, lập trình qua interface | 8 | 260–277 | 295–312 |
| UML lớp và quan hệ | 9 | 292–308 | 327–343 |
| JDK/JRE/JVM và nền tảng Java | 10 | 326–335 | 361–370 |

**Scanner** là phần thực hành Console bổ sung. Bài `Integer.parseInt` cùng `NumberFormatException` và `try/catch` cũng là bài bổ sung: sách chỉ nhắc ngoại lệ rải rác và bảng câu lệnh, không có chương hướng dẫn xử lý ngoại lệ đầy đủ. Khóa ghi rõ điều này ngay trong bài học. Các ví dụ `equals`, `valueOf` và mô hình đăng ký được tự viết để thực hành khái niệm.

Các nội dung Applet/MIDlet hoặc tổng quan Java ME/EE trong sách chỉ được nhắc khi giải thích bối cảnh. Khóa không thêm các công nghệ đó thành bài thực hành xây dựng web.

## Chạy chương trình mẫu ngoài website

Ví dụ dùng cú pháp và thư viện chuẩn tương thích **Java 8**. Máy cần một JDK có `javac` và `java`; kiểm tra công cụ trong terminal:

```text
javac -version
java -version
```

Sao chép mã mẫu vào file **Main.java**. Chỉ có lớp `Main` là public; các lớp trợ giúp trong ví dụ được đặt cùng file sau lớp Main. Không thêm `package` khi chạy theo lệnh dưới đây:

```text
javac -encoding UTF-8 Main.java
java Main
```

Nhập dữ liệu đúng mẫu đề bài. Ví dụ bài tổng hai số nhận `2 3` rồi Enter và in `5`. Từ JDK 9 trở lên, có thể kiểm tra khả năng biên dịch với Java 8 bằng `javac --release 8 -encoding UTF-8 Main.java`.

Website cho phép đọc bài, đánh dấu hoàn thành, lọc bài tập và lưu bài nộp Java với lịch sử của từng học viên. Việc chọn Java không thay thế bộ chạy chương trình: **website hiện chưa thực thi hoặc tự chấm bài nộp**. Trạng thái chờ chấm và các bộ kiểm thử là phần chuẩn bị để tích hợp dịch vụ chấm sau này; các giới hạn thời gian/bộ nhớ trong đề là cấu hình cho dịch vụ đó.

## Mã nguồn nội dung

Nội dung khóa được định nghĩa tại `Models/JavaCurriculumData.cs` bằng `JavaCurriculumData.Definition()`. Trình khởi tạo nội dung của dự án thêm chương, bài học, bài tập và kiểm thử theo khóa, đồng thời giữ dữ liệu học viên, tiến độ và lịch sử đã có.
