using System.Collections.Generic;

namespace WordAddin.Core.Model
{
    /// <summary>
    /// Căn lề của đoạn văn. Dùng để so khớp với quy định thể thức.
    /// </summary>
    public enum TextAlign
    {
        /// <summary>Căn trái.</summary>
        Left,
        /// <summary>Căn giữa.</summary>
        Center,
        /// <summary>Căn phải.</summary>
        Right,
        /// <summary>Căn đều hai lề.</summary>
        Justify
    }

    /// <summary>
    /// Thiết lập trang: khổ giấy và bốn lề (đơn vị mm).
    /// Mặc định là khổ A4 với lề 20/20/30/15 mm.
    /// </summary>
    public class PageSetup
    {
        /// <summary>Chiều rộng khổ giấy, mm. A4 = 210.</summary>
        public double PaperWidthMm = 210;
        /// <summary>Chiều cao khổ giấy, mm. A4 = 297.</summary>
        public double PaperHeightMm = 297;
        /// <summary>Lề trên, mm.</summary>
        public double TopMm = 20;
        /// <summary>Lề dưới, mm.</summary>
        public double BottomMm = 20;
        /// <summary>Lề trái, mm.</summary>
        public double LeftMm = 30;
        /// <summary>Lề phải, mm.</summary>
        public double RightMm = 15;
    }

    /// <summary>
    /// Thông tin định dạng của một đoạn văn trong tài liệu.
    /// </summary>
    public class ParagraphInfo
    {
        /// <summary>Vị trí đoạn (bắt đầu từ 0).</summary>
        public int Index;
        /// <summary>Nội dung văn bản của đoạn.</summary>
        public string Text = string.Empty;
        /// <summary>Tên font chữ.</summary>
        public string FontName = "Times New Roman";
        /// <summary>Cỡ chữ, pt.</summary>
        public double FontSize = 13;
        /// <summary>Đậm.</summary>
        public bool Bold;
        /// <summary>Nghiêng.</summary>
        public bool Italic;
        /// <summary>Kiểu căn lề của đoạn.</summary>
        public TextAlign Alignment = TextAlign.Justify;
    }

    /// <summary>
    /// Mô hình tài liệu trung lập, không phụ thuộc Word.
    /// Add-in đọc tài liệu Word vào mô hình này, rồi kiểm tra bằng <see cref="Rules.FormatChecker"/>.
    /// </summary>
    public class DocumentModel
    {
        /// <summary>Thiết lập trang của tài liệu.</summary>
        public PageSetup Page { get; } = new PageSetup();

        /// <summary>Danh sách đoạn văn theo thứ tự xuất hiện.</summary>
        public List<ParagraphInfo> Paragraphs { get; } = new List<ParagraphInfo>();
    }
}
