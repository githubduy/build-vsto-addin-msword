using System;
using System.Collections.Generic;
using WordAddin.Core.Model;

namespace WordAddin.Core.Rules
{
    public enum IssueSeverity { Warning, Error }

    public class FormatIssue
    {
        public string Code { get; set; }
        public IssueSeverity Severity { get; set; }
        public string MessageVi { get; set; }
        public string FixLabelVi { get; set; }   // null nếu không có gợi ý tự động
        public Action<DocumentModel> Fix { get; set; }
    }

    // Kiểm tra mô hình tài liệu theo DecreeSpec. Không gọi Word, nên chạy được trong unit test.
    public static class FormatChecker
    {
        public static List<FormatIssue> Check(DocumentModel doc)
        {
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
                        Fix = d => d.Paragraphs[idx].FontName = DecreeSpec.FontName
                    });
                }
            }
            return issues;
        }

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
