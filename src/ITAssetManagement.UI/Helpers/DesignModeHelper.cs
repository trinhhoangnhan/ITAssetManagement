using System.ComponentModel;
using System.Windows.Forms;

namespace ITAssetManagement.UI.Helpers
{
    internal static class DesignModeHelper
    {
        public static bool IsDesignMode(Control control)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return true;
            }

            Control current = control;
            while (current != null)
            {
                if (current.Site != null && current.Site.DesignMode)
                {
                    return true;
                }
                current = current.Parent;
            }

            return false;
        }
    }
}
