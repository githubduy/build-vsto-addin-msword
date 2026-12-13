// Entry-point wiring for the VSTO add-in.
namespace WordAddin
{
    partial class ThisAddIn
    {
        private void InternalStartup()
        {
            this.Startup += new System.EventHandler(ThisAddIn_Startup);
            this.Shutdown += new System.EventHandler(ThisAddIn_Shutdown);
        }
    }
}
