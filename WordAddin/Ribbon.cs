using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Office = Microsoft.Office.Core;
using Word = Microsoft.Office.Interop.Word;

namespace WordAddin
{
    /// <summary>
    /// Ribbon của add-in. Nạp giao diện từ file <c>Ribbon.xml</c> nhúng trong assembly
    /// và xử lý callback của các nút.
    /// </summary>
    [ComVisible(true)]
    public class Ribbon : Office.IRibbonExtensibility
    {
        private Office.IRibbonUI ribbon;

        /// <summary>Tạo ribbon mới. Không làm gì thêm.</summary>
        public Ribbon()
        {
        }

        /// <summary>
        /// Trả về XML giao diện ribbon cho Word.
        /// Tên tài nguyên "WordAddin.Ribbon.xml" phải khớp với tên nhúng trong csproj.
        /// </summary>
        /// <param name="ribbonID">ID ribbon do Word yêu cầu. Không dùng trong add-in này.</param>
        /// <returns>Nội dung XML của ribbon.</returns>
        public string GetCustomUI(string ribbonID)
        {
            return GetResourceText("WordAddin.Ribbon.xml");
        }

        /// <summary>
        /// Chạy khi ribbon được nạp. Lưu tham chiếu để làm mới giao diện sau này.
        /// </summary>
        /// <param name="ribbonUI">Giao diện ribbon do Word cấp.</param>
        public void Ribbon_Load(Office.IRibbonUI ribbonUI)
        {
            this.ribbon = ribbonUI;
        }

        /// <summary>
        /// Callback của nút "Hello" (tên <c>OnHelloClicked</c> phải khớp với <c>onAction</c> trong Ribbon.xml).
        /// Chèn một dòng chữ vào vị trí con trỏ trong Word.
        /// </summary>
        /// <param name="control">Nút đã được bấm. Không dùng.</param>
        public void OnHelloClicked(Office.IRibbonControl control)
        {
            Word.Application app = Globals.ThisAddIn.Application;
            app.Selection.TypeText("Hello from the VSTO add-in!");
        }

        /// <summary>
        /// Đọc nội dung text của một tài nguyên nhúng trong assembly.
        /// </summary>
        /// <param name="resourceName">Tên đầy đủ của tài nguyên, gồm namespace.</param>
        /// <returns>Nội dung dạng text (UTF-8).</returns>
        private static string GetResourceText(string resourceName)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream stream = asm.GetManifestResourceStream(resourceName))
            using (StreamReader reader = new StreamReader(stream))
            {
                return reader.ReadToEnd();
            }
        }
    }
}
