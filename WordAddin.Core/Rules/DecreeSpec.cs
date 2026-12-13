namespace WordAddin.Core.Rules
{
    // Thông số theo Phụ lục I, Nghị định 30/2020/NĐ-CP.
    // Nguồn: bản PDF Phụ lục I (VCCI). Chưa đối chiếu với Công báo; kiểm tra hiệu lực trước khi phát hành.
    public static class DecreeSpec
    {
        public const string SourceNote = "Nghị định 30/2020/NĐ-CP, Phụ lục I";

        public const double PaperWidthMm = 210;
        public const double PaperHeightMm = 297;

        public const double TopMinMm = 20, TopMaxMm = 25;
        public const double BottomMinMm = 20, BottomMaxMm = 25;
        public const double LeftMinMm = 30, LeftMaxMm = 35;
        public const double RightMinMm = 15, RightMaxMm = 20;

        public const string FontName = "Times New Roman";

        // Cỡ chữ nội dung văn bản.
        public const double BodyFontMinPt = 13, BodyFontMaxPt = 14;
    }
}
