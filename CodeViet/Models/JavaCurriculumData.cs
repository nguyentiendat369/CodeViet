using System.Collections.Generic;

namespace CodeViet.Models
{
    // Original Vietnamese curriculum; SCJA.pdf is a private topic reference, not redistributed.
    public static class JavaCurriculumData
    {
        public static CourseDefinition Definition()
        {
            var course = new CourseDefinition
            {
                Slug = "java-co-ban",
                Title = "Java cơ bản và hướng đối tượng",
                Language = "Java",
                SortOrder = 5,
                Description =
                    "Bắt đầu với chương trình Java Console, rồi thực hành kiểu dữ liệu, điều khiển, mảng, phương thức, lớp, interface và mô hình UML.",
                Level = "Nhập môn đến cơ bản",
                Prerequisites =
                    "Không cần học C# trước. Biết sử dụng máy tính, lưu file và mở terminal để chạy ví dụ ngoài website.",
                ReferenceTitle = "SCJA Sun Certified Java Associate Study Guide (Exam CX-310-019)",
                ReferenceUrl = null,
                ReferenceNote =
                    "Robert Liguori và Edward Finegan, McGraw-Hill, copyright 2010. SCJA.pdf do người học cung cấp được dùng để đối chiếu các khái niệm nền tảng; bài học, code và bài tập tiếng Việt được tự biên soạn. Ví dụ tương thích Java 8. Scanner và bài xử lý lỗi nhập liệu là phần bổ sung. Các công nghệ Java SE/ME/EE và chứng chỉ trong sách được trình bày theo bối cảnh lịch sử.",
            };

            course.Chapters.Add(
                Chapter(
                    "Khởi đầu với Java",
                    1,
                    Lesson(
                        "JDK, JVM và chương trình đầu tiên",
                        1,
                        @"Mục tiêu
• Phân biệt mã nguồn .java, bytecode .class và JVM.
• Lưu đúng Main.java, biên dịch rồi chạy một chương trình Console.

JDK cung cấp công cụ phát triển, trong đó có javac để biên dịch. JVM thực thi bytecode của Java. Ta viết Main.java, chạy javac Main.java để tạo Main.class, rồi dùng java Main để chạy. Tên lớp public phải trùng tên file; chú ý chữ hoa và chữ thường.

Phương thức public static void main(String[] args) là điểm vào của ví dụ. System.out.println in dữ liệu và xuống dòng. Dấu chấm phẩy kết thúc câu lệnh; cặp ngoặc nhọn xác định khối lệnh.

Chương trình dưới đây đọc một dòng tên bằng Scanner rồi in lời chào. Scanner là phần thực hành Console bổ sung; bài tiếp theo giải thích import và cách đọc dữ liệu. Các ví dụ của khóa dùng cú pháp tương thích Java 8 và chỉ cần thư viện chuẩn.

Tự kiểm tra
Nếu lớp public tên Main nhưng lưu file Hello.java, javac có chấp nhận không? Hãy sửa tên file trước khi sửa nội dung chương trình. Khi chạy, dùng java Main, không thêm .class.

Luyện tập
Đọc cả dòng tên để giữ khoảng trắng và in đúng một lời chào. Không in câu hỏi yêu cầu nhập tên vì bài tập so sánh đầu ra chính xác.",
                        "Chương 1, trang in 19–26 (trang PDF 54–61); môi trường Java ở chương 10, trang in 327–329 (PDF 362–364). Nhập Scanner là phần bổ sung.",
                        Program(
                            @"Scanner input = new Scanner(System.in);
String name = input.nextLine();
System.out.println(""Xin chao "" + name + ""!"");"
                        ),
                        Exercise(
                            "Lời chào Java",
                            "Đầu vào: một dòng tên dài 1–100 ký tự, có thể chứa khoảng trắng.\nĐầu ra: Xin chao <tên>! trên một dòng, giữ nguyên tên đã nhập. Ví dụ tên An tạo Xin chao An! Không in lời nhắc nhập dữ liệu.",
                            "An",
                            "Xin chao An!",
                            "Nguyen Van Binh",
                            "Xin chao Nguyen Van Binh!",
                            "Java",
                            "Xin chao Java!"
                        )
                    ),
                    Lesson(
                        "Package, import và nhập dữ liệu",
                        2,
                        @"Mục tiêu
• Hiểu package dùng để tổ chức lớp, import giúp gọi tên một kiểu.
• Đọc các giá trị số bằng Scanner mà không phụ thuộc cách xuống dòng.

Một package tạo không gian tên cho các lớp. Khi có khai báo package, nó đứng trước import. import java.util.Scanner cho phép viết Scanner thay cho tên đầy đủ java.util.Scanner. Import không sao chép một thư viện vào file và không thay đổi package của lớp đang viết.

Các ví dụ nộp bài dùng public class Main trong package mặc định để cách biên dịch thống nhất. Khi làm dự án riêng, hãy tổ chức package và thư mục phù hợp; không tự thêm package vào Main.java nếu công cụ chạy đang tìm Main ở package mặc định.

Scanner đọc từ System.in. nextLong đọc một số nguyên và bỏ qua khoảng trắng giữa các giá trị; nextLine đọc phần còn lại của dòng. Nếu trộn nextInt hoặc nextLong với nextLine, dấu xuống dòng còn lại có thể làm lần đọc tên nhận chuỗi rỗng. Bài này chỉ đọc số nên tránh được tình huống đó.

Tự kiểm tra
Hai số đặt cùng một dòng và hai số đặt trên hai dòng có tạo kết quả khác nhau khi dùng nextLong không? Với đầu vào hợp lệ, không.

Luyện tập
Đọc hai số theo kiểu long rồi in tổng. Phần thực hành Scanner được tự biên soạn để áp dụng import và nhập xuất Console.",
                        "Chương 1, trang in 4–9 (PDF 39–44) về package và import. Scanner và bài đọc số là phần bổ sung.",
                        Program(
                            @"Scanner input = new Scanner(System.in);
long a = input.nextLong();
long b = input.nextLong();
System.out.println(a + b);"
                        ),
                        Exercise(
                            "Đọc hai số và tính tổng",
                            "Đầu vào: hai số nguyên a, b, mỗi số trong [-1000000000, 1000000000], ngăn bởi khoảng trắng hoặc xuống dòng.\nĐầu ra: a + b dưới dạng số nguyên trên một dòng. Dùng Scanner và không in lời nhắc.",
                            "2 3",
                            "5",
                            "-7\n7",
                            "0",
                            "1000000000 1000000000",
                            "2000000000"
                        )
                    )
                )
            );

            course.Chapters.Add(
                Chapter(
                    "Dữ liệu, toán tử và chuỗi",
                    2,
                    Lesson(
                        "Kiểu nguyên thủy và toán tử số học",
                        1,
                        @"Mục tiêu
• Chọn int hoặc long theo miền giá trị và kết quả phép tính.
• Phân biệt chia nguyên với phép chia số thực, hiểu dấu của số dư.

Java có các kiểu nguyên thủy như int, long, double, char và boolean. int là số nguyên có dấu 32 bit; long có dấu 64 bit. Tên biến chỉ một vùng dữ liệu thuộc kiểu đã khai báo, chẳng hạn long a = 12.

Với hai toán hạng nguyên, / là phép chia nguyên: phần thập phân bị bỏ theo hướng về 0. Do đó -7 / 3 bằng -2, còn -7 % 3 bằng -1. Quan hệ a = (a / b) * b + a % b đúng với b khác 0 trong miền không gây tràn.

Kiểu của phép tính được quyết định trước khi gán kết quả. Nếu hai toán hạng là int, phép nhân có thể tràn int dù biến nhận là long. Có thể khai báo toán hạng long hoặc ép kiểu trước phép nhân. Chia cho 0 là lỗi; giới hạn đề bài phải loại bỏ hoặc yêu cầu xử lý riêng.

Tự kiểm tra
Với a = 7 và b = 3, thương và số dư lần lượt là gì? Đổi a thành -7 rồi đối chiếu quy tắc hướng về 0.

Luyện tập
In thương và số dư trên cùng một dòng. Bài quy định mẫu số dương để tập trung vào cách Java xử lý số nguyên âm.",
                        "Chương 3, trang in 82–94 (PDF 117–129); kiểu nguyên thủy ở chương 4, trang in 130–147 (PDF 165–182).",
                        Program(
                            @"Scanner input = new Scanner(System.in);
long a = input.nextLong();
long b = input.nextLong();
System.out.println((a / b) + "" "" + (a % b));"
                        ),
                        Exercise(
                            "Thương nguyên và số dư",
                            "Đầu vào: hai số nguyên a và b; -1000000000 ≤ a ≤ 1000000000, 1 ≤ b ≤ 1000000000.\nĐầu ra: a / b và a % b theo quy tắc Java, cách nhau một khoảng trắng. Chia nguyên cắt phần thập phân theo hướng về 0.",
                            "7 3",
                            "2 1",
                            "-7 3",
                            "-2 -1",
                            "0 1000000000",
                            "0 0"
                        )
                    ),
                    Lesson(
                        "String và so sánh nội dung",
                        2,
                        @"Mục tiêu
• Đọc một dòng văn bản, nối chuỗi và so sánh bằng equals.
• Phân biệt nội dung chuỗi với tham chiếu đối tượng.

String biểu diễn chuỗi ký tự. Toán tử + có thể nối chuỗi; length() trả số đơn vị char. String là bất biến: các phương thức như trim hoặc replace trả một chuỗi kết quả, không sửa đối tượng chuỗi cũ.

Với đối tượng, == kiểm tra hai tham chiếu có cùng chỉ tới một đối tượng hay không. Để kiểm tra hai String có nội dung bằng nhau, dùng equals. Một số literal có thể dùng chung đối tượng, khiến == có vẻ hoạt động ở vài ví dụ nhưng không phải phép so sánh nội dung phù hợp.

equals phân biệt chữ hoa và chữ thường. Trong bài này, khoảng trắng cũng là một phần của nội dung; không gọi trim nếu đề yêu cầu giữ nguyên. Hai chuỗi rỗng có nội dung bằng nhau. Scanner.nextLine trả cả dòng, phù hợp với tên hoặc văn bản có khoảng trắng.

Tự kiểm tra
Hai biến được tạo từ new String(""Java"") có luôn thỏa == không? equals mới thể hiện câu hỏi về nội dung. Từ Java và java khác nhau với equals.

Luyện tập
Đọc đúng hai dòng và in GIONG hoặc KHAC. Không thay đổi chữ, dấu cách hoặc nội dung trước khi so sánh.",
                        "Chương 3, trang in 95–108 (PDF 130–143) về chuỗi; tham chiếu đối tượng ở chương 4, trang in 134–138 (PDF 169–173). Giải thích equals được bổ sung trong ví dụ mới.",
                        Program(
                            @"Scanner input = new Scanner(System.in);
String first = input.nextLine();
String second = input.nextLine();
System.out.println(first.equals(second) ? ""GIONG"" : ""KHAC"");"
                        ),
                        Exercise(
                            "Hai dòng có giống nhau không?",
                            "Đầu vào: đúng hai dòng, mỗi dòng dài 0–100 ký tự; có thể chứa khoảng trắng.\nĐầu ra: GIONG nếu hai dòng có nội dung giống hệt nhau, ngược lại in KHAC. Phân biệt hoa/thường và giữ nguyên khoảng trắng; dùng String.equals.",
                            "Java\nJava",
                            "GIONG",
                            "Java\njava",
                            "KHAC",
                            "\n",
                            "GIONG"
                        )
                    )
                )
            );

            course.Chapters.Add(
                Chapter(
                    "Điều khiển luồng thực thi",
                    3,
                    Lesson(
                        "Điều kiện if và lựa chọn switch",
                        1,
                        @"Mục tiêu
• Dùng if để kiểm tra một điều kiện boolean.
• Dùng switch cho nhiều giá trị rời rạc và hiểu vai trò của break.

if chọn một nhánh dựa vào điều kiện true hoặc false. Có thể ghép các điều kiện bằng && và ||. else chỉ chạy khi điều kiện tương ứng không được thỏa mãn. Ngoặc nhọn giúp nhận rõ những câu lệnh thuộc cùng nhánh.

switch so khớp một biểu thức với các case. Cú pháp switch truyền thống tương thích Java 8 cho phép thực thi tiếp các case sau nếu không có break. Đây là fall-through; chỉ dùng khi có chủ ý. default xử lý giá trị không thuộc các case đã nêu.

Ví dụ kiểm tra số ngày từ 1 đến 7 bằng if trước, rồi dùng switch để in nhãn. Bài quy ước 1 là thứ Hai và 7 là Chủ nhật; đây là quy tắc của bài tập, không dựa vào một thư viện lịch.

Tự kiểm tra
Nếu bỏ break sau case 1, chương trình có thể in thêm nhãn nào? Hãy đọc thứ tự các case thay vì đoán theo tên ngày.

Luyện tập
Khi số nằm ngoài 1–7, in KHONG HOP LE. Với số hợp lệ, chỉ in một nhãn theo quy ước.",
                        "Chương 2, trang in 46–54 (PDF 81–89).",
                        Program(
                            @"Scanner input = new Scanner(System.in);
int day = input.nextInt();
if (day < 1 || day > 7) {
    System.out.println(""KHONG HOP LE"");
} else {
    switch (day) {
        case 1: System.out.println(""T2""); break;
        case 2: System.out.println(""T3""); break;
        case 3: System.out.println(""T4""); break;
        case 4: System.out.println(""T5""); break;
        case 5: System.out.println(""T6""); break;
        case 6: System.out.println(""T7""); break;
        default: System.out.println(""CN""); break;
    }
}"
                        ),
                        Exercise(
                            "Nhãn ngày trong tuần",
                            "Đầu vào: một số nguyên d trong [-100, 1000].\nĐầu ra: với d = 1, 2, 3, 4, 5, 6, 7, lần lượt in T2, T3, T4, T5, T6, T7, CN. Nếu d nằm ngoài 1–7, in KHONG HOP LE. Dùng if kiểm tra miền và switch chọn nhãn.",
                            "2",
                            "T3",
                            "7",
                            "CN",
                            "0",
                            "KHONG HOP LE"
                        )
                    ),
                    Lesson(
                        "Vòng lặp và biến tích lũy",
                        2,
                        @"Mục tiêu
• Đọc ba thành phần của vòng lặp for: khởi tạo, điều kiện và cập nhật.
• Chọn giá trị ban đầu đúng cho biến tích lũy và kiểm tra trường hợp n = 0.

for phù hợp khi biết số lượt lặp. Câu lệnh for (int i = 1; i <= n; i++) bắt đầu ở 1, kiểm tra i <= n trước mỗi lượt và tăng i sau mỗi lượt. while cũng kiểm tra trước khi chạy; do-while chạy thân ít nhất một lần trước khi kiểm tra.

Để cộng các số từ 1 đến n, đặt total bằng 0 rồi cộng i ở từng lượt. Dùng long cho total vì tổng có thể lớn hơn int. Biến i là biến điều khiển; total là biến tích lũy và phải được khởi tạo ngoài vòng lặp.

Với n = 0, điều kiện 1 <= 0 sai ngay nên vòng lặp không chạy và kết quả vẫn là 0. Đó là một trường hợp biên cần kiểm tra. Thuật toán này chạy O(n); bài giới hạn n để thời gian duyệt phù hợp.

Tự kiểm tra
Nếu dùng i < n thay cho i <= n, số nào bị thiếu khỏi tổng? Nếu khởi tạo total = 1, trường hợp n = 0 có còn đúng không?

Luyện tập
Giải bằng vòng lặp để luyện biến tích lũy. Sau đó có thể đối chiếu với công thức tổng số học mà không thay đổi định dạng đầu ra.",
                        "Chương 2, trang in 54–58 (PDF 89–93).",
                        Program(
                            @"Scanner input = new Scanner(System.in);
int n = input.nextInt();
long total = 0;
for (int i = 1; i <= n; i++) {
    total += i;
}
System.out.println(total);"
                        ),
                        Exercise(
                            "Tổng từ 1 đến n bằng vòng lặp",
                            "Đầu vào: một số nguyên n, 0 ≤ n ≤ 1000000.\nĐầu ra: tổng 1 + 2 + ... + n. Khi n = 0, kết quả bằng 0. Thực hành vòng lặp for và dùng long cho tổng.",
                            "5",
                            "15",
                            "0",
                            "0",
                            "1000000",
                            "500000500000"
                        )
                    )
                )
            );

            course.Chapters.Add(
                Chapter(
                    "Mảng và phương thức",
                    4,
                    Lesson(
                        "Mảng, chỉ số và duyệt phần tử",
                        1,
                        @"Mục tiêu
• Tạo mảng int có kích thước biết trước và truy cập bằng chỉ số.
• Tìm phần tử lớn nhất mà không cần sắp xếp mảng.

int[] values = new int[n] tạo một mảng n phần tử. Chỉ số hợp lệ bắt đầu ở 0 và kết thúc ở n - 1. values.length cho biết số phần tử; khác String.length(), length của mảng là một trường, không phải lời gọi phương thức.

Mảng giữ nguyên kích thước sau khi được tạo. Đọc n số rồi gán values[i] trong vòng lặp với i < values.length. Truy cập tại chỉ số n là vượt biên và gây lỗi; không dùng i <= n khi duyệt mảng n phần tử.

Đề bảo đảm n >= 1 nên có thể khởi tạo maximum bằng values[0]. Sau đó so sánh các phần tử còn lại. Không khởi tạo maximum bằng 0 vì dãy toàn số âm sẽ cho đáp án sai.

Tự kiểm tra
Mảng gồm một phần tử -5 phải có giá trị lớn nhất là -5. Mảng [3, 3, 3] vẫn chỉ in một số 3. Duyệt một lần mất O(n) thời gian.

Luyện tập
Đọc đúng n số nguyên rồi in giá trị lớn nhất. Mã mẫu tách bước đọc mảng và bước tính để dễ theo dõi.",
                        "Chương 4, trang in 138–139 (PDF 173–174).",
                        Program(
                            @"Scanner input = new Scanner(System.in);
int n = input.nextInt();
int[] values = new int[n];
for (int i = 0; i < values.length; i++) {
    values[i] = input.nextInt();
}
int maximum = values[0];
for (int i = 1; i < values.length; i++) {
    if (values[i] > maximum) maximum = values[i];
}
System.out.println(maximum);"
                        ),
                        Exercise(
                            "Số lớn nhất trong mảng Java",
                            "Đầu vào: số nguyên n (1 ≤ n ≤ 10000), tiếp theo là đúng n số nguyên trong [-1000000000, 1000000000], ngăn bởi khoảng trắng hoặc xuống dòng.\nĐầu ra: giá trị lớn nhất trong dãy. Dùng int[] và duyệt mảng, không cần sắp xếp.",
                            "4\n3 -2 7 1",
                            "7",
                            "1\n-5",
                            "-5",
                            "3\n-1000000000 -1 -9",
                            "-1"
                        )
                    ),
                    Lesson(
                        "Phương thức, tham số và phạm vi biến",
                        2,
                        @"Mục tiêu
• Tách một phép tính thành phương thức có tham số và giá trị trả về.
• Hiểu biến cục bộ và phạm vi của tham số phương thức.

Phương thức mô tả một thao tác có tên. static int digitSum(long number) nhận một số long và trả về int. return kết thúc phương thức và đưa kết quả về nơi gọi. Vì main là static, ví dụ gọi trực tiếp một phương thức static cùng lớp.

Tham số number và biến sum thuộc phạm vi của digitSum; main không truy cập trực tiếp các biến đó. Với tham số nguyên thủy, Java truyền giá trị: thay đổi number trong phương thức không làm biến nguyên thủy ở nơi gọi thay đổi.

Để tính tổng chữ số của số không âm, lấy number % 10 rồi chia number cho 10 ở mỗi lượt. Phương thức dùng long để giữ đầu vào lớn, còn tổng chữ số nằm trong int. Khi number = 0, vòng lặp không chạy và sum bằng 0 là đáp án đúng.

Tự kiểm tra
Nếu main có một biến cũng tên sum, nó có phải cùng biến sum trong digitSum không? Không; cần phân biệt tên trùng với phạm vi riêng.

Luyện tập
Gọi digitSum từ main rồi in giá trị trả về. Phương thức chỉ tính, main chỉ đọc và in để trách nhiệm rõ ràng.",
                        "Chương 5, trang in 162–174 (PDF 197–209) về phạm vi biến, tham số và kết quả phương thức.",
                        Program(
                            @"Scanner input = new Scanner(System.in);
long n = input.nextLong();
System.out.println(digitSum(n));",
                            null,
                            @"static int digitSum(long number) {
    int sum = 0;
    while (number > 0) {
        sum += (int)(number % 10);
        number /= 10;
    }
    return sum;
}"
                        ),
                        Exercise(
                            "Hàm tính tổng chữ số",
                            "Đầu vào: một số nguyên n, 0 ≤ n ≤ 1000000000000000000.\nĐầu ra: tổng các chữ số thập phân của n; n = 0 cho kết quả 0. Viết phương thức static int digitSum(long number) và gọi từ main.",
                            "5073",
                            "15",
                            "0",
                            "0",
                            "999999999999999999",
                            "162"
                        )
                    )
                )
            );

            course.Chapters.Add(
                Chapter(
                    "Lớp, đối tượng và đóng gói",
                    5,
                    Lesson(
                        "Lớp và trạng thái của đối tượng",
                        1,
                        @"Mục tiêu
• Mô tả dữ liệu và hành vi bằng một lớp Java.
• Tạo đối tượng bằng new và gọi phương thức của đối tượng đó.

Lớp mô tả cấu trúc chung; đối tượng là một trường hợp cụ thể của lớp. SanPham có các trường donGia, soLuong và phương thức thanhTien. Mỗi lần new SanPham() tạo một đối tượng có trạng thái riêng.

Khai báo SanPham product giữ một tham chiếu. Khi gọi product.thanhTien(), phương thức đọc trường của đúng đối tượng product. Nếu hai biến tham chiếu cùng một đối tượng, thay đổi qua một biến có thể được thấy qua biến còn lại; hai đối tượng được tạo riêng thì có trạng thái riêng.

Ví dụ dùng các trường chưa private để nhìn rõ việc gán dữ liệu. Bài tiếp theo cải thiện thiết kế bằng constructor và private. Thành tiền dùng long vì đơn giá nhân số lượng có thể vượt int.

Tự kiểm tra
Tạo hai sản phẩm riêng, gán số lượng khác nhau, rồi thay đổi một sản phẩm. Hãy xác định biến nào là tham chiếu và giá trị nào nằm trong mỗi đối tượng.

Luyện tập
Nhập đơn giá và số lượng, gán vào một SanPham rồi gọi thanhTien. Chỉ in kết quả tính, không in tên lớp hoặc thông tin đối tượng mặc định.",
                        "Chương 4, trang in 134–138 (PDF 169–173) về lớp, new và đối tượng. Ví dụ sản phẩm được tự biên soạn.",
                        Program(
                            @"Scanner input = new Scanner(System.in);
SanPham product = new SanPham();
product.donGia = input.nextLong();
product.soLuong = input.nextLong();
System.out.println(product.thanhTien());",
                            @"class SanPham {
    long donGia;
    long soLuong;
    long thanhTien() { return donGia * soLuong; }
}"
                        ),
                        Exercise(
                            "Sản phẩm và thành tiền trong Java",
                            "Tạo lớp SanPham có trường đơn giá, số lượng và phương thức thanhTien.\nĐầu vào: đơn giá p (0 ≤ p ≤ 1000000000), số lượng q (0 ≤ q ≤ 1000000).\nĐầu ra: p × q dưới dạng số nguyên. Dùng long và gọi phương thức của đối tượng.",
                            "12000 3",
                            "36000",
                            "0 7",
                            "0",
                            "1000000000 1000000",
                            "1000000000000000"
                        )
                    ),
                    Lesson(
                        "Constructor, private và getter",
                        2,
                        @"Mục tiêu
• Khởi tạo dữ liệu bắt buộc qua constructor.
• Giữ dữ liệu private và cung cấp phương thức đọc có chủ ý.

Constructor có cùng tên lớp và không khai báo kiểu trả về. Nó chạy khi tạo đối tượng bằng new. this.ten phân biệt trường ten của đối tượng với tham số ten có cùng tên.

Đóng gói đặt dữ liệu và hành vi liên quan trong lớp, đồng thời kiểm soát truy cập. Trong ví dụ HocVien, tên và điểm là private final: mã bên ngoài không trực tiếp thay đổi và các trường được gán khi khởi tạo. getTen cho phép đọc tên, conDat áp dụng quy tắc điểm từ 5 trở lên.

Java dùng các phương thức getter như getTen(); không có cú pháp property get/set giống C#. Chỉ thêm setter khi mô hình cần thay đổi dữ liệu và lớp có thể kiểm tra quy tắc. Không tự tạo setter cho mọi trường.

Tự kiểm tra
Đoạn hv.diem = -1 bên ngoài lớp có biên dịch được khi diem private không? Phân biệt kiểm soát truy cập với kiểm tra miền điểm; bài tập đã bảo đảm đầu vào 0–10.

Luyện tập
Đọc tên bằng nextLine trước khi đọc điểm. Tạo đối tượng qua constructor rồi dùng hai phương thức để tạo đầu ra.",
                        "Constructor: chương 4, trang in 134–138 (PDF 169–173). Đóng gói và getter/setter: chương 7, trang in 225–230 (PDF 260–265).",
                        Program(
                            @"Scanner input = new Scanner(System.in);
String name = input.nextLine();
int score = input.nextInt();
HocVien student = new HocVien(name, score);
System.out.println(student.getTen());
System.out.println(student.conDat() ? ""DAT"" : ""CHUA DAT"");",
                            @"class HocVien {
    private final String ten;
    private final int diem;
    HocVien(String ten, int diem) {
        this.ten = ten;
        this.diem = diem;
    }
    String getTen() { return ten; }
    boolean conDat() { return diem >= 5; }
}"
                        ),
                        Exercise(
                            "Hồ sơ học viên được đóng gói",
                            "Viết lớp HocVien có constructor nhận tên, điểm; dùng trường private và getter hoặc phương thức kiểm tra kết quả.\nĐầu vào: dòng 1 là tên dài 1–100 ký tự; dòng 2 là điểm nguyên d, 0 ≤ d ≤ 10.\nĐầu ra: dòng 1 giữ nguyên tên; dòng 2 in DAT nếu d ≥ 5, ngược lại CHUA DAT.",
                            "Nguyen An\n7",
                            "Nguyen An\nDAT",
                            "Binh\n0",
                            "Binh\nCHUA DAT",
                            "Le Mai\n5",
                            "Le Mai\nDAT"
                        )
                    )
                )
            );

            course.Chapters.Add(
                Chapter(
                    "Quan hệ đối tượng và kế thừa",
                    6,
                    Lesson(
                        "Composition và quan hệ có một",
                        1,
                        @"Mục tiêu
• Thiết kế đối tượng sử dụng một đối tượng khác như thành phần.
• Phân biệt quan hệ có một với quan hệ là một.

Đơn hàng có một dòng sản phẩm; đơn hàng không phải là một sản phẩm. DonHang vì vậy giữ một đối tượng DongHang thay vì extends DongHang. Phương thức tongTien của đơn hàng cộng thành tiền của dòng hàng với phí giao hàng.

Trong ví dụ, DonHang tự tạo DongHang trong constructor và không đưa tham chiếu thành phần ra ngoài. Cách tổ chức này thể hiện ý tưởng composition: đối tượng bao chứa quản lý thành phần của mình. Java thu gom bộ nhớ tự động; ý nghĩa sở hữu vẫn là quyết định thiết kế, không chỉ là có một biến tham chiếu.

Tách tính thành tiền vào DongHang giúp mỗi lớp có trách nhiệm rõ. Khi đơn hàng có nhiều dòng ở bài mở rộng, ta có thể giữ một mảng hoặc danh sách DongHang rồi cộng các kết quả.

Tự kiểm tra
Nếu DonHang extends DongHang, quan hệ là một có hợp lý về nghiệp vụ không? Hãy diễn đạt quan hệ bằng một câu trước khi chọn composition hoặc kế thừa.

Luyện tập
Tạo một đơn hàng với một dòng và phí giao hàng. Dùng long cho tiền; không cộng phí nhiều lần.",
                        "Chương 6, trang in 188–200 (PDF 223–235) về association, composition và quan hệ đối tượng.",
                        Program(
                            @"Scanner input = new Scanner(System.in);
long price = input.nextLong();
long quantity = input.nextLong();
long shipping = input.nextLong();
DonHang order = new DonHang(price, quantity, shipping);
System.out.println(order.tongTien());",
                            @"class DongHang {
    private final long donGia;
    private final long soLuong;
    DongHang(long donGia, long soLuong) {
        this.donGia = donGia;
        this.soLuong = soLuong;
    }
    long thanhTien() { return donGia * soLuong; }
}
class DonHang {
    private final DongHang dongHang;
    private final long phiGiaoHang;
    DonHang(long donGia, long soLuong, long phiGiaoHang) {
        this.dongHang = new DongHang(donGia, soLuong);
        this.phiGiaoHang = phiGiaoHang;
    }
    long tongTien() { return dongHang.thanhTien() + phiGiaoHang; }
}"
                        ),
                        Exercise(
                            "Đơn hàng có một dòng sản phẩm",
                            "Thiết kế DonHang chứa một DongHang; không dùng kế thừa giữa hai lớp.\nĐầu vào: đơn giá p (0 ≤ p ≤ 1000000000), số lượng q (0 ≤ q ≤ 1000000), phí giao hàng f (0 ≤ f ≤ 1000000000), ngăn bởi khoảng trắng.\nĐầu ra: p × q + f dưới dạng số nguyên. Dùng long.",
                            "12000 3 15000",
                            "51000",
                            "0 0 0",
                            "0",
                            "1000000000 1000000 1000000000",
                            "1000001000000000"
                        )
                    ),
                    Lesson(
                        "Kế thừa, abstract và ghi đè",
                        2,
                        @"Mục tiêu
• Dùng extends khi lớp con thực sự là một dạng của lớp cha.
• Định nghĩa phương thức abstract và ghi đè bằng @Override.

HinhVuong và HinhChuNhat đều là hình. Lớp abstract Hinh định nghĩa hành vi chuVi nhưng chưa biết cách tính cụ thể. Không tạo trực tiếp new Hinh(); các lớp con triển khai chuVi theo dữ liệu của chúng.

Java dùng extends để kế thừa một lớp. @Override giúp trình biên dịch kiểm tra rằng phương thức thực sự ghi đè thành viên của kiểu cha. Khi gọi hinh.chuVi() qua biến Hinh, phương thức được chọn theo đối tượng thực tế: hình vuông hoặc hình chữ nhật.

Một lớp chỉ extends một lớp cha, nhưng có thể implements nhiều interface. Kế thừa không nên chỉ để tiết kiệm vài dòng code; cần có quan hệ là một và khả năng thay thế hợp lý.

Tự kiểm tra
Biến kiểu Hinh có làm đối tượng HinhChuNhat mất chiều dài và chiều rộng không? Kiểu của biến và kiểu thực tế của đối tượng không phải cùng một khái niệm.

Luyện tập
Đọc nhãn để tạo đúng lớp, rồi gọi một phương thức chung. Dùng long để chu vi không tràn khi các cạnh lớn.",
                        "Chương 7, trang in 216–224 (PDF 251–259); đa hình ở chương 8, trang in 260–277 (PDF 295–312).",
                        Program(
                            @"Scanner input = new Scanner(System.in);
String kind = input.next();
Hinh shape;
if (kind.equals(""VUONG"")) {
    shape = new HinhVuong(input.nextLong());
} else {
    shape = new HinhChuNhat(input.nextLong(), input.nextLong());
}
System.out.println(shape.chuVi());",
                            @"abstract class Hinh {
    abstract long chuVi();
}
class HinhVuong extends Hinh {
    private final long canh;
    HinhVuong(long canh) { this.canh = canh; }
    @Override long chuVi() { return 4 * canh; }
}
class HinhChuNhat extends Hinh {
    private final long dai;
    private final long rong;
    HinhChuNhat(long dai, long rong) { this.dai = dai; this.rong = rong; }
    @Override long chuVi() { return 2 * (dai + rong); }
}"
                        ),
                        Exercise(
                            "Chu vi qua lớp abstract",
                            "Tạo abstract class Hinh và hai lớp con có chuVi ghi đè.\nĐầu vào: VUONG a hoặc CHUNHAT a b, các thành phần ngăn bởi khoảng trắng. Mỗi cạnh là số nguyên từ 1 đến 1000000000.\nĐầu ra: chu vi; hình vuông là 4 × a, hình chữ nhật là 2 × (a + b). Dùng long.",
                            "CHUNHAT 5 3",
                            "16",
                            "VUONG 1",
                            "4",
                            "CHUNHAT 1000000000 1000000000",
                            "4000000000"
                        )
                    )
                )
            );

            course.Chapters.Add(
                Chapter(
                    "Interface và xử lý đầu vào",
                    7,
                    Lesson(
                        "Interface và đa hình theo hành vi",
                        1,
                        @"Mục tiêu
• Mô tả một khả năng bằng interface và triển khai bằng implements.
• Gọi nhiều cách tính qua cùng một hợp đồng.

Interface HocPhi yêu cầu phương thức tinhTien. HocTrucTiep và HocOnline cùng triển khai interface nhưng có đơn giá khác nhau. Chương trình giữ một biến kiểu HocPhi rồi gọi tinhTien mà không cần biết công thức của từng lớp ở nơi gọi.

Phương thức khai báo trong interface ở ví dụ này có mức truy cập public; phương thức triển khai phải public để không giảm mức truy cập. @Override giúp phát hiện sai tên hoặc sai tham số.

Lập trình qua interface tạo chỗ thay thế hành vi. Khi thêm một hình thức học khác, có thể thêm lớp triển khai. Nơi chuyển nhãn đầu vào thành đối tượng vẫn phải nhận biết nhãn mới; interface không tự thực hiện bước lựa chọn đó.

Tự kiểm tra
Một đối tượng HocOnline có thể được tham chiếu bằng biến HocPhi không? Có. Nó có cần extends HocTrucTiep không? Không, chỉ cần cùng đáp ứng hợp đồng.

Luyện tập
Học trực tiếp có đơn giá 50.000 mỗi buổi, online là 30.000. Ví dụ chỉ dùng quy tắc tính tiền đơn giản để tập trung vào interface.",
                        "Chương 7, trang in 222–224 (PDF 257–259); chương 8, trang in 260–277 (PDF 295–312).",
                        Program(
                            @"Scanner input = new Scanner(System.in);
String kind = input.next();
long sessions = input.nextLong();
HocPhi fee;
if (kind.equals(""TRUCTIEP"")) fee = new HocTrucTiep();
else fee = new HocOnline();
System.out.println(fee.tinhTien(sessions));",
                            @"interface HocPhi {
    long tinhTien(long soBuoi);
}
class HocTrucTiep implements HocPhi {
    @Override public long tinhTien(long soBuoi) { return soBuoi * 50000; }
}
class HocOnline implements HocPhi {
    @Override public long tinhTien(long soBuoi) { return soBuoi * 30000; }
}"
                        ),
                        Exercise(
                            "Tính học phí qua interface",
                            "Tạo interface HocPhi và hai lớp triển khai cho học trực tiếp, online.\nĐầu vào: TRUCTIEP n hoặc ONLINE n, cách nhau bởi khoảng trắng; 0 ≤ n ≤ 1000000.\nĐầu ra: 50000 × n nếu TRUCTIEP, 30000 × n nếu ONLINE. In số nguyên, dùng long và gọi qua biến kiểu interface.",
                            "ONLINE 5",
                            "150000",
                            "TRUCTIEP 0",
                            "0",
                            "TRUCTIEP 1000000",
                            "50000000000"
                        )
                    ),
                    Lesson(
                        "Bổ sung: xử lý lỗi chuyển chuỗi thành số",
                        2,
                        @"Mục tiêu
• Chuyển một dòng thành int bằng Integer.parseInt.
• Bắt NumberFormatException cho đầu vào dự kiến có thể không hợp lệ.

Đây là bài thực hành bổ sung do nhóm tự biên soạn. Sách có nhắc exception và một số câu lệnh liên quan, nhưng không có chương riêng hướng dẫn đầy đủ try/catch hoặc Scanner.

Integer.parseInt chuyển một chuỗi số nguyên sang int. Nó ném NumberFormatException nếu văn bản không phải số nguyên hợp lệ hoặc giá trị vượt miền int. Trong ví dụ, trim loại khoảng trắng đầu/cuối trước khi chuyển; không tự xóa khoảng trắng ở giữa chuỗi.

Đặt thao tác chuyển đổi trong try và xử lý NumberFormatException trong catch cụ thể. Không bắt mọi Exception rồi bỏ qua vì cách đó có thể che lỗi lập trình khác. Khi nhận một int hợp lệ, nhân đôi theo kiểu long để kết quả không tràn int.

Tự kiểm tra
abc và 2147483648 đều không chuyển được thành int. -2147483648 là một int hợp lệ; khi nhân đôi, cần ép sang long trước phép nhân.

Luyện tập
In kết quả hoặc KHONG HOP LE theo quy tắc. Không in nội dung exception hay stack trace vào đầu ra bài tập.",
                        "Phần bổ sung tự biên soạn. Sách chỉ nêu câu lệnh liên quan ở chương 2, trang in 43 (PDF 78) và nhắc exception rải rác; không đối chiếu bài này với một chương xử lý ngoại lệ riêng.",
                        Program(
                            @"Scanner input = new Scanner(System.in);
String line = input.nextLine();
try {
    int number = Integer.parseInt(line.trim());
    System.out.println((long) number * 2);
} catch (NumberFormatException error) {
    System.out.println(""KHONG HOP LE"");
}"
                        ),
                        Exercise(
                            "Đọc int an toàn và nhân đôi",
                            "Đầu vào: một dòng dài 0–100 ký tự. Áp dụng trim rồi Integer.parseInt theo Java.\nĐầu ra: nếu chuyển được thành int, in giá trị nhân đôi bằng long; nếu sai định dạng hoặc vượt miền int, in KHONG HOP LE. Dùng try/catch với NumberFormatException. Không in lời nhắc.",
                            "12",
                            "24",
                            "abc",
                            "KHONG HOP LE",
                            "2147483648",
                            "KHONG HOP LE"
                        )
                    )
                )
            );

            course.Chapters.Add(
                Chapter(
                    "Enum, UML và tổng kết",
                    8,
                    Lesson(
                        "Enum và tập trạng thái hữu hạn",
                        1,
                        @"Mục tiêu
• Dùng enum cho các trạng thái có tên rõ ràng.
• Chuyển nhãn hợp lệ thành enum và xử lý nhãn không tồn tại.

Enum định nghĩa một kiểu với một tập hằng có tên. OrderStatus chỉ có NEW, PAID và SENT. Biến OrderStatus không nhận một chuỗi bất kỳ như ""FINISHED""; kiểu giúp hạn chế các giá trị trạng thái ngay khi biên dịch.

OrderStatus.valueOf nhận đúng tên hằng và phân biệt chữ hoa/thường. Nhãn không có trong enum làm phát sinh IllegalArgumentException; ví dụ bắt lỗi này để báo KHONG HOP LE. Dữ liệu đầu vào vẫn cần được kiểm tra trước hoặc trong lúc chuyển đổi.

switch trên enum dùng tên hằng ở case. Khi thêm trạng thái mới, cần xem lại logic chuyển trạng thái và cách hiển thị; chỉ thêm hằng không làm mọi nghiệp vụ tự đúng.

Tự kiểm tra
Chuỗi PAID chuyển được nhưng Paid không chuyển được bằng valueOf. Nhãn hiển thị DA THANH TOAN không phải tên hằng enum, dù cùng mô tả một trạng thái.

Luyện tập
Chuyển một nhãn trạng thái thành enum rồi in mô tả theo đề. Các mô tả đầu ra dùng chữ ASCII để kết quả nhất quán trong terminal.",
                        "Chương 4, trang in 139 (PDF 174) về enum. Ví dụ valueOf, switch và bắt lỗi được tự biên soạn.",
                        Program(
                            @"Scanner input = new Scanner(System.in);
String label = input.nextLine();
try {
    OrderStatus status = OrderStatus.valueOf(label);
    switch (status) {
        case NEW: System.out.println(""MOI""); break;
        case PAID: System.out.println(""DA THANH TOAN""); break;
        case SENT: System.out.println(""DA GUI""); break;
        default: throw new IllegalStateException(""Trang thai chua xu ly"");
    }
} catch (IllegalArgumentException error) {
    System.out.println(""KHONG HOP LE"");
}",
                            @"enum OrderStatus { NEW, PAID, SENT }"
                        ),
                        Exercise(
                            "Đọc trạng thái đơn hàng bằng enum",
                            "Đầu vào: một dòng nhãn dài 0–50 ký tự, giữ nguyên nội dung.\nĐầu ra: NEW → MOI; PAID → DA THANH TOAN; SENT → DA GUI. Nhãn khác, kể cả khác hoa/thường hoặc có khoảng trắng thêm, in KHONG HOP LE. Tạo enum OrderStatus và dùng valueOf hoặc kiểm tra nhãn tương đương.",
                            "PAID",
                            "DA THANH TOAN",
                            "NEW",
                            "MOI",
                            "UNKNOWN",
                            "KHONG HOP LE"
                        )
                    ),
                    Lesson(
                        "Từ UML đến mô hình đăng ký khóa học",
                        2,
                        @"Mục tiêu
• Đọc tên lớp, thuộc tính, phương thức và quan hệ trong sơ đồ UML đơn giản.
• Chuyển mô hình thành lớp Java và giải thích trách nhiệm từng lớp.

Một ô lớp UML thường gồm tên, thuộc tính và phương thức. Dấu - chỉ private, dấu + chỉ public. Quan hệ association mô tả các đối tượng liên hệ; composition mô tả thành phần được bao chứa; generalization thể hiện kế thừa. Các ký hiệu cần đi cùng ý nghĩa nghiệp vụ.

Mô hình bài này: PhieuDangKy liên hệ với một HocVienDangKy và một KhoaHoc. HocVienDangKy giữ tên; KhoaHoc giữ tên, số tuần và số phút mỗi tuần; PhieuDangKy tạo dòng mô tả và tính tổng số phút qua KhoaHoc. Nhiều phiếu có thể cùng tham chiếu một khóa học nên đây là association, không cần kế thừa giữa ba lớp.

Sơ đồ chữ
HocVienDangKy ← PhieuDangKy → KhoaHoc
KhoaHoc: -ten, -soTuan, -phutMoiTuan; +tongPhut()

Bối cảnh Java
Ví dụ Console của khóa thuộc Java SE. Các mục Java ME/EE, Applet và MIDlet trong sách phản ánh bối cảnh thời xuất bản; khóa không dùng chúng làm hướng dẫn xây web hiện tại. Website CodeViet vẫn dùng ASP.NET MVC 5, còn chương trình Java được chạy riêng bằng JDK.

Tự kiểm tra
Nếu đổi số tuần của khóa học, lớp nào chịu trách nhiệm tính tổng phút? Không đặt công thức lặp lại ở main và PhieuDangKy.

Luyện tập
Đọc tên học viên, tên khóa và thời lượng; tạo các đối tượng rồi in thông tin đăng ký. Hoàn thành bài này trước khi mở rộng sang nhiều học viên hoặc danh sách khóa.",
                        "Chương 9, trang in 292–308 (PDF 327–343) về UML. Bối cảnh nền tảng: chương 10, trang in 326–335 (PDF 361–370). Mô hình đăng ký và chương trình là nội dung tự biên soạn.",
                        Program(
                            @"Scanner input = new Scanner(System.in);
String studentName = input.nextLine();
String courseName = input.nextLine();
int weeks = input.nextInt();
int minutes = input.nextInt();
HocVienDangKy student = new HocVienDangKy(studentName);
KhoaHoc course = new KhoaHoc(courseName, weeks, minutes);
PhieuDangKy registration = new PhieuDangKy(student, course);
System.out.println(registration.moTa());
System.out.println(registration.tongPhut() + "" phut"");",
                            @"class HocVienDangKy {
    private final String ten;
    HocVienDangKy(String ten) { this.ten = ten; }
    public String getTen() { return ten; }
}
class KhoaHoc {
    private final String ten;
    private final int soTuan;
    private final int phutMoiTuan;
    KhoaHoc(String ten, int soTuan, int phutMoiTuan) {
        this.ten = ten;
        this.soTuan = soTuan;
        this.phutMoiTuan = phutMoiTuan;
    }
    public String getTen() { return ten; }
    public long tongPhut() { return (long) soTuan * phutMoiTuan; }
}
class PhieuDangKy {
    private final HocVienDangKy hocVien;
    private final KhoaHoc khoaHoc;
    PhieuDangKy(HocVienDangKy hocVien, KhoaHoc khoaHoc) {
        this.hocVien = hocVien;
        this.khoaHoc = khoaHoc;
    }
    public String moTa() { return hocVien.getTen() + "" -> "" + khoaHoc.getTen(); }
    public long tongPhut() { return khoaHoc.tongPhut(); }
}"
                        ),
                        Exercise(
                            "Phiếu đăng ký và tổng thời lượng",
                            "Mô hình gồm HocVienDangKy, KhoaHoc và PhieuDangKy liên hệ với hai đối tượng kia.\nĐầu vào: dòng 1 là tên học viên; dòng 2 là tên khóa học (mỗi tên dài 1–100 ký tự, có thể có khoảng trắng); dòng 3 là số tuần w (0 ≤ w ≤ 52); dòng 4 là số phút mỗi tuần m (0 ≤ m ≤ 10000).\nĐầu ra: dòng 1 là <tên học viên> -> <tên khóa>; dòng 2 là <w × m> phut. Giữ nguyên tên. Gọi phương thức của mô hình thay vì đặt mọi tính toán trong main.",
                            "An\nJava\n4\n90",
                            "An -> Java\n360 phut",
                            "Binh\nJava OOP\n0\n120",
                            "Binh -> Java OOP\n0 phut",
                            "Le Mai\nJava co ban\n52\n10000",
                            "Le Mai -> Java co ban\n520000 phut"
                        )
                    )
                )
            );

            return course;
        }

        private static ChapterDefinition Chapter(
            string title,
            int order,
            params LessonDefinition[] lessons
        )
        {
            return new ChapterDefinition
            {
                Title = title,
                SortOrder = order,
                Lessons = new List<LessonDefinition>(lessons),
            };
        }

        private static LessonDefinition Lesson(
            string title,
            int order,
            string content,
            string source,
            string code,
            ExerciseDefinition exercise
        )
        {
            return new LessonDefinition
            {
                Title = title,
                SortOrder = order,
                Content =
                    content
                    + "\n\nTài liệu tham khảo\nSCJA Sun Certified Java Associate Study Guide (2010): "
                    + source,
                SampleCode = code,
                Exercises = new List<ExerciseDefinition> { exercise },
            };
        }

        private static ExerciseDefinition Exercise(
            string title,
            string statement,
            params string[] inputOutput
        )
        {
            var exercise = new ExerciseDefinition
            {
                Title = title,
                Statement = statement,
                StarterCode = Program(
                    "Scanner input = new Scanner(System.in);\n// TODO: Doc du lieu, xu ly va in dung dinh dang de bai.\n// Neu can lop hoac interface, khai bao them sau lop Main."
                ),
            };
            for (int i = 0; i < inputOutput.Length; i += 2)
                exercise.Tests.Add(
                    new TestDefinition
                    {
                        Input = inputOutput[i],
                        Output = inputOutput[i + 1],
                        IsSample = i == 0,
                        SortOrder = i / 2 + 1,
                    }
                );
            return exercise;
        }

        private static string Program(string body, string types = null, string methods = null)
        {
            string result =
                "import java.util.Scanner;\n\npublic class Main {\n    public static void main(String[] args) {\n"
                + Indent(body, 8)
                + "\n    }";
            if (!string.IsNullOrWhiteSpace(methods))
                result += "\n\n" + Indent(methods, 4);
            result += "\n}\n";
            if (!string.IsNullOrWhiteSpace(types))
                result += "\n" + types.Replace("\r\n", "\n") + "\n";
            return result;
        }

        private static string Indent(string source, int spaces)
        {
            string padding = new string(' ', spaces);
            return padding + source.Replace("\r\n", "\n").Replace("\n", "\n" + padding);
        }
    }
}
