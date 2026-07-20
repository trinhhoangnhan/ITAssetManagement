using System;
using System.ComponentModel;
using DevExpress.XtraEditors;
using ITAssetManagement.UI.Helpers;

namespace ITAssetManagement.UI.Infrastructure
{
    /// <summary>
    /// Provides common high-DPI styling for reusable DevExpress user controls.
    /// </summary>
    [DesignerCategory("Code")]
    public class ModernXtraUserControlBase : XtraUserControl
    {
        /// <inheritdoc />
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignModeHelper.IsDesignMode(this))
            {
                return;
            }

            ModernUiService.Apply(this);
        }
    }
}
