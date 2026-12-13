using System.Collections.Generic;

namespace WordAddin.Core.Model
{
    // Mô hình trung lập, không phụ thuộc Word. Add-in sẽ đọc tài liệu Word vào đây.
    public enum TextAlign { Left, Center, Right, Justify }

    public class PageSetup
    {
        public double PaperWidthMm = 210;   // A4
        public double PaperHeightMm = 297;  // A4
        public double TopMm = 20;
        public double BottomMm = 20;
        public double LeftMm = 30;
        public double RightMm = 15;
    }

    public class ParagraphInfo
    {
        public int Index;
        public string Text = string.Empty;
        public string FontName = "Times New Roman";
        public double FontSize = 13;
        public bool Bold;
        public bool Italic;
        public TextAlign Alignment = TextAlign.Justify;
    }

    public class DocumentModel
    {
        public PageSetup Page { get; } = new PageSetup();
        public List<ParagraphInfo> Paragraphs { get; } = new List<ParagraphInfo>();
    }
}
