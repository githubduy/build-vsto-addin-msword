using System;

namespace WordAddin
{
    public partial class ThisAddIn
    {
        private void ThisAddIn_Startup(object sender, EventArgs e)
        {
            Globals.ThisAddIn = this;
        }

        private void ThisAddIn_Shutdown(object sender, EventArgs e)
        {
            Globals.ThisAddIn = null;
        }
    }
}
