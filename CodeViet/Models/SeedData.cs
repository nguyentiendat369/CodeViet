using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using CodeViet.Services;

namespace CodeViet.Models
{
    public static class SeedData
    {
        public static void SeedBaseline(CodeVietDb db)
        {
            var basic = CurriculumBootstrap.NewCourse(CurriculumData.BasicCourse());
            db.Courses.Add(basic);
            db.SaveChanges();
            db.Users.Add(
                new User
                {
                    FullName = "Quản trị CodeViet",
                    Email = "admin@codeviet.local",
                    PasswordHash = PasswordService.Hash("Admin@123456"),
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow,
                }
            );
            db.Users.Add(
                new User
                {
                    FullName = "Học viên CodeViet",
                    Email = "hocvien@codeviet.local",
                    PasswordHash = PasswordService.Hash("HocVien@123456"),
                    Role = "Student",
                    CreatedAt = DateTime.UtcNow,
                }
            );
            string[] chapters =
            {
                "Làm quen với C#",
                "Biến và toán tử",
                "Điều kiện và vòng lặp",
                "Mảng và chuỗi",
                "Hàm và ôn tập",
            };
            // Keep references to saved entities so foreign keys use real generated IDs
            // instead of assuming IDENTITY values start at 1.
            var chapterEntities = new List<Chapter>();
            for (int i = 0; i < chapters.Length; i++)
            {
                var chapter = new Chapter
                {
                    CourseId = basic.CourseId,
                    Title = chapters[i],
                    SortOrder = i + 1,
                    IsPublished = true,
                };
                chapterEntities.Add(chapter);
                db.Chapters.Add(chapter);
            }
            db.SaveChanges();
            string[] titles =
            {
                "Giới thiệu C#",
                "Cú pháp và nhập xuất",
                "Biến và kiểu dữ liệu",
                "Toán tử",
                "Câu lệnh điều kiện",
                "Vòng lặp",
                "Mảng",
                "Chuỗi",
                "Hàm",
                "Ôn tập C# cơ bản",
            };
            string[] content =
            {
                "C# là ngôn ngữ lập trình do Microsoft phát triển. Bạn có thể dùng C# để tạo ứng dụng web, phần mềm máy tính và nhiều loại ứng dụng khác.\n\nTrong khóa học này, bạn sẽ bắt đầu từ cách in thông tin ra màn hình, sau đó học biến, điều kiện, vòng lặp, mảng và hàm.\n\nMục tiêu bài học\n• Nhận biết cấu trúc một chương trình đơn giản.\n• Hiểu vai trò của phương thức Main.\n• Đọc ví dụ Hello World.",
                "Một chương trình C# gồm các câu lệnh, thường kết thúc bằng dấu chấm phẩy. Main là nơi chương trình bắt đầu chạy.\n\nConsole.WriteLine in nội dung và xuống dòng. Console.ReadLine đọc một dòng người dùng nhập. Khi cần số nguyên, dùng int.Parse để chuyển chuỗi sang int.\n\nHãy kiểm tra dữ liệu đầu vào khi xây dựng ứng dụng thực tế.",
                "Biến dùng để lưu dữ liệu. Khi khai báo biến, bạn chỉ rõ kiểu dữ liệu, tên và giá trị ban đầu.\n\nint lưu số nguyên; double lưu số thực; string lưu văn bản; bool lưu true hoặc false.\n\nTên biến nên diễn tả ý nghĩa của dữ liệu. C# phân biệt chữ hoa và chữ thường: tuoi và Tuoi là hai tên khác nhau.",
                "Toán tử số học gồm +, -, *, / và %. Với hai số nguyên, phép chia / cho kết quả số nguyên; % lấy phần dư.\n\nCác toán tử so sánh như ==, !=, > và < trả về bool. Kết hợp điều kiện bằng &&, || và !.\n\nVí dụ: n % 2 == 0 kiểm tra một số có chia hết cho 2 hay không.",
                "Câu lệnh if chỉ thực hiện một khối lệnh khi điều kiện đúng. else xử lý trường hợp còn lại. Bạn có thể dùng else if để kiểm tra nhiều điều kiện theo thứ tự.\n\nĐặt các câu lệnh trong cặp dấu ngoặc nhọn để thể hiện rõ phạm vi. Khi có nhiều giá trị cụ thể cần xét, bạn có thể dùng switch.",
                "Vòng lặp giúp thực hiện lặp lại một nhóm câu lệnh. for phù hợp khi biết số lần lặp. while lặp khi điều kiện còn đúng.\n\nCần cập nhật biến điều khiển để vòng lặp kết thúc. break thoát khỏi vòng lặp; continue bỏ qua phần còn lại của lượt hiện tại.",
                "Mảng lưu nhiều phần tử cùng kiểu. Chỉ số đầu tiên là 0, chỉ số cuối là Length - 1.\n\nDùng for khi cần chỉ số; foreach khi chỉ cần đọc từng phần tử. Không truy cập phần tử ngoài phạm vi mảng.",
                "string lưu một chuỗi ký tự. Length cho biết độ dài; ToUpper và ToLower đổi chữ hoa và chữ thường.\n\nBạn có thể ghép chuỗi bằng +. Để tách các phần được ngăn bằng khoảng trắng, dùng Split. Khi xử lý đầu vào, chú ý chuỗi rỗng và khoảng trắng.",
                "Hàm đóng gói một nhiệm vụ để sử dụng nhiều lần. Hàm có thể nhận tham số và trả về giá trị bằng return.\n\nKhai báo rõ kiểu của tham số và kiểu trả về. void dùng khi hàm không trả về giá trị. Tên hàm nên mô tả hành động nó thực hiện.",
                "Bạn đã có các kiến thức để giải những bài toán cơ bản: đọc đầu vào, chọn kiểu dữ liệu, kiểm tra điều kiện, lặp và tổ chức mã bằng hàm.\n\nTrước khi viết code, hãy xác định đầu vào và đầu ra. Chạy thử với trường hợp thông thường, số 0 và giá trị biên.\n\nTiếp tục luyện tập để biết cách kết hợp các kiến thức đã học.",
            };
            string[] code =
            {
                "Console.WriteLine(\"Hello World!\");",
                "string ten = Console.ReadLine();\nConsole.WriteLine(\"Xin chào \" + ten);",
                "int tuoi = 20;\nstring ten = \"An\";\nConsole.WriteLine(ten + \" - \" + tuoi);",
                "int a = 7, b = 2;\nConsole.WriteLine(a / b);\nConsole.WriteLine(a % b);",
                "int n = 8;\nif (n % 2 == 0) Console.WriteLine(\"CHAN\");\nelse Console.WriteLine(\"LE\");",
                "for (int i = 1; i <= 5; i++)\n{\n    Console.WriteLine(i);\n}",
                "int[] mang = { 2, 4, 6 };\nforeach (int n in mang) Console.WriteLine(n);",
                "string ten = \"CodeViet\";\nConsole.WriteLine(ten.Length);\nConsole.WriteLine(ten.ToUpper());",
                "Console.WriteLine(Cong(2, 3));",
                "int tong = 0;\nfor (int i = 1; i <= 10; i++) tong += i;\nConsole.WriteLine(tong);",
            };
            var lessonEntities = new List<Lesson>();
            for (int i = 0; i < titles.Length; i++)
            {
                string sample =
                    "using System;\nclass Program\n{\n    static void Main()\n    {\n        "
                    + code[i].Replace("\n", "\n        ")
                    + "\n    }\n"
                    + (i == 8 ? "    static int Cong(int a, int b) { return a + b; }\n" : "")
                    + "}";
                // Two lessons per chapter.
                var lesson = new Lesson
                {
                    ChapterId = chapterEntities[i / 2].ChapterId,
                    Title = titles[i],
                    ContentHtml = content[i],
                    SampleCode = sample,
                    SortOrder = i % 2 + 1,
                    IsPublished = true,
                };
                lessonEntities.Add(lesson);
                db.Lessons.Add(lesson);
            }
            db.SaveChanges();
            string[] exerciseTitles =
            {
                "In lời chào",
                "Tính tổng hai số",
                "Tính hiệu hai số",
                "Diện tích hình chữ nhật",
                "Chia lấy dư",
                "Kiểm tra số chẵn",
                "Số lớn hơn",
                "Xếp loại điểm",
                "In dãy số",
                "Tổng từ 1 đến n",
                "Đếm số chẵn",
                "Tìm số lớn nhất",
                "Tổng phần tử mảng",
                "Độ dài chuỗi",
                "Viết hàm tính tổng",
            };
            // Index (0-based) into lessonEntities for each exercise.
            int[] lessonIndexes = { 0, 1, 2, 2, 3, 4, 4, 4, 5, 5, 5, 6, 6, 7, 8 };
            string[] statements =
            {
                "Không có dữ liệu đầu vào. In chính xác dòng: Hello CodeViet!",
                "Nhập hai số nguyên a và b trên hai dòng. In ra tổng a + b.",
                "Nhập hai số nguyên a và b trên hai dòng. In ra hiệu a - b.",
                "Nhập chiều dài và chiều rộng là hai số nguyên dương trên hai dòng. In diện tích hình chữ nhật.",
                "Nhập a và b trên hai dòng, với b khác 0. In phần dư của a chia b.",
                "Nhập một số nguyên n. In CHAN nếu n chẵn, ngược lại in LE.",
                "Nhập hai số nguyên a và b trên hai dòng. In số lớn hơn.",
                "Nhập điểm nguyên từ 0 đến 10. In DAT nếu điểm từ 5 trở lên, ngược lại in CHUA DAT.",
                "Nhập số nguyên n từ 1 đến 100. In các số từ 1 đến n, mỗi số trên một dòng.",
                "Nhập số nguyên n từ 1 đến 10000. In tổng các số từ 1 đến n.",
                "Nhập số nguyên n từ 1 đến 10000. In số lượng số chẵn trong đoạn từ 1 đến n.",
                "Nhập ba số nguyên trên ba dòng. In số lớn nhất.",
                "Nhập một dòng chứa các số nguyên ngăn bởi khoảng trắng. In tổng các số.",
                "Nhập một dòng văn bản. In số ký tự trong chuỗi, tính cả khoảng trắng.",
                "Nhập hai số nguyên trên hai dòng. Viết hàm Cong nhận hai số và trả về tổng. In kết quả gọi hàm.",
            };
            string[] inputs =
            {
                "",
                "2\n3",
                "7\n2",
                "5\n3",
                "7\n3",
                "8",
                "9\n4",
                "7",
                "3",
                "5",
                "7",
                "3\n9\n5",
                "2 4 6",
                "CodeViet",
                "4\n6",
            };
            string[] outputs =
            {
                "Hello CodeViet!",
                "5",
                "5",
                "15",
                "1",
                "CHAN",
                "9",
                "DAT",
                "1\n2\n3",
                "15",
                "3",
                "9",
                "12",
                "8",
                "10",
            };
            var exerciseEntities = new List<Exercise>();
            for (int i = 0; i < exerciseTitles.Length; i++)
            {
                var exercise = new Exercise
                {
                    Title = exerciseTitles[i],
                    LessonId = lessonEntities[lessonIndexes[i]].LessonId,
                    Statement = statements[i],
                    TimeLimitMs = 2000,
                    MemoryLimitMb = 128,
                    IsPublished = true,
                    StarterCode =
                        "using System;\nclass Program\n{\n    static void Main()\n    {\n        // Viết chương trình của bạn tại đây\n    }\n}",
                };
                exerciseEntities.Add(exercise);
                db.Exercises.Add(exercise);
            }
            db.SaveChanges();
            for (int i = 0; i < inputs.Length; i++)
                db.TestCases.Add(
                    new TestCase
                    {
                        ExerciseId = exerciseEntities[i].ExerciseId,
                        InputData = inputs[i],
                        ExpectedOutput = outputs[i],
                        IsSample = true,
                        SortOrder = 1,
                    }
                );
            // Extra hidden tests for "Tính tổng hai số".
            int sumExerciseId = exerciseEntities[1].ExerciseId;
            db.TestCases.Add(
                new TestCase
                {
                    ExerciseId = sumExerciseId,
                    InputData = "-2\n7",
                    ExpectedOutput = "5",
                    IsSample = false,
                    SortOrder = 2,
                }
            );
            db.TestCases.Add(
                new TestCase
                {
                    ExerciseId = sumExerciseId,
                    InputData = "0\n0",
                    ExpectedOutput = "0",
                    IsSample = false,
                    SortOrder = 3,
                }
            );
            db.SaveChanges();
        }
    }
}
