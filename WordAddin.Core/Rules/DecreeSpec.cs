namespace WordAddin.Core.Rules
{
    /// <summary>
    /// Thông số thể thức theo Phụ lục I, Nghị định 30/2020/NĐ-CP.
    /// Đây là hằng số cứng (hardcode). Khi quy định thay đổi, chỉ sửa file này.
    /// Nguồn: bản PDF Phụ lục I (VCCI). Chưa đối chiếu với Công báo.
    /// Kiểm tra hiệu lực trước khi phát hành.
    /// </summary>
    public static class DecreeSpec
    {
        /// <summary>Tên văn bản nguồn, hiển thị trong thông báo lỗi.</summary>
        public const string SourceNote = "Nghị định 30/2020/NĐ-CP, Phụ lục I";

        /// <summary>Chiều rộng khổ A4, mm.</summary>
        public const double PaperWidthMm = 210;
        /// <summary>Chiều cao khổ A4, mm.</summary>
        public const double PaperHeightMm = 297;

        /// <summary>Khoảng cho phép của lề trên, mm.</summary>
        public const double TopMinMm = 20, TopMaxMm = 25;
        /// <summary>Khoảng cho phép của lề dưới, mm.</summary>
        public const double BottomMinMm = 20, BottomMaxMm = 25;
        /// <summary>Khoảng cho phép của lề trái, mm.</summary>
        public const double LeftMinMm = 30, LeftMaxMm = 35;
        /// <summary>Khoảng cho phép của lề phải, mm.</summary>
        public const double RightMinMm = 15, RightMaxMm = 20;

        /// <summary>Font chữ bắt buộc.</summary>
        public const string FontName = "Times New Roman";

        /// <summary>Cỡ chữ nội dung tối thiểu, pt.</summary>
        public const double BodyFontMinPt = 13;
        /// <summary>Cỡ chữ nội dung tối đa, pt.</summary>
        public const double BodyFontMaxPt = 14;
    }
}
