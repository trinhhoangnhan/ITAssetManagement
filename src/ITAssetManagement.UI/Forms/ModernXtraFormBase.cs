using System;
using System.ComponentModel;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using ITAssetManagement.UI.Helpers;
using ITAssetManagement.UI.Infrastructure;

namespace ITAssetManagement.UI.Forms
{
    /// <summary>
    /// Provides common high-DPI styling and validation support for application forms.
    /// </summary>
    [DesignerCategory("Form")]
    public class ModernXtraFormBase : XtraForm
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ModernXtraFormBase"/> class.
        /// </summary>
        public ModernXtraFormBase()
        {
            ValidationProvider = new DXValidationProvider();
            AutoScaleMode = AutoScaleMode.Dpi;
        }

        /// <summary>
        /// Gets the shared validation provider for the form.
        /// </summary>
        protected DXValidationProvider ValidationProvider { get; }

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
