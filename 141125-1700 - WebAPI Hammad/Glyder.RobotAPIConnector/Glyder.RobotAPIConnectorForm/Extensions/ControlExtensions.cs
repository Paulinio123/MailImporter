using System.Windows.Forms;

namespace Glyder.RobotAPIConnectorForm.Extensions
{
    public static class ControlExtensions
    {
        public static void RemoveFromUI(this TabPage tab)
        {
            try
            {
                TabControl parentTabControl = (TabControl)tab.Parent;
                parentTabControl.TabPages.Remove(tab);
            }
            catch (System.Exception)
            {
            }
        }
    }
}
