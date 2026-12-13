using System;
using System.Collections.Generic;
using WordAddin.Core.Model;

namespace WordAddin.Core.Rules
{
    /// <summary>
    /// Mức độ nghiêm trọng của một lỗi thể thức.
    /// </summary>
    public enum IssueSeverity
    {
        /// <summary>Cảnh báo, không bắt buộc sửa.</summary>
        Warning,
        /// <summary>Lỗi, không đúng quy định.</summary>
        Error
    }

    /// <summary>
    /// Một lỗi thể thức, kèm thông báo tiếng Việt và hành động sửa tự động (nếu có).
    /// </summary>
    public class FormatIssue
    {
        /// <summary>Mã lỗi ổn định, ví dụ MARGIN_TOP, FONT_NAME.</summary>
        public string Code { get; set; }
        /// <summary>Mức độ nghiêm trọng.</summary>
        public IssueSeverity Severity { get; set; }
        /// <summary>Thông báo tiếng Việt hiển thị cho người dùng.</summary>
        public string MessageVi { get; set; }
        /// <summary>Nhãn nút sửa, ví dụ "Đổi sang Times New Roman". Null nếu không có gợi ý tự động.</summary>
        public string FixLabelVi { get; set; }
        /// <summary>Hành động sửa trên mô hình tài liệu. Null nếu không có gợi ý tự động.</summary>
        public Action<DocumentModel> Fix { get; set; }
    }

    /// <summary>
    /// Kiểm tra mô hình tài liệu theo <see cref="DecreeSpec"/>.
    /// Không gọi Word, nên chạy được trong unit test và không cần Office.
    /// </summary>
    public static class FormatChecker
    {
        /// <summary>
        /// Kiểm tra lề trang và font của từng đoạn văn không rỗng.
        /// </summary>
        /// <param name="doc">Tài liệu cần kiểm tra. Không được null.</param>
        /// <returns>Danh sách lỗi (có thể rỗng). Không bao giờ trả về null.</returns>
        public static List<FormatIssue> Check(DocumentModel doc)
        {
            if (doc == null) throw new ArgumentNullException(nameof(doc));

            var issues = new List<FormatIssue>();
            CheckMargin(issues, "top", doc.Page.TopMm, DecreeSpec.TopMinMm, DecreeSpec.TopMaxMm, "Lề trên", (d, v) => d.Page.TopMm = v);
            CheckMargin(issues, "bottom", doc.Page.BottomMm, DecreeSpec.BottomMinMm, DecreeSpec.BottomMaxMm, "Lề dưới", (d, v) => d.Page.BottomMm = v);
            CheckMargin(issues, "left", doc.Page.LeftMm, DecreeSpec.LeftMinMm, DecreeSpec.LeftMaxMm, "Lề trái", (d, v) => d.Page.LeftMm = v);
            CheckMargin(issues, "right", doc.Page.RightMm, DecreeSpec.RightMinMm, DecreeSpec.RightMaxMm, "Lề phải", (d, v) => d.Page.RightMm = v);

            foreach (var p in doc.Paragraphs)
            {
                if (string.IsNullOrWhiteSpace(p.Text)) continue;

                if (!string.Equals(p.FontName, DecreeSpec.FontName, StringComparison.OrdinalIgnoreCase))
                {
                    int idx = p.Index;
                    issues.Add(new FormatIssue
                    {
                        Code = "FONT_NAME",
                        Severity = IssueSeverity.Error,
                        MessageVi = $"Đoạn {idx + 1}: font \"{p.FontName}\" không đúng quy định (Times New Roman).",
                        FixLabelVi = "Đổi sang Times New Roman",
                        Fix = d => SetFontByIndex(d, idx, DecreeSpec.FontName)
                    });
                }
            }
            return issues;
        }

        /// <summary>
        /// Đổi font của đoạn có <see cref="ParagraphInfo.Index"/> cho trước.
        /// Tìm theo Index, không theo vị trí trong danh sách, để không sửa nhầm đoạn.
        /// Không làm gì nếu không tìm thấy đoạn.
        /// </summary>
        /// <param name="doc">Tài liệu cần sửa.</param>
        /// <param name="index">Index của đoạn cần sửa.</param>
        /// <param name="fontName">Tên font mới.</param>
        private static void SetFontByIndex(DocumentModel doc, int index, string fontName)
        {
            var target = doc.Paragraphs.Find(x => x.Index == index);
            if (target != null) target.FontName = fontName;
        }

        /// <summary>
        /// Thêm lỗi nếu một lề nằm ngoài khoảng quy định. Gợi ý sửa là giá trị giữa khoảng.
        /// </summary>
        /// <param name="issues">Danh sách lỗi để thêm vào.</param>
        /// <param name="code">Hậu tố mã lỗi, ví dụ "top".</param>
        /// <param name="value">Giá trị lề hiện tại, mm.</param>
        /// <param name="min">Giá trị nhỏ nhất cho phép, mm.</param>
        /// <param name="max">Giá trị lớn nhất cho phép, mm.</param>
        /// <param name="label">Tên tiếng Việt của lề, dùng trong thông báo.</param>
        /// <param name="setter">Hàm ghi giá trị mới vào mô hình khi người dùng chọn sửa.</param>
        private static void CheckMargin(List<FormatIssue> issues, string code, double value, double min, double max,
            string label, Action<DocumentModel, double> setter)
        {
            if (value >= min && value <= max) return;
            double target = (min + max) / 2;
            issues.Add(new FormatIssue
            {
                Code = "MARGIN_" + code.ToUpperInvariant(),
                Severity = IssueSeverity.Error,
                MessageVi = $"{label} là {value} mm, ngoài khoảng {min}–{max} mm.",
                FixLabelVi = $"Đặt {label.ToLowerInvariant()} thành {target} mm",
                Fix = d => setter(d, target)
            });
        }
    }
}
