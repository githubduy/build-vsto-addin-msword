using System;
using System.Collections.Generic;
using System.Linq;
using WordAddin.Core.Model;
using WordAddin.Core.Rules;

namespace WordAddin.Core.Tests
{
    /// <summary>
    /// Các test cho <see cref="FormatChecker"/>. Mỗi test là một hàm không tham số.
    /// Hàm <see cref="All"/> liệt kê các test cần chạy.
    /// </summary>
    internal static class FormatCheckerTests
    {
        /// <summary>
        /// Trả về danh sách mọi test trong lớp này.
        /// </summary>
        /// <returns>Mảng các hàm test.</returns>
        public static Action[] All()
        {
            return new Action[]
            {
                NoIssuesWhenCompliant,
                TopMarginTooSmallIsReportedAndFixable,
                FontNameWrongIsReportedAndFixable,
                EmptyParagraphIsIgnored,
                FixTargetsParagraphByIndexNotPosition,
                NullDocumentThrows
            };
        }

        /// <summary>
        /// Tài liệu đúng quy định không có lỗi nào.
        /// </summary>
        private static void NoIssuesWhenCompliant()
        {
            var doc = Compliant();
            var issues = FormatChecker.Check(doc);
            Assert(issues.Count == 0, "Kỳ vọng 0 lỗi, nhận " + issues.Count);
        }

        /// <summary>
        /// Lề trên 10 mm nằm ngoài khoảng 20–25 mm. Phải báo MARGIN_TOP và sửa về giữa khoảng (22,5 mm).
        /// </summary>
        private static void TopMarginTooSmallIsReportedAndFixable()
        {
            var doc = Compliant();
            doc.Page.TopMm = 10;
            var issue = Single(FormatChecker.Check(doc));
            Assert(issue.Code == "MARGIN_TOP", "Sai mã lỗi: " + issue.Code);
            Assert(issue.Fix != null, "Lỗi lề phải có hành động sửa");
            issue.Fix(doc);
            Assert(Math.Abs(doc.Page.TopMm - 22.5) < 0.0001, "Sau khi sửa lề trên phải là 22,5, nhận " + doc.Page.TopMm);
        }

        /// <summary>
        /// Đoạn dùng Arial phải báo FONT_NAME, và hành động sửa đổi về Times New Roman.
        /// </summary>
        private static void FontNameWrongIsReportedAndFixable()
        {
            var doc = Compliant();
            doc.Paragraphs.Add(new ParagraphInfo { Index = 0, Text = "Nội dung", FontName = "Arial" });
            var issue = Single(FormatChecker.Check(doc));
            Assert(issue.Code == "FONT_NAME", "Sai mã lỗi: " + issue.Code);
            issue.Fix(doc);
            Assert(doc.Paragraphs[0].FontName == DecreeSpec.FontName, "Font sau khi sửa phải là Times New Roman");
        }

        /// <summary>
        /// Đoạn rỗng hoặc chỉ có khoảng trắng không bị kiểm tra font.
        /// </summary>
        private static void EmptyParagraphIsIgnored()
        {
            var doc = Compliant();
            doc.Paragraphs.Add(new ParagraphInfo { Index = 0, Text = "   ", FontName = "Arial" });
            Assert(FormatChecker.Check(doc).Count == 0, "Đoạn rỗng không được báo lỗi");
        }

        /// <summary>
        /// Hành động sửa phải tìm đoạn theo Index, không theo vị trí trong danh sách.
        /// Đoạn có Index = 5 đặt ở vị trí 0 phải là đoạn được sửa, đoạn Index 0 ở vị trí 1 không đổi.
        /// </summary>
        private static void FixTargetsParagraphByIndexNotPosition()
        {
            var doc = Compliant();
            doc.Paragraphs.Add(new ParagraphInfo { Index = 5, Text = "Chữ", FontName = "Arial" });
            doc.Paragraphs.Add(new ParagraphInfo { Index = 0, Text = "Khác", FontName = "Arial" });
            var issues = FormatChecker.Check(doc);
            var target = issues.Single(i => i.MessageVi.Contains("Đoạn 6"));
            target.Fix(doc);
            // Đoạn Index 5 nằm ở vị trí 0 trong danh sách và phải được sửa.
            Assert(doc.Paragraphs.Single(p => p.Index == 5).FontName == DecreeSpec.FontName, "Đoạn Index 5 phải được sửa");
            // Đoạn Index 0 nằm ở vị trí 1 và không được đụng tới.
            Assert(doc.Paragraphs.Single(p => p.Index == 0).FontName == "Arial", "Không được sửa đoạn có Index 0");
        }

        /// <summary>
        /// Truyền null phải ném ArgumentNullException.
        /// </summary>
        private static void NullDocumentThrows()
        {
            bool thrown = false;
            try { FormatChecker.Check(null); }
            catch (ArgumentNullException) { thrown = true; }
            Assert(thrown, "Kỳ vọng ArgumentNullException khi doc là null");
        }

        /// <summary>
        /// Tạo tài liệu đúng quy định: lề nằm trong khoảng, không có đoạn nào.
        /// </summary>
        /// <returns>Tài liệu mẫu hợp lệ.</returns>
        private static DocumentModel Compliant()
        {
            var doc = new DocumentModel();
            doc.Page.TopMm = 20;
            doc.Page.BottomMm = 20;
            doc.Page.LeftMm = 30;
            doc.Page.RightMm = 15;
            return doc;
        }

        /// <summary>
        /// Lấy đúng một lỗi từ danh sách, báo lỗi nếu số lượng khác 1.
        /// </summary>
        /// <param name="issues">Danh sách lỗi.</param>
        /// <returns>Lỗi duy nhất.</returns>
        private static FormatIssue Single(List<FormatIssue> issues)
        {
            Assert(issues.Count == 1, "Kỳ vọng đúng 1 lỗi, nhận " + issues.Count);
            return issues[0];
        }

        /// <summary>
        /// Ném lỗi nếu điều kiện sai.
        /// </summary>
        /// <param name="condition">Điều kiện cần đúng.</param>
        /// <param name="message">Thông báo khi sai.</param>
        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }
    }
}
