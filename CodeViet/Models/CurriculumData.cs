using System.Collections.Generic;

namespace CodeViet.Models
{
    // Original Vietnamese lessons. Book names identify topic references, not copied chapters.
    public class CourseDefinition
    {
        public string Slug { get; set; }
        public string Title { get; set; }
        public string Language { get; set; } = "C#";
        public string Description { get; set; }
        public string Level { get; set; }
        public string Prerequisites { get; set; }
        public string ReferenceTitle { get; set; }
        public string ReferenceUrl { get; set; }
        public string ReferenceNote { get; set; }
        public int SortOrder { get; set; }
        public List<ChapterDefinition> Chapters { get; set; } = new List<ChapterDefinition>();
    }

    public class ChapterDefinition
    {
        public string Title { get; set; }
        public int SortOrder { get; set; }
        public List<LessonDefinition> Lessons { get; set; } = new List<LessonDefinition>();
    }

    public class LessonDefinition
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string SampleCode { get; set; }
        public int SortOrder { get; set; }
        public List<ExerciseDefinition> Exercises { get; set; } = new List<ExerciseDefinition>();
    }

    public class ExerciseDefinition
    {
        public string Title { get; set; }
        public string Statement { get; set; }
        public string StarterCode { get; set; }
        public int TimeLimitMs { get; set; } = 2000;
        public int MemoryLimitMb { get; set; } = 128;
        public List<TestDefinition> Tests { get; set; } = new List<TestDefinition>();
    }

    public class TestDefinition
    {
        public string Input { get; set; }
        public string Output { get; set; }
        public bool IsSample { get; set; }
        public int SortOrder { get; set; }
    }

    public static class CurriculumData
    {
        public static CourseDefinition BasicCourse()
        {
            return new CourseDefinition
            {
                Slug = "csharp-co-ban",
                Title = "C# cơ bản",
                SortOrder = 1,
                Description =
                    "Bắt đầu với nhập xuất, biến, điều kiện, vòng lặp, mảng và hàm. Xây nền tảng trước khi học lập trình hướng đối tượng.",
                Level = "Nhập môn",
                Prerequisites = "Không yêu cầu kiến thức lập trình trước đó.",
                ReferenceTitle = "The C# Yellow Book (8.1 Edition)",
                ReferenceUrl = "https://www.robmiles.com/c-yellow-book",
            };
        }

        public static List<CourseDefinition> Definitions()
        {
            return new List<CourseDefinition>
            {
                ObjectOriented(),
                DataStructures(),
                Competitive(),
                JavaCurriculumData.Definition(),
            };
        }

        static CourseDefinition ObjectOriented()
        {
            var course = new CourseDefinition
            {
                Slug = "csharp-huong-doi-tuong",
                Title = "C# hướng đối tượng",
                SortOrder = 2,
                Description =
                    "Biến bài toán thành lớp và đối tượng; thực hành đóng gói, kế thừa, interface và xử lý lỗi bằng các chương trình C# nhỏ.",
                Level = "Cơ bản mở rộng",
                Prerequisites = "Biết biến, if, vòng lặp, mảng và hàm trong học phần C# cơ bản.",
                ReferenceTitle = "The C# Player's Guide (4th Edition)",
                ReferenceUrl = "https://csharpplayersguide.com/articles/whats-new-4th-edition.html",
            };
            course.Chapters.Add(
                Chapter(
                    "Mô hình đối tượng",
                    1,
                    Lesson(
                        "Lớp và đối tượng",
                        1,
                        "Mục tiêu\n• Phân biệt lớp với đối tượng.\n• Gom dữ liệu và hành vi của một sản phẩm vào cùng một lớp.\n\nLớp mô tả một loại dữ liệu do bạn định nghĩa. Mỗi lần dùng new, chương trình tạo một đối tượng cụ thể. Hai đối tượng của cùng lớp có thể giữ giá trị khác nhau.\n\nTrong ví dụ, SanPham có DonGia và SoLuong. Phương thức ThanhTien sử dụng dữ liệu của chính đối tượng để tính tổng. Cách tổ chức này giúp tránh truyền rời rạc nhiều biến giữa các hàm.\n\nDùng long cho thành tiền: hai số int hợp lệ khi nhân có thể tạo kết quả vượt giới hạn int. Ép kiểu trước phép nhân để phép tính thực hiện theo kiểu long.\n\nTự kiểm tra\nNếu tạo hai sản phẩm rồi đổi số lượng của một sản phẩm, sản phẩm còn lại có thay đổi không? Với hai đối tượng riêng trong ví dụ, câu trả lời là không.\n\nLuyện tập\nTạo lớp SanPham, đọc đơn giá và số lượng, sau đó gọi phương thức ThanhTien. Chương trình mẫu bên dưới giải minh họa bài tập này.",
                        Program(
                            "var p = new SanPham();\np.DonGia = int.Parse(Console.ReadLine());\np.SoLuong = int.Parse(Console.ReadLine());\nConsole.WriteLine(p.ThanhTien());",
                            "class SanPham\n{\n    public int DonGia;\n    public int SoLuong;\n    public long ThanhTien() { return (long)DonGia * SoLuong; }\n}"
                        ),
                        Exercise(
                            "Thành tiền của sản phẩm",
                            "Tạo lớp SanPham có đơn giá, số lượng và phương thức tính thành tiền.\nĐầu vào: dòng 1 là đơn giá p (0 ≤ p ≤ 1.000.000.000); dòng 2 là số lượng q (0 ≤ q ≤ 1.000.000).\nĐầu ra: một số nguyên là p × q. Dùng long cho kết quả. Không in lời nhắc nhập dữ liệu.",
                            "12000\n3",
                            "36000",
                            "0\n7",
                            "0",
                            "1000000000\n1000000",
                            "1000000000000000"
                        )
                    ),
                    Lesson(
                        "Constructor và thuộc tính",
                        2,
                        "Mục tiêu\n• Khởi tạo đối tượng qua constructor.\n• Đọc dữ liệu bằng property có private set.\n\nConstructor có cùng tên với lớp và không ghi kiểu trả về. Constructor chạy khi tạo đối tượng, giúp các dữ liệu cần thiết có giá trị ngay từ đầu.\n\nProperty có cú pháp get và set. Với private set, mã bên ngoài đọc được thuộc tính nhưng không tự gán lại. Ví dụ HocVien nhận tên và điểm ở constructor; kết quả Đạt được tính từ điểm đã lưu.\n\nĐiểm từ 5 trở lên được coi là đạt. Quy tắc này được đặt trong phương thức của lớp để tránh viết lại ở nhiều nơi. Chương trình học phần dùng điểm nguyên từ 0 đến 10 để đầu vào rõ ràng.\n\nTự kiểm tra\nNếu bỏ constructor rồi quên gán tên, chương trình có thể in dữ liệu thiếu. Hãy xác định những dữ liệu bắt buộc trước khi thiết kế constructor.\n\nLuyện tập\nĐọc cả dòng tên để giữ được khoảng trắng, tạo HocVien rồi in tên và kết quả trên hai dòng.",
                        Program(
                            "string ten = Console.ReadLine();\nint diem = int.Parse(Console.ReadLine());\nvar hv = new HocVien(ten, diem);\nConsole.WriteLine(hv.Ten);\nConsole.WriteLine(hv.XepLoai());",
                            "class HocVien\n{\n    public string Ten { get; private set; }\n    public int Diem { get; private set; }\n    public HocVien(string ten, int diem) { Ten = ten; Diem = diem; }\n    public string XepLoai() { return Diem >= 5 ? \"DAT\" : \"CHUA DAT\"; }\n}"
                        ),
                        Exercise(
                            "Khởi tạo hồ sơ học viên",
                            "Viết lớp HocVien có constructor nhận tên và điểm.\nĐầu vào: dòng 1 là tên dài 1–100 ký tự, có thể có khoảng trắng; dòng 2 là điểm nguyên d (0 ≤ d ≤ 10).\nĐầu ra: dòng 1 giữ nguyên tên; dòng 2 in DAT nếu d ≥ 5, ngược lại in CHUA DAT. Không thêm ký tự hoặc lời nhắc.",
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
                    "Đóng gói và tái sử dụng",
                    2,
                    Lesson(
                        "Đóng gói dữ liệu",
                        1,
                        "Mục tiêu\n• Bảo vệ trạng thái của một đối tượng bằng private.\n• Thay đổi trạng thái thông qua phương thức có kiểm tra.\n\nĐóng gói giúp lớp tự bảo vệ các quy tắc của mình. Trong ví dụ ViTien, số dư không được âm. Nếu để số dư public, mã bên ngoài có thể gán một giá trị phá vỡ quy tắc đó.\n\nGiữ trường soDu ở private và chỉ cung cấp Nap, Rut cùng thuộc tính SoDu chỉ đọc. Rut chỉ trừ tiền khi đủ số dư; nếu không đủ thì giữ nguyên trạng thái.\n\nQuy tắc từ chối thao tác phải được mô tả rõ. Ở bài này, rút vượt số dư bị bỏ qua hoàn toàn; hệ thống không rút một phần. Số tiền đầu vào luôn không âm.\n\nTự kiểm tra\nThử nạp 10, rút 7, rồi rút 4. Số dư cuối là 3 vì lần rút thứ hai không được thực hiện.\n\nLuyện tập\nMỗi dòng lệnh thay đổi cùng một ví. Sau khi xử lý tất cả lệnh, in số dư cuối cùng.",
                        Program(
                            "int n = int.Parse(Console.ReadLine());\nvar vi = new ViTien();\nfor (int i = 0; i < n; i++)\n{\n    string[] p = Console.ReadLine().Split(' ');\n    long x = long.Parse(p[1]);\n    if (p[0] == \"NAP\") vi.Nap(x);\n    else vi.Rut(x);\n}\nConsole.WriteLine(vi.SoDu);",
                            "class ViTien\n{\n    private long soDu;\n    public long SoDu { get { return soDu; } }\n    public void Nap(long x) { soDu += x; }\n    public void Rut(long x) { if (x <= soDu) soDu -= x; }\n}"
                        ),
                        Exercise(
                            "Ví tiền không âm",
                            "Tạo lớp ViTien có số dư riêng tư, phương thức Nap và Rut. Ví ban đầu có số dư 0.\nĐầu vào: dòng 1 là n (1 ≤ n ≤ 1000); mỗi dòng tiếp theo là NAP x hoặc RUT x (0 ≤ x ≤ 1.000.000.000), cách nhau đúng một khoảng trắng. Nạp cộng x vào số dư. Rút chỉ thực hiện khi đủ tiền; nếu không đủ, bỏ qua lệnh.\nĐầu ra: số dư cuối cùng dưới dạng số nguyên. Dùng long.",
                            "3\nNAP 10\nRUT 7\nRUT 4",
                            "3",
                            "2\nRUT 10\nNAP 0",
                            "0",
                            "4\nNAP 1000000000\nNAP 1000000000\nNAP 1000000000\nRUT 1",
                            "2999999999"
                        )
                    ),
                    Lesson(
                        "Kế thừa và đa hình",
                        2,
                        "Mục tiêu\n• Tái sử dụng một kiểu chung cho nhiều loại đối tượng.\n• Hiểu phương thức virtual và override.\n\nKế thừa phù hợp khi đối tượng con thực sự là một loại của đối tượng cha. HinhVuong và HinhChuNhat đều là Hinh. Kiểu chung cho phép chương trình giữ một biến Hinh dù đối tượng thực tế khác nhau.\n\nPhương thức virtual cho phép lớp con cung cấp cách tính riêng. Khi gọi ChuVi qua biến Hinh, C# chọn phương thức override của đối tượng thực tế: đó là đa hình.\n\nHình vuông tính 4 × cạnh; hình chữ nhật tính 2 × (chiều dài + chiều rộng). Ta chọn long để tránh tràn khi các cạnh lớn.\n\nTự kiểm tra\nBiến khai báo kiểu Hinh có làm một HinhChuNhat biến thành hình vuông không? Không: kiểu của biến và kiểu thực tế của đối tượng là hai khái niệm cần phân biệt.\n\nLuyện tập\nDựa vào nhãn ở đầu dòng để tạo đúng lớp, rồi gọi một phương thức chung ChuVi.",
                        Program(
                            "string[] p = Console.ReadLine().Split(' ');\nHinh h;\nif (p[0] == \"VUONG\") h = new HinhVuong(long.Parse(p[1]));\nelse h = new HinhChuNhat(long.Parse(p[1]), long.Parse(p[2]));\nConsole.WriteLine(h.ChuVi());",
                            "class Hinh { public virtual long ChuVi() { return 0; } }\nclass HinhVuong : Hinh\n{\n    private long canh;\n    public HinhVuong(long a) { canh = a; }\n    public override long ChuVi() { return 4 * canh; }\n}\nclass HinhChuNhat : Hinh\n{\n    private long dai, rong;\n    public HinhChuNhat(long a, long b) { dai = a; rong = b; }\n    public override long ChuVi() { return 2 * (dai + rong); }\n}"
                        ),
                        Exercise(
                            "Chu vi đa hình",
                            "Thiết kế lớp Hinh và hai lớp con cho hình vuông, hình chữ nhật; ghi đè phương thức tính chu vi.\nĐầu vào: một dòng VUONG a hoặc CHUNHAT a b, các thành phần cách nhau đúng một khoảng trắng. Mỗi cạnh là số nguyên từ 1 đến 1.000.000.000.\nĐầu ra: chu vi hình tương ứng. Dùng long cho phép tính và kết quả.",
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
                    "Hợp đồng và xử lý lỗi",
                    3,
                    Lesson(
                        "Interface và thay thế hành vi",
                        1,
                        "Mục tiêu\n• Dùng interface để mô tả một khả năng.\n• Thay thế cách tính mà phần gọi không phải viết lại.\n\nInterface liệt kê những thành viên mà lớp triển khai phải cung cấp. ICuocVanChuyen chỉ yêu cầu phương thức TinhPhi, không quyết định cách tính của từng dịch vụ.\n\nCuocThuong và CuocNhanh cùng triển khai interface nhưng dùng đơn giá khác nhau. Biến kiểu ICuocVanChuyen gọi được hai cách tính qua cùng một phương thức.\n\nDùng interface khi cần nhiều cách thực hiện một hành vi. Không cần tạo quan hệ cha con giữa các lớp chỉ để dùng chung một phương thức.\n\nTự kiểm tra\nNếu bổ sung dịch vụ mới, phần tính phí có thể được đặt trong lớp mới. Nơi chọn dịch vụ vẫn cần cập nhật để nhận nhãn đầu vào mới.\n\nLuyện tập\nĐơn giá thường là 5.000 đồng mỗi đơn vị khối lượng, nhanh là 10.000 đồng. Bài tập chỉ xét quy tắc đơn giản này.",
                        Program(
                            "string[] p = Console.ReadLine().Split(' ');\nICuocVanChuyen cuoc;\nif (p[0] == \"THUONG\") cuoc = new CuocThuong();\nelse cuoc = new CuocNhanh();\nConsole.WriteLine(cuoc.TinhPhi(long.Parse(p[1])));",
                            "interface ICuocVanChuyen { long TinhPhi(long khoiLuong); }\nclass CuocThuong : ICuocVanChuyen\n{\n    public long TinhPhi(long khoiLuong) { return khoiLuong * 5000; }\n}\nclass CuocNhanh : ICuocVanChuyen\n{\n    public long TinhPhi(long khoiLuong) { return khoiLuong * 10000; }\n}"
                        ),
                        Exercise(
                            "Chọn cách tính phí",
                            "Tạo interface ICuocVanChuyen và hai lớp tính phí.\nĐầu vào: một dòng THUONG n hoặc NHANH n, cách nhau đúng một khoảng trắng; n là số nguyên từ 0 đến 1.000.000. Phí thường = 5000 × n; phí nhanh = 10000 × n.\nĐầu ra: tổng phí dạng số nguyên. Không thêm đơn vị tiền hoặc lời nhắc.",
                            "THUONG 3",
                            "15000",
                            "NHANH 0",
                            "0",
                            "NHANH 1000000",
                            "10000000000"
                        )
                    ),
                    Lesson(
                        "Xử lý ngoại lệ khi đọc dữ liệu",
                        2,
                        "Mục tiêu\n• Nhận biết lỗi định dạng và lỗi vượt giới hạn số.\n• Xử lý đúng loại ngoại lệ thay vì che giấu mọi lỗi.\n\nint.Parse chuyển chuỗi sang số nguyên 32 bit. Nó có thể phát sinh FormatException khi văn bản không phải số, hoặc OverflowException khi số nằm ngoài phạm vi int.\n\nĐặt thao tác có thể lỗi trong try và xử lý các tình huống dự kiến trong catch cụ thể. Thông báo đầu ra nên nhất quán để chương trình gọi hoặc người dùng hiểu được kết quả.\n\nTrong ví dụ, dữ liệu không hợp lệ được báo KHONG HOP LE. Khi đọc được int, chương trình nhân đôi theo kiểu long để kết quả không bị tràn int.\n\nVới việc kiểm tra đầu vào thông thường, TryParse cũng là lựa chọn phù hợp. Ví dụ này dùng try/catch để minh họa cơ chế ngoại lệ.\n\nTự kiểm tra\nThử abc, 2147483648 và -2147483648. Hai chuỗi đầu không hợp lệ; chuỗi cuối là một int hợp lệ.\n\nLuyện tập\nChỉ in kết quả theo quy tắc đề bài, không in nội dung ngoại lệ hoặc stack trace.",
                        Program(
                            "try\n{\n    int n = int.Parse(Console.ReadLine());\n    Console.WriteLine((long)n * 2);\n}\ncatch (FormatException) { Console.WriteLine(\"KHONG HOP LE\"); }\ncatch (OverflowException) { Console.WriteLine(\"KHONG HOP LE\"); }"
                        ),
                        Exercise(
                            "Nhân đôi với đầu vào an toàn",
                            "Đầu vào: một dòng dài 1–100 ký tự. Nếu dòng biểu diễn một số int theo quy tắc int.Parse (cho phép dấu và khoảng trắng đầu/cuối), in giá trị nhân đôi bằng long. Nếu sai định dạng hoặc vượt phạm vi int, in KHONG HOP LE.\nĐầu ra: đúng một dòng. Dùng try/catch cho FormatException và OverflowException.",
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
            return course;
        }

        static CourseDefinition DataStructures()
        {
            var course = new CourseDefinition
            {
                Slug = "cau-truc-du-lieu",
                Title = "Cấu trúc dữ liệu và tư duy giải bài",
                SortOrder = 3,
                Description =
                    "Phân tích đầu vào và đầu ra, chia nhỏ lời giải, rồi chọn List, Dictionary, HashSet, Stack hoặc Queue phù hợp với bài toán.",
                Level = "Trung cấp",
                Prerequisites = "Hoàn thành C# cơ bản; biết gọi hàm và làm việc với mảng, chuỗi.",
                ReferenceTitle = "Fundamentals of Computer Programming with C#",
                ReferenceUrl = "https://introprogramming.info/english-intro-csharp-book/",
            };
            course.Chapters.Add(
                Chapter(
                    "Phân tích và tổ chức dữ liệu",
                    1,
                    Lesson(
                        "Chia nhỏ bài toán thành hàm",
                        1,
                        "Mục tiêu\n• Xác định đầu vào, đầu ra và dữ liệu cần giữ.\n• Tách thao tác đọc, tính và in để dễ kiểm tra.\n\nTrước khi viết code, hãy mô tả kết quả cần tìm bằng một câu. Bài thống kê một dãy cần tổng, giá trị nhỏ nhất và lớn nhất. Ta không cần sắp xếp để tìm những giá trị này.\n\nHàm Tong chịu trách nhiệm cộng, NhoNhat và LonNhat tìm cực trị. Mỗi hàm đi qua dãy một lần. Ba lần duyệt vẫn có độ phức tạp O(n); hệ số ba không làm thay đổi bậc tăng trưởng.\n\nKhởi tạo cực trị bằng phần tử đầu khi chắc chắn dãy có ít nhất một phần tử. Khởi tạo nhỏ nhất bằng 0 sẽ sai với dãy toàn số dương. Tổng dùng long vì tổng nhiều số có thể vượt int.\n\nTự kiểm tra\nChạy với dãy chỉ có một số, dãy toàn số âm và dãy có nhiều phần tử bằng nhau.\n\nLuyện tập\nĐọc n và đúng n số trên dòng tiếp theo, rồi in ba kết quả trên ba dòng để tránh nhập nhằng định dạng.",
                        Program(
                            "int n = int.Parse(Console.ReadLine());\nstring[] p = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);\nint[] a = new int[n];\nfor (int i = 0; i < n; i++) a[i] = int.Parse(p[i]);\nConsole.WriteLine(Tong(a));\nConsole.WriteLine(NhoNhat(a));\nConsole.WriteLine(LonNhat(a));",
                            null,
                            "static long Tong(int[] a)\n{\n    long tong = 0;\n    foreach (int x in a) tong += x;\n    return tong;\n}\nstatic int NhoNhat(int[] a)\n{\n    int kq = a[0];\n    foreach (int x in a) if (x < kq) kq = x;\n    return kq;\n}\nstatic int LonNhat(int[] a)\n{\n    int kq = a[0];\n    foreach (int x in a) if (x > kq) kq = x;\n    return kq;\n}"
                        ),
                        Exercise(
                            "Thống kê dãy số",
                            "Đầu vào: dòng 1 là n (1 ≤ n ≤ 10000); dòng 2 có đúng n số nguyên ngăn bởi khoảng trắng, mỗi số nằm trong [-1.000.000.000, 1.000.000.000].\nĐầu ra: dòng 1 là tổng; dòng 2 là giá trị nhỏ nhất; dòng 3 là giá trị lớn nhất. Chia phần tính toán thành các hàm và dùng long cho tổng.",
                            "4\n3 -2 7 1",
                            "9\n-2\n7",
                            "1\n-5",
                            "-5\n-5\n-5",
                            "3\n1000000000 1000000000 1000000000",
                            "3000000000\n1000000000\n1000000000"
                        )
                    ),
                    Lesson(
                        "Danh sách động List<T>",
                        2,
                        "Mục tiêu\n• Thêm và xóa phần tử trong một danh sách có kích thước thay đổi.\n• Phân biệt Count của List với Length của mảng.\n\nMảng có kích thước cố định sau khi tạo. List<T> phù hợp khi số phần tử thay đổi trong quá trình xử lý. T chỉ kiểu phần tử; List<int> giữ các số nguyên.\n\nAdd thêm ở cuối. Remove(x) xóa lần xuất hiện đầu tiên của x và trả false nếu không tìm thấy. Count cho biết số phần tử hiện có.\n\nPhần tử trùng nhau vẫn được giữ. Ví dụ [2, 2, 5] sau Remove(2) trở thành [2, 5]. Đừng nhầm Remove(value) với RemoveAt(index).\n\nTìm và xóa theo giá trị có thể phải duyệt O(n) phần tử. Với ít lệnh, List giúp lời giải ngắn và rõ; với lượng dữ liệu lớn, cần xem lại cấu trúc và yêu cầu thứ tự.\n\nTự kiểm tra\nThử xóa giá trị chưa có và xóa một giá trị xuất hiện nhiều lần.\n\nLuyện tập\nGiữ nguyên thứ tự còn lại; nếu danh sách rỗng, in RONG.",
                        Program(
                            "int n = int.Parse(Console.ReadLine());\nvar a = new List<int>();\nfor (int i = 0; i < n; i++)\n{\n    string[] p = Console.ReadLine().Split(' ');\n    int x = int.Parse(p[1]);\n    if (p[0] == \"THEM\") a.Add(x);\n    else a.Remove(x);\n}\nConsole.WriteLine(a.Count == 0 ? \"RONG\" : string.Join(\" \", a));"
                        ),
                        Exercise(
                            "Sửa danh sách số",
                            "Danh sách ban đầu rỗng.\nĐầu vào: dòng 1 là n (1 ≤ n ≤ 1000); n dòng tiếp theo có dạng THEM x hoặc XOA x, cách nhau đúng một khoảng trắng, với -1000000 ≤ x ≤ 1000000. THEM thêm x cuối danh sách; XOA xóa lần xuất hiện đầu tiên của x, bỏ qua nếu không có.\nĐầu ra: các số còn lại theo thứ tự, cách nhau một khoảng trắng; nếu rỗng, in RONG.",
                            "5\nTHEM 2\nTHEM 2\nTHEM 5\nXOA 2\nXOA 9",
                            "2 5",
                            "1\nXOA 7",
                            "RONG",
                            "4\nTHEM -1\nTHEM 0\nXOA -1\nXOA 0",
                            "RONG"
                        )
                    )
                )
            );
            course.Chapters.Add(
                Chapter(
                    "Tra cứu theo khóa",
                    2,
                    Lesson(
                        "Dictionary và bảng tần suất",
                        1,
                        "Mục tiêu\n• Lưu số lần xuất hiện của mỗi khóa.\n• Quy định cách xử lý khi nhiều từ cùng tần suất.\n\nDictionary<TKey, TValue> gắn một khóa với một giá trị. Để đếm từ, khóa là string và giá trị là int. Khi một từ xuất hiện lần đầu, tạo mục đếm; các lần sau tăng giá trị.\n\nTryGetValue vừa kiểm tra khóa vừa lấy giá trị hiện tại. Ta dùng StringComparer.Ordinal để phép so sánh khóa không phụ thuộc thiết lập ngôn ngữ máy.\n\nKhông dựa vào thứ tự duyệt Dictionary để chọn kết quả. Nếu hai từ cùng tần suất, bài này chọn từ nhỏ hơn theo StringComparer.Ordinal; quy tắc được kiểm tra rõ trong vòng lặp.\n\nMỗi thao tác tra cứu có chi phí trung bình O(1), nhưng đây không phải bảo đảm cho mọi trường hợp. Sau khi đếm, duyệt các khóa để tìm đáp án.\n\nTự kiểm tra\nVới an, binh, binh, an, chọn an vì tần suất bằng nhau và an đứng trước binh.\n\nLuyện tập\nTừ trong đề chỉ gồm chữ thường a–z, giúp thứ tự so sánh dễ hiểu và nhất quán.",
                        Program(
                            "int n = int.Parse(Console.ReadLine());\nvar counts = new Dictionary<string, int>(StringComparer.Ordinal);\nfor (int i = 0; i < n; i++)\n{\n    string word = Console.ReadLine();\n    int current;\n    counts.TryGetValue(word, out current);\n    counts[word] = current + 1;\n}\nstring best = null;\nint frequency = 0;\nforeach (var item in counts)\n{\n    if (item.Value > frequency || (item.Value == frequency && StringComparer.Ordinal.Compare(item.Key, best) < 0))\n    {\n        best = item.Key;\n        frequency = item.Value;\n    }\n}\nConsole.WriteLine(counts.Count);\nConsole.WriteLine(best + \" \" + frequency);"
                        ),
                        Exercise(
                            "Từ xuất hiện nhiều nhất",
                            "Đầu vào: dòng 1 là n (1 ≤ n ≤ 10000); n dòng tiếp theo, mỗi dòng có một từ dài 1–20 ký tự chỉ gồm a–z.\nĐầu ra: dòng 1 là số từ khác nhau; dòng 2 là từ xuất hiện nhiều nhất và số lần xuất hiện, cách nhau một khoảng trắng. Nếu có nhiều từ đồng hạng, chọn từ nhỏ nhất theo StringComparer.Ordinal (thứ tự từ điển với chữ a–z).",
                            "5\nan\nbinh\nan\nchi\nbinh",
                            "3\nan 2",
                            "1\nz",
                            "1\nz 1",
                            "4\nzz\na\nzz\na",
                            "2\na 2"
                        )
                    ),
                    Lesson(
                        "HashSet và giá trị duy nhất",
                        2,
                        "Mục tiêu\n• Loại bỏ trùng lặp khi thứ tự không phải yêu cầu.\n• Phân biệt tập hợp với danh sách.\n\nHashSet<T> lưu mỗi giá trị một lần. Add trả true khi tập hợp nhận thêm giá trị mới, false khi giá trị đã tồn tại. Count là số giá trị khác nhau.\n\nList vẫn giữ các phần tử trùng; HashSet dùng quy tắc so sánh bằng nhau để quyết định trùng. Với int, các số có cùng giá trị được coi là một.\n\nThứ tự duyệt HashSet không phải thứ tự sắp xếp. Khi chỉ cần đếm số giá trị khác nhau, ta không cần giữ thứ tự. Nếu phải in tăng dần, cần sắp xếp riêng.\n\nChi phí thêm hoặc kiểm tra có giá trị trung bình O(1); bộ nhớ tăng theo số giá trị khác nhau.\n\nTự kiểm tra\nDãy [3, 3, -1, 3, -1] có hai giá trị khác nhau. Một dãy rỗng có số giá trị khác nhau bằng 0.\n\nLuyện tập\nĐề cho phép n = 0. Khi đó vẫn có dòng dữ liệu thứ hai rỗng; chương trình phải xử lý mà không cố parse một chuỗi rỗng.",
                        Program(
                            "int n = int.Parse(Console.ReadLine());\nstring[] p = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);\nvar values = new HashSet<int>();\nfor (int i = 0; i < n; i++) values.Add(int.Parse(p[i]));\nConsole.WriteLine(values.Count);"
                        ),
                        Exercise(
                            "Đếm số khác nhau",
                            "Đầu vào: dòng 1 là n (0 ≤ n ≤ 100000); dòng 2 có đúng n số nguyên ngăn bởi khoảng trắng, mỗi số nằm trong [-1000000000, 1000000000]. Khi n = 0, dòng 2 rỗng.\nĐầu ra: số giá trị khác nhau trong dãy. Dùng HashSet<int>.",
                            "5\n3 3 -1 3 -1",
                            "2",
                            "0\n",
                            "0",
                            "4\n-1000000000 0 1000000000 0",
                            "3"
                        )
                    )
                )
            );
            course.Chapters.Add(
                Chapter(
                    "Truy cập theo thứ tự",
                    3,
                    Lesson(
                        "Stack và kiểm tra ngoặc",
                        1,
                        "Mục tiêu\n• Hiểu nguyên tắc vào sau, ra trước của Stack.\n• Nhận biết lỗi thiếu ngoặc mở hoặc còn ngoặc chưa đóng.\n\nStack<T> hoạt động theo nguyên tắc LIFO: phần tử đưa vào gần nhất được lấy ra trước. Push thêm, Pop lấy khỏi đỉnh, Peek chỉ đọc đỉnh.\n\nĐể kiểm tra một chuỗi chỉ có ngoặc tròn, gặp '(' thì Push. Gặp ')' thì cần một ngoặc mở đang chờ; nếu stack rỗng, chuỗi sai ngay. Nếu có thì Pop để ghép cặp.\n\nSau khi duyệt, stack phải rỗng. Chỉ đếm tổng số ngoặc mở và đóng là chưa đủ: chuỗi ')(' có số lượng bằng nhau nhưng thứ tự sai.\n\nBài chỉ có một loại ngoặc nên có thể thay stack bằng một biến đếm. Ta dùng Stack để chuẩn bị cho bài mở rộng nhiều loại ngoặc.\n\nTự kiểm tra\nChuỗi rỗng được xem là hợp lệ; '(())' hợp lệ; '(()' còn ngoặc mở chưa đóng.\n\nLuyện tập\nDuyệt O(n), kiểm tra Count trước mỗi Pop để tránh lỗi lấy phần tử từ stack rỗng.",
                        Program(
                            "string text = Console.ReadLine();\nvar stack = new Stack<char>();\nbool valid = true;\nforeach (char c in text)\n{\n    if (c == '(') stack.Push(c);\n    else if (stack.Count == 0) { valid = false; break; }\n    else stack.Pop();\n}\nConsole.WriteLine(valid && stack.Count == 0 ? \"HOP LE\" : \"KHONG HOP LE\");"
                        ),
                        Exercise(
                            "Ngoặc tròn cân bằng",
                            "Đầu vào: một dòng chỉ chứa '(' và ')', dài từ 0 đến 200000 ký tự. Chuỗi hợp lệ khi mỗi ngoặc đóng ghép với một ngoặc mở trước nó và cuối cùng không còn ngoặc mở chưa ghép; chuỗi rỗng hợp lệ.\nĐầu ra: HOP LE hoặc KHONG HOP LE. Thực hành Stack<char> và kiểm tra Count trước Pop.",
                            "(()())",
                            "HOP LE",
                            ")(",
                            "KHONG HOP LE",
                            "",
                            "HOP LE"
                        )
                    ),
                    Lesson(
                        "Queue và lượt phục vụ",
                        2,
                        "Mục tiêu\n• Hiểu nguyên tắc vào trước, ra trước của Queue.\n• Mô phỏng thứ tự phục vụ và trường hợp hàng đợi rỗng.\n\nQueue<T> làm việc theo FIFO: phần tử được đưa vào sớm nhất được lấy ra trước. Enqueue thêm cuối, Dequeue lấy đầu, Peek đọc đầu mà chưa lấy ra.\n\nVí dụ mô phỏng lượt phục vụ: THEM x đưa mã x cuối hàng; GOI lấy và in mã ở đầu. Nếu hàng rỗng, in RONG mà không gọi Dequeue.\n\nKhác với List.RemoveAt(0), Queue được thiết kế cho thao tác lấy đầu lặp lại. Trong ứng dụng web, ý tưởng hàng đợi cũng dùng để tổ chức các tác vụ nền, nhưng ví dụ này chỉ mô phỏng trong một chương trình Console.\n\nTự kiểm tra\nThêm 8 rồi 3 thì hai lần gọi lần lượt lấy 8 và 3; Queue không tự sắp xếp theo giá trị.\n\nLuyện tập\nChỉ in kết quả khi gặp lệnh GOI. Một lệnh THEM không tạo dòng đầu ra.",
                        Program(
                            "int n = int.Parse(Console.ReadLine());\nvar queue = new Queue<int>();\nfor (int i = 0; i < n; i++)\n{\n    string line = Console.ReadLine();\n    if (line == \"GOI\")\n        Console.WriteLine(queue.Count == 0 ? \"RONG\" : queue.Dequeue().ToString());\n    else queue.Enqueue(int.Parse(line.Split(' ')[1]));\n}"
                        ),
                        Exercise(
                            "Mô phỏng hàng chờ",
                            "Hàng chờ ban đầu rỗng.\nĐầu vào: dòng 1 là n (1 ≤ n ≤ 20000); n dòng tiếp theo là THEM x hoặc GOI, trong đó -1000000000 ≤ x ≤ 1000000000. THEM thêm x vào cuối hàng, GOI lấy phần tử đầu. Có ít nhất một lệnh GOI.\nĐầu ra: với mỗi GOI, in mã vừa lấy hoặc RONG nếu hàng trống, mỗi kết quả trên một dòng.",
                            "5\nTHEM 8\nTHEM 3\nGOI\nGOI\nGOI",
                            "8\n3\nRONG",
                            "1\nGOI",
                            "RONG",
                            "4\nTHEM -4\nGOI\nTHEM 0\nGOI",
                            "-4\n0"
                        )
                    )
                )
            );
            return course;
        }

        static CourseDefinition Competitive()
        {
            var course = new CourseDefinition
            {
                Slug = "thuat-toan-thi-dau",
                Title = "Thuật toán và lập trình thi đấu",
                SortOrder = 4,
                Description =
                    "Tập chọn lời giải theo giới hạn dữ liệu: tổng tiền tố, tìm kiếm nhị phân, tham lam, quy hoạch động, BFS và thuật toán Euclid.",
                Level = "Trung cấp nâng cao",
                Prerequisites =
                    "Biết mảng, hàm, List và Queue; nên học Cấu trúc dữ liệu và tư duy giải bài trước.",
                ReferenceTitle =
                    "Guide to Competitive Programming: Learning and Improving Algorithms Through Contests (1st Edition)",
                ReferenceUrl = "https://link.springer.com/book/10.1007/978-3-319-72547-5",
            };
            course.Chapters.Add(
                Chapter(
                    "Hiệu quả và tìm kiếm",
                    1,
                    Lesson(
                        "Độ phức tạp và tổng tiền tố",
                        1,
                        "Mục tiêu\n• Dùng giới hạn dữ liệu để lựa chọn thuật toán.\n• Tính tổng đoạn bằng tổng tiền tố.\n\nNếu có q truy vấn và mỗi lần cộng lại n phần tử, số bước có thể tăng theo O(nq). Khi n và q đều lớn, cách này không phù hợp.\n\nTạo prefix[0] = 0 và prefix[i] = prefix[i - 1] + a[i]. Khi đó tổng từ vị trí l đến r, tính cả hai đầu, bằng prefix[r] - prefix[l - 1].\n\nChuẩn bị bảng mất O(n), mỗi truy vấn O(1), tổng O(n + q). Bộ nhớ O(n). Đây là trao đổi giữa việc lưu kết quả trung gian và tính lại nhiều lần.\n\nMảng trong C# có chỉ số bắt đầu từ 0; ví dụ cố ý dùng bảng prefix dài n + 1 để ánh xạ vị trí đề bài bắt đầu từ 1. Dùng long cho tổng dù mỗi phần tử vừa int.\n\nTự kiểm tra\nThử một đoạn chỉ có một phần tử, cả dãy và dãy có số âm. Công thức vẫn đúng.\n\nLuyện tập\nPhân biệt n là độ dài dãy, q là số truy vấn; mỗi truy vấn tạo đúng một dòng đầu ra.",
                        Program(
                            "string[] first = Console.ReadLine().Split(' ');\nint n = int.Parse(first[0]), q = int.Parse(first[1]);\nstring[] p = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);\nlong[] prefix = new long[n + 1];\nfor (int i = 1; i <= n; i++) prefix[i] = prefix[i - 1] + long.Parse(p[i - 1]);\nfor (int i = 0; i < q; i++)\n{\n    string[] range = Console.ReadLine().Split(' ');\n    int l = int.Parse(range[0]), r = int.Parse(range[1]);\n    Console.WriteLine(prefix[r] - prefix[l - 1]);\n}"
                        ),
                        Exercise(
                            "Nhiều truy vấn tổng đoạn",
                            "Đầu vào: dòng 1 có n q (1 ≤ n, q ≤ 100000), cách nhau một khoảng trắng; dòng 2 có n số nguyên a[i] trong [-1000000000, 1000000000] ngăn bởi khoảng trắng. q dòng tiếp theo có l r với 1 ≤ l ≤ r ≤ n, cách nhau một khoảng trắng. Vị trí bắt đầu từ 1.\nĐầu ra: tổng a[l] + ... + a[r] của mỗi truy vấn trên một dòng. Dùng tổng tiền tố kiểu long để đạt O(n + q).",
                            "5 3\n2 -1 4 3 6\n1 3\n2 5\n4 4",
                            "5\n12\n3",
                            "1 2\n-7\n1 1\n1 1",
                            "-7\n-7",
                            "3 2\n1000000000 1000000000 1000000000\n1 3\n2 3",
                            "3000000000\n2000000000"
                        )
                    ),
                    Lesson(
                        "Tìm kiếm nhị phân",
                        2,
                        "Mục tiêu\n• Tìm kiếm trong dãy đã sắp xếp với O(log n) bước.\n• Xử lý phần tử trùng và trường hợp không tìm thấy.\n\nTìm kiếm nhị phân dựa vào thứ tự: sau khi xem phần tử giữa, ta loại được một nửa vùng tìm kiếm. Không dùng trực tiếp thuật toán này trên dãy chưa sắp xếp.\n\nVí dụ tìm vị trí đầu tiên có giá trị không nhỏ hơn x. Ta giữ khoảng nửa mở [left, right), khởi tạo left = 0, right = n. Nếu a[mid] < x, đáp án phải nằm sau mid; ngược lại giữ mid và phần bên trái.\n\nKhi left == right, kiểm tra left < n và a[left] == x. Nếu đúng, left là lần xuất hiện đầu tiên; nếu không, x không có trong dãy.\n\nTính mid bằng left + (right - left) / 2 giúp tránh cộng hai chỉ số lớn. Khi trả vị trí theo đề, cộng 1 vì đề bắt đầu từ 1.\n\nTự kiểm tra\nThử x nhỏ hơn mọi phần tử, lớn hơn mọi phần tử và một dãy toàn giá trị bằng x.\n\nLuyện tập\nĐảm bảo mỗi vòng lặp thu nhỏ vùng tìm kiếm để thuật toán kết thúc.",
                        Program(
                            "string[] first = Console.ReadLine().Split(' ');\nint n = int.Parse(first[0]), x = int.Parse(first[1]);\nstring[] p = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);\nint[] a = new int[n];\nfor (int i = 0; i < n; i++) a[i] = int.Parse(p[i]);\nint left = 0, right = n;\nwhile (left < right)\n{\n    int mid = left + (right - left) / 2;\n    if (a[mid] < x) left = mid + 1;\n    else right = mid;\n}\nConsole.WriteLine(left < n && a[left] == x ? left + 1 : -1);"
                        ),
                        Exercise(
                            "Vị trí đầu tiên của x",
                            "Đầu vào: dòng 1 có n x, cách nhau một khoảng trắng, với 1 ≤ n ≤ 100000 và -1000000000 ≤ x ≤ 1000000000. Dòng 2 có n số nguyên trong cùng phạm vi, đã sắp xếp không giảm, ngăn bởi khoảng trắng.\nĐầu ra: vị trí đầu tiên có giá trị x (bắt đầu từ 1); nếu không có, in -1. Dùng tìm kiếm nhị phân O(log n) sau khi đọc dữ liệu.",
                            "6 4\n1 2 4 4 4 8",
                            "3",
                            "3 7\n1 3 5",
                            "-1",
                            "4 -2\n-2 -2 -2 0",
                            "1"
                        )
                    )
                )
            );
            course.Chapters.Add(
                Chapter(
                    "Thiết kế lời giải",
                    2,
                    Lesson(
                        "Tham lam với lịch hoạt động",
                        1,
                        "Mục tiêu\n• Chọn một tiêu chí tham lam và giải thích vì sao nó đúng.\n• Sắp xếp các khoảng theo thời điểm kết thúc.\n\nMột lựa chọn có vẻ tốt ở hiện tại chưa chắc tạo đáp án tốt nhất. Với bài chọn nhiều hoạt động không chồng thời gian, tiêu chí đúng là chọn hoạt động kết thúc sớm nhất trong số hoạt động còn phù hợp.\n\nSau khi sắp xếp theo thời điểm kết thúc, duyệt từ trái sang phải. Chọn hoạt động nếu thời điểm bắt đầu của nó không nhỏ hơn thời điểm kết thúc đã chọn gần nhất.\n\nLập luận đổi chỗ: thay hoạt động đầu của một lịch tối ưu bằng hoạt động kết thúc sớm nhất không làm giảm số hoạt động có thể chọn tiếp. Áp dụng lại cho phần lịch còn lại.\n\nChi phí chính là sắp xếp O(n log n); lượt duyệt là O(n). Bài cho phép hai hoạt động nối nhau khi một hoạt động kết thúc đúng lúc hoạt động kia bắt đầu.\n\nTự kiểm tra\nChọn hoạt động bắt đầu sớm nhất có thể giữ một hoạt động rất dài và bỏ nhiều hoạt động ngắn.\n\nLuyện tập\nĐầu ra chỉ là số hoạt động tối đa, không cần in lịch cụ thể.",
                        Program(
                            "int n = int.Parse(Console.ReadLine());\nvar a = new HoatDong[n];\nfor (int i = 0; i < n; i++)\n{\n    string[] p = Console.ReadLine().Split(' ');\n    a[i] = new HoatDong { BatDau = int.Parse(p[0]), KetThuc = int.Parse(p[1]) };\n}\nArray.Sort(a, (u, v) =>\n{\n    int order = u.KetThuc.CompareTo(v.KetThuc);\n    return order != 0 ? order : u.BatDau.CompareTo(v.BatDau);\n});\nint lastEnd = -1, count = 0;\nforeach (var item in a)\n{\n    if (item.BatDau >= lastEnd) { count++; lastEnd = item.KetThuc; }\n}\nConsole.WriteLine(count);",
                            "class HoatDong { public int BatDau; public int KetThuc; }"
                        ),
                        Exercise(
                            "Chọn nhiều hoạt động nhất",
                            "Đầu vào: dòng 1 là n (1 ≤ n ≤ 100000); n dòng tiếp theo có s e, cách nhau một khoảng trắng, với 0 ≤ s < e ≤ 1000000000. Mỗi cặp mô tả thời điểm bắt đầu và kết thúc của một hoạt động. Hai hoạt động nối nhau nếu hoạt động sau bắt đầu đúng lúc hoạt động trước kết thúc được xem là không chồng nhau.\nĐầu ra: số hoạt động tối đa có thể chọn. Sắp xếp theo thời điểm kết thúc rồi dùng tham lam.",
                            "4\n1 3\n2 4\n3 5\n5 6",
                            "3",
                            "3\n0 10\n1 9\n2 8",
                            "1",
                            "4\n0 2\n0 2\n2 4\n4 5",
                            "3"
                        )
                    ),
                    Lesson(
                        "Quy hoạch động cơ bản",
                        2,
                        "Mục tiêu\n• Định nghĩa trạng thái, trường hợp cơ sở và công thức chuyển.\n• Tính bài toán nhỏ trước để dùng lại kết quả.\n\nVới các mệnh giá 1, 3 và 4, chọn đồng lớn nhất trước chưa chắc tối ưu: số tiền 6 có thể đổi bằng hai đồng 3, thay vì 4 + 1 + 1. Ta cần một cách xét nhiều lựa chọn.\n\nĐặt dp[s] là số đồng ít nhất để tạo tổng s. Trường hợp cơ sở dp[0] = 0. Với mỗi đồng c không vượt s, thử dp[s - c] + 1 và lấy nhỏ nhất.\n\nDuyệt s tăng dần đảm bảo trạng thái nhỏ hơn đã tính. Đồng 1 luôn có sẵn nên mọi tổng không âm trong bài đều đổi được; có thể khởi tạo dp[s] = s trước khi thử các đồng khác.\n\nVới ba mệnh giá cố định, thời gian O(n), bộ nhớ O(n). Công thức giải đúng vì đồng cuối cùng của một phương án phải là một trong ba lựa chọn đã xét.\n\nTự kiểm tra\nThử 0, 1, 6 và 7. Với 0, không cần đồng nào.\n\nLuyện tập\nKhông dùng một quy tắc tham lam khi chưa chứng minh được tính tối ưu.",
                        Program(
                            "int n = int.Parse(Console.ReadLine());\nint[] coins = { 1, 3, 4 };\nint[] dp = new int[n + 1];\nfor (int s = 1; s <= n; s++)\n{\n    dp[s] = s;\n    foreach (int c in coins)\n        if (c <= s) dp[s] = Math.Min(dp[s], dp[s - c] + 1);\n}\nConsole.WriteLine(dp[n]);"
                        ),
                        Exercise(
                            "Đổi tiền ít đồng nhất",
                            "Có vô hạn đồng xu với mệnh giá 1, 3 và 4.\nĐầu vào: một số nguyên n (0 ≤ n ≤ 1000000).\nĐầu ra: số đồng xu ít nhất để có tổng đúng n. Với n = 0, in 0. Dùng quy hoạch động; ví dụ 6 = 3 + 3 cần 2 đồng.",
                            "6",
                            "2",
                            "0",
                            "0",
                            "7",
                            "2"
                        )
                    )
                )
            );
            course.Chapters.Add(
                Chapter(
                    "Đồ thị và số học",
                    3,
                    Lesson(
                        "BFS trên đồ thị không trọng số",
                        1,
                        "Mục tiêu\n• Biểu diễn đồ thị bằng danh sách kề.\n• Dùng BFS để tìm số cạnh ít nhất.\n\nĐồ thị gồm đỉnh và cạnh nối giữa các đỉnh. Với đồ thị vô hướng, mỗi cạnh u–v được lưu ở cả danh sách kề của u và của v.\n\nBFS duyệt theo từng lớp khoảng cách bằng Queue. Đặt dist[s] = 0, đưa s vào queue. Khi gặp một đỉnh chưa thăm từ u, gán dist[v] = dist[u] + 1 và đưa vào queue ngay.\n\nĐánh dấu khi đưa vào queue giúp mỗi đỉnh chỉ được thêm một lần. Giá trị -1 biểu thị chưa tới được. Trong đồ thị không trọng số, lần đầu BFS đến v đã dùng số cạnh ít nhất.\n\nThời gian O(n + m), bộ nhớ O(n + m). Thuật toán này không thay thế thuật toán đường đi ngắn nhất khi các cạnh có trọng số khác nhau.\n\nTự kiểm tra\nNếu s = t, khoảng cách là 0 ngay cả khi không có cạnh. Nếu t thuộc thành phần liên thông khác, kết quả là -1.\n\nLuyện tập\nDữ liệu đỉnh bắt đầu từ 1, vì vậy ví dụ tạo mảng có n + 1 phần tử.",
                        Program(
                            "string[] first = Console.ReadLine().Split(' ');\nint n = int.Parse(first[0]), m = int.Parse(first[1]);\nint s = int.Parse(first[2]), t = int.Parse(first[3]);\nvar graph = new List<int>[n + 1];\nint[] dist = new int[n + 1];\nfor (int i = 1; i <= n; i++) { graph[i] = new List<int>(); dist[i] = -1; }\nfor (int i = 0; i < m; i++)\n{\n    string[] p = Console.ReadLine().Split(' ');\n    int u = int.Parse(p[0]), v = int.Parse(p[1]);\n    graph[u].Add(v);\n    graph[v].Add(u);\n}\nvar queue = new Queue<int>();\ndist[s] = 0;\nqueue.Enqueue(s);\nwhile (queue.Count > 0)\n{\n    int u = queue.Dequeue();\n    foreach (int v in graph[u])\n    {\n        if (dist[v] != -1) continue;\n        dist[v] = dist[u] + 1;\n        queue.Enqueue(v);\n    }\n}\nConsole.WriteLine(dist[t]);"
                        ),
                        Exercise(
                            "Ít cạnh nhất để tới đích",
                            "Đồ thị vô hướng không trọng số, đỉnh đánh số từ 1 đến n.\nĐầu vào: dòng 1 có n m s t, các số cách nhau một khoảng trắng (1 ≤ n ≤ 50000, 0 ≤ m ≤ 100000, 1 ≤ s,t ≤ n). m dòng tiếp theo có u v (1 ≤ u,v ≤ n), cách nhau một khoảng trắng. Cho phép cạnh trùng và cạnh nối một đỉnh với chính nó.\nĐầu ra: số cạnh ít nhất để đi từ s đến t; nếu không có đường, in -1. Nếu s = t, in 0. Dùng BFS.",
                            "5 5 1 5\n1 2\n2 3\n3 5\n1 4\n4 5",
                            "2",
                            "3 1 1 3\n1 2",
                            "-1",
                            "1 0 1 1",
                            "0"
                        )
                    ),
                    Lesson(
                        "Ước chung lớn nhất bằng Euclid",
                        2,
                        "Mục tiêu\n• Rút bài toán số học về bài toán nhỏ hơn.\n• Xử lý số 0 và chọn kiểu số phù hợp.\n\nƯớc chung lớn nhất của a và b là số nguyên dương lớn nhất chia hết cả hai khi ít nhất một số khác 0. Bài này quy ước UCLN(0, 0) = 0 để có đầu ra xác định.\n\nThuật toán Euclid dùng tính chất UCLN(a, b) = UCLN(b, a % b). Lặp đến khi b = 0 thì trả a. Với hai số không âm, phần dư không âm và nhỏ hơn b, nên bài toán giảm dần.\n\nKhông cần liệt kê mọi ước hay thử tới a: số bước tăng theo O(log max(a,b)) khi có số khác 0, bộ nhớ O(1). Ví dụ 48 và 18 lần lượt giảm thành (18,12), (12,6), (6,0).\n\nDùng long vì giới hạn đề vượt int. Trong học phần này, các số không âm nên không cần xử lý Math.Abs(long.MinValue).\n\nTự kiểm tra\nUCLN(0,7) là 7; UCLN(9,9) là 9; hai số liên tiếp có UCLN bằng 1.\n\nLuyện tập\nĐọc hai số trên cùng một dòng và in duy nhất kết quả.",
                        Program(
                            "string[] p = Console.ReadLine().Split(' ');\nlong a = long.Parse(p[0]), b = long.Parse(p[1]);\nwhile (b != 0)\n{\n    long remainder = a % b;\n    a = b;\n    b = remainder;\n}\nConsole.WriteLine(a);"
                        ),
                        Exercise(
                            "Ước chung lớn nhất",
                            "Đầu vào: một dòng có hai số nguyên a b, cách nhau một khoảng trắng, với 0 ≤ a,b ≤ 1000000000000.\nĐầu ra: UCLN(a,b). Quy ước UCLN(0,0) = 0; UCLN(0,b) = b. Dùng long và thuật toán Euclid.",
                            "48 18",
                            "6",
                            "0 7",
                            "7",
                            "1000000000000 999999999999",
                            "1"
                        )
                    )
                )
            );
            return course;
        }

        static ChapterDefinition Chapter(string title, int order, params LessonDefinition[] lessons)
        {
            return new ChapterDefinition
            {
                Title = title,
                SortOrder = order,
                Lessons = new List<LessonDefinition>(lessons),
            };
        }

        static LessonDefinition Lesson(
            string title,
            int order,
            string content,
            string code,
            ExerciseDefinition exercise
        )
        {
            return new LessonDefinition
            {
                Title = title,
                SortOrder = order,
                Content = content,
                SampleCode = code,
                Exercises = new List<ExerciseDefinition> { exercise },
            };
        }

        static ExerciseDefinition Exercise(
            string title,
            string statement,
            string input,
            string output,
            string hiddenInput1,
            string hiddenOutput1,
            string hiddenInput2,
            string hiddenOutput2
        )
        {
            return new ExerciseDefinition
            {
                Title = title,
                Statement = statement,
                StarterCode =
                    "using System;\nusing System.Collections.Generic;\nclass Program\n{\n    static void Main()\n    {\n        // Đọc dữ liệu đúng định dạng của đề bài.\n        // Viết lời giải và chỉ in kết quả được yêu cầu.\n    }\n}",
                Tests = new List<TestDefinition>
                {
                    new TestDefinition
                    {
                        Input = input,
                        Output = output,
                        IsSample = true,
                        SortOrder = 1,
                    },
                    new TestDefinition
                    {
                        Input = hiddenInput1,
                        Output = hiddenOutput1,
                        IsSample = false,
                        SortOrder = 2,
                    },
                    new TestDefinition
                    {
                        Input = hiddenInput2,
                        Output = hiddenOutput2,
                        IsSample = false,
                        SortOrder = 3,
                    },
                },
            };
        }

        static string Program(string body, string classes = null, string methods = null)
        {
            return "using System;\nusing System.Collections.Generic;\nclass Program\n{\n    static void Main()\n    {\n        "
                + body.Replace("\n", "\n        ")
                + "\n    }\n"
                + (methods == null ? "" : "    " + methods.Replace("\n", "\n    ") + "\n")
                + "}\n"
                + (classes ?? "");
        }
    }
}
