using System;

namespace WordAddin
{
    /// <summary>
    /// Điểm vào của add-in VSTO cho Word. Lớp này nhận sự kiện khởi động và tắt của Word.
    /// Lưu ý: lớp này cần lớp cơ sở và constructor do Visual Studio sinh ra.
    /// Xem docs/BUILD_ERRORS.md, mục CS7036 và CS1061.
    /// </summary>
    public partial class ThisAddIn
    {
        /// <summary>
        /// Chạy khi Word khởi động và add-in được nạp. Gán <see cref="Globals.ThisAddIn"/>.
        /// </summary>
        /// <param name="sender">Nguồn sự kiện, do VSTO truyền vào.</param>
        /// <param name="e">Tham số sự kiện.</param>
        private void ThisAddIn_Startup(object sender, EventArgs e)
        {
            Globals.ThisAddIn = this;
        }

        /// <summary>
        /// Chạy khi Word đóng hoặc add-in bị gỡ. Xóa <see cref="Globals.ThisAddIn"/>.
        /// </summary>
        /// <param name="sender">Nguồn sự kiện, do VSTO truyền vào.</param>
        /// <param name="e">Tham số sự kiện.</param>
        private void ThisAddIn_Shutdown(object sender, EventArgs e)
        {
            Globals.ThisAddIn = null;
        }
    }
}
