# Học phần mở rộng của CodeViet

Nhóm C# có bốn học phần theo thứ tự gợi ý dưới đây. Website còn có khóa Java độc lập theo SCJA.pdf; xem [khóa Java](khoa-hoc-java.md). Phần C# cơ bản giữ 10 bài học và 15 bài tập đã có; ba học phần mới bổ sung 18 bài học, 18 bài tập và 54 bộ kiểm thử. Nhóm C#: 28 bài học, 33 bài tập, 14 chương. Cộng khóa Java: toàn website có 5 học phần, 44 bài học, 49 bài tập, 22 chương.

| Học phần | Bài học | Bài tập | Chủ đề |
| --- | ---: | ---: | --- |
| C# cơ bản | 10 | 15 | Nhập xuất, biến, toán tử, điều kiện, vòng lặp, mảng, chuỗi, hàm |
| C# hướng đối tượng | 6 | 6 | Lớp và đối tượng; constructor và property; đóng gói; kế thừa; interface; ngoại lệ |
| Cấu trúc dữ liệu và tư duy giải bài | 6 | 6 | Chia nhỏ bài toán; List; Dictionary; HashSet; Stack; Queue |
| Thuật toán và lập trình thi đấu | 6 | 6 | Tổng tiền tố; tìm kiếm nhị phân; tham lam; quy hoạch động; BFS; Euclid |

## Lộ trình và mục tiêu

1. **C# cơ bản:** đọc hiểu chương trình Console và giải bài bằng biến, điều kiện, vòng lặp, mảng và hàm.
2. **C# hướng đối tượng:** thiết kế lớp có trạng thái và hành vi; bảo vệ dữ liệu; dùng kế thừa và interface có mục đích; xử lý lỗi đầu vào dự kiến.
3. **Cấu trúc dữ liệu và tư duy giải bài:** xác định đầu vào, đầu ra, trường hợp biên; chọn cấu trúc dữ liệu theo nhu cầu truy cập và thứ tự.
4. **Thuật toán và lập trình thi đấu:** đọc giới hạn dữ liệu, đánh giá độ phức tạp, giải thích tính đúng của thuật toán và kiểm tra trường hợp đặc biệt.

Học phần cấu trúc dữ liệu cần C# cơ bản; học hướng đối tượng trước sẽ giúp hiểu các kiểu collection. Học phần thuật toán cần biết mảng, hàm, List và Queue. Đây là điều kiện kiến thức gợi ý; website không khóa quyền truy cập theo thứ tự.

## Đối chiếu với sách tham khảo

Các bài học, ví dụ và bài tập bằng tiếng Việt do nhóm tự biên soạn theo chủ đề. Đây là lộ trình rút gọn cho đồ án, không phải bản dịch hay mục lục nguyên bản của bốn sách.

| Sách trong ảnh | Học phần tham khảo chủ đề | Nguồn tác giả hoặc nhà xuất bản |
| --- | --- | --- |
| The C# Yellow Book (8.1 Edition) | C# cơ bản | [Rob Miles – C# Yellow Book](https://www.robmiles.com/c-yellow-book); [PDF chính thức xác nhận Edition 8.1](https://www.robmiles.com/s/CSharp-Book-2019-Refresh.pdf) |
| The C# Player's Guide (4th Edition) | C# hướng đối tượng | [RB Whitaker – What’s New in the 4th Edition](https://csharpplayersguide.com/articles/whats-new-4th-edition.html); [bản đọc thử 4th Edition](https://csharpplayersguide.com/TheCSharpPlayersGuide-4thEdition-Sample.pdf) |
| Fundamentals of Computer Programming with C# | Cấu trúc dữ liệu và tư duy giải bài | [Svetlin Nakov và nhóm tác giả – website sách](https://introprogramming.info/english-intro-csharp-book/) |
| Guide to Competitive Programming: Learning and Improving Algorithms Through Contests (1st Edition) | Thuật toán và lập trình thi đấu | [Springer – 1st Edition, Antti Laaksonen](https://link.springer.com/book/10.1007/978-3-319-72547-5) |

Trang Springer của bản đầu tiên mô tả các ví dụ C++; CodeViet dùng các chủ đề thuật toán làm định hướng rồi viết ví dụ C# riêng. Các ví dụ của website dùng cú pháp tương thích C# 7.3 và .NET Framework 4.8 để phù hợp dự án ASP.NET MVC 5.

## Nội dung mới và bài tập tương ứng

| Học phần / chương | Bài học | Bài tập |
| --- | --- | --- |
| Hướng đối tượng / Mô hình đối tượng | Lớp và đối tượng | Thành tiền của sản phẩm |
| Hướng đối tượng / Mô hình đối tượng | Constructor và thuộc tính | Khởi tạo hồ sơ học viên |
| Hướng đối tượng / Đóng gói và tái sử dụng | Đóng gói dữ liệu | Ví tiền không âm |
| Hướng đối tượng / Đóng gói và tái sử dụng | Kế thừa và đa hình | Chu vi đa hình |
| Hướng đối tượng / Hợp đồng và xử lý lỗi | Interface và thay thế hành vi | Chọn cách tính phí |
| Hướng đối tượng / Hợp đồng và xử lý lỗi | Xử lý ngoại lệ khi đọc dữ liệu | Nhân đôi với đầu vào an toàn |
| Cấu trúc dữ liệu / Phân tích và tổ chức dữ liệu | Chia nhỏ bài toán thành hàm | Thống kê dãy số |
| Cấu trúc dữ liệu / Phân tích và tổ chức dữ liệu | Danh sách động List&lt;T&gt; | Sửa danh sách số |
| Cấu trúc dữ liệu / Tra cứu theo khóa | Dictionary và bảng tần suất | Từ xuất hiện nhiều nhất |
| Cấu trúc dữ liệu / Tra cứu theo khóa | HashSet và giá trị duy nhất | Đếm số khác nhau |
| Cấu trúc dữ liệu / Truy cập theo thứ tự | Stack và kiểm tra ngoặc | Ngoặc tròn cân bằng |
| Cấu trúc dữ liệu / Truy cập theo thứ tự | Queue và lượt phục vụ | Mô phỏng hàng chờ |
| Thuật toán / Hiệu quả và tìm kiếm | Độ phức tạp và tổng tiền tố | Nhiều truy vấn tổng đoạn |
| Thuật toán / Hiệu quả và tìm kiếm | Tìm kiếm nhị phân | Vị trí đầu tiên của x |
| Thuật toán / Thiết kế lời giải | Tham lam với lịch hoạt động | Chọn nhiều hoạt động nhất |
| Thuật toán / Thiết kế lời giải | Quy hoạch động cơ bản | Đổi tiền ít đồng nhất |
| Thuật toán / Đồ thị và số học | BFS trên đồ thị không trọng số | Ít cạnh nhất để tới đích |
| Thuật toán / Đồ thị và số học | Ước chung lớn nhất bằng Euclid | Ước chung lớn nhất |

Mỗi bài học mới có mục tiêu, giải thích, câu hỏi tự kiểm tra và một chương trình Console đầy đủ minh họa lời giải. Mỗi bài tập mới có định dạng đầu vào/đầu ra, giới hạn dữ liệu, mã khởi đầu, một bộ kiểm thử mẫu công khai và hai bộ kiểm thử ẩn.

## Cách sử dụng trong giai đoạn hiện tại

Người học có thể chọn học phần, đọc bài, đánh dấu hoàn thành và lưu bài nộp. Tiến độ được tổng hợp theo từng học phần. Các bộ kiểm thử là dữ liệu để tích hợp dịch vụ chấm code ở giai đoạn sau. Website hiện chưa chạy chương trình hay tự cho điểm; bài nộp được giữ ở trạng thái chờ chấm.

Chạy ví dụ tham khảo bên ngoài website để kiểm tra kiến thức. Các bài tập hướng đối tượng đánh giá đầu ra qua bộ kiểm thử; tiêu chí như có dùng lớp, đóng gói hoặc interface cần giảng viên xem mã nguồn hoặc một bước đánh giá bổ sung. Bộ kiểm thử đầu ra không tự xác nhận được mọi yêu cầu về thiết kế mã.
