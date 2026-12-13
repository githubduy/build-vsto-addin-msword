namespace WordAddin
{
    /// <summary>
    /// Phần đăng ký sự kiện của <see cref="ThisAddIn"/>.
    /// Trong project Visual Studio thật, file này do trình thiết kế sinh ra. Không sửa tay.
    /// </summary>
    partial class ThisAddIn : Microsoft.Office.Tools.AddInBase
    {
        /// <summary>
        /// Gắn hai sự kiện Startup và Shutdown vào các handler tương ứng.
        /// Được gọi từ constructor do Visual Studio sinh ra.
        /// </summary>
        private void InternalStartup()
        {
            this.Startup += new System.EventHandler(ThisAddIn_Startup);
            this.Shutdown += new System.EventHandler(ThisAddIn_Shutdown);
        }
    }
}
