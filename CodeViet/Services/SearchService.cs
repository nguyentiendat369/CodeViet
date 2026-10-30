using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using CodeViet.Models;

namespace CodeViet.Services
{
    // Finds published courses, lessons and exercises. Their titles and texts come to about
    // 50,000 characters, so matching runs in memory, where "vong lap" also finds "vòng lặp".
    public sealed class SearchService
    {
        private const int MaxQueryLength = 100;
        private static readonly char[] FoldTable = BuildFoldTable();
        private static readonly char[] TermEdges = ",.;:!?\"'()“”‘’".ToCharArray();
        private readonly CodeVietDb db;

        public SearchService(CodeVietDb db)
        {
            this.db = db;
        }

        public SearchPage Find(string query)
        {
            var text = Clean(query);
            if (text.Length > MaxQueryLength)
                text = text.Substring(0, MaxQueryLength).TrimEnd();
            var page = new SearchPage { Query = text };
            // Every term must appear in the title or the text; edge punctuation such as "lặp," is ignored.
            var terms = Fold(text)
                .Split(' ')
                .Select(x => x.Trim(TermEdges))
                .Where(x => x.Length > 0)
                .Distinct()
                .ToList();
            if (text.Length < 2 || terms.Count == 0)
                return page;
            page.Searched = true;
            page.Courses = Rank(
                db.Courses.Where(x => x.IsPublished)
                    .OrderBy(x => x.SortOrder)
                    .ThenBy(x => x.CourseId)
                    .Select(x => new { x.CourseId, x.Title, x.Description, x.Language, x.Level })
                    .ToList()
                    .Select(x => Hit(x.CourseId, x.Language, x.Level, x.Title, x.Description, terms))
            );
            page.Lessons = Rank(
                db.Lessons.Where(x =>
                        x.IsPublished && x.Chapter.IsPublished && x.Chapter.Course.IsPublished
                    )
                    .OrderBy(x => x.Chapter.Course.SortOrder)
                    .ThenBy(x => x.Chapter.CourseId)
                    .ThenBy(x => x.Chapter.SortOrder)
                    .ThenBy(x => x.SortOrder)
                    .Select(x => new
                    {
                        x.LessonId,
                        x.Title,
                        x.ContentHtml,
                        ChapterTitle = x.Chapter.Title,
                        CourseTitle = x.Chapter.Course.Title,
                        x.Chapter.Course.Language,
                    })
                    .ToList()
                    .Select(x =>
                        Hit(x.LessonId, x.Language, x.CourseTitle + " · " + x.ChapterTitle, x.Title, x.ContentHtml, terms)
                    )
            );
            page.Exercises = Rank(
                db.Exercises.Where(x =>
                        x.IsPublished
                        && x.Lesson.IsPublished
                        && x.Lesson.Chapter.IsPublished
                        && x.Lesson.Chapter.Course.IsPublished
                    )
                    .OrderBy(x => x.Lesson.Chapter.Course.SortOrder)
                    .ThenBy(x => x.Lesson.Chapter.CourseId)
                    .ThenBy(x => x.Lesson.Chapter.SortOrder)
                    .ThenBy(x => x.Lesson.SortOrder)
                    .ThenBy(x => x.ExerciseId)
                    .Select(x => new
                    {
                        x.ExerciseId,
                        x.Title,
                        x.Statement,
                        LessonTitle = x.Lesson.Title,
                        CourseTitle = x.Lesson.Chapter.Course.Title,
                        x.Lesson.Chapter.Course.Language,
                    })
                    .ToList()
                    .Select(x =>
                        Hit(x.ExerciseId, x.Language, x.CourseTitle + " · " + x.LessonTitle, x.Title, x.Statement, terms)
                    )
            );
            return page;
        }

        // Title matches come first; the stable sort keeps curriculum order within each group.
        private static List<SearchHit> Rank(IEnumerable<SearchHit> hits)
        {
            return hits.Where(x => x != null).OrderBy(x => x.InTitle ? 0 : 1).ToList();
        }

        private static SearchHit Hit(int id, string language, string context, string title, string body, IList<string> terms)
        {
            title = Clean(title);
            body = Clean(body);
            string foldedTitle = Fold(title), foldedBody = Fold(body);
            if (!terms.All(x => IndexOfWord(foldedTitle, x, 0) >= 0 || IndexOfWord(foldedBody, x, 0) >= 0))
                return null;
            return new SearchHit
            {
                Id = id,
                Language = language,
                Context = context,
                InTitle = terms.All(x => IndexOfWord(foldedTitle, x, 0) >= 0),
                Title = Mark(title, foldedTitle, terms),
                Snippet = Snippet(body, foldedBody, terms),
            };
        }

        // About 200 characters of the text around the first matched term, cut at spaces.
        private static List<TextPart> Snippet(string body, string folded, IList<string> terms)
        {
            var found = terms.Select(x => IndexOfWord(folded, x, 0)).Where(x => x >= 0).ToList();
            int at = found.Count == 0 ? 0 : found.Min();
            int start = Math.Max(0, at - 60), end = Math.Min(body.Length, at + 140);
            if (start > 0)
            {
                int space = body.IndexOf(' ', start);
                if (space >= 0 && space < at)
                    start = space + 1;
            }
            if (end < body.Length)
            {
                int space = body.LastIndexOf(' ', end);
                if (space > at)
                    end = space;
            }
            var parts = Mark(body.Substring(start, end - start), folded.Substring(start, end - start), terms);
            if (start > 0)
                parts.Insert(0, new TextPart { Text = "… " });
            if (end < body.Length)
                parts.Add(new TextPart { Text = " …" });
            return parts;
        }

        // Splits text into runs and marks where a term of two or more characters matched.
        private static List<TextPart> Mark(string text, string folded, IList<string> terms)
        {
            var marked = new bool[text.Length];
            foreach (var term in terms.Where(x => x.Length > 1))
            {
                for (int at = IndexOfWord(folded, term, 0); at >= 0; at = IndexOfWord(folded, term, at + term.Length))
                {
                    for (int i = at; i < at + term.Length; i++)
                        marked[i] = true;
                }
            }
            var parts = new List<TextPart>();
            for (int start = 0, end; start < text.Length; start = end)
            {
                for (end = start + 1; end < text.Length && marked[end] == marked[start]; end++) { }
                parts.Add(new TextPart { Text = text.Substring(start, end - start), IsMatch = marked[start] });
            }
            return parts;
        }

        // A term matches at the start of a word, and a term shorter than four characters must be the
        // whole word: "hai" finds "hai số" but not "phải", "đa" does not find "dạng", "dict" finds "Dictionary".
        private static int IndexOfWord(string folded, string term, int from)
        {
            for (int at = folded.IndexOf(term, from, StringComparison.Ordinal); at >= 0; at = folded.IndexOf(term, at + 1, StringComparison.Ordinal))
            {
                int end = at + term.Length;
                if ((at == 0 || !char.IsLetterOrDigit(folded[at - 1]))
                    && (term.Length >= 4 || end == folded.Length || !char.IsLetterOrDigit(folded[end])))
                    return at;
            }
            return -1;
        }

        private static string Clean(string text)
        {
            text = Regex.Replace(text ?? "", @"\s+", " ").Trim();
            try
            {
                return text.Normalize();
            }
            catch (ArgumentException)
            {
                // A query can carry a lone surrogate such as %uD800, which Normalize rejects.
                return text;
            }
        }

        // Folding keeps one character per character, so a match in the folded text marks the same
        // range in the original.
        private static string Fold(string text)
        {
            var chars = text.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
                chars[i] = chars[i] < FoldTable.Length ? FoldTable[chars[i]] : char.ToLowerInvariant(chars[i]);
            return new string(chars);
        }

        // Lower case without marks up to Latin Extended Additional, where every Vietnamese letter sits.
        // đ has no decomposition, so it is mapped by hand.
        private static char[] BuildFoldTable()
        {
            var table = new char[0x1F00];
            for (int i = 0; i < table.Length; i++)
            {
                var c = (char)i;
                var latin = (i >= 0xC0 && i <= 0x24F) || i >= 0x1E00;
                table[i] = char.ToLowerInvariant(latin ? c.ToString().Normalize(NormalizationForm.FormD)[0] : c);
            }
            table['Đ'] = table['đ'] = 'd';
            return table;
        }
    }
}
