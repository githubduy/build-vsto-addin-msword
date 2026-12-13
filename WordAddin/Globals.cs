namespace WordAddin
{
    /// <summary>
    /// Điểm truy cập toàn cục tới instance add-in đang chạy.
    /// Được gán trong <see cref="ThisAddIn"/> khi khởi động và đặt về null khi tắt.
    /// Ribbon dùng biến này để gọi Word.
    /// </summary>
    internal static class Globals
    {
        /// <summary>Instance <see cref="ThisAddIn"/> hiện tại. Null khi add-in chưa khởi động hoặc đã tắt.</summary>
        internal static ThisAddIn ThisAddIn;
    }
}
