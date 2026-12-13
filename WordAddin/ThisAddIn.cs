using System;
using Word = Microsoft.Office.Interop.Word;

namespace WordAddin
{
    public partial class ThisAddIn
    {
        public Word.Application Application => Globals.ThisAddIn == null ? null : Globals.ThisAddIn.app;

        private Word.Application app;

        private void ThisAddIn_Startup(object sender, EventArgs e)
        {
            Globals.ThisAddIn = this;
            app = this.Application;
        }

        private void ThisAddIn_Shutdown(object sender, EventArgs e)
        {
            Globals.ThisAddIn = null;
        }
    }
}
